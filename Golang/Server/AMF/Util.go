package AMF

import (
	"Msp/Checksum"
	"Msp/Checksum/TicketObj"
	"bytes"
	"encoding/json"
	"errors"
	"io/ioutil"
	"net/http"
)

func Encode(jsonStr []byte) ([]byte, error) {
	var cStr string
	var jsonArr interface{}

	if err := json.Unmarshal(jsonStr, &jsonArr); err != nil {
		return nil, err
	}

	if jsonArr.(map[string]interface{})["Type"] == 0 {
		cStr = Checksum.Create(jsonArr.(map[string]interface{})["Body"].([]interface{}))
	} else {
		var cTicket string

		if jsonArr.(map[string]interface{})["Ticket"] == nil {
			cTicket = ""
		} else {
			cTicket = jsonArr.(map[string]interface{})["Ticket"].(string)
		}

		cStr = Checksum.Create([]interface{}{
			TicketObj.TicketHeader{
				Ticket: cTicket,
			},
			jsonArr.(map[string]interface{})["Body"].([]interface{})[0],
		})
	}

	jsonStr, _ = json.Marshal(map[string]interface{}{
		"Host": jsonArr.(map[string]interface{})["Host"],
		"Headers": map[string]interface{}{
			"Session":  jsonArr.(map[string]interface{})["Session"],
			"Checksum": cStr,
		},
		"Body": jsonArr.(map[string]interface{})["Body"].([]interface{})[0],
		"Type": jsonArr.(map[string]interface{})["Type"],
	})

	resp, err := http.Post("http://localhost/checks/go/Encoder.php", "application/json", bytes.NewBuffer(jsonStr))

	if resp.Header.Get("Content-Type") != "application/x-amf" {
		return nil, errors.New("Issue with encoding to AMF")
	}

	if err != nil {
		return nil, err
	}

	return ioutil.ReadAll(resp.Body)
}

func Decode(amfBytes []byte) (interface{}, error) {
	return nil, nil
}
