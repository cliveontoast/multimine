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
<p>Here we have a screenshot of two players, Yellow and Orange. It's at the end of the game and Orange won. Notice that we've been clicking on some mines. In Multimine it's not the end of the game when a player clicks on a mine, their points are subtracted by a set amount (subject to the owner of the game)</p>
<img src="multimine-game1.gif">
<?php
postSkeleton();
?>
