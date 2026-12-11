(* STBlock1 - Lab 6, Variant 9 (Cscape 10.2, XL4 Prime, Enhanced IEC) *)

VAR
    sensorHumidity : REAL := 65.0;
    sensorPressure : REAL := 3.2;
    humStr : STRING(20);
    pressStr : STRING(20);
    outMessage : STRING(80);
    updateTimer : TON1s;
    rxMessage : STRING(80);
    posCR : DINT;
    posHum : DINT;
    posPress : DINT;
    humRxStr : STRING(20);
    pressRxStr : STRING(20);
    rxHumidity : REAL;
    rxPressure : REAL;
    parseOK : BOOL;
    parseErrors : DINT;
    msgCounter : DINT;
    tenths : DINT;
    simEnable : BOOL;
    simUp : BOOL := TRUE;
END_VAR

(* ======================================================= *)
(* Lab 6, Variant 9: build and parse an ASCII message       *)
(* Format: HUM=65.0;PRESSURE=3.2<CR><LF>                    *)
(* ======================================================= *)

(* --- Self-restarting timer: pulse every 2 s --- *)
updateTimer(NOT updateTimer.Q, 2);

IF updateTimer.Q THEN

    (* --- Self task: simulated change of sensor values --- *)
    IF simEnable THEN
        IF simUp THEN
            sensorHumidity := sensorHumidity + 0.5;
            sensorPressure := sensorPressure + 0.1;
            IF sensorHumidity >= 70.0 THEN simUp := FALSE; END_IF;
        ELSE
            sensorHumidity := sensorHumidity - 0.5;
            sensorPressure := sensorPressure - 0.1;
            IF sensorHumidity <= 60.0 THEN simUp := TRUE; END_IF;
        END_IF;
    END_IF;

    (* --- 1. Build the message (REAL -> STRING, CONCAT) --- *)
    (* ANY_TO_STRING(65.0) gives '65', so the XX.X format   *)
    (* is built from tenths: integer part + '.' + 1 digit   *)
    tenths := ANY_TO_DINT(sensorHumidity * 10.0 + 0.001);
    humStr := CONCAT(CONCAT(ANY_TO_STRING(tenths / 10), '.'),
                     ANY_TO_STRING(tenths MOD 10));
    tenths := ANY_TO_DINT(sensorPressure * 10.0 + 0.001);
    pressStr := CONCAT(CONCAT(ANY_TO_STRING(tenths / 10), '.'),
                       ANY_TO_STRING(tenths MOD 10));

    outMessage := CONCAT(CONCAT(CONCAT(CONCAT(
                  'HUM=', humStr),
                  ';PRESSURE='), pressStr),
                  '$R$N');
    msgCounter := msgCounter + 1;

    (* --- 2. Parse the message (receiver model) --- *)
    (* STRINGFIND: 1-based position, 0 = not found       *)
    (* STRINGMID(IN, count, pos): pos is 0-based          *)
    rxMessage := outMessage;
    posHum   := STRINGFIND(rxMessage, 'HUM=');
    posPress := STRINGFIND(rxMessage, ';PRESSURE=');
    posCR    := STRINGFIND(rxMessage, '$R');

    IF (posHum = 1) AND (posPress > posHum) AND (posCR > posPress) THEN
        (* value between 'HUM=' (4 chars) and ';PRESSURE=' *)
        humRxStr   := STRINGMID(rxMessage, posPress - posHum - 4, posHum + 3);
        (* value between ';PRESSURE=' (10 chars) and CR *)
        pressRxStr := STRINGMID(rxMessage, posCR - posPress - 10, posPress + 9);
        rxHumidity := ANY_TO_REAL(humRxStr);
        rxPressure := ANY_TO_REAL(pressRxStr);
        parseOK    := (ABS(rxHumidity - sensorHumidity) < 0.05)
                      AND (ABS(rxPressure - sensorPressure) < 0.05);
    ELSE
        parseOK := FALSE;
        parseErrors := parseErrors + 1;
    END_IF;

END_IF;
