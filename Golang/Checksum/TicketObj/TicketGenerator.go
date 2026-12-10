package TicketObj

import (
	"crypto/md5"
	"encoding/hex"
	"math/rand"
	"strconv"
	"time"
)

func GenerateHeader(ticket string) TicketHeader {
	GetMarkingID := func() string {
		markingID := int(randFloat(0, 2)*1000) + 1
		md5 := md5.New()

		return hex.EncodeToString(md5.Sum([]byte(strconv.Itoa(markingID))))
	}

	markingId := GetMarkingID()

	if len(markingId) != 38 {
		return GenerateHeader(ticket)
	}

	return TicketHeader{Ticket: ticket + markingId, anyAttribute: nil}
}

func randFloat(min, max float64) float64 {
	rand.Seed(time.Now().UnixNano())
	return min + rand.Float64()*(max-min)
}
