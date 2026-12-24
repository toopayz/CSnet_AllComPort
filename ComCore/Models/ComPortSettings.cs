using System.IO.Ports;
using ComCore.Enums;

namespace ComCore.Models;

public class ComPortSettings
{
    public string PortName { get; set; } = "COM1";
    public int BaudRate { get; set; } = 9600;
    public int DataBits { get; set; } = 8;
    public Parity Parity { get; set; } = Parity.None;
    public StopBits StopBits { get; set; } = StopBits.One;
    public Handshake Handshake { get; set; } = Handshake.None;
    public int ReadTimeout { get; set; } = 1000;
    public int WriteTimeout { get; set; } = 1000;
    public int ReceiveIdleTimeout { get; set; } = 300;
    public int MaxReceiveMessageSize { get; set; } = 65536;
    public ComTerminator Terminator { get; set; } = ComTerminator.CRLF;
    public ComTerminator ReceiveTerminator { get; set; } = ComTerminator.CRLF;
    public CommunicationMode CommunicationMode { get; set; } = CommunicationMode.Text;
    public string EncodingName { get; set; } = "UTF-8";
}

