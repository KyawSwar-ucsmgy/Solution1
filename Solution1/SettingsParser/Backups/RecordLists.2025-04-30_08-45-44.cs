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

namespace OutSystems.NssSettingsParser {

	/// <summary>
	/// RecordList type <code>RLSettingRecordList</code> that represents a record list of
	///  <code>Setting</code>
	/// </summary>
	[Serializable()]
	public partial class RLSettingRecordList: GenericRecordList<RCSettingRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCSettingRecord GetElementDefaultValue() {
			return new RCSettingRecord("");
		}

		public T[] ToArray<T>(Func<RCSettingRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLSettingRecordList recordlist, Func<RCSettingRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLSettingRecordList(RCSettingRecord[] array) {
			RLSettingRecordList result = new RLSettingRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLSettingRecordList ToList<T>(T[] array, Func <T, RCSettingRecord> converter) {
			RLSettingRecordList result = new RLSettingRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLSettingRecordList FromRestList<T>(RestList<T> restList, Func <T, RCSettingRecord> converter) {
			RLSettingRecordList result = new RLSettingRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLSettingRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLSettingRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLSettingRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLSettingRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCSettingRecord> NewList() {
			return new RLSettingRecordList();
		}


	} // RLSettingRecordList
}
