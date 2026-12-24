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
<h3>Contact the Author</h3>
<p>
I'm sorry I've been so uncontactable in the recent years but feel free to contact me the author, Clive Gout via any of the following:
</p>
<p>
Send me a web pager message through <a href="http://web.icq.com/wwp?Uin=20269272">ICQ</a>,
I ignore all regular ICQ messages from contacts not on my list.
</p>
<p>
I'm not sure how you can contact me via MSN, because I ignore all messages from people not on my contact list.
</p>
<p>

Send me an email, <a href="&#109;&#117;&#108;&#116;&#105;&#109;&#105;&#110;&#101;&#064;&#099;&#108;&#105;&#118;&#101;&#046;&#105;&#100;&#046;&#097;&#117;">multimine AT the domain clive.id.au</a>. Email is often spammed so if this isn't working then please don't hesitate to call or SMS me on +61 429025483 (australia - 0429025483)
</p>

<?php
postSkeleton();
/* http://www.wbwip.com/wbw/emailencoder.html */
?>
