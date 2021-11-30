<?php
include('vendor/autoload.php');
require_once 'Checksum/ChecksumCalculator.php';

class JsonUtils {

    private $Data;

    public function __construct() {
        $content = file_get_contents("php://input");

        if(empty($content) || !$this->IsJson($content))
        exit($this->Error(["responseCode" => 999, "message" => "Invalid format."]));
        else
        $this->Data = $this->FixAndDecodeJson($content);
    }

    private function IsJson($input) : bool
    {
        $input = json_decode($input);
        if($input == "" || $input == null) return false; else return true;
    }

    private function Error($err) {
        return json_encode($err);
    }

    private function ConvertToUtf8($input) : string
    {
        $utf8 = '';
        $max = strlen($input);
    
        for($i = 0; $i < $max; $i++) {
            if($input{$i} == "&")
            $new = "&x26;";
            else if((ord($input{$i}) < 32) or (ord($input{$i}) > 127)) {
                $neu = urlencode(utf8_encode($input{$i}));
                $neu = preg_replace('#\%(..)\%(..)\%(..)#','&#x\1;&#x\2;&#x\3;', $neu);
                $neu = preg_replace('#\%(..)\%(..)#','&#x\1;&#x\2;', $neu);
                $neu = preg_replace('#\%(..)#','&#x\1;', $neu);
            }
            else
            $new = $input{$i};
    
            $utf8 .= $new;
        }
    
        $utf8 = preg_replace('/[^a-z0-9_<>\\s!@#$%^&*()+={}\\[\\]|\\/:;"\\\'?.,®-]/i', '', $utf8);
        return str_replace('u001d', '', str_replace('u001f', '', str_replace('u001', '', str_replace('u001e', '', $utf8))));
    }

    private function FixAndDecodeJson($input) : array {
        $jsonInput = json_encode(json_decode($input)); // make sure its not indented
        $contentData = explode(',"Type":', explode(',"Body":', $jsonInput)[1])[0];
        $contentUtf8 = $this->ConvertToUtf8($contentData);
        $jsonInput = str_replace($contentData, $contentUtf8, $jsonInput);
        $jsonInput = json_decode($jsonInput, true); // want to convert to an array, not an object
        return $jsonInput;
    }

    private function GenerateGUID()
    {
        if (function_exists('com_create_guid') === true)
        {
            return strtolower(trim(com_create_guid(), '{}'));
        }
    
        return strtolower(sprintf('%04X%04X-%04X-%04X-%04X-%04X%04X%04X', mt_rand(0, 65535), mt_rand(0, 65535), mt_rand(0, 65535), mt_rand(16384, 20479), mt_rand(32768, 49151), mt_rand(0, 65535), mt_rand(0, 65535), mt_rand(0, 65535)));
    }

    private function ApplyMethod() {
        $this->Data["Method"] = strval(explode('Gateway.aspx?method=', $this->Data["Host"])[1]);
    }

    public function ToAmf($encoding = 3) {
        if(isset($this->Data["Host"]) && isset($this->Data["Headers"]) && isset($this->Data["Body"]) && isset($this->Data["Type"])) {
            $this->ApplyMethod();

            $client = new SabreAMF_Client($this->Data["Host"]);
            $client->setEncoding($encoding);

            switch($this->Data["Type"]) {
                case 0:
                    if(isset($this->Data["Body"][0]) && is_array($this->Data["Body"][0]) && array_key_exists('Ticket', $this->Data["Body"][0]))
                    $this->Data["Body"][0] = new TicketHeader($this->Data["Body"][0]["Ticket"]);

                    if(!empty($this->Data["Headers"]["Session"]))
                    $client->addHeader("sessionID", false, $this->Data["Headers"]["Session"]);

                    if($this->Data["Headers"]["Checksum"]) {
                        $checksumCalc = new ChecksumCalculator();
                        $client->addHeader("id", false, $checksumCalc->createChecksum($this->Data["Body"]));
                    }

                    $client->addHeader("needClassName", false, true);
                    $amfResponse = $client->Encode($this->Data["Method"], $this->Data["Body"]);

                    if($this->IsJson($amfResponse))
                    return $this->Error(["responseCode" => 999, "message" => "Error in encoding."]);
                    else {
                        header("Content-Type: application/x-amf");
                        return $amfResponse;
                    }

                case 1:
                    $client->addHeader("RequestPersistentHeader", true, new SabreAMF_TypedObject(null, ["name" => "DSId", "mustUnderstand" => false, "data" => $this->GenerateGUID()]));
        
                    if($this->Data["Headers"]["Checksum"]) {
                        $checksumCalc = new ChecksumCalculator();
                        $loc3 = [(empty($this->Data["Headers"]["Ticket"]) ? null : new TicketHeader($this->Data["Headers"]["Ticket"])), $this->Data["Body"]];
                        $client->addHeader("hashContent", true, $checksumCalc->createChecksum($loc3));
                    }
        
                    $amfResponse = $client->EncodeRes($this->Data["Method"], $this->Data["Body"]);

                    if($this->IsJson($amfResponse))
                    return $this->Error(["responseCode" => 999, "message" => "Error in encoding."]);
                    else {
                        header("Content-Type: application/x-amf");
                        return $amfResponse;
                    }

                default:
                    return $this->Error(["responseCode" => 999, "message" => "Invalid type."]);
            }

            return $this->Error(["responseCode" => 999, "message" => "Something went wrong."]);
        }
        else
        return $this->Error(["responseCode" => 999, "message" => "Invalid format."]);
    }

}

?>