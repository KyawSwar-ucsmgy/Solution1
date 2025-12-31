using System;
using System.Collections;
using System.Data;
using System.Runtime.Serialization;
using System.Reflection;
using System.Xml;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;

namespace OutSystems.NssRandomNumberGuess {

	/// <summary>
	/// Structure <code>RCGuessResultRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCGuessResultRecord: ISerializable, ITypedRecord<RCGuessResultRecord> {
		internal static readonly GlobalObjectKey IdGuessResult = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*gAj02rQrZuXtwHfkvV6pPw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("GuessResult")]
		public STGuessResultStructure ssSTGuessResult;


		public static implicit operator STGuessResultStructure(RCGuessResultRecord r) {
			return r.ssSTGuessResult;
		}

		public static implicit operator RCGuessResultRecord(STGuessResultStructure r) {
			RCGuessResultRecord res = new RCGuessResultRecord(null);
			res.ssSTGuessResult = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCGuessResultRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTGuessResult = new STGuessResultStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTGuessResult.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTGuessResult.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCGuessResultRecord r) {
			this = r;
		}


		public static bool operator == (RCGuessResultRecord a, RCGuessResultRecord b) {
			if (a.ssSTGuessResult != b.ssSTGuessResult) return false;
			return true;
		}

		public static bool operator != (RCGuessResultRecord a, RCGuessResultRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCGuessResultRecord)) return false;
			return (this == (RCGuessResultRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTGuessResult.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCGuessResultRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTGuessResult = new STGuessResultStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTGuessResult", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTGuessResult' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTGuessResult = (STGuessResultStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTGuessResult.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTGuessResult.InternalRecursiveSave();
		}


		public RCGuessResultRecord Duplicate() {
			RCGuessResultRecord t;
			t.ssSTGuessResult = (STGuessResultStructure) this.ssSTGuessResult.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTGuessResult.ToXml(this, recordElem, "GuessResult", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "guessresult") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".GuessResult")) variable.Value = ssSTGuessResult; else variable.Optimized = true;
				variable.SetFieldName("guessresult");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdGuessResult) {
				return ssSTGuessResult;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTGuessResult.FillFromOther((IRecord) other.AttributeGet(IdGuessResult));
		}
		public bool IsDefault() {
			RCGuessResultRecord defaultStruct = new RCGuessResultRecord(null);
			if (this.ssSTGuessResult != defaultStruct.ssSTGuessResult) return false;
			return true;
		}
	} // RCGuessResultRecord
}
