<?php
include('vendor/autoload.php');

class AmfUtils {

    private $Data;

    public function __construct() {
        $content = file_get_contents("php://input");

        if(empty($content) || $this->IsJson($content))
        exit($this->Error(["responseCode" => 999, "message" => "Invalid format."]));
        else
        $this->Data = $content;
    }

    private function IsJson($input) : bool
    {
        $input = json_decode($input);
        if($input == "" || $input == null) return false; else return true;
    }

    private function Error($err) {
        return json_encode($err);
    }

    private function IsArrayCollection($array, $keySearch) {
        try {
            foreach($array as $key => $value) // key is basically useless
            if(is_array($value) && array_key_exists($keySearch, $value))
            return true;

            return false;
        }
        catch(Exception $e) {
            return false;
        }
    }

    private function IsObjectArray($array) {
        try {
            if(!isset($array["0"]) && empty($array["0"]) && !array_key_exists('IsArrayCollection', $array))
            return true;

            return false;
        }
        catch(Exception $e) {
            return false;
        }
    }

    private function GetDecodedData($amfData) {
        if(is_array($amfData)) {
            $array = [];

            foreach($amfData as $index => $key)
            $array[$index] = $this->GetDecodedData($key);

            return $array;
        }
        else if(is_a($amfData, 'SabreAMF_TypedObject')) {
            $array = [];
            
            foreach($amfData->getAMFData() as $index => $key)
            $array[$index] = $this->GetDecodedData($key);

            return $array;
        }
        else if(is_a($amfData, 'SabreAMF_ArrayCollection')) {
            $array = [];
            
            foreach($amfData->getIterator()->getArrayCopy() as $index => $key)
            $array[$index] = $this->GetDecodedData($key);

            return $array;
        }
        else if(is_a($amfData, 'SabreAMF_ByteArray')) {
            $byteHex = bin2hex($amfData->getData());
            return $byteHex;
        }
        else
        return $amfData;
    }

    public function ToJson($indent = false, $encoding = 3) {
        try {
            $jsonData = [
                "Method" => null,
                "Headers" => [
                    "Session" => null,
                    "Ticket" => null,
                    "Checksum" => false
                ],
                "Body" => [],
                "Type" => null
            ];
    
            $stream = new SabreAMF_InputStream($this->Data);
            $amfMsg = new SabreAMF_Message();
            $amfMsg->deserialize($stream);
    
            foreach($amfMsg->getHeaders() as $header)
            if($header["name"] === "hashContent" || $header["name"] === "id")
            $jsonData["Headers"]["Checksum"] = true;
            else if($header["name"] === "sessionID")
            $jsonData["Headers"]["Session"] = urlencode($header["data"]);
    
            foreach($amfMsg->getBodies() as $body)
            if(strpos($body['target'], '/1') === 0) {
                $jsonData["Body"] = $this->GetDecodedData($body['data']);
                $jsonData["Type"] = "Response";
                header("Content-Type: application/json");
                return ($indent ? json_encode($jsonData, JSON_PRETTY_PRINT) : json_encode($jsonData));
            }
            else if($body['target'] != null) {
                $jsonData["Body"] = $this->GetDecodedData($body['data']);
                $jsonData["Method"] = $body['target'];
                $jsonData["Type"] = "Request";

                if(isset($jsonData["Body"][0]) && is_array($jsonData["Body"][0]) && array_key_exists('Ticket', $jsonData["Body"][0]))
                $jsonData["Headers"]["Ticket"] = $jsonData["Body"][0]["Ticket"];
                else if(isset($jsonData["Body"][0]) && isset($jsonData["Body"][0]->Ticket))
                $jsonData["Headers"]["Ticket"] = $jsonData["Body"][0]->Ticket;

                header("Content-Type: application/json");
                return ($indent ? json_encode($jsonData, JSON_PRETTY_PRINT) : json_encode($jsonData));
            }
    
            return $this->Error(["responseCode" => 999, "message" => "Issue with decoding."]);
        }
        catch(Exception $e) { return $this->Error(["responseCode" => 999, "message" => "Issue with decoding."]); echo $e; }
    }

}