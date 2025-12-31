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

namespace OutSystems.NssExternalDatabaseMySqlCleverClaude {

	/// <summary>
	/// RecordList type <code>RLPARAMETERSRecordList</code> that represents a record list of
	///  <code>PARAMETERS</code>
	/// </summary>
	[Serializable()]
	public partial class RLPARAMETERSRecordList: GenericRecordList<RCPARAMETERSRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCPARAMETERSRecord GetElementDefaultValue() {
			return new RCPARAMETERSRecord("");
		}

		public T[] ToArray<T>(Func<RCPARAMETERSRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLPARAMETERSRecordList recordlist, Func<RCPARAMETERSRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLPARAMETERSRecordList(RCPARAMETERSRecord[] array) {
			RLPARAMETERSRecordList result = new RLPARAMETERSRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLPARAMETERSRecordList ToList<T>(T[] array, Func <T, RCPARAMETERSRecord> converter) {
			RLPARAMETERSRecordList result = new RLPARAMETERSRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLPARAMETERSRecordList FromRestList<T>(RestList<T> restList, Func <T, RCPARAMETERSRecord> converter) {
			RLPARAMETERSRecordList result = new RLPARAMETERSRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLPARAMETERSRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPARAMETERSRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPARAMETERSRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLPARAMETERSRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(16, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCPARAMETERSRecord> NewList() {
			return new RLPARAMETERSRecordList();
		}


	} // RLPARAMETERSRecordList
}
