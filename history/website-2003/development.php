<?php

include("home.php");
include("$home/functions.php");
include("$home/global_variables.php");


$keywords = "development";
$description = "Development news for multi-mine";
$title = "Development news";
$file_ = $_SERVER['PHP_SELF'];

preSkeleton($file_, $keywords, $description, $home, $title, $log_file);
?><h3>Development</h3>
<p>The current development of multimine is in the &#8220;it&#8217;s done as far 
  as I&#8217;m concerned&#8221; phase. The features that I originally wanted multimine 
  to be have all been completed. There is a lot more than the game can be extended 
  to, but currently I do not have the inspiration to continue developing it until 
  perhaps it becomes so popular that the community demand it!</p>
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