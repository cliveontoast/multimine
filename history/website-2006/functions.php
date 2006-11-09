	<?php

include("client_info.php");

/**	Prints out the header for all html files
 *	@param	file 			The file that is calling this function
 *	@param	keywords		The keywords for the web page for search engins
 *	@param	description		The description of the web page for the search engine
 *	@param	home			The location of the root directory of this web page
 *	@param	title			The title of this web page
 */
function includeHeader($file, $keywords, $description, $home, $title){
?>
	<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
	<html>
	<head>
	<META NAME="keywords" CONTENT="Multi-mine multimine multiplayer minesweeper <?php echo $keywords ?>">
	<META NAME="description" CONTENT="<?php echo $description ?>">
	<META HTTP-EQUIV="Expires" CONTENT="Tue, 20 Aug 1996 14:25:27 GMT">
	<link rel="stylesheet" type="text/css" href="<?php echo $home ?>/mm<?php

	/*
	this solves the problem where opera makes a crap display of the 0 border tables
	so ive made a new css file with this not in it

	later on, perhaps add in specific ie and netscape ones accordingly
	*/
	if($client->browser{0} == 'O')
		echo '.opera';

	?>.css">
	<meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1">
	<title><?php echo $title ?></title>
	</head>
<?php
}

function email_maintainer($file_, $message){
	include("maintainer.php");
	$message = "Hello maintainer,

	You are being sent this email because a php page is having a problem and you are listed as the maintainer.

	$message";

	mail($maintainer, "BLIA YAD WA Web Problem!", $message,
		 "From: clives_php_scripts@$SERVER_NAME\r\n"
		."Reply-To: clives_php_scripts@$SERVER_NAME\r\n"
		."X-Mailer: PHP/" . phpversion());
}

function logRequest($file_, $log){

	$log_file=fopen("$log","a");
	$timE = date("Y-m-d H:i:s");
	$tim = time();
	$remote_host = $_SERVER['REMOTE_HOST'];
	$user_agent = $_SERVER['HTTP_USER_AGENT'];
	if (getenv(HTTP_X_FORWARDED_FOR)) {
		$ip = getenv(HTTP_X_FORWARDED_FOR);
	} else {
		$ip = getenv(REMOTE_ADDR);
	}

	if (empty($remote_host)){
		$answer = `dig -x $ip |grep "ANSWER:" |cut -d',' -f2|cut -d':' -f2|cut -d' ' -f2`;
		if ( $answer == 1)
			$ip_string = `dig -x $ip |grep -A1 "ANSWER SECTION"|tail -n1`;
		else if($answer == 0)
			$ip_string = `dig -x $ip |grep -A1 "AUTHORITY SECTION"|tail -n1`;
		else
			$remote_host="a b c d Unknown_IP";
		$tok = strtok($ip_string," \n\t");
		$tok = strtok(" \n\t");
		$tok = strtok(" \n\t");
		$tok = strtok(" \n\t");
		$remote_host = strtok(" \n\t");
	}
	$splitter="¯";
	$time_def="0";
	//echo "$remote__<br>\n";
	//echo "file = $file_ $remote_host # $ip # timestamp timE $user_agent";
	fwrite($log_file,$file_.$splitter.$remote_host.$splitter.$ip.$splitter.$tim.$splitter.$timE.$splitter.$user_agent."\n");
}

function printMenu(){
?>
<a href="index.php" class="menu">Home</a><br>
<a href="features.php" class="menu">Features</a><br>
<a href="howtoplay.php" class="menu">How to play</a><br>
<a href="download.php" class="menu">Download</a><br>
<a href="irc.php" class="menu">IRC channel</a><br>
<a href="screenshots.php" class="menu">Screenshots</a><br>
<a href="history.php" class="menu">History</a><br>
<a href="future.php" class="menu">Future</a><br>
<a href="faq.php" class="menu">FAQ</a><br>
<a href="links.php" class="menu">Links</a><br>
<a href="contact.php" class="menu">Contact Author</a><br>
<IMG SRC="http://counter.digits.com/wc/-d/4/multimine" ALIGN=middle
      WIDTH=0 HEIGHT=0 BORDER=0 HSPACE=0 VSPACE=0>
<?php
}

/**	Sets up all the php required before the actual client area. This includes, header info, menu, tables setups.
 *	@param	file 			The file that is calling this function
 *	@param	keywords		The keywords for the web page for search engins
 *	@param	description		The description of the web page for the search engine
 *	@param	home			The location of the root directory of this web page
 *	@param	title			The title of this web page
 */
function preSkeleton($file, $keywords, $description, $home, $title, $log_file){
	includeHeader($file, $keywords, $description, $home, $title);
	//logRequest($file, $log_file);
?>	<body background="clientArea.gif">
	<TABLE BORDER="0" CELLSPACING="0" CELLPADDING="0" WIDTH="100%">
	<tr>
	<td style="background: url(topbackground.gif);"  colspan="2" height="100">
		<img src="top.jpg" alt="Multi-mine">
	</td>
	</tr>
	<TR style="background: url(clientArea.gif);">
    <TD WIDTH="130" VALIGN="TOP">
<?php printMenu() ?>
	</TD>
	<TD valign="top">
<?php
}

function postSkeleton(){
?>
	</TD>
	</TR>
	</TABLE>
	</BODY>
	</HTML>
<?php
}
/*
function list_my_files($this_file){
	if ($handle = opendir('.')) {
		while (false !== ($file = readdir($handle))) {
			if ($file != "." && $file != ".." && $file != "home.php" && $file != "index.php" && $file != $this_file) {
				$list_of_files[] = $file;
			}
		}
		closedir($handle);
	}
	return $list_of_files;
}
*/
?>
