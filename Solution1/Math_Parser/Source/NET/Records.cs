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

namespace OutSystems.NssMath_Parser {

	/// <summary>
	/// Structure <code>RCArgumentRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCArgumentRecord: ISerializable, ITypedRecord<RCArgumentRecord> {
		internal static readonly GlobalObjectKey IdArgument = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*ZRFNZAWwim0Wd9p8+HRI8w");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Argument")]
		public STArgumentStructure ssSTArgument;


		public static implicit operator STArgumentStructure(RCArgumentRecord r) {
			return r.ssSTArgument;
		}

		public static implicit operator RCArgumentRecord(STArgumentStructure r) {
			RCArgumentRecord res = new RCArgumentRecord(null);
			res.ssSTArgument = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCArgumentRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTArgument = new STArgumentStructure(null);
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
					ssSTArgument.OptimizedAttributes = value[0];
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
			ssSTArgument.Read(r, ref index);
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
		public void ReadIM(RCArgumentRecord r) {
			this = r;
		}


		public static bool operator == (RCArgumentRecord a, RCArgumentRecord b) {
			if (a.ssSTArgument != b.ssSTArgument) return false;
			return true;
		}

		public static bool operator != (RCArgumentRecord a, RCArgumentRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCArgumentRecord)) return false;
			return (this == (RCArgumentRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTArgument.GetHashCode()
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

		public RCArgumentRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTArgument = new STArgumentStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTArgument", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTArgument' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTArgument = (STArgumentStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTArgument.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTArgument.InternalRecursiveSave();
		}


		public RCArgumentRecord Duplicate() {
			RCArgumentRecord t;
			t.ssSTArgument = (STArgumentStructure) this.ssSTArgument.Duplicate();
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
				ssSTArgument.ToXml(this, recordElem, "Argument", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "argument") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Argument")) variable.Value = ssSTArgument; else variable.Optimized = true;
				variable.SetFieldName("argument");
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
			if (key == IdArgument) {
				return ssSTArgument;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTArgument.FillFromOther((IRecord) other.AttributeGet(IdArgument));
		}
		public bool IsDefault() {
			RCArgumentRecord defaultStruct = new RCArgumentRecord(null);
			if (this.ssSTArgument != defaultStruct.ssSTArgument) return false;
			return true;
		}
	} // RCArgumentRecord
}
