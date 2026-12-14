using Fragment.NetSlum.Networking.Constants;
using Fragment.NetSlum.Networking.Objects;
using System;
using System.Buffers.Binary;
using OpCodes = Fragment.NetSlum.Networking.Constants.OpCodes;

namespace Fragment.NetSlum.Networking.Packets.Response.Mail
{
    public class SendMailResponse :BaseResponse
    {
        private OpCodes _responseCode;
        private uint _mailId;

        public SendMailResponse SetStatusCode(OpCodes responseCode)
        {
            _responseCode = responseCode;
            return this;
        }

        public SendMailResponse SetMailId(uint mailId)
        {
            _mailId = mailId;
            return this;
        }

        public override FragmentMessage Build()
        {
            var buffer = new Memory<byte>(new byte[sizeof(uint)]);
            BinaryPrimitives.WriteUInt32BigEndian(buffer.Span, _mailId);

            return new FragmentMessage
            {
                MessageType = MessageType.Data,
                DataPacketType = _responseCode,
                Data = buffer,
            };
        }
    }
}
