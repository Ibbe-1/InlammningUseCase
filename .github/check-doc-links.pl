#!/usr/bin/env perl
#
# Kontrollerar att varje länk till en fil i repot pekar på en fil som finns.
#
# Bakgrund: dokumenten numrerades om (01–07) och länkarna i issues, skript och
# kodkommentarer pekade kvar på gamla filnamn. Det är den sortens fel som ingen
# ser förrän någon klickar, och därför kör CI det här på varje PR.
#
# Kontrollerar:
#   1. markdown-länkar i *.md till lokala filer, relativt dokumentets mapp,
#   2. strängar av formen docs/NN-namn.md i kod och skript.
#
# Ankare (#…) kontrolleras inte – bara att filen finns.

use strict;
use warnings;
use File::Basename qw(dirname);
use File::Spec;

my @md    = split /\n/, `git ls-files "*.md"`;
my @other = split /\n/, `git ls-files "*.cs" "*.sh" "*.html" "*.yml"`;
my $fails = 0;

sub broken {
    my ($file, $line, $target, $why) = @_;
    print "FEL  $file:$line  ->  $target  ($why)\n";
    $fails++;
}

# 1. Markdown-länkar till lokala filer.
for my $file (@md) {
    open my $fh, '<', $file or next;
    my $dir = dirname($file);
    my $lineno = 0;

    while (my $line = <$fh>) {
        $lineno++;

        while ($line =~ /\]\(([^)\s]+)\)/g) {
            my $target = $1;

            next if $target =~ m{^(https?:|mailto:|#)};   # externt eller rent ankare
            $target =~ s/#.*$//;                          # bort med ankaret
            next if $target eq '';

            my $path = File::Spec->canonpath("$dir/$target");
            $path =~ s{\\}{/}g;

            broken($file, $lineno, $target, 'filen finns inte')
                unless -e $path;
        }
    }
    close $fh;
}

# 2. Referenser till dokumentfiler ur kod, skript och arbetsflöden.
for my $file (@other) {
    open my $fh, '<', $file or next;
    my $lineno = 0;

    while (my $line = <$fh>) {
        $lineno++;

        while ($line =~ m{((?:\.\./)*docs/[0-9A-Za-z._-]+\.md)}g) {
            my $target = $1;
            (my $bare = $target) =~ s{^(\.\./)+}{};

            broken($file, $lineno, $target, 'dokumentet finns inte')
                unless -e $bare;
        }
    }
    close $fh;
}

if ($fails) {
    print "\n$fails trasig(a) länk(ar).\n";
    exit 1;
}

print "Alla länkar till filer i repot pekar på filer som finns.\n";
exit 0;
