using System;
using System.Data;
using System.Collections;
using System.Runtime.Serialization;
using System.Reflection;
using System.Xml;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;
using OutSystems.HubEdition.RuntimePlatform.NewRuntime;

namespace OutSystems.NssExternalDatabaseUsingMySQLServer {

	/// <summary>
	/// RecordList type <code>RLAPPLICABLE_ROLESRecordList</code> that represents a record list of
	///  <code>APPLICABLE_ROLES</code>
	/// </summary>
	[Serializable()]
	public partial class RLAPPLICABLE_ROLESRecordList: GenericRecordList<RCAPPLICABLE_ROLESRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCAPPLICABLE_ROLESRecord GetElementDefaultValue() {
			return new RCAPPLICABLE_ROLESRecord("");
		}

		public T[] ToArray<T>(Func<RCAPPLICABLE_ROLESRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLAPPLICABLE_ROLESRecordList recordlist, Func<RCAPPLICABLE_ROLESRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLAPPLICABLE_ROLESRecordList(RCAPPLICABLE_ROLESRecord[] array) {
			RLAPPLICABLE_ROLESRecordList result = new RLAPPLICABLE_ROLESRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLAPPLICABLE_ROLESRecordList ToList<T>(T[] array, Func <T, RCAPPLICABLE_ROLESRecord> converter) {
			RLAPPLICABLE_ROLESRecordList result = new RLAPPLICABLE_ROLESRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLAPPLICABLE_ROLESRecordList FromRestList<T>(RestList<T> restList, Func <T, RCAPPLICABLE_ROLESRecord> converter) {
			RLAPPLICABLE_ROLESRecordList result = new RLAPPLICABLE_ROLESRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLAPPLICABLE_ROLESRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAPPLICABLE_ROLESRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAPPLICABLE_ROLESRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLAPPLICABLE_ROLESRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(9, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCAPPLICABLE_ROLESRecord> NewList() {
			return new RLAPPLICABLE_ROLESRecordList();
		}


	} // RLAPPLICABLE_ROLESRecordList
}
