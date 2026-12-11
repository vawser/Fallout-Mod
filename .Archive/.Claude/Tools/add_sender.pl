# usage: perl add_sender.pl FILE MISSION HOOK_TRIGGER EVENT_ID
# Inserts, at the top of MISSION's effect block, a block that sends offer EVENT_ID
# to every country matching HOOK_TRIGGER that is not at war with ROOT or its subject.
use strict;
my ($file, $mission, $hook, $id) = @ARGV;
local $/; open my $fh, '<', $file or die; my $s = <$fh>; close $fh;
my $eol = ($s =~ /\r\n/) ? "\r\n" : "\n";
my $block = join($eol,
 "\t\t\tcustom_tooltip = HOOK_OFFER_SENT_TT",
 "\t\t\tevery_country = {",
 "\t\t\t\tlimit = {",
 "\t\t\t\t\t$hook = yes",
 "\t\t\t\t\tNOT = { war_with = ROOT }",
 "\t\t\t\t\tNOT = { is_subject_of = ROOT }",
 "\t\t\t\t}",
 "\t\t\t\tcountry_event = { id = fallout_mission_hooks.$id }",
 "\t\t\t}", "");
my $n = ($s =~ s/(\t$mission = \{.*?\r?\n\t\teffect = \{\r?\n)/$1$block/s);
die "mission $mission not found in $file\n" unless $n;
open $fh, '>', $file or die; print $fh $s; close $fh;
print "ok $mission\n";
