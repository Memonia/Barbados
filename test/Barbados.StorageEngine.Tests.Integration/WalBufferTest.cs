using System.Threading;
using System.Threading.Tasks;

using Barbados.StorageEngine.BTree;
using Barbados.StorageEngine.Tests.Integration.Utils;
using Barbados.StorageEngine.Transactions;

namespace Barbados.StorageEngine.Tests.Integration
{
	internal sealed class WalBufferTest : SetupTeardownTransactionManagerTestClass<WalBufferTest>
	{
		[Test]
		public void CommitWrite_RollbackRead_NothingPersisted()
		{
			_commitWrite();
			var dbPersists = Db.PersistCount;
			var walPersists = Wal.PersistCount;

			var tx = TransactionManager.CreateTransaction(TransactionMode.Read).BeginTransaction();
			TransactionManager.RollbackTransaction(tx);

			using (Assert.EnterMultipleScope())
			{
				Assert.That(Db.PersistCount, Is.EqualTo(dbPersists));
				Assert.That(Wal.PersistCount, Is.EqualTo(walPersists));
			}
		}

		[Test]
		public void CommitWrite_CommitRead_NothingPersisted()
		{
			_commitWrite();
			var dbPersists = Db.PersistCount;
			var walPersists = Wal.PersistCount;

			var tx = TransactionManager.CreateTransaction(TransactionMode.Read).BeginTransaction();
			TransactionManager.CommitTransaction(tx);

			using (Assert.EnterMultipleScope())
			{
				Assert.That(Db.PersistCount, Is.EqualTo(dbPersists));
				Assert.That(Wal.PersistCount, Is.EqualTo(walPersists));
			}
		}

		[Test]
		public void CommitRead_CommitWrite_WalCheckpointed()
		{
			var tx = TransactionManager.CreateTransaction(TransactionMode.Read).BeginTransaction();
			TransactionManager.CommitTransaction(tx);

			_commitWrite();

			Assert.That(Wal.Length, Is.EqualTo(Constants.WalHeaderLength));
		}

		[Test]
		public async Task BeginRead_CommitWrite_CompleteRead_WalCheckpointed()
		{
			var readSync = new ManualResetEventSlim(false);
			var writeSync = new ManualResetEventSlim(false);
			var read = new Task(() =>
			{
				using var _ = TransactionManager.CreateTransaction(TransactionMode.Read).BeginTransaction();

				readSync.Set();
				writeSync.Wait();
			});

			read.Start();
			readSync.Wait();
			_commitWrite();
			var walLength = Wal.Length;
			writeSync.Set();
			await read;

			using (Assert.EnterMultipleScope())
			{
				Assert.That(walLength, Is.GreaterThan(Constants.WalHeaderLength));
				Assert.That(Wal.Length, Is.EqualTo(Constants.WalHeaderLength));
			}
		}

		private void _commitWrite()
		{
			var tx = TransactionManager.CreateTransaction(TransactionMode.ReadWrite).BeginTransaction();
			BTreeContext.CreateBTree(tx);
			TransactionManager.CommitTransaction(tx);
		}
	}
}
