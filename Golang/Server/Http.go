package Server

import (
	"Msp/Checksum/SessionID"
	"Msp/Server/AMF"
	"encoding/json"
	"fmt"
	"io/ioutil"
	"log"
	"net/http"

	"github.com/elazarl/goproxy"
)

func indexHandler(w http.ResponseWriter, r *http.Request) {
	if r.URL.Path != "/msp/" {
		w.WriteHeader(404)
		w.Write([]byte("404 Not Found."))
		return
	}

	//http.ServeFile(w, r, "C:\\Users\\minni\\go\\src\\Msp\\Server\\HtmlPages\\index.html")
	fmt.Fprintln(w, "Welcome to some MSP stuff by Desource, written in GO.\nThe following commands are:\n\n/getHisto - Method:POST | ReqType:Json | Params:{\"tjData\":\"TJDATA_TOKEN\"}\n/amfEncode - Method:POST | ReqType:Json | Params:{\"Host\":\"MSP_API_URL\",\"Body\":[(MULTIPLE_BODY)],\"Type\":(0 - Request, 1 - Response)}\n...")
}

func grabHistoHandler(w http.ResponseWriter, r *http.Request) {
	if r.Method != http.MethodPost || r.Header.Get("Content-Type") != "application/json" {
		w.WriteHeader(405)
		w.Write([]byte("405 Method Not Allowed."))
		return
	}

	SessionID.Init()
	var jsonArr interface{}

	if err := json.NewDecoder(r.Body).Decode(&jsonArr); err != nil {
		w.WriteHeader(500)
		w.Write([]byte("500 Internal Server Error. Could not parse json request data."))
		return
	}

	for i := 0; i < len(SessionID.SessionData); i++ {
		if jsonArr.(map[string]interface{})["tjData"] == SessionID.SessionData[i].TjData {
			jsonRes, _ := json.Marshal(map[string]interface{}{"responseCode": 1, "histo": SessionID.SessionData[i].Histogram})
			w.Header().Set("Content-Type", "application/json")
			w.Write(jsonRes)
			return
		}
	}

	jsonRes, _ := json.Marshal(map[string]interface{}{"responseCode": -1, "histo": nil, "message": "could not generate a proper histogram."})
	w.Header().Set("Content-Type", "application/json")
	w.Write(jsonRes)
}

func amfEncodeHandler(w http.ResponseWriter, r *http.Request) {
	if r.Method != http.MethodPost || r.Header.Get("Content-Type") != "application/json" {
		w.WriteHeader(405)
		w.Write([]byte("405 Method Not Allowed."))
		return
	}

	jsonStr, _ := ioutil.ReadAll(r.Body)
	amfBytes, err := AMF.Encode(jsonStr)

	if err != nil {
		w.WriteHeader(500)
		w.Write([]byte(err.Error()))
		return
	}

	//ioutil.WriteFile("C:\\Users\\minni\\go\\src\\Msp\\tester.txt", amfBytesTest, fs.ModePerm)
	w.Header().Set("Content-Type", "application/x-amf")
	w.Write(amfBytes)
}

func LaunchHttpServices() {
	http.HandleFunc("/msp/", indexHandler)
	http.HandleFunc("/msp/getHisto", grabHistoHandler)
	http.HandleFunc("/msp/amfEncode", amfEncodeHandler)

	log.Println("Listening on port: 8080 ...")
	log.Fatal(http.ListenAndServe(":8080", nil))
}

func LaunchProxyService() {
	proxy := goproxy.NewProxyHttpServer()
	proxy.Verbose = true

	log.Println("Listening on proxy port: 8080 ...")
	log.Fatal(http.ListenAndServe(":8080", proxy))
}
