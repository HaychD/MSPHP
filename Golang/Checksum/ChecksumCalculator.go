package Checksum

import (
	"Msp/Checksum/TicketObj"
	"crypto/sha1"
	"encoding/hex"
	"fmt"
	"sort"
	"strconv"
	"strings"
	"time"
	"unicode"
	"unicode/utf8"
)

func Create(param1 []interface{}) string {
	sha1 := sha1.New()
	sha1.Write([]byte(fromArray(param1) + getEndData(param1) + getLogData()))

	return hex.EncodeToString(sha1.Sum(nil))
}

func getLogData() string {
	loc1 := 0
	loc2 := 0
	loc3 := 0
	loc4 := 0
	loc5 := 0
	loc6 := ""
	saltCharactersString := uc()
	saltCharactersAllowedString := i()
	var saltCharactersOrigin []string
	var saltCharactersAllowed []string
	var saltCharactersAllowedCopy []string
	var saltNumericsOrigin []int
	var saltNumerics []int
	var saltNumericBytes []byte

	if saltNumericsOrigin == nil {
		saltCharactersAllowed = strings.Split(saltCharactersAllowedString, "")
		saltCharactersAllowedCopy = strings.Split(saltCharactersAllowedString, "")
		saltCharactersOrigin = strings.Split(saltCharactersString, "")
		saltNumerics = append(saltNumerics, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0)

		for loc3 < len(saltCharactersOrigin) {
			saltNumericsOrigin = append(saltNumericsOrigin, int(saltCharactersOrigin[loc3][0]))
			loc3++
		}
	}

	for loc1 < (len(saltCharactersAllowedString) - 1) {
		saltCharactersAllowedCopy[loc1] = saltCharactersAllowed[loc1]
		loc1++
	}

	for loc2 < len(saltCharactersOrigin) {
		loc4 = saltNumericsOrigin[loc2]

		if loc2%2 == 0 {
			loc4 += loc2
		} else {
			loc4 -= loc2
		}

		loc5 = loc4 % (len(saltCharactersAllowedString) - 1)
		loc6 = saltCharactersAllowedCopy[loc5]
		saltNumericBytes = append(saltNumericBytes, loc6...)

		swapSaltIndexes(loc5, saltCharactersAllowedCopy)
		loc2++
	}

	return string(saltNumericBytes)
}

func swapSaltIndexes(param1 int, param2 []string) {
	loc3 := len(param2)
	loc4 := (param1 + 14) % loc3
	loc5 := 0
	loc6 := 0

	if loc4-1 < 0 {
		loc5 = loc3 - 1
	} else {
		loc5 = loc4 - 1
	}

	if loc4+1 > loc3-1 {
		loc6 = 0
	} else {
		loc6 = loc4 + 1
	}

	loc7 := param2[loc5]
	param2[loc5] = param2[loc6]
	param2[loc6] = loc7
}

func validHex(str string) (res bool) {
	validNumAndCharList := []string{"0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "a", "b", "c", "d", "e", "f"}
	charArr := strings.Split(str, "")

	for i := 0; i < len(charArr); i++ {
		for c := 0; c < len(validNumAndCharList); c++ {
			if charArr[i] == validNumAndCharList[c] {
				res = true
				break
			} else {
				res = false
			}
		}
	}

	return res
}

func lessLower(sa, sb string) bool {
	for {
		rb, nb := utf8.DecodeRuneInString(sb)
		if nb == 0 {
			// The number of runes in sa is greater than or
			// equal to the number of runes in sb. It follows
			// that sa is not less than sb.
			return false
		}

		ra, na := utf8.DecodeRuneInString(sa)
		if na == 0 {
			// The number of runes in sa is less than the
			// number of runes in sb. It follows that sa
			// is less than sb.
			return true
		}

		rb = unicode.ToLower(rb)
		ra = unicode.ToLower(ra)

		if ra != rb {
			return ra < rb
		}

		sa = sa[na:]
		sb = sb[nb:]
	}
}

func fromArray(param1 []interface{}) string {
	if param1 == nil {
		//fmt.Println("Found empty param")
		return ""
	}

	switch param1[0].(type) {
	case TicketObj.TicketHeader:
		switch param1[1].(type) {
		case map[string]interface{}:
			if param1[1].(map[string]interface{})["AMF_CLASSNAME"] != nil {
				return fromObject(param1[1])
			}
		default:
			break
		}

		break
	default:
		break
	}

	loc2 := ""

	for _, value := range param1 {
		loc2 += fromObjectInner(value)
	}

	return loc2
}

func fromObjectInner(param1 interface{}) string {
	if param1 == nil {
		return ""
	}

	switch v := param1.(type) {
	case TicketObj.TicketHeader:
		return ""
	case string:
		// Check if string is meant to be a valid date.
		// First check if the last 5 chars are .000Z

		if len(param1.(string)) >= 24 {
			if param1.(string)[len(param1.(string))-5:] == ".000Z" {
				return param1.(string)
			}
		}

		dTest, err := time.Parse(time.RFC3339, param1.(string))

		if err == nil {
			return strconv.Itoa(dTest.UTC().Year()) + strconv.Itoa(int(dTest.UTC().Month())-1) + strconv.Itoa(dTest.UTC().Day())
		}

		if validHex(param1.(string)) && len(param1.(string)) > 40 {
			hTest, err := hex.DecodeString(param1.(string))

			if err == nil {
				return fromByteArray(hTest)
			}
		}

		return param1.(string)
	case int:
		return strconv.Itoa(param1.(int))
	case int32:
		return strconv.Itoa(param1.(int))
	case int64:
		return fromNumber(int(param1.(int64)))
	case float32:
		return fromNumber(int(param1.(float32)))
	case float64:
		return fromNumber(int(param1.(float64)))
	case bool:
		if !!param1.(bool) {
			return "True"
		}

		return "False"
	case time.Time:
		curDate := param1.(time.Time)
		return strconv.Itoa(curDate.UTC().Year()) + strconv.Itoa(int(curDate.UTC().Month())-1) + strconv.Itoa(curDate.UTC().Day())
	case []byte:
		return fromByteArray(param1.([]byte))
	case []interface{}:
		// Object arrays are different. They could mean anything above ^^ and not key => value data specifically.
		return fromArray(param1.([]interface{}))
	case interface{}:
		// Final objective... Objects (Usually key => value data).
		return fromObject(param1.(interface{}))
	default:
		fmt.Printf("Found type: %T\n", v)
		break
	}

	return ""
}

func fromNumber(param1 interface{}) string {
	loc2 := fmt.Sprintf("%v", param1)
	loc3 := strings.Index(loc2, ".")

	if loc3 >= 0 && len(loc2)-1 > loc3+5 {
		return loc2[:loc3+5]
	}

	return loc2
}

func fromByteArray(param1 []byte) string {
	if len(param1) <= 20 {
		return hex.EncodeToString(param1)
	}

	loc3 := []byte{}
	loc4 := len(param1) / 20
	loc5 := 0

	for loc5 < 20 {
		position := uint(loc4 * loc5)
		loc3 = append(loc3, param1[position])
		loc5++
	}

	return hex.EncodeToString(loc3)
}

func fromObject(param1 interface{}) string {
	if param1 == nil || param1.(map[string]interface{})["Ticket"] != nil {
		return ""
	}

	loc2 := ""
	var objectNamesArray []string

	for key := range param1.(map[string]interface{}) {
		if key != "AMF_CLASSNAME" && key != "IsArrayCollection" {
			objectNamesArray = append(objectNamesArray, key)
		}
	}

	sort.Slice(objectNamesArray, func(i, j int) bool { return lessLower(objectNamesArray[i], objectNamesArray[j]) })

	for _, objectName := range objectNamesArray {
		loc2 += fromObjectInner(param1.(map[string]interface{})[objectName])
	}

	return loc2
}

func getEndData(param1 []interface{}) string {
	for _, loc2 := range param1 {
		switch loc2.(type) {
		case TicketObj.TicketHeader:
			loc3 := loc2.(TicketObj.TicketHeader).Ticket

			if strings.Contains(loc3, ",") {
				loc4 := strings.Split(loc3, ",")
				return loc4[len(loc4)-1][:5]
			}
		case map[string]interface{}:
			if loc2.(map[string]interface{})["Ticket"] != nil {
				loc3 := fmt.Sprintf("%v", loc2.(map[string]interface{})["Ticket"])
				loc4 := strings.Split(loc3, ",")
				return loc4[len(loc4)-1][:5]
			}
		}
	}

	return "v1n3g4r"
}
