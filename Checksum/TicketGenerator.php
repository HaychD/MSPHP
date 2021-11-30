<?php
include('TicketHeader.php');

class TicketGenerator {

    public function GenerateHeader($ticket) : TicketHeader {
        $markingId = $this->getMarkingID();
        return (strlen($markingId) != 38 ? $this->GenerateHeader($ticket) : new TicketHeader($ticket.$markingId));
    }

    private function getMarkingID() : String {
        $markingID = (int)($this->rand_float() * 1000);
        $markingID++;

        $markingIdString = strval($markingID);
        $markid = unpack('C*', $markingIdString);

        $bytemarkingid = md5(utf8_encode($markingIdString));
        $markingIdStringHex = $this->HexStringFromBytes($markid);
    
        return $bytemarkingid.$markingIdStringHex;
    }

    private function rand_float($st_num = 0, $end_num = 1, $mul = 1000000000000000)
    {
        if($st_num > $end_num) return false;
        return mt_rand($st_num * $mul, $end_num * $mul) / $mul;
    }

    private function HexStringFromBytes($bytes)
    {
        $chars = array_map("chr", $bytes);
        $bin = join($chars);
        $hex = bin2hex($bin);
        return strtolower($hex);
    }
}

?>