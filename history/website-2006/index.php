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
<h3>Multimine - Multiplayer Minesweeper Home Page</h3>
<p>
Welcome to the home of multimine, the first multiplayer minesweeper game where you can truly battle
against one another to find the ultimate champion of minesweeper.
</p>
<p>
If you have played and enjoyed minesweeper, have friends
who have played and enjoyed minesweeper, then this is the game for you!
</p>
<?php
postSkeleton();
?>
