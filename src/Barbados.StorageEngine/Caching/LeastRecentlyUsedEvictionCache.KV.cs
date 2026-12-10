using System;

namespace Barbados.StorageEngine.Caching
{
	internal partial class LeastRecentlyUsedEvictionCache<K, V>
	{
		private sealed class KV
		{
			public K Key { get; }
			public V Value { get; }

			public KV(K key, V value)
			{
				Key = key;
				Value = value;
			}
		}
	}
}
