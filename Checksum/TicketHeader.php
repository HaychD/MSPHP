<?php

class TicketHeader {

    public $Ticket = "";
    public $anyAttribute = null;

    public function __construct($ticket) {
        $this->Ticket = $ticket;
    }

}

?>