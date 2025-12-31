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

namespace OutSystems.NssSettingsParser {

	/// <summary>
	/// Structure <code>RCSettingRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCSettingRecord: ISerializable, ITypedRecord<RCSettingRecord> {
		internal static readonly GlobalObjectKey IdSetting = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*ffooRLAT_YAYlfs9U09Bjw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Setting")]
		public STSettingStructure ssSTSetting;


		public static implicit operator STSettingStructure(RCSettingRecord r) {
			return r.ssSTSetting;
		}

		public static implicit operator RCSettingRecord(STSettingStructure r) {
			RCSettingRecord res = new RCSettingRecord(null);
			res.ssSTSetting = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCSettingRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTSetting = new STSettingStructure(null);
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
					ssSTSetting.OptimizedAttributes = value[0];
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
			ssSTSetting.Read(r, ref index);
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
		public void ReadIM(RCSettingRecord r) {
			this = r;
		}


		public static bool operator == (RCSettingRecord a, RCSettingRecord b) {
			if (a.ssSTSetting != b.ssSTSetting) return false;
			return true;
		}

		public static bool operator != (RCSettingRecord a, RCSettingRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCSettingRecord)) return false;
			return (this == (RCSettingRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTSetting.GetHashCode()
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

		public RCSettingRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTSetting = new STSettingStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTSetting", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTSetting' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTSetting = (STSettingStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTSetting.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTSetting.InternalRecursiveSave();
		}


		public RCSettingRecord Duplicate() {
			RCSettingRecord t;
			t.ssSTSetting = (STSettingStructure) this.ssSTSetting.Duplicate();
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
				ssSTSetting.ToXml(this, recordElem, "Setting", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "setting") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Setting")) variable.Value = ssSTSetting; else variable.Optimized = true;
				variable.SetFieldName("setting");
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
			if (key == IdSetting) {
				return ssSTSetting;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTSetting.FillFromOther((IRecord) other.AttributeGet(IdSetting));
		}
		public bool IsDefault() {
			RCSettingRecord defaultStruct = new RCSettingRecord(null);
			if (this.ssSTSetting != defaultStruct.ssSTSetting) return false;
			return true;
		}
	} // RCSettingRecord
}
