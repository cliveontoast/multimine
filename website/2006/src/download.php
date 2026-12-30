<?php

include("home.php");
include("$home/functions.php");
include("$home/global_variables.php");


$keywords = "Download Multimine Multiplayer Minesweeper";
$description = "Download Multimine - Home page of Multiplayer Minesweeper";
$title = "Multimine - Multiplayer Minesweeper";
$file_ = $_SERVER['PHP_SELF'];

preSkeleton($file_, $keywords, $description, $home, $title, $log_file);
?><h3>Download Multi-mine</h3>
Had enough reading and just want to play the game? The easiest way to play this 
game is to have Microsoft Windows installed. 
<p>Multimine&#8217;s current version is 26, download the latest one here, <a href="multimine.zip">multimine.zip</a>. 
</p>
<p>If you are downloading it for the first time and have Windows 9x, ME, NT, 2000 
  you need to download an additional file, <a href="gdiplus.zip">gdiplus.zip</a></p>
<p>Please extract both zip files into the same directory as the miltimine.exe 
  requires the gdiplus.dll file. In order not to break the conditions of the gdiplus.dll 
  file, Microsoft says not to move it to your Windows or windows\system directory. 
  Moving it here does mean that it makes life easier though ?<br>
</p>
<p>
If you're looking for older versions then you can download<br>
<a href="older.versions/multimine-25-debug.zip">Multimine 25 here</a><br>
<a href="older.versions/multimine-22.zip">Multimine 22 here</a>
</p>
<?php
postSkeleton();
?>
