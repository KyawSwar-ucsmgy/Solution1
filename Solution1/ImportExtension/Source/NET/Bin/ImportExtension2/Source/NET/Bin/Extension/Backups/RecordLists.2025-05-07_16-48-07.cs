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

namespace OutSystems.NssDBEntity {

	/// <summary>
	/// RecordList type <code>RLStudentRecordList</code> that represents a record list of
	///  <code>Student</code>
	/// </summary>
	[Serializable()]
	public partial class RLStudentRecordList: GenericRecordList<RCStudentRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCStudentRecord GetElementDefaultValue() {
			return new RCStudentRecord("");
		}

		public T[] ToArray<T>(Func<RCStudentRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLStudentRecordList recordlist, Func<RCStudentRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLStudentRecordList(RCStudentRecord[] array) {
			RLStudentRecordList result = new RLStudentRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLStudentRecordList ToList<T>(T[] array, Func <T, RCStudentRecord> converter) {
			RLStudentRecordList result = new RLStudentRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLStudentRecordList FromRestList<T>(RestList<T> restList, Func <T, RCStudentRecord> converter) {
			RLStudentRecordList result = new RLStudentRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLStudentRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLStudentRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLStudentRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLStudentRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(3, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCStudentRecord> NewList() {
			return new RLStudentRecordList();
		}


	} // RLStudentRecordList
}
