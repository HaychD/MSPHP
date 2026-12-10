package Server

import (
	"encoding/json"
	"fmt"
	"io/ioutil"
	"net/http"
	"strings"
)

func GetApiService(server string, method string) string {
	resp, err := http.Get("https://disco.mspapis.com/disco/v1/services/msp/" + strings.ToLower(server) + "?services=mspwebservice")

	if err != nil {
		panic(err)
	}

	defer resp.Body.Close()
	b, err := ioutil.ReadAll(resp.Body)
	var jsonArr interface{}

	if err != nil {
		panic(err)
	}

	if err := json.Unmarshal(b, &jsonArr); err != nil {
		panic(err)
	}

	return fmt.Sprintf("%v", jsonArr.(map[string]interface{})["Services"].([]interface{})[0].(map[string]interface{})["Endpoint"]) + "/Gateway.aspx?method=" + method
}
