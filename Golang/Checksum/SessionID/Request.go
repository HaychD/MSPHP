package SessionID

import (
	"encoding/json"
	"io/ioutil"
	"math/rand"
	"os"
	"time"
)

var SessionData []DataStruct
var countryServer string
var webService string

func Init() {
	if len(SessionData) == 0 {
		jsonFile, _ := os.Open("C:\\sessionIds.json")
		defer jsonFile.Close()

		jsonBytes, _ := ioutil.ReadAll(jsonFile)

		if err := json.Unmarshal(jsonBytes, &SessionData); err != nil {
			panic(err)
		}
	}
}

func createOsRef() {
	/*if webService == "" {
		webService = "http://localhost/checks/AMF/Decoder.php?indent=true&method="
		//webService = Server.GetApiService(countryServer, "")
	}

	amfHeaders, amfMessages, msgBundle, client := []amf.Header{
		{
			Name:           "sessionID",
			MustUnderstand: false,
			Value:          "YThmNWYxNjdmNDRmNDk2NGU2Yzk5OGRlZTgyNzExMGM=",
		},
		{
			Name:           "id",
			MustUnderstand: false,
			Value:          Checksum.Create([]interface{}{}),
		},
		{
			Name:           "needClassName",
			MustUnderstand: false,
			Value:          true,
		},
	}, []amf.AmfMessage{
		{
			TargetUri:   "MovieStarPlanet.WebService.Os.AMFOs.CreateOsRef",
			ResponseUri: "/1",
			Body:        []interface{}{},
		},
	}, amf.MessageBundle{AmfVersion: 3}, &http.Client{}

	var buf []byte

	msgBundle.Headers = amfHeaders
	msgBundle.Messages = amfMessages
	buffer := bytes.NewBuffer(buf)
	amfEncoder := amf.NewEncoder(buffer)

	if err := amf.EncodeMessageBundle(amfEncoder, &msgBundle); err != nil {
		panic(err)
	}

	req, err := http.NewRequest(http.MethodPost, webService+"MovieStarPlanet.WebService.Os.AMFOs.CreateOsRef", bytes.NewReader(buffer.Bytes()))

	if err != nil {
		panic(err)
	}

	//req.Header.Set("Host", "ws-"+countryServer+".mspapis.com")
	//req.Header.Set("User-Agent", "Mozilla/5.0 (Windows; U; en) AppleWebKit/533.19.4 (KHTML, like Gecko) AdobeAIR/32.0")
	//req.Header.Set("Referer", "app:/cache/t1.bin/[[DYNAMIC]]/2")
	req.Header.Set("Content-type", "application/x-amf")
	//req.Header.Set("Cookie", "ASP.NET_SessionId=zivwfoe0hivpfrb14vpg2k4x")
	//req.Header.Add("x-flash-version", "32,0,0,100")

	resp, err := client.Do(req)

	fmt.Println(string(buffer.Bytes()))

	if err != nil {
		panic(err)
	}

	defer resp.Body.Close()
	b, err := ioutil.ReadAll(resp.Body)

	fmt.Println(string(b))

	return amf.ParseRespBody(nil)*/
}

func randFloat(min, max float64) float64 {
	rand.Seed(time.Now().UnixNano())
	return min + rand.Float64()*(max-min)
}
