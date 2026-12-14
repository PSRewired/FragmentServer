using System;
using Fragment.NetSlum.Core.Buffers;
using Fragment.NetSlum.Core.Constants;
using Fragment.NetSlum.Core.Extensions;
using Fragment.NetSlum.Networking.Objects;
using Fragment.NetSlum.Networking.Constants;

namespace Fragment.NetSlum.Networking.Packets.Response.Articles;

public class NewsArticleEntryResponse : BaseResponse
{
    private const int TitleLength = 0x22;
    private const int ContentLength = 0x25a;

    /// <summary>
    /// Keeps the date of unread articles above any value that previous versions of the server caused the game to save
    /// </summary>
    private const ulong UnreadDateOffset = 1UL << 33;

    public ushort articleId { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime DateCreated { get; set; } = DateTime.MinValue;
    public bool Read { get; set; }
    public NewsArticleLayout Layout { get; set; } = NewsArticleLayout.ImageRight;

    public NewsArticleEntryResponse SetArticleId(ushort id)
    {
        articleId = id;

        return this;
    }

    public NewsArticleEntryResponse SetTitle(string title)
    {
        Title = title;

        return this;
    }

    public NewsArticleEntryResponse SetContent(string content)
    {
        Content = content;

        return this;
    }

    public NewsArticleEntryResponse SetArticleCreationDate(DateTime createdAt)
    {
        DateCreated = createdAt;

        return this;
    }

    public NewsArticleEntryResponse IsRead(bool read)
    {
        Read = read;

        return this;
    }

    public NewsArticleEntryResponse SetLayout(NewsArticleLayout layout)
    {
        Layout = layout;

        return this;
    }

    public override FragmentMessage Build()
    {
        var titleBytes = Title.ToShiftJis();
        var contentBytes = Content.ToShiftJis();

        var writer = new MemoryWriter(sizeof(ushort) * 2 + TitleLength + ContentLength + sizeof(ulong) * 2);
        writer.Write(articleId);
        writer.Write(titleBytes[..Math.Min(titleBytes.Length, TitleLength - 1)]);
        writer.SetPosition(sizeof(ushort) + TitleLength);
        writer.Write(contentBytes[..Math.Min(contentBytes.Length, ContentLength - 1)]);
        writer.SetPosition(sizeof(ushort) + TitleLength + ContentLength);
        writer.Write(DateCreated.ToEpoch());
        // The game marks an article as unread when this is newer than the date of the last article that was viewed
        writer.Write(Read ? 0UL : UnreadDateOffset + DateTime.UtcNow.ToEpoch());
        writer.Write((ushort)Layout);

        return new FragmentMessage
        {
            MessageType = MessageType.Data,
            DataPacketType = OpCodes.DataNewsEntryArticle,
            Data = writer.Buffer,
        };
    }
}
