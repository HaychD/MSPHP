<?php
//error_reporting(0);
require_once 'TicketHeader.php';
require_once __DIR__.'/../vendor/autoload.php';

class ChecksumCalculator
{

    public function createChecksum(array $param1) : string
    {
        $loc1 = $this->fromArray($param1);
        $loc2 = $this->getEndData($param1);
        return sha1(utf8_encode($loc1.$loc2."\$CuaS44qoi0Mp2qp"));
    }

    private function fromArray(array $param1) : string
    {
        if($param1 == null)
        return "";
        $loc2 = "";
        
        if(array_key_exists("AMF_CLASSNAME", $param1) || $this->IsObjectArray($param1))
        return $this->fromObject($param1);
        else
        foreach($param1 as $loc3)
        $loc2 .= $this->fromObjectInner($loc3);

        return $loc2;
    }

    private function fromObjectInner($param1) : string
    {
        if($param1 == null && !is_int($param1) && !is_bool($param1) || is_a($param1, "TicketHeader") && !is_int($param1) && !is_bool($param1))
        return "";

        if(is_int($param1) && !is_bool($param1) || is_string($param1) && !is_bool($param1)) {
            if(is_string($param1) && !is_int($param1) && ctype_xdigit($param1) && !$this->ContainsHexColor($param1) && !$this->isValidMd5($param1))
            return $this->fromByteArray($this->HexToByteArray($param1));
            else if($this->is_datetime($param1)) {
                $date = new DateTime($param1);
                return strval(intval($date->format('Y'))) . strval($date->format('n') - 1) . strval($date->format('j'));
            }
            
            return strval($param1);
        }

        if(is_float($param1) || is_double($param1) || is_long($param1))
        return $this->fromNumber($param1);

        if(is_bool($param1))
        return !!(boolean)$param1 ? "True" : "False";

        if(is_a($param1, "DateTime"))
        return strval(intval($param1->format('Y'))) . strval($param1->format('n') - 1) . strval($param1->format('j'));

        if(is_a($param1, "SabreAMF_ByteArray"))
        return $this->fromByteArray($this->HexToByteArray(bin2hex($param1->getData())));

        if(is_array($param1) && !array_key_exists('Ticket', $param1) && !array_key_exists('IsArrayCollection', $param1))
        return $this->fromArray($param1);

        if(gettype($param1) == "object" || is_object($param1) || $this->IsObjectArray($param1))
        return $this->fromObject($param1);

        if(ctype_xdigit($param1) && !$this->ContainsHexColor($param1))
        return $this->fromByteArray($this->HexToByteArray($param1));

        return "";
    }

    private function is_datetime($param1) {
        try
        {
            if(!is_string($param1))
            return false;

            $date = new DateTime(strval($param1));

            if(substr($param1, 10, 1) == "T" && substr($param1, 19, 1) == "Z")
            return true;

            return false;
        }
        catch(Exception $x) { return false; }
    }

    private function ContainsHexColor($param1) {
        try {
            if(strpos($param1, ',') !== false) {
                foreach(explode(',', $param1) as $value) {
                    $colorCode = ltrim($value, '0x');
                    if (
                        ctype_xdigit($colorCode) &&
                        (strlen($colorCode) == 1 || strlen($colorCode) == 6 || strlen($colorCode) == 3 || strlen($colorCode) == 7 || strlen($colorCode) <= 19) || strlen($colorCode) <= 19)
                             return true;
                }
            } // checks if there would be more than 1 color code
            else {
                $colorCode = ltrim($param1, '0x');
                if (
                    ctype_xdigit($colorCode) &&
                    (strlen($colorCode) == 1 || strlen($colorCode) == 6 || strlen($colorCode) == 3 || strlen($colorCode) == 7 || strlen($colorCode) <= 19) || strlen($colorCode) <= 19)
                         return true;
            }

            return false;
        }
        catch(Exception $x) { return true; }
    }

    private function isValidMd5(string $md5 = null) : bool
    {
        return (bool)($md5 === null ? false : preg_match('/^[a-f0-9]{32}$/', $md5));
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

    public function fromByteArray($param1) : string
    {
        if(intval(count($param1)) <= 20) return $this->HexStringFromBytes($param1);
        $loc3 = array();
        $loc4 = intval(count($param1) / 20);
        $loc5 = 0;
        while($loc5 < 20)
        {
            $position = $loc4 * $loc5;
            array_push($loc3, $param1[$position]);
            $loc5++;
        }
        return $this->HexStringFromBytes($loc3);
    }

    public function HexToByteArray($param1) {
        return array_map('hexdec', str_split($param1, 2));
    }

    public function HexStringFromBytes($param1) : string
    {
        $chars = array_map("chr", $param1);
        $bin = join($chars);
        return bin2hex($bin);
    }

    private function fromNumber($param1) : string
    {
        $loc2 = strval($param1);
        $loc3 = stripos($loc2, '.');
        if($loc3 >= 0 && strlen($loc2) > $loc3 + 5)
        {
            return substr($loc2, 0, $loc3 + strlen($loc2));
        }
        return $loc2;
    }

    private function fromObject($param1) : string
    {
        if($param1 == null)
        return "";

        $clone = (array)$param1;
        $loc2 = "";
        $objectNames = [];

        foreach(array_keys($clone) as $key)
        if(strval($key) != "AMF_CLASSNAME")
        array_push($objectNames, $key);

        $this->alphabetize($objectNames);
        //usort($array, 'strcasecmp');
        //natcasesort($objectNames);

        foreach($objectNames as $objectName)
        $loc2 .= $this->fromObjectInner((is_array($param1) ? $param1[$objectName] : $param1->{$objectName}));

        return $loc2; // msp can smd - Desource
    }

    private function alphabetize(&$array) {
        //natcasesort($array);
        usort($array, 'strcasecmp');

        foreach ($array as &$a)
        is_array($a) && $this->alphabetize($a);
    }

    private function getEndData($param1) : string
    {
        try
        {
            foreach($param1 as $loc2)
            if(is_a($loc2, "TicketHeader")) {
                $loc3 = $loc2->Ticket;
                $loc4 = explode(',', $loc3);
                return substr(array_pop($loc4), 0, 5);
            }
            else if(is_array($loc2) && array_key_exists('Ticket', $loc2)) {
                $loc3 = $loc2["Ticket"];
                $loc4 = explode(',', $loc3);
                return substr(array_pop($loc4), 0, 5);
            }
        }
        catch(Exception $a) { }
        return "v1n3g4r";
    }

}

?>