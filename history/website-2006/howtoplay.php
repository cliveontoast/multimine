
<?php

include("home.php");
include("$home/functions.php");
include("$home/global_variables.php");


$keywords = "Multimine - Multiplayer Minesweeper";
$description = "Multimine - Home page of Multiplayer Minesweeper";
$title = "Multimine - Multiplayer Minesweeper";
$file_ = $_SERVER['PHP_SELF'];

preSkeleton($file_, $keywords, $description, $home, $title, $log_file);
?>
<h3>How to play Multimine</h3><p>Multimine is based on very similar rules to the original minesweeper. You click 
on squares, to either reveal what is underneath, or to flag them because you believe 
a mine exists underneath it.
</p>
<p>
The differences are that it's multiplayer!</p>
<p>
Another difference is that if you see other players flagging 
squares that in your opinion do not have mines underneath them, you have the opportunity to 
significantly reduce their score by revealing what was there! If there wasn't a mine there then they
lose a bunch of points!</p>
<p>
Yet another difference would be that you don't die when you click on a mine. You just lose a bunch of points.
</p>
<p>
The scoring system in multimine is slightly different to the original too. In order to encourage people to
click on squares, every reveal of a square is worth something. Even if you never flag a mine, because 
everyone always beats you too it, you can still get points.
</p>
<?php
postSkeleton();
?>
