<?php
error_reporting(0);
include('Api/AmfUtils.php');

if($_SERVER["REQUEST_METHOD"] === "POST" && $_SERVER["CONTENT_TYPE"] === "application/x-amf") {
    $au = new AmfUtils();
    $indent = $_GET['indent'];
    echo $au->ToJson(($indent == "true" ? true : false));
}
else
echo json_encode(["responseCode" => 999, "message" => "Invalid format."]);
?>