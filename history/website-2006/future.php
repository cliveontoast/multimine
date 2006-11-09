<?php

include("home.php");
include("$home/functions.php");
include("$home/global_variables.php");


$keywords = "Multimine - Multiplayer Minesweeper";
$description = "Multimine - Home page of Multiplayer Minesweeper";
$title = "Multimine - Multiplayer Minesweeper";
$file_ = $_SERVER['PHP_SELF'];

preSkeleton($file_, $keywords, $description, $home, $title, $log_file);
?><h3>Development</h3>
<p>Since 2003 up until October 16th 2006 there was very little done on 
multimine. At one stage the source code was thought to have been lost!
The devolpment of multimine was in the &#8220;it&#8217;s done as far
as I&#8217;m concerned&#8221; phase. The features that I originally wanted 
multimine to have had all been completed. There was a lot more than the game
to be extended but I had had enough, there just wasn't any inspiration left.
I fleetingly said that perhaps one day it would become popular and the
community would demand it!
</p>
<p>
Well that day has come my friends, ever since Andrew McCauley (schu) 
got in contact with me there have been new developments. It appears that 
there is a minesweeper community out there who actually enjoys playing 
multimine! 
Check out the <a href="links.php">links</a>. From version 25 is all new stuff!
Requested from the community. If you have something you would like, then
let me know, you may just get lucky enough to have it in the next version.
</p>

<p>Here is a brief list of things that can be put into a newer version of the 
  game.</p>
<p>Team based games.<br>
  ie. More than just deathmatch game type.</p>
<p>Dedicated server written in ANSI C.<br>
  Client that can send dedicated servers messages to change their settings. </p>
<p>Clients message a server about the Luigi question.<br>
  Servers message a central server when they play a game.</p>
<p>Consider how to solve when clients dont want to click anywhere.<br>
  ideas so far include the following:</p>
<p>-deduct points after 20 seconds of idle, this can be discriminatory to the 
  losers.<br>
  -deduct points from the highest player(s) until everyone is zero or someone 
  clicks.<br>
  -have a give up button which stops points going down, but also forfeits clicking.<br>
  -The game can end if all players have clicked the give up button, finally a 
  use for the<br>
  smilie!</p>
<?php
postSkeleton();
?>
