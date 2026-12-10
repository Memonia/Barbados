using System;

using Barbados.StorageEngine.Storage;

namespace Barbados.StorageEngine.Tests.Integration.Utils
{
	internal sealed class OperationCountingStorageWrapper : IStorageWrapper
	{
		public long Length => _storage.Length;
		public int ReadCount { get; private set; }
		public int WriteCount { get; private set; }
		public int PersistCount { get; private set; }
		public int TruncateCount { get; private set; }

		private readonly IStorageWrapper _storage;

		public OperationCountingStorageWrapper(IStorageWrapper storage)
		{
			_storage = storage;
		}

		public int Read(long offset, Span<byte> destination)
		{
			ReadCount += 1;
			return _storage.Read(offset, destination);
		}

		public int Write(long offset, ReadOnlySpan<byte> data)
		{
			WriteCount += 1;
			return _storage.Write(offset, data);
		}

		public void Persist()
		{
			PersistCount += 1;
			_storage.Persist();
		}

		public void Truncate(long length)
		{
			TruncateCount += 1;
			_storage.Truncate(length);
		}

		public void Dispose() => _storage.Dispose();
	}
}
