<?php
error_reporting(0);
include('Api/JsonUtils.php');
//include('Api/AmfUtils.php');

if($_SERVER["REQUEST_METHOD"] === "POST" && $_SERVER["CONTENT_TYPE"] === "application/json") {
    $ju = new JsonUtils();
    echo $ju->ToAmf();
}
else
echo json_encode(["responseCode" => 999, "message" => "Invalid format."]);
?>