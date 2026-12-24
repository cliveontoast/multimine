<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head>
<META NAME="keywords" CONTENT="homepage Multi-mine multimine multiplayer minesweeper" >
<META NAME="description" CONTENT="Multi-mine home page">
<META HTTP-EQUIV="Expires" CONTENT="Tue, 20 Aug 1996 14:25:27 GMT">
<link rel="stylesheet" type="text/css" href="http://multimine.hopto.org/mm.css">
<meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1">
<title>Welcome to the Luigi Easter Egg vote of Multi-mine</title>
</head>
	<body background="http://multimine.hopto.org/clientArea.gif">
<TABLE BORDER="0" CELLSPACING="0" CELLPADDING="0" WIDTH="100%">
<tr>
<td style="background: url(http://multimine.hopto.org/topbackground.gif);"  colspan="2" height="100">
	<img src="http://multimine.hopto.org/top.jpg" alt="Multi-mine">
</td>
</tr>
<TR style="background: url(http://multimine.hopto.org/clientArea.gif);">
<td>
<p>Voting results for the Luigi Easter Egg are as follows:</p>
<?php
import_request_variables("gP","");
$poll = "luigiEasterEgg.poll";
if ($poll == "") {
 	echo "You didn't specify a poll to view.";
} 
else if (file_exists("$poll") != 1) {
 	echo "That poll doesn't exist yet.";
} 
else {
	
	if (getenv(HTTP_X_FORWARDED_FOR)) {
    	$ip = getenv(HTTP_X_FORWARDED_FOR); 
	} else { 
	    $ip = getenv(REMOTE_ADDR);
	}

	if ($vote != "" && `cat $poll | grep $vote` != "" && `cat $poll | tail -n 1 | cut -f2` != "$ip\n" && `cat $poll |grep $ip` == "" && `echo $ip | grep 130.94` == "") {
  		$file=fopen("$poll","a");
  		$timE = date("Y-m-d_H:m:s");
  		fwrite($file,"$vote $ip $timE\n");
  		fclose($file);
 	}
	else {
		$voted_twice = true;
	}
 	echo `cat $poll | head -n 1`;
 	$options=split(':', `cat $poll | head -n 2 | tail -n 1`);
	
	reset($options);
 	$count=0;
 	$high=0;
 	while (list(, $value) = each($options)) {
		if (trim($value) != "") {
   			$count=$count+trim(`cat $poll | grep $value | wc -l`)-1;
   			if (trim(`cat $poll | grep $value | wc -l`)-1 > $high)
   			$high=trim(`cat $poll | grep $value | wc -l`)-1;
  		}
 	}
 	
	reset($options);
 	echo "<p><table class=\"noborder\">";
 	while (list(, $value) = each($options)) {
  		if (trim($value) != "") {  
   			$thi=trim(`cat $poll | grep $value | wc -l`)-1;
   			$spaced=str_replace("_", " ", $value);
  			echo "<tr><td><center>$spaced:</center></td>";
   			if ($thi <= 0)
    			echo "<td></td>";
   			else {
    			if ($thi == $high)
     				echo "<td>&nbsp;<img src=\"poll_green.jpg\" ";
    			else
     				echo "<td>&nbsp;<img src=\"poll_red.jpg\" ";
    			echo "width=\""; echo $thi/$high*250; echo "\" ";
    			echo "height=\"17\">&nbsp;</td>";
   			}
   			echo "<td><small>"; 
			if ($count > 0){
				echo round($thi/$count*100);
				echo "%";
			}
   			if ($thi == 1)
    			echo " (1 vote)";
   			else
    			echo " ($thi votes)";
   			echo "</small></td></tr>\n";
  		}		
 	}
	echo "</table>";
	echo "<p>Total votes: $count</p>";
	if($voted_twice)
		echo "<p>Next time, try not to vote twice</p>";
}
?>

<p>Thanks goes to <a href="http://tartarus.uwa.edu.au/~wedgey">danno</a> for the poll code.</p>
<p>Visit the <a href="http://multimine.hopto.org/">home of Multimine</a></p>
</td>
</tr>
</TABLE>
</BODY>
</HTML>