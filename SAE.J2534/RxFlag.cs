using System;

namespace SAE.J2534;

[Flags]
public enum RxFlag
{
	NONE = 0,
	TX_MSG_TYPE = 1,
	START_OF_MESSAGE = 2,
	RX_BREAK = 4,
	TX_INDICATION = 8,
	ISO15765_PADDING_ERROR = 0x10,
	ISO15765_EXT_ADDR = 0x80,
	CAN_29BIT_ID = 0x100
}
