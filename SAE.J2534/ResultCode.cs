using System.ComponentModel;

namespace SAE.J2534;

public enum ResultCode
{
	[Description("Function completed successfully.")]
	STATUS_NOERROR = 0,
	[Description("Function option is not supported.")]
	NOT_SUPPORTED = 1,
	[Description("Channel Identifier or handle was not recognized.")]
	INVALID_CHANNEL_ID = 2,
	[Description("Protocol identifier was not recognized.")]
	INVALID_PROTOCOL_ID = 3,
	[Description("NULL pointer presented as a function parameter address.")]
	NULL_PARAMETER = 4,
	[Description("IOCTL GET_CONFIG/SET_CONFIG parameter value is not recognized.")]
	INVALID_IOCTL_VALUE = 5,
	[Description("Flags bit field(s) contain(s) an invalid value.")]
	INVALID_FLAGS = 6,
	[Description("Unspecified error, use PassThruGetLastError for obtaining error text string.")]
	FAILED = 7,
	[Description("The PassThru device is not connected to the PC.")]
	DEVICE_NOT_CONNECTED = 8,
	[Description("The PassThru device was unable to read the specified number of messages from the vehicle network within the specified time.")]
	TIMEOUT = 9,
	[Description("Message contains a min/max Length, ExtraData support or J1850PWM specific source address conflict violation.")]
	INVALID_MSG = 10,
	[Description("The time interval value is outside the allowed range.")]
	INVALID_TIME_INTERVAL = 11,
	[Description("The limit (ten) of filter/periodic messages has been exceed. for the protocol associated with the communications channel.")]
	EXCEEDED_LIMIT = 12,
	[Description("The message identifier or handle was not recognized.")]
	INVALID_MSG_ID = 13,
	[Description("The specified PassThru device is already in use.")]
	DEVICE_IN_USE = 14,
	[Description("IOCTL identifier is not recognized.")]
	INVALID_IOCTL_ID = 15,
	[Description("The PassThru device could not read any messages from the vehicle network.")]
	BUFFER_EMPTY = 16,
	[Description("The PassThru device could not queue any more transmit messages destined for the vehicle network.")]
	BUFFER_FULL = 17,
	[Description("The PassThru device experienced a buffer overflow and receive messages were lost.")]
	BUFFER_OVERFLOW = 18,
	[Description("An unknown pin number specified for the J1962 connector, or the resource is already in use.")]
	PIN_INVALID = 19,
	[Description("An existing communications channel is currently using the specified network protocol.")]
	CHANNEL_IN_USE = 20,
	[Description("The specified protocol type within the message structure is different from the protocol associated with the communications channel when it was opened.")]
	MSG_PROTOCOL_ID = 21,
	[Description("Filter identifier is not recognized.")]
	INVALID_FILTER_ID = 22,
	[Description("No ISO15765 flow control filter matches the header of the outgoing message.")]
	NO_FLOW_CONTROL = 23,
	[Description("An existing filter already matches this header or node identifier.")]
	NOT_UNIQUE = 24,
	[Description("Unable to honor requested baud-rate within required tolerances.")]
	INVALID_BAUDRATE = 25,
	[Description("PassThru device identifier was not recognized.")]
	INVALID_DEVICE_ID = 26,
	[Description("Invalid IOCTL Parameter ID (either in the reserved range or not appropriate for the current channel)")]
	ERR_INVALID_IOCTL_PARAM_ID = 30,
	[Description("Programming voltage is currently being applied to another pin")]
	ERR_VOLTAGE_IN_USE = 31,
	[Description("Pin number specified is currently in use(another protocol is using the pin)")]
	ERR_PIN_IN_USE = 32,
	[Description("The API call was not mapped to a function in the PassThru DLL.")]
	FUNCTION_NOT_ASSIGNED = 2125315823
}
