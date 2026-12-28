namespace Streams.Resources;

public class ResourceReaderStream : Stream
{
    public ResourceReaderStream(Stream stream, string key)
    {
        // You should not use stream in the constructor of wrapping stream.
        throw new NotImplementedException();
    }

    public override bool CanRead { get; }
    public override bool CanSeek { get; }
    public override bool CanWrite { get; }
    public override long Length { get; }
    public override long Position { get; set; }

    public override int Read(byte[] buffer, int offset, int count)
    {
        // if key not found yet: SeekValue();
        // if value is not read yet: ReadFieldValue(...)
        // else return 0;
        throw new NotImplementedException();
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotImplementedException();
    }

    public override void SetLength(long value)
    {
        throw new NotImplementedException();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException();
    }

    private void SeekValue()
    {
        // while not end of stream read next section key, compare with required key and skip value if read key is not equal to required key
    }

    public override void Flush()
    {
        // nothing to do
    }
}