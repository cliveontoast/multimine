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
<h3>Frequently Asked Questions (and answers)</h3>
<p>Question:<br>
The game keeps complaining about a missing DLL file.
</p>
<p>The dynamic link library gdiplus.dll could not be found in the specified path...</p>
<p>Answer:<br>
  Put gdiplus.dll into one of those directories. You can put it in the same directory<br>
  as multimine, or one of the windows directories, providing it doesnt break any 
  licences.</p>
<p>Question:<br>
  Why isn&#8217;t feature xyz in the game? I think that would be cool</p>
<p>Answer:<br>
  I can&#8217;t do everything everyone wants. Please accept the game as it is 
  and enjoy it.<br>
</p>
<?php
postSkeleton();
?>
