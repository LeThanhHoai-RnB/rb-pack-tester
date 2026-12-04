using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using SystemServices.ExtServices;
using SystemServices.IServices;
using SystemServices.ProcessMethod;
using SystemServices.ProcessMethod.Charge;
using SystemServices.ProcessMethod.IMethod;
using SystemServices.Services;
using Communication;
using Communication.CommunicationModel;
using Communication.ExtProgram.EIS;
using DBUnit.DataBase;
using DBUnit.IDataBase;
using Entity;
using Entity.Charge;
using Entity.Charge.SX.SxChargeSchemeModel;
using Entity.Charge.SX.SxModel;
using Entity.Charge.SX.SxRealDataModel;
using Entity.Charge.SX.TypeEnum;
using Entity.Config;
using Entity.ExtProgram.EIS;
using Entity.Models;
using Entity.Models.API;
using Entity.Models.API.DPCharge;
using Entity.Models.BatteryTest;
using Entity.Models.Charge;
using Entity.Models.CustomModels.VF;
using Entity.Models.CustomModels.Volvo;
using Entity.Models.DataUpload;
using Entity.Models.FunctionModel;
using Entity.Models.HMI;
using Entity.Models.QueryCondition;
using Entity.Models.RequestModels;
using Entity.Models.TempModels;
using Entity.Models.ToolClass;
using Entity.Table;
using Entity.Table.CustomTable.Volvo;
using Entity.TableExt.ComparisonTableExt;
using Entity.ViewModel;
using IniParser;
using IniParser.Model;
using Logger;
using Microsoft.AspNetCore.Http;
using Microsoft.ClearScript.V8;
using Microsoft.CodeAnalysis;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyCompany("Haosen Runbo Intelligent Equipment Changzhou Co.,Ltd.")]
[assembly: AssemblyProduct("Battery Test Platform")]
[assembly: AssemblyCopyright("Copyright ©  2014")]
[assembly: TargetFramework(".NETCoreApp,Version=v6.0", FrameworkDisplayName = ".NET 6.0")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	[CompilerGenerated]
	[Microsoft.CodeAnalysis.Embedded]
	internal sealed class EmbeddedAttribute : Attribute
	{
	}
}
namespace System.Runtime.CompilerServices
{
	[CompilerGenerated]
	[Microsoft.CodeAnalysis.Embedded]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			NullableFlags = new byte[1] { P_0 };
		}

		public NullableAttribute(byte[] P_0)
		{
			NullableFlags = P_0;
		}
	}
	[CompilerGenerated]
	[Microsoft.CodeAnalysis.Embedded]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			Flag = P_0;
		}
	}
}
namespace SystemServices
{
	[Description("解析方法")]
	public class AnalyzeMethod
	{
		public delegate void OriginalValueEventHandle(string value);

		public event OriginalValueEventHandle OriginalValueEvent;

		public event Action<string> CompensationInfoEvent;

		[Description("Bytes To String")]
		public string BytesToString(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				string @string = Encoding.UTF8.GetString(bytes);
				this.OriginalValueEvent?.Invoke(@string);
				@string = FormulaAnalyze(@string, formula, reserved);
				if (double.TryParse(@string, out var result) && !string.IsNullOrWhiteSpace(reserved))
				{
					return result.ToString(reserved);
				}
				return @string;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "Bytes To String",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		[Description("ASCII To String")]
		public string AsciiToString(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				string @string = Encoding.ASCII.GetString(bytes);
				this.OriginalValueEvent?.Invoke(@string);
				@string = FormulaAnalyze(@string, formula, reserved);
				if (double.TryParse(@string, out var result) && !string.IsNullOrWhiteSpace(reserved))
				{
					return result.ToString(reserved);
				}
				return @string;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "ASCII To String",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		[Description("Bytes To DecString")]
		public string BytesToDecString(byte[] bytes, string formula, string reserved = "")
		{
			string text = FormulaAnalyze(bytes, formula);
			this.OriginalValueEvent?.Invoke(text);
			if (double.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(reserved))
			{
				return result.ToString(reserved);
			}
			return text;
		}

		[Description("Bytes To DecString With Sign")]
		public string BytesToDecStringWithSign(byte[] bytes, string formula, string reserved = "")
		{
			string text = FormulaAnalyze(bytes, formula);
			this.OriginalValueEvent?.Invoke(text);
			if (double.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(reserved))
			{
				return result.ToString(reserved);
			}
			return text;
		}

		[Description("Bytes To HexStrings")]
		public string BytesToHexStrings(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			this.OriginalValueEvent?.Invoke(bytes.ByteToHexString());
			return FormulaAnalyze_Split(bytes, formula).ByteToHexString();
		}

		[Description("Bytes To ByteStrings")]
		public string BytesStrings(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			string text = bytes.BytesToBytesStr();
			this.OriginalValueEvent?.Invoke(text);
			return text;
		}

		[Description("Double To TimeFormat")]
		public string DoubleToDateTime(byte[] bytes, string formula, string reserved = "")
		{
			string @string = Encoding.UTF8.GetString(bytes);
			this.OriginalValueEvent?.Invoke(@string);
			@string = FormulaAnalyze(@string, formula, reserved);
			if (!double.TryParse(@string, out var result))
			{
				return @string;
			}
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(result);
			if (string.IsNullOrWhiteSpace(reserved))
			{
				return timeSpan.ToString("hh\\:mm\\:ss");
			}
			return timeSpan.ToString(reserved);
		}

		[Description("Frame To String")]
		public string CanFrameToString(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			this.OriginalValueEvent?.Invoke(bytes.ByteToHexString());
			if (CanNrc(bytes, out var nrc))
			{
				return nrc;
			}
			return CanFormulaAnalyze_Split(bytes, formula).ByteToString_ASCII();
		}

		[Description("Frame To HexStrings")]
		public string CanFrameToHexStrings(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			this.OriginalValueEvent?.Invoke(bytes.ByteToHexString());
			if (CanNrc(bytes, out var nrc))
			{
				return nrc;
			}
			return CanFormulaAnalyze_Split(bytes, formula).ByteToHexString();
		}

		[Description("Frame To DecString")]
		public string CanFrameToDecString(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			this.OriginalValueEvent?.Invoke(bytes.ByteToHexString());
			if (CanNrc(bytes, out var nrc))
			{
				return nrc;
			}
			string text = CanFormulaAnalyze_Split(bytes, formula).ByteToHexStringWithoutSpace().HexStringToUint();
			if (string.IsNullOrWhiteSpace(formula))
			{
				return text;
			}
			string[] source = formula.Split('|');
			if (source.Last().Contains("{0}"))
			{
				text = FormulaAnalyze(text, source.Last(), reserved);
				if (double.TryParse(text, out var result))
				{
					text = result.ToString(reserved);
				}
			}
			return text;
		}

		[Description("Frame To DecString With Sign")]
		public string CanFrameToDecStringWithSign(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			this.OriginalValueEvent?.Invoke(bytes.ByteToHexString());
			if (CanNrc(bytes, out var nrc))
			{
				return nrc;
			}
			string text = CanFormulaAnalyze_Split(bytes, formula).ByteToHexStringWithoutSpace().HexStringToShort();
			if (string.IsNullOrWhiteSpace(formula))
			{
				return text;
			}
			string[] source = formula.Split('|');
			if (source.Last().Contains("{0}"))
			{
				text = FormulaAnalyze(text, source.Last(), reserved);
				if (double.TryParse(text, out var result))
				{
					text = result.ToString(reserved);
				}
			}
			return text;
		}

		[Description("Frame DTC")]
		public string CanFrameDTC(byte[] bytes, string formula, string reserved = "")
		{
			try
			{
				if (bytes == null || !bytes.Any())
				{
					return string.Empty;
				}
				this.OriginalValueEvent?.Invoke(bytes.ByteToHexString());
				if (CanNrc(bytes, out var nrc))
				{
					return nrc;
				}
				string text = string.Empty;
				if (bytes[0] < 7)
				{
					return "None";
				}
				if (bytes[0] == 7)
				{
					text = bytes[4].ToString("X2") + bytes[5].ToString("X2") + bytes[6].ToString("X2");
				}
				else
				{
					int count = Convert.ToUInt16((bytes[0].ToString("X2") + bytes[1].ToString("X2")).Substring(1, 3), 16);
					List<byte> list = bytes.Where((byte value, int index) => index == 0 || index % 8 != 0).Skip(2).Take(count)
						.ToList();
					list.RemoveRange(0, 3);
					for (int i = 0; i < list.Count; i++)
					{
						text = (((i + 1) % 4 != 0) ? (text + list[i].ToString("X2")) : (text + ","));
					}
					text = text.TrimEnd(',');
				}
				if (!string.IsNullOrWhiteSpace(formula))
				{
					text = string.Join(",", text.Split(',').Except(formula.Split(",")));
				}
				return string.IsNullOrWhiteSpace(text) ? "None" : text;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "Frame DTC",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return "Error";
			}
		}

		[Description("HttpResponse Key To Value")]
		public string HttpResponseKeyForValue(byte[] bytes, string formula, string reserved = "")
		{
			string @string = Encoding.UTF8.GetString(bytes);
			try
			{
				JObject jObject = JObject.Parse(@string);
				return ((string?)jObject.SelectToken("$." + formula)) ?? @string;
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
		}

		[Description("R&T Compensation")]
		public string ResTemperatureCompensation(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				string @string = Encoding.UTF8.GetString(bytes);
				this.OriginalValueEvent?.Invoke(@string);
				if (double.TryParse(@string, out var result) && double.TryParse(formula, out var temp))
				{
					List<ResTemperatureFactor> comparisonTable = AppSettings.GetComparisonTable<ResTemperatureFactor>();
					if (comparisonTable == null || !comparisonTable.Any())
					{
						return result.ToString(reserved);
					}
					ResTemperatureFactor resTemperatureFactor = AppSettings.GetComparisonTable<ResTemperatureFactor>().Aggregate((ResTemperatureFactor min, ResTemperatureFactor next) => (Math.Abs(next.Temperature - temp) < Math.Abs(min.Temperature - temp)) ? next : min);
					this.CompensationInfoEvent?.Invoke($"Trigger temperature internal resistance compensation. Variable: {{0}}, original value: {result}, current actual temperature: {temp}, applicable compensation temperature: {resTemperatureFactor.Temperature}, compensation value: {resTemperatureFactor.Compensation.GetValueOrDefault(0.0)}, factor: {resTemperatureFactor.Factor.GetValueOrDefault(1.0)}");
					return ((result + resTemperatureFactor.Compensation.GetValueOrDefault(0.0)) * resTemperatureFactor.Factor.GetValueOrDefault(1.0)).ToString(reserved);
				}
				return @string;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "R&T Compensationg",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		[Description("Byte to Uint16")]
		public string ByteToUint16(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				if (bytes.Length % 2 != 0)
				{
					return "Wrong format";
				}
				string text = string.Join(',', from i in Enumerable.Range(0, bytes.Length / 2)
					select ((bytes[i * 2] << 8) | bytes[i * 2 + 1]).ToString());
				this.OriginalValueEvent?.Invoke(text);
				text = FormulaAnalyze(text, formula, reserved);
				if (double.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(reserved))
				{
					return result.ToString(reserved);
				}
				return text;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "Byte to Uint16",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		[Description("Byte to Int16")]
		public string ByteToInt16(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				if (bytes.Length % 2 != 0)
				{
					return "Wrong format";
				}
				string text = string.Join(',', from i in Enumerable.Range(0, bytes.Length / 2)
					select (short)((bytes[i * 2] << 8) | bytes[i * 2 + 1]));
				this.OriginalValueEvent?.Invoke(text);
				text = FormulaAnalyze(text, formula, reserved);
				if (double.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(reserved))
				{
					return result.ToString(reserved);
				}
				return text;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "Byte to Int16",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		[Description("Byte to Uint32")]
		public string ByteToUint32(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				if (bytes.Length % 4 != 0)
				{
					return "Wrong format";
				}
				string text = string.Join(',', from i in Enumerable.Range(0, bytes.Length / 4)
					select (uint)((bytes[i * 4] << 24) | (bytes[i * 4 + 1] << 16) | (bytes[i * 4 + 2] << 8) | bytes[i * 4 + 3]));
				this.OriginalValueEvent?.Invoke(text);
				text = FormulaAnalyze(text, formula, reserved);
				if (double.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(reserved))
				{
					return result.ToString(reserved);
				}
				return text;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "Byte to Uint32",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		[Description("Byte to Int32")]
		public string ByteToInt32(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				if (bytes.Length % 4 != 0)
				{
					return "Wrong format";
				}
				string text = string.Join(',', from i in Enumerable.Range(0, bytes.Length / 4)
					select (bytes[i * 4] << 24) | (bytes[i * 4 + 1] << 16) | (bytes[i * 4 + 2] << 8) | bytes[i * 4 + 3]);
				this.OriginalValueEvent?.Invoke(text);
				text = FormulaAnalyze(text, formula, reserved);
				if (double.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(reserved))
				{
					return result.ToString(reserved);
				}
				return text;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "Byte to Int32",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		[Description("Byte to Uint64")]
		public string ByteToUint64(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				if (bytes.Length % 8 != 0)
				{
					return "Wrong format";
				}
				string text = string.Join(',', from i in Enumerable.Range(0, bytes.Length / 8)
					select ((ulong)bytes[i * 8] << 56) | ((ulong)bytes[i * 8 + 1] << 48) | ((ulong)bytes[i * 8 + 2] << 40) | ((ulong)bytes[i * 8 + 3] << 32) | ((ulong)bytes[i * 8 + 4] << 24) | ((ulong)bytes[i * 8 + 5] << 16) | ((ulong)bytes[i * 8 + 6] << 8) | bytes[i * 8 + 7]);
				this.OriginalValueEvent?.Invoke(text);
				text = FormulaAnalyze(text, formula, reserved);
				if (double.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(reserved))
				{
					return result.ToString(reserved);
				}
				return text;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "Byte to Uint64",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		[Description("Byte to Int64")]
		public string ByteToInt64(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				if (bytes.Length % 8 != 0)
				{
					return "Wrong format";
				}
				string text = string.Join(',', from i in Enumerable.Range(0, bytes.Length / 8)
					select (long)(((ulong)bytes[i * 8] << 56) | ((ulong)bytes[i * 8 + 1] << 48) | ((ulong)bytes[i * 8 + 2] << 40) | ((ulong)bytes[i * 8 + 3] << 32) | ((ulong)bytes[i * 8 + 4] << 24) | ((ulong)bytes[i * 8 + 5] << 16) | ((ulong)bytes[i * 8 + 6] << 8) | bytes[i * 8 + 7]));
				this.OriginalValueEvent?.Invoke(text);
				text = FormulaAnalyze(text, formula, reserved);
				if (double.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(reserved))
				{
					return result.ToString(reserved);
				}
				return text;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "Byte to Int64",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		[Description("Byte to Double")]
		public string ByteToDouble(byte[] bytes, string formula, string reserved = "")
		{
			if (bytes == null || !bytes.Any())
			{
				return string.Empty;
			}
			try
			{
				if (bytes.Length % 8 != 0)
				{
					return "Wrong format";
				}
				string text = string.Join(',', Enumerable.Range(0, bytes.Length / 8).Select(delegate(int i)
				{
					Span<byte> span = stackalloc byte[8];
					for (int j = 0; j < 8; j++)
					{
						span[j] = bytes[i * 8 + 7 - j];
					}
					return BitConverter.ToDouble(span);
				}));
				this.OriginalValueEvent?.Invoke(text);
				text = FormulaAnalyze(text, formula, reserved);
				if (double.TryParse(text, out var result) && !string.IsNullOrWhiteSpace(reserved))
				{
					return result.ToString(reserved);
				}
				return text;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "Byte to Double",
					Parameter = $"bytes: {bytes.BytesToBytesStr()}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				return string.Empty;
			}
		}

		private string FormulaAnalyze(string val, string formula = "", string reserved = "")
		{
			try
			{
				if (string.IsNullOrWhiteSpace(formula))
				{
					return val;
				}
				string[] array = formula.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Contains('<') && array[i].Contains('>'))
					{
						Regex regex = new Regex("^\\<\\d{1,},\\d*\\>$");
						Match match = regex.Match(array[i]);
						if (match.Success)
						{
							string[] array2 = array[0].Replace("<", string.Empty).Replace(">", string.Empty).Split(',');
							if (int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
							{
								val = val.Substring(result - 1, result2);
							}
							continue;
						}
						string text = array[i].Replace("<", string.Empty).Replace(">", string.Empty).Substring(0, 1);
						string s = array[i].Replace("<", string.Empty).Replace(">", string.Empty).Replace(text, string.Empty);
						if (int.TryParse(s, out var result3))
						{
							val = val.Split(text)[result3 - 1];
						}
					}
					else
					{
						if ((val.Contains("E-") || val.Contains("E+")) && double.TryParse(val, out var result4))
						{
							val = result4.ToString();
						}
						val = DynamicCalc(string.Format(array[i], val));
					}
				}
				return val;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "FormulaAnalyze",
					Parameter = $"val: {val}; formula: {formula}; reserved: {reserved}",
					Content = ex.StackTrace
				});
				DataTools.SaveDebugModeToDisk(ErrCode.AnalyzeMethod_FormulaAnalyze_String_Exception_SystemError, ex.ToString());
				return val;
			}
		}

		private string FormulaAnalyze(byte[] bytes, string formula = "")
		{
			try
			{
				if (bytes == null || !bytes.Any())
				{
					return string.Empty;
				}
				string result = BitConverter.ToInt16(bytes, 0).ToString();
				List<byte> list = new List<byte>();
				if (string.IsNullOrWhiteSpace(formula))
				{
					return result;
				}
				string[] array = formula.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Contains('<') && array[i].Contains('>'))
					{
						Regex regex = new Regex("^\\<\\d{1,},\\d*\\>$");
						Match match = regex.Match(array[i]);
						if (match.Success)
						{
							string[] array2 = array[0].Replace("<", string.Empty).Replace(">", string.Empty).Split(',');
							if (int.TryParse(array2[0], out var result2) && int.TryParse(array2[1], out var result3))
							{
								list = bytes.Skip(result2 - 1).Take(result3).ToList();
							}
						}
						else
						{
							list = bytes.ToList();
						}
					}
					else
					{
						list.Reverse();
						short num = BitConverter.ToInt16(list.ToArray(), 0);
						result = DynamicCalc(string.Format(array[i], num));
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.AnalyzeMethod_FormulaAnalyze_Byte_Exception_SystemError, ex.ToString());
				return BitConverter.ToDouble(bytes, 0).ToString();
			}
		}

		private byte[] FormulaAnalyze_Split(byte[] bytes, string formula = "")
		{
			if (string.IsNullOrWhiteSpace(formula))
			{
				return bytes;
			}
			string[] array = formula.Split('|');
			if (array[0].Contains('<') && array[0].Contains('>'))
			{
				Regex regex = new Regex("^\\<\\d{1,},\\d*\\>$");
				Match match = regex.Match(array[0]);
				if (match.Success)
				{
					string[] array2 = array[0].Replace("<", string.Empty).Replace(">", string.Empty).Split(',');
					if (array.Length > 1 && (array[1].ToUpper() == "TRUE" || array[1] == "1"))
					{
						return bytes.ToList().Skip(int.Parse(array2[0]) - 1).Take(int.Parse(array2[1]))
							.Reverse()
							.ToArray();
					}
					return bytes.ToList().Skip(int.Parse(array2[0]) - 1).Take(int.Parse(array2[1]))
						.ToArray();
				}
			}
			return bytes;
		}

		private byte[] CanFormulaAnalyze_Split(byte[] bytes, string formula = "")
		{
			try
			{
				if (bytes[0].ToString("X2").Substring(0, 1) == "1")
				{
					int count = Convert.ToUInt16((bytes[0].ToString("X2") + bytes[1].ToString("X2")).Substring(1, 3), 16);
					List<byte> list = bytes.Where((byte value, int index) => index == 0 || index % 8 != 0).Skip(2).Take(count)
						.ToList();
					bytes = list.ToArray();
				}
				else
				{
					byte[] array = new byte[bytes[0]];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = bytes[i + 1];
					}
					bytes = array;
				}
				if (string.IsNullOrWhiteSpace(formula))
				{
					return bytes;
				}
				string[] array2 = formula.Split('|');
				if (array2[0].Contains('<') && array2[0].Contains('>'))
				{
					Regex regex = new Regex("^\\<\\d{1,},\\d*\\>$");
					Match match = regex.Match(array2[0]);
					if (match.Success)
					{
						string[] array3 = array2[0].Replace("<", string.Empty).Replace(">", string.Empty).Split(',');
						if (array2.Length > 1 && (array2[1].ToUpper() == "TRUE" || array2[1] == "1"))
						{
							return bytes.ToList().Skip(int.Parse(array3[0]) - 1).Take(int.Parse(array3[1]))
								.Reverse()
								.ToArray();
						}
						return bytes.ToList().Skip(int.Parse(array3[0]) - 1).Take(int.Parse(array3[1]))
							.ToArray();
					}
				}
				return bytes;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "CanFormulaAnalyze_Split",
					Parameter = "bytes: " + bytes.BytesToBytesStr() + "; formula: " + formula,
					Content = ex.StackTrace
				});
				return bytes;
			}
		}

		private bool CanNrc(byte[] bytes, out string nrc)
		{
			nrc = string.Empty;
			try
			{
				if (bytes[1] == 127)
				{
					nrc = $"{bytes[1].ToString("X2")} {bytes[2].ToString("X2")} {bytes[3].ToString("X2")}";
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Method = "CanNrc",
					Parameter = "bytes: " + bytes.BytesToBytesStr(),
					Content = ex.StackTrace
				});
				return true;
			}
		}

		private string DynamicCalc(string formula)
		{
			try
			{
				using V8ScriptEngine v8ScriptEngine = new V8ScriptEngine();
				try
				{
					object obj = v8ScriptEngine.Evaluate(formula.Replace("\r\n", string.Empty));
					return Convert.ToString(obj);
				}
				catch
				{
					return string.Empty;
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.AnalyzeMethod_DynamicCalc_Exception_SystemError, ex.ToString());
				return string.Empty;
			}
		}

		public static List<string> AnalyzeMethods()
		{
			Type typeFromHandle = typeof(AnalyzeMethod);
			List<string> list = new List<string>();
			try
			{
				MethodInfo[] methods = typeFromHandle.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
				foreach (MemberInfo memberInfo in methods)
				{
					object[] customAttributes = memberInfo.GetCustomAttributes(typeof(DescriptionAttribute), inherit: true);
					if (customAttributes.Any())
					{
						list.Add(((DescriptionAttribute)customAttributes[0]).Description);
					}
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.AnalyzeMethod_AnalyzeMethods_Exception_SystemError, ex.ToString());
			}
			return list;
		}

		public static Dictionary<string, string> AnalyzeCanFrame(FrameView frame, DBC dBC, Dictionary<string, string> cache = null)
		{
			FrameContent frameContent = dBC.FrameContents.FirstOrDefault((FrameContent m) => Convert.ToUInt32(m.FrameId, 16) == frame.FrameId);
			if (frameContent == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			try
			{
				string text = string.Empty;
				string text2 = string.Empty;
				byte[] frameData = frame.FrameData;
				foreach (byte b in frameData)
				{
					text = Convert.ToString(b, 2).PadLeft(8, '0') + text;
					text2 += Convert.ToString(b, 2).PadLeft(8, '0');
				}
				if (cache == null)
				{
					foreach (FrameDetail frameDetail in frameContent.FrameDetails)
					{
						dictionary.TryAdd(frameDetail.Name, AnalyzeSignal(frameDetail, (frameDetail.OrderBy == OrderBy_Can.LSB) ? text : text2));
					}
					return dictionary;
				}
				foreach (FrameDetail frameDetail2 in frameContent.FrameDetails)
				{
					if (cache.ContainsKey(frameDetail2.Name))
					{
						cache[frameDetail2.Name] = AnalyzeSignal(frameDetail2, (frameDetail2.OrderBy == OrderBy_Can.LSB) ? text : text2);
					}
				}
				return cache;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.AnalyzeMethod_AnalyzeCanFrame_Exception_SystemError, ex.ToString());
			}
			return dictionary;
		}

		public static string AnalyzeSignal(FrameDetail detail, string bitStr)
		{
			int num = bitStr.Length / 8;
			try
			{
				if (detail.BitLen == 0)
				{
					return null;
				}
				int num2 = 0;
				int num3 = 0;
				string empty = string.Empty;
				if (detail.OrderBy == OrderBy_Can.MSB)
				{
					num3 = ((detail.StartBit % 8 != 0) ? ((detail.StartBit / 8 + 1) * 8 - detail.StartBit % 8) : (detail.StartBit + 8));
					num2 = num3 - detail.BitLen;
					if (num2 < 0)
					{
						num2 = 0;
					}
					empty = bitStr.Substring(num2, detail.BitLen);
				}
				else
				{
					empty = bitStr.Substring(8 * num - detail.StartBit - detail.BitLen, detail.BitLen);
				}
				ulong num4 = Convert.ToUInt64(empty, 2);
				decimal num5 = default(decimal);
				if (detail.Signed)
				{
					ulong num6 = (ulong)Math.Pow(2.0, detail.BitLen);
					if (num4 >= num6 / 2)
					{
						long num7 = (long)(num4 - num6);
						num5 = (decimal)num7 * (decimal)detail.Factor;
						num5 += (decimal)detail.Offset;
					}
					else
					{
						num5 = (decimal)num4 * (decimal)detail.Factor;
						num5 += (decimal)detail.Offset;
					}
				}
				else
				{
					num5 = (decimal)num4 * (decimal)detail.Factor;
					num5 += (decimal)detail.Offset;
				}
				detail.Value = num5.ToString();
				return detail.Value;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.AnalyzeMethod_AnalyzeSignal_Exception_SystemError, ex.ToString());
				return null;
			}
		}
	}
	public static class AppSettings : INotifyPropertyChanged
	{
		private static string channelcount;

		public static ConcurrentDictionary<string, bool> ProbeLimit = new ConcurrentDictionary<string, bool>();

		private static JObject? others;

		private static IDbContext ctx;

		public static string SystemName { get; set; }

		public static string Version { get; set; }

		public static string Unicode { get; set; }

		public static string StationName { get; set; }

		public static string CheckSoftwareHeart { get; set; }

		public static string OnlineUser { get; set; }

		public static ChargeServiceAddress ChargeServiceAddress { get; set; }

		public static string StartWithPN { get; set; }

		public static string StartWithBarcodeRule { get; set; }

		public static string InboundCheck { get; set; }

		public static string EnableAutoProcessPLC { get; set; }

		public static string ChannelCount
		{
			get
			{
				return channelcount;
			}
			set
			{
				if (int.TryParse(value, out var result))
				{
					EolIsTesting.Clear();
					EolTestResult.Clear();
					for (int i = 0; i < result; i++)
					{
						EolIsTesting.Add(i + 1, value: false);
						EolTestResult.Add(i + 1, 255);
					}
					channelcount = value;
				}
			}
		}

		public static List<string> CusMethods { get; set; } = new List<string>();


		public static CancellationTokenSource GlobalToken { get; private set; } = new CancellationTokenSource();


		public static JObject? Others
		{
			get
			{
				if (others == null)
				{
					try
					{
						others = JObject.Parse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "others.json"), Encoding.UTF8));
					}
					catch
					{
					}
					return others;
				}
				return others;
			}
		}

		public static bool EolEmergencyStop { get; set; } = false;


		public static Dictionary<int, bool> EolIsTesting { get; set; } = new Dictionary<int, bool>();


		public static ConcurrentDictionary<int, bool> ChannelNOK { get; set; } = new ConcurrentDictionary<int, bool>();


		public static Dictionary<int, int> EolTestResult { get; set; } = new Dictionary<int, int>();


		public static Dictionary<string, bool> ChargeIsTesting { get; set; } = new Dictionary<string, bool>();


		public static Dictionary<string, int> ChargeTestResult { get; set; } = new Dictionary<string, int>();


		public static bool InTesting => EolIsTesting.ToList().Any((KeyValuePair<int, bool> m) => m.Value);

		public static IDbContext DbContext => ctx;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public static void SetValue(List<SystemConfig> configs)
		{
			typeof(AppSettings).GetProperties().ToList().ForEach(delegate(PropertyInfo p)
			{
				SystemConfig systemConfig = configs.FirstOrDefault((SystemConfig m) => m.ConfigurationItem == p.Name);
				if (systemConfig != null)
				{
					p.SetValue(null, Convert.ToString(systemConfig.SetValue));
				}
			});
		}

		public static void SetDatabase(IDbContext db)
		{
			ctx = db;
		}

		public static IEnumerable<T> GetDatabaseData<T>(Expression<Func<T, bool>> match) where T : BaseEntity
		{
			return ctx.Query_Expression(match);
		}

		public static T GetDatabaseData_Single<T>(Expression<Func<T, bool>> match) where T : BaseEntity
		{
			return ctx.Query_SingleExpression(match);
		}

		public static bool SetDatabaseData_Single<T>(T entity, bool isUpsert = false) where T : BaseEntity
		{
			return ctx.SetEntity_Single(entity, isUpsert);
		}

		public static bool DelDatabase_Single<T>(string id) where T : BaseEntity
		{
			return ctx.Delete_Single<T>(id);
		}

		public static List<T> GetComparisonTable<T>() where T : ComparisonTableBasic
		{
			try
			{
				string text = ctx.GetBsonDocuments<ComparisonTable>().Find((BsonDocument x) => x["Name"].AsString == typeof(T).Name).FirstOrDefault()?.ToJson();
				if (string.IsNullOrWhiteSpace(text))
				{
					return new List<T>();
				}
				JObject jObject = JObject.Parse(text);
				if (!jObject["Enable"].Value<bool>())
				{
					return new List<T>();
				}
				return JsonConvert.DeserializeObject<List<T>>(jObject["Entities"].ToString());
			}
			catch
			{
				return new List<T>();
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		private void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class DeviceControl
	{
	}
	public static class ExtensionServicesMethod
	{
		public static string VarFind(this ConcurrentDictionary<string, string> cache, string displayNameOrKey)
		{
			return cache.GetOrAdd(displayNameOrKey, (string x) => string.Empty);
		}

		public static string DynamicCalc(this Variable variable, ConcurrentDictionary<string, string> cache)
		{
			variable.AnalyzeExpression(cache);
			if (variable.Formula.Contains('['))
			{
				return string.Empty;
			}
			try
			{
				using V8ScriptEngine v8ScriptEngine = new V8ScriptEngine();
				object obj = v8ScriptEngine.Evaluate(variable.Formula);
				return Convert.ToString(obj);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ExtensionServicesMethod_DynamicCalc_Exception_SystemException, ex.ToString());
				return string.Empty;
			}
		}

		public static string DynamicCalc(this string formula, ConcurrentDictionary<string, string> cache)
		{
			formula = AnalyzeExpression_String(formula, cache);
			if (formula.Contains('['))
			{
				return string.Empty;
			}
			try
			{
				using V8ScriptEngine v8ScriptEngine = new V8ScriptEngine();
				object obj = v8ScriptEngine.Evaluate(formula);
				return Convert.ToString(obj);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ExtensionServicesMethod_DynamicCalc_Exception_SystemException, ex.ToString());
				return string.Empty;
			}
		}

		public static bool VarAnalyze(this Variable variable, byte[] buff = null)
		{
			try
			{
				if (buff == null)
				{
					buff = variable.OriVal.BytesStrToBytes();
				}
				MethodInfo[] methods = typeof(AnalyzeMethod).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
				foreach (MethodInfo methodInfo in methods)
				{
					object[] customAttributes = methodInfo.GetCustomAttributes(typeof(DescriptionAttribute), inherit: true);
					if (customAttributes.Any() && ((DescriptionAttribute)customAttributes[0]).Description == variable.AnalyzeMethod)
					{
						AnalyzeMethod analyzeMethod = new AnalyzeMethod();
						analyzeMethod.OriginalValueEvent += delegate(string e)
						{
							variable.OriVal = e;
						};
						analyzeMethod.CompensationInfoEvent += delegate(string e)
						{
							variable.ComparisonInfo = string.Format(e, variable.DisplayName);
						};
						variable.Val = (string)methodInfo.Invoke(analyzeMethod, new object[3] { buff, variable.Formula, variable.Reserved });
						return true;
					}
					variable.Val = "NULL";
					variable.ErrInfo = variable.AnalyzeMethod + " not found";
				}
				return false;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ExtensionServicesMethod_VarAnalyze_Exception_SystemException, ex.ToString());
				variable.Val = "NULL";
				variable.ErrInfo = ex.Message;
				return false;
			}
		}

		public static void AnalyzeExpression(this Variable variable, ConcurrentDictionary<string, string> cache)
		{
			if (string.IsNullOrWhiteSpace(variable.Formula))
			{
				return;
			}
			MatchCollection matchCollection = Regex.Matches(variable.Formula, "\\[(.*?)\\]");
			foreach (Match item in matchCollection)
			{
				string text = cache.VarFind(item.Groups[1].Value);
				if (!string.IsNullOrWhiteSpace(text))
				{
					variable.Formula = variable.Formula.Replace("[" + item.Groups[1].Value + "]", text);
				}
			}
			variable.Formula = ExpressionCompose(variable.Formula, string.Empty);
		}

		public static string AnalyzeExpression_String(string formula, ConcurrentDictionary<string, string> cache)
		{
			if (string.IsNullOrWhiteSpace(formula))
			{
				return string.Empty;
			}
			try
			{
				MatchCollection matchCollection = Regex.Matches(formula, "\\[(.*?)\\]");
				foreach (Match item in matchCollection)
				{
					string text = cache.VarFind(item.Groups[1].Value);
					if (!string.IsNullOrWhiteSpace(text))
					{
						formula = formula.Replace("[" + item.Groups[1].Value + "]", text);
					}
				}
				formula = ExpressionCompose(formula, string.Empty);
				return formula;
			}
			catch
			{
				return string.Empty;
			}
		}

		public static string ExpressionCompose(string input, string expression)
		{
			try
			{
				if (input.Contains("&&"))
				{
					string[] array = input.Split("&&");
					expression = ExpressionCompose_Step(array[0]) + "&&";
					List<string> list = array.ToList();
					list.RemoveAt(0);
					if (list.Count > 0)
					{
						expression += ExpressionCompose(string.Join("&&", list), expression);
					}
					return expression;
				}
				if (input.Contains("||"))
				{
					string[] array2 = input.Split("||");
					expression = ExpressionCompose_Step(array2[0]) + "||";
					List<string> list2 = array2.ToList();
					list2.RemoveAt(0);
					if (list2.Count > 0)
					{
						expression += ExpressionCompose(string.Join("||", list2), expression);
					}
					return expression;
				}
				if (!input.Contains("&&") && !input.Contains("||"))
				{
					expression = ExpressionCompose_Step(input);
				}
				return expression;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ExtensionServicesMethod_ExpressionCompose_Exception_SystemException, ex.ToString());
				return expression;
			}
		}

		private static string ExpressionCompose_Step(string expression)
		{
			if (expression.Contains("&&") || expression.Contains("||"))
			{
				return ExpressionCompose(expression, string.Empty);
			}
			if (expression.Contains("=="))
			{
				string[] array = expression.Split("==");
				array[0] = array[0].Replace("\"", string.Empty);
				string empty = string.Empty;
				if (decimal.TryParse(array[0].Replace("(", string.Empty).Replace(")", string.Empty), out var result))
				{
					empty = Regex.Replace(array[0], "[^0-9]+", "");
					array[0] = array[0].Replace(empty, result.ToString());
				}
				array[0] = array[0].Replace(array[0].Replace("(", string.Empty).Replace(")", string.Empty), "\"" + array[0].Replace("(", string.Empty).Replace(")", string.Empty) + "\"");
				array[1] = array[1].Replace("\"", string.Empty);
				if (decimal.TryParse(array[1].Replace("(", string.Empty).Replace(")", string.Empty), out var result2))
				{
					empty = Regex.Replace(array[1], "[^0-9]+", "");
					array[1] = array[1].Replace(empty, result2.ToString());
				}
				array[1] = array[1].Replace(array[1].Replace("(", string.Empty).Replace(")", string.Empty), "\"" + array[1].Replace("(", string.Empty).Replace(")", string.Empty) + "\"");
				expression = string.Join("==", array);
			}
			else if (expression.Contains("!="))
			{
				string[] array2 = expression.Split("!=");
				array2[0] = array2[0].Replace("\"", string.Empty);
				string empty2 = string.Empty;
				if (decimal.TryParse(array2[0], out var result3))
				{
					empty2 = Regex.Replace(array2[0], "[^0-9]+", "");
					array2[0] = array2[0].Replace(empty2, result3.ToString());
				}
				array2[0] = array2[0].Replace(array2[0].Replace("(", string.Empty).Replace(")", string.Empty), "\"" + array2[0].Replace("(", string.Empty).Replace(")", string.Empty) + "\"");
				array2[1] = array2[1].Replace("\"", string.Empty);
				if (decimal.TryParse(array2[1], out var result4))
				{
					empty2 = Regex.Replace(array2[1], "[^0-9]+", "");
					array2[1] = array2[1].Replace(empty2, result4.ToString());
				}
				array2[1] = array2[1].Replace(array2[1].Replace("(", string.Empty).Replace(")", string.Empty), "\"" + array2[1].Replace("(", string.Empty).Replace(")", string.Empty) + "\"");
				expression = string.Join("!=", array2);
			}
			else
			{
				expression = expression.Replace("\"", string.Empty);
			}
			return expression;
		}

		public static Result CheckMaintenanceModel()
		{
			if (AppSettings.GetDatabaseData_Single((SystemConfig x) => x.ConfigurationItem == "EquipmentHasRunModel")?.SetValue != "1")
			{
				return Result.SetSuccess();
			}
			SystemConfig databaseData_Single = AppSettings.GetDatabaseData_Single((SystemConfig x) => x.ConfigurationItem == "EquipmentRunModel");
			if (databaseData_Single == null || string.IsNullOrWhiteSpace(databaseData_Single.SetValue) || databaseData_Single.SetValue.Split(",").Length != 3)
			{
				return Result.SetErr(ErrCode.None, "Please complete the maintenance mode signal monitoring settings first");
			}
			string[] @params = databaseData_Single.SetValue.Split(",");
			Instruction databaseData_Single2 = AppSettings.GetDatabaseData_Single((Instruction x) => ((object)x._id).ToString() == @params[0]);
			if (databaseData_Single2 == null || !databaseData_Single2.Commands.Any())
			{
				return Result.SetErr(ErrCode.None, "Maintenance mode monitoring signal command not found");
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Command command = databaseData_Single2.Commands.First();
			IDevice device = DeviceManage.Instances.GetDevice(command.DeviceId);
			if (device == null)
			{
				return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Commnuication_DeviceNotFound, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Device:[{DeviceManage.Instances.MapDeviceName(command.DeviceId)}] communication abnormality");
			}
			Result result = DeviceManage.Instances.Send(command, null);
			if (!result.IsSuccess)
			{
				return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Commnuication_SendMessageFail, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: System warn: info " + result.Msg);
			}
			if (!result.HasData)
			{
				return Result.SetErr(ErrCode.None, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: The maintenance mode monitoring signal no data returned");
			}
			string text = ((byte[])result.Data).BytesToBytesStr();
			if (!command.Variables.Any())
			{
				return Result.SetErr(ErrCode.None, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: The maintenance mode monitoring signal has no return value set");
			}
			Variable variable = command.Variables.First();
			variable.OriVal = ((byte[])result.Data).BytesToBytesStr();
			if (!variable.VarAnalyze())
			{
				return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Condition_VarAnalyzeFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Method({variable.AnalyzeMethod}) exception");
			}
			return (variable.Val == @params[2]) ? Result.SetSuccess() : Result.SetErr(ErrCode.None, "Currently not in maintenance mode, unable to manually send commands");
		}
	}
	public class HttpHelper
	{
		private static object locker = new object();

		public static ReData GetRequest<T>(string baseAddress, string action, string userName = "", string password = "")
		{
			try
			{
				HttpClientHandler handler = new HttpClientHandler
				{
					Credentials = new NetworkCredential(userName, password)
				};
				HttpClient httpClient = new HttpClient(handler)
				{
					BaseAddress = new Uri(baseAddress)
				};
				httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				HttpResponseMessage result = httpClient.GetAsync(action).Result;
				if (!result.IsSuccessStatusCode)
				{
					return new ReData
					{
						Code = -1,
						StatusCode = result.StatusCode,
						Msg = result.StatusCode.ToString()
					};
				}
				return new ReData
				{
					StatusCode = result.StatusCode,
					Data = result.Content.ReadAsAsync<T>().Result
				};
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HttpHelper_GetRequestT_Exception_SystemException, ex.ToString());
				return new ReData
				{
					Code = -1,
					Msg = ex.StackTrace
				};
			}
		}

		public static ReData PostRequest<T>(string baseAddress, string action, object model, string userName = "", string password = "")
		{
			try
			{
				HttpClientHandler handler = new HttpClientHandler
				{
					Credentials = new NetworkCredential(userName, password)
				};
				HttpClient httpClient = new HttpClient(handler)
				{
					BaseAddress = new Uri(baseAddress)
				};
				httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				HttpContent httpContent;
				if (model == null)
				{
					httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(Convert.ToString("{}"))));
				}
				else if (model is Dictionary<string, string>)
				{
					MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
					foreach (KeyValuePair<string, string> item in (Dictionary<string, string>)model)
					{
						multipartFormDataContent.Add(new StringContent(item.Value), item.Key);
					}
					httpContent = multipartFormDataContent;
				}
				else if (model is string)
				{
					httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(Convert.ToString(model))));
					httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				}
				else
				{
					httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model))));
					httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				}
				httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				HttpResponseMessage result = httpClient.PostAsync(new Uri(new Uri(baseAddress), action), httpContent).Result;
				if (!result.IsSuccessStatusCode)
				{
					return new ReData
					{
						Code = -1,
						StatusCode = result.StatusCode,
						Msg = result.StatusCode.ToString()
					};
				}
				try
				{
					return new ReData
					{
						StatusCode = result.StatusCode,
						Data = result.Content.ReadAsAsync<T>().Result
					};
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.HttpHelper_PostRequestT_Exception_ReadDataException, ex.ToString());
					return new ReData
					{
						StatusCode = result.StatusCode,
						Data = result.Content.ReadAsStringAsync().Result
					};
				}
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HttpHelper_PostRequestT_Exception_SystemException, ex2.ToString());
				return new ReData
				{
					Code = -1,
					Msg = ex2.Message
				};
			}
		}

		public static Result PostRequest(string baseAddress, string action, object model, string userName = "", string password = "", Dictionary<string, string> heards = null)
		{
			try
			{
				lock (locker)
				{
					HttpClientHandler handler = new HttpClientHandler
					{
						Credentials = new NetworkCredential(userName, password)
					};
					HttpClient httpClient = new HttpClient(handler)
					{
						BaseAddress = new Uri(baseAddress)
					};
					httpClient.Timeout = new TimeSpan(0, 0, 5);
					httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
					HttpContent httpContent;
					if (model == null)
					{
						httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(Convert.ToString("{}"))));
					}
					else if (model is Dictionary<string, string>)
					{
						MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
						foreach (KeyValuePair<string, string> item in (Dictionary<string, string>)model)
						{
							multipartFormDataContent.Add(new StringContent(item.Value), item.Key);
						}
						httpContent = multipartFormDataContent;
					}
					else if (model is string)
					{
						httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(model.ToString())));
						httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
					}
					else
					{
						httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model))));
						httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
					}
					if (heards != null)
					{
						foreach (KeyValuePair<string, string> heard in heards)
						{
							httpContent.Headers.Add(heard.Key ?? "", heard.Value ?? "");
						}
					}
					HttpResponseMessage result = httpClient.PostAsync(new Uri(new Uri(baseAddress), action), httpContent).Result;
					if (!result.IsSuccessStatusCode)
					{
						return new Result
						{
							Code = -1,
							StatusCode = result.StatusCode,
							Msg = result.StatusCode.ToString()
						};
					}
					return Result.SetSuccess(result.Content.ReadAsAsync<object>().Result);
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HttpHelper_PostRequest_Exception_SystemException, ex.ToString());
				return new Result
				{
					Code = -1,
					Msg = ex.Message
				};
			}
		}

		public static ApiResult<string> HttpGetRequest(string baseAddress, string action, string userName = "", string password = "")
		{
			try
			{
				HttpClientHandler handler = new HttpClientHandler
				{
					Credentials = new NetworkCredential(userName, password)
				};
				HttpClient httpClient = new HttpClient(handler)
				{
					BaseAddress = new Uri(baseAddress)
				};
				httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				HttpResponseMessage result = httpClient.GetAsync(action).Result;
				if (!result.IsSuccessStatusCode)
				{
					return new ApiResult<string>
					{
						Code = -1,
						StatusCode = result.StatusCode,
						Msg = result.StatusCode.ToString()
					};
				}
				return new ApiResult<string>
				{
					StatusCode = result.StatusCode,
					Data = result.Content.ReadAsStringAsync().Result
				};
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HttpHelper_GetRequestT_Exception_SystemException, ex.ToString());
				return new ApiResult<string>
				{
					Code = -1,
					Msg = ex.StackTrace
				};
			}
		}

		public static ApiResult<string> HttpPostRequest(string baseAddress, string action, object model, string userName = "", string password = "")
		{
			try
			{
				HttpClientHandler handler = new HttpClientHandler
				{
					Credentials = new NetworkCredential(userName, password)
				};
				HttpClient httpClient = new HttpClient(handler)
				{
					BaseAddress = new Uri(baseAddress)
				};
				httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				HttpContent httpContent;
				if (model == null)
				{
					httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(Convert.ToString("{}"))));
				}
				else if (model is Dictionary<string, string>)
				{
					MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
					foreach (KeyValuePair<string, string> item in (Dictionary<string, string>)model)
					{
						multipartFormDataContent.Add(new StringContent(item.Value), item.Key);
					}
					httpContent = multipartFormDataContent;
				}
				else if (model is string)
				{
					httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(Convert.ToString(model))));
					httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				}
				else
				{
					httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model))));
					httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				}
				httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				HttpResponseMessage result = httpClient.PostAsync(new Uri(new Uri(baseAddress), action), httpContent).Result;
				if (!result.IsSuccessStatusCode)
				{
					return new ApiResult<string>
					{
						Code = -1,
						StatusCode = result.StatusCode,
						Msg = result.StatusCode.ToString()
					};
				}
				return new ApiResult<string>
				{
					StatusCode = result.StatusCode,
					Data = result.Content.ReadAsStringAsync().Result
				};
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HttpHelper_PostRequestT_Exception_SystemException, ex.ToString());
				return new ApiResult<string>
				{
					Code = -1,
					Msg = ex.Message
				};
			}
		}
	}
	public static class IniFileHelper
	{
		private static FileIniDataParser instances;

		public static FileIniDataParser Instances
		{
			get
			{
				if (instances == null)
				{
					instances = new FileIniDataParser();
				}
				return instances;
			}
		}

		public static IniData GetFileData(string filePath)
		{
			try
			{
				return Instances.ReadFile(filePath, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.IniFileHelper_GetFileData_Exception_SystemException, ex.ToString());
				return GetFileData(filePath);
			}
		}

		public static void SaveFileData(string filePath, IniData data)
		{
			try
			{
				Instances.WriteFile(filePath, data, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.IniFileHelper_SaveFileData_Exception_SystemException, ex.ToString());
				SaveFileData(filePath, data);
			}
		}
	}
	public class TcpServer
	{
		public delegate void DataReceivedEventHandler(object sender, byte[] data);

		private static Socket listener;

		private static Socket handler;

		private static BackgroundWorker worker;

		private static CancellationTokenSource token;

		public static bool heart { get; set; }

		public static bool IsOpen { get; set; }

		public static event DataReceivedEventHandler DataReceived;

		public static bool Open()
		{
			if (IsOpen)
			{
				return true;
			}
			IsOpen = true;
			if (listener == null)
			{
				listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				IPAddress address = IPAddress.Parse("127.0.0.1");
				IPEndPoint localEP = new IPEndPoint(address, 8080);
				listener.Bind(localEP);
				listener.Listen(10);
			}
			byte[] array = new byte[256];
			worker = new BackgroundWorker();
			token = new CancellationTokenSource();
			worker.DoWork += delegate
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				int num = 1024;
				while (IsOpen && !token.IsCancellationRequested)
				{
					try
					{
						handler = listener.Accept();
						while (true)
						{
							byte[] array2 = new byte[num];
							int num2 = handler.Receive(array2);
							if (num2 > 0)
							{
								byte[] array3 = new byte[num2];
								Buffer.BlockCopy(array2, 0, array3, 0, num2);
								if (Encoding.UTF8.GetString(array3, 0, array3.Length).Contains("HeartBit"))
								{
									stopwatch.Restart();
									handler.Send(array3);
								}
								else
								{
									OnDataReceived(array3);
								}
							}
							if (stopwatch.ElapsedMilliseconds > 1000)
							{
								break;
							}
							Thread.Sleep(100);
						}
					}
					catch (Exception)
					{
						handler.Close();
					}
				}
			};
			worker.RunWorkerCompleted += delegate
			{
				IsOpen = false;
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Content = "系统TCP服务终止",
					Method = "TcpServer",
					LogType = LogType.SystemWarn
				});
			};
			if (!worker.IsBusy)
			{
				worker.RunWorkerAsync();
			}
			return true;
		}

		public static void Close()
		{
			if (IsOpen)
			{
				token.Cancel();
				IsOpen = false;
			}
		}

		public static bool MessageSend(byte[] data)
		{
			if (!IsOpen)
			{
				return false;
			}
			try
			{
				return handler.Send(data) > 0;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public static void CloseSingle(string name)
		{
			handler.Shutdown(SocketShutdown.Both);
			handler.Close();
		}

		public static void OnDataReceived(byte[] data)
		{
			if (TcpServer.DataReceived != null)
			{
				TcpServer.DataReceived(null, data);
			}
		}
	}
}
namespace SystemServices.Services
{
	public class BatteryChargeService : IBatteryChargeService
	{
		private protected readonly IDbContext ctx;

		protected BackgroundWorker LogAndReportWorker;

		private ConcurrentQueue<ChargeDataReport> DataReports = new ConcurrentQueue<ChargeDataReport>();

		public static Dictionary<string, IChargeExecuteService> ChargeExecuteServices = new Dictionary<string, IChargeExecuteService>();

		public ConcurrentQueue<ChargeInfoLog> ChargeInfoLogs = new ConcurrentQueue<ChargeInfoLog>();

		private string DeviceMappingId = string.Empty;

		protected Timer Trigger { get; set; }

		public BatteryChargeService(IDbContext ctx)
		{
			BatteryChargeService batteryChargeService = this;
			this.ctx = ctx;
			LogAndReportWorker = new BackgroundWorker
			{
				WorkerSupportsCancellation = true
			};
			LogAndReportWorker.RunWorkerCompleted += delegate
			{
				batteryChargeService.Trigger.DisposeAsync();
			};
			LogAndReportWorker.RunWorkerCompleted += delegate
			{
				try
				{
					while (!AppSettings.GlobalToken.IsCancellationRequested)
					{
						if (batteryChargeService.DataReports.TryDequeue(out var result))
						{
							ctx.Insert_SingleAsync(result);
						}
						if (batteryChargeService.ChargeInfoLogs.TryDequeue(out var result2))
						{
							ctx.Insert_SingleAsync(result2);
						}
						Thread.Sleep(1);
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				}
			};
			Trigger = new Timer(delegate
			{
				foreach (KeyValuePair<string, IChargeExecuteService> chargeExecuteService in ChargeExecuteServices)
				{
					if (!(chargeExecuteService.Value.TokenSource?.IsCancellationRequested).GetValueOrDefault(true))
					{
						chargeExecuteService.Value.ExecuteTrigger();
					}
				}
			}, null, 0, 10);
		}

		public virtual Result RegisterChargeChannel(ChargeDeviceMapping mapping)
		{
			DeviceMappingId = mapping.ChargeDevice._DeviceId ?? "";
			if (!ChargeExecuteServices.ContainsKey(DeviceMappingId))
			{
				try
				{
					Type type = Type.GetType("SystemServices.Services." + ConstValue.ChargeSeries + "ChargeExecuteService");
					if (!(Activator.CreateInstance(type, ctx) is IChargeExecuteService chargeExecuteService))
					{
						return Result.SetErr(ErrCode.None, "Register channel failed");
					}
					MountEvent_Default(chargeExecuteService);
					ChargeExecuteServices.Add(DeviceMappingId, chargeExecuteService);
				}
				catch (Exception ex)
				{
					return Result.SetErr(ErrCode.None, ex.Message);
				}
			}
			return ChargeExecuteServices[DeviceMappingId].RegisterChargeChannel(mapping);
		}

		public virtual Result UnregisterChargeChannel()
		{
			try
			{
				foreach (KeyValuePair<string, IChargeExecuteService> chargeExecuteService in ChargeExecuteServices)
				{
					chargeExecuteService.Value.UnregisterChargeChannel();
					UnmountEventAll(chargeExecuteService.Value);
				}
				ChargeExecuteServices.Clear();
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public virtual Result InitProcess(ChargeBeginTest beginTest)
		{
			if (!CheckService(beginTest.DeviceMappingId, out var result, out var chargeExecute))
			{
				return result;
			}
			return chargeExecute.InitProcess(beginTest);
		}

		public virtual Result StartProcess(ChargeBeginTest beginTest)
		{
			if (!CheckService(beginTest.DeviceMappingId, out var result, out var chargeExecute))
			{
				return result;
			}
			result = chargeExecute.StartChargeProcess(waitResult: true, 5000);
			MountEvent(chargeExecute);
			return result;
		}

		public virtual Result StopProcess(ChargeBeginTest beginTest)
		{
			if (!CheckService(beginTest.DeviceMappingId, out var result, out var chargeExecute))
			{
				return result;
			}
			return chargeExecute.StopChargeProcess(waitResult: true, 2000);
		}

		public virtual Result PauseProcess(ChargeBeginTest beginTest)
		{
			if (!CheckService(beginTest.DeviceMappingId, out var result, out var chargeExecute))
			{
				return result;
			}
			return chargeExecute.PauseChargeProcess(waitResult: true, 2000);
		}

		public virtual Result ContinueProcess(ChargeBeginTest beginTest)
		{
			if (!CheckService(beginTest.DeviceMappingId, out var result, out var chargeExecute))
			{
				return result;
			}
			return chargeExecute.ContinueChargeProcess(waitResult: true, 5000);
		}

		public virtual Result JumpStep(ChargeBeginTest beginTest)
		{
			if (int.TryParse(beginTest.CtrlPara, out var result))
			{
				if (!CheckService(beginTest.DeviceMappingId, out var result2, out var chargeExecute))
				{
					return result2;
				}
				return chargeExecute.JumpChargeStep(result, waitResult: true, 3000);
			}
			return Result.SetErr(ErrCode.None, "Control param [" + beginTest.CtrlPara + "] err");
		}

		public virtual Result ResetChargeDevice(ChargeBeginTest beginTest)
		{
			if (!CheckService(beginTest.DeviceMappingId, out var result, out var chargeExecute))
			{
				return result;
			}
			return chargeExecute.ResetChargeDevice(waitResult: true, 2000);
		}

		protected virtual bool CheckService(string name, out Result result, out IChargeExecuteService chargeExecute)
		{
			result = Result.SetSuccess();
			if (!ChargeExecuteServices.TryGetValue(name, out chargeExecute))
			{
				result = Result.SetErr(ErrCode.None, "Channel [" + name + "] not found");
				return false;
			}
			return true;
		}

		protected virtual void MountEvent_Default(IChargeExecuteService chargeExecute)
		{
			chargeExecute.DataReport += Handler_Report;
			chargeExecute.ResultOfExecution += TransmitToView;
			chargeExecute.ExecuteInfo += TransmitToView;
			chargeExecute.ProWarn += TransmitToView;
			chargeExecute.Protect += TransmitToView;
			chargeExecute.Fault += TransmitToView;
			chargeExecute.DisplayVal += TransmitToView;
		}

		protected virtual void MountEvent(IChargeExecuteService chargeExecute)
		{
			chargeExecute.ExecuteInfo += Handler_Log;
			chargeExecute.ProWarn += Handler_ProcessOver;
			chargeExecute.Protect += Handler_ProcessOver;
			chargeExecute.Fault += Handler_ProcessOver;
			chargeExecute.ProCompleted += Handler_ProcessOver;
		}

		protected virtual void UnmountEvent(IChargeExecuteService chargeExecute)
		{
			chargeExecute.ExecuteInfo -= Handler_Log;
			chargeExecute.ProWarn -= Handler_ProcessOver;
			chargeExecute.Protect -= Handler_ProcessOver;
			chargeExecute.Fault -= Handler_ProcessOver;
			chargeExecute.ProCompleted -= Handler_ProcessOver;
		}

		protected virtual void UnmountEventAll(IChargeExecuteService chargeExecute)
		{
			chargeExecute.DataReport -= Handler_Report;
			chargeExecute.ResultOfExecution -= TransmitToView;
			chargeExecute.ExecuteInfo -= TransmitToView;
			chargeExecute.ProWarn -= TransmitToView;
			chargeExecute.Protect -= TransmitToView;
			chargeExecute.Fault -= TransmitToView;
			chargeExecute.DisplayVal -= TransmitToView;
			UnmountEvent(chargeExecute);
		}

		protected virtual void Handler_Report(object sender, List<ChargeDataReport> reports)
		{
			foreach (ChargeDataReport report in reports)
			{
				DataReports.Enqueue(report);
			}
		}

		protected virtual void Handler_Log(object sender, ChargeTransmitDataModel data)
		{
			if (sender is IChargeExecuteService chargeExecuteService && !chargeExecuteService.TokenSource.IsCancellationRequested)
			{
				ChargeInfoLogs.Enqueue(new ChargeInfoLog
				{
					Index_FK = chargeExecuteService.Index_FK,
					Message = data.Msg
				});
			}
		}

		protected virtual void Handler_ProcessOver(object sender, ChargeTransmitDataModel data)
		{
			if (sender is IChargeExecuteService chargeExecuteService && !chargeExecuteService.TokenSource.IsCancellationRequested)
			{
				ChargeInfoLogs.Enqueue(new ChargeInfoLog
				{
					Index_FK = chargeExecuteService.Index_FK,
					Message = data.Msg
				});
				chargeExecuteService.TokenSource.Cancel();
				ctx.Insert_SingleAsync(new DataReport
				{
					Barcode = chargeExecuteService.VariableCache["Barcode"],
					Index_FK = chargeExecuteService.Index_FK,
					ReportType = ReportType.CHARGE,
					Result = chargeExecuteService.ChargeStatus.ToString(),
					StationName = AppSettings.StationName + "_" + chargeExecuteService.MappingName,
					Tester = AppSettings.OnlineUser,
					StartTime = chargeExecuteService.StartTime,
					TotalTime = chargeExecuteService.TotalTime
				});
				UnmountEvent(chargeExecuteService);
			}
		}

		protected virtual void TransmitToView(object sender, ChargeTransmitDataModel info)
		{
			WebSocketClientCollection.Client("Charge").MessageSend(new SocketMessage
			{
				MappingId = (sender as IChargeExecuteService)?.MappingId,
				MessageType = MessageType.CHARGEINFO,
				Msg = JsonConvert.SerializeObject(info)
			});
		}

		public Result SetChargeDeviceMapping(IEnumerable<ChargeDeviceMapping> maps)
		{
			if (!ctx.Delete_Expression((ChargeDeviceMapping x) => true))
			{
				return Result.SetErr(ErrCode.None, "Current mapping setting clearing failed");
			}
			if (!ctx.Insert_Many(maps))
			{
				return Result.SetErr(ErrCode.None, "Failed to update mapping setting");
			}
			return UnregisterChargeChannel();
		}

		public IEnumerable<ChargeDeviceMapping> GetChargeDeviceMappings()
		{
			return ctx.Db<ChargeDeviceMapping>();
		}
	}
	public class BatteryTestService : IBatteryTestService
	{
		private protected readonly IDbContext ctx;

		public static Dictionary<int, string> Log_FK = new Dictionary<int, string>();

		public static Dictionary<int, EolTestInfoLog> EolTestInfoLogs = new Dictionary<int, EolTestInfoLog>();

		public static Dictionary<int, CancellationTokenSource> TokenPool { get; set; } = new Dictionary<int, CancellationTokenSource>();


		public static Dictionary<int, IProExecuteService> ProExecutes { get; set; } = new Dictionary<int, IProExecuteService>();


		public BatteryTestService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual bool CheckBarcode(string barcode)
		{
			return false;
		}

		public virtual Result InitTest(BeginTestModel begin)
		{
			if (AppSettings.EolEmergencyStop)
			{
				return Result.SetErr(ErrCode.BatteryTestService_InitTest_Condition_EmergencyStop, "Emergency Stop");
			}
			if (!ProExecutes.ContainsKey(begin.Channel))
			{
				if (!TokenPool.TryAdd(begin.Channel, new CancellationTokenSource()))
				{
					TokenPool[begin.Channel].Dispose();
					TokenPool[begin.Channel] = new CancellationTokenSource();
				}
				if (!begin.IsExtProcess)
				{
					begin.IsExtProcess = ctx.Query_SingleExpression((SoftwareRunTime m) => m.Key == "IsExtProcess")?.Value == "1";
				}
				IProExecuteService proExecuteService;
				if (begin.IsExtProcess)
				{
					try
					{
						string text = ctx.Query_SingleExpression((SoftwareRunTime m) => m.Key == "BatteryTestService_ExtProcess")?.Value;
						Type type = Type.GetType("SystemServices.ExtServices." + text);
						proExecuteService = Activator.CreateInstance(type, ctx) as IProExecuteService;
						if (proExecuteService == null)
						{
							return Result.SetErr(ErrCode.BatteryTestService_InitTest_Condition_ExtServicesNotFound, $"Extension process [{text}] not found, workflow creation failed.", text);
						}
					}
					catch (Exception ex)
					{
						return Result.SetErr(ErrCode.BatteryTestService_InitTest_Exception_CreateInstance, ex.Message);
					}
				}
				else
				{
					proExecuteService = new ProExecuteTaskService(ctx);
				}
				ProExecutes[begin.Channel] = proExecuteService;
				ProExecutes[begin.Channel].ProCompleted += delegate(object s, Result e)
				{
					try
					{
						if (ProExecutes.ContainsKey(begin.Channel))
						{
							ProExecutes[begin.Channel] = null;
							ProExecutes.Remove(begin.Channel);
						}
						TimeSpan timeSpan = DateTime.Now - EolTestInfoLogs[begin.Channel].TestStartTime;
						EolTestInfoLogs[begin.Channel].TestTotalTime = $"{timeSpan.Hours}:{timeSpan.Minutes}:{timeSpan.Seconds}:{timeSpan.Milliseconds}";
						if (int.TryParse(e.Msg, out var result2))
						{
							switch (result2)
							{
							case 0:
								EolTestInfoLogs[begin.Channel].Messages.Add("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Total result:Pass====");
								break;
							case -1:
								EolTestInfoLogs[begin.Channel].Messages.Add("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Total result:System warn====");
								break;
							case -3:
								EolTestInfoLogs[begin.Channel].Messages.Add("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Total result:Manual stop====");
								break;
							case -4:
								EolTestInfoLogs[begin.Channel].Messages.Add("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Total result:Emergency stop====");
								break;
							default:
								EolTestInfoLogs[begin.Channel].Messages.Add("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Total result:Fail====");
								break;
							}
						}
						else
						{
							EolTestInfoLogs[begin.Channel].Messages.Add($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Total result:{e.Msg}====");
						}
						if (string.IsNullOrWhiteSpace(EolTestInfoLogs[begin.Channel].Barcode) && !string.IsNullOrWhiteSpace(begin.Barcode))
						{
							EolTestInfoLogs[begin.Channel].Barcode = begin.Barcode;
						}
					}
					catch
					{
					}
					ctx.Insert_SingleAsync(EolTestInfoLogs[begin.Channel]);
					TransmitToView(new SocketMessage
					{
						BindChannel = begin.Channel,
						MessageType = MessageType.COMPLETE,
						Msg = e.Msg
					});
				};
				ProExecutes[begin.Channel].ExecuteInfo += delegate(object s, Result e)
				{
					EolTestInfoLogs[begin.Channel].Messages.Add(e.Msg);
					TransmitToView(new SocketMessage
					{
						BindChannel = begin.Channel,
						MessageType = MessageType.INFO,
						Msg = e.Msg
					});
				};
				ProExecutes[begin.Channel].ProWarn += delegate(object s, Result e)
				{
					EolTestInfoLogs[begin.Channel].Messages.Add(e.Msg);
					TransmitToView(new SocketMessage
					{
						BindChannel = begin.Channel,
						MessageType = MessageType.WARN,
						Msg = e.Msg
					});
				};
				ProExecutes[begin.Channel].ProFail += delegate(object s, Result e)
				{
					EolTestInfoLogs[begin.Channel].Messages.Add(e.Msg);
					TransmitToView(new SocketMessage
					{
						BindChannel = begin.Channel,
						MessageType = MessageType.FAIL,
						Msg = e.Msg
					});
				};
				ProExecutes[begin.Channel].DisplayVal += delegate(object s, Result e)
				{
					if (e.Data is KeyValPairBattery { DisplayValType: var displayValType } keyValPairBattery)
					{
						switch (displayValType)
						{
						case DisplayValType.Request:
							EolTestInfoLogs[begin.Channel].Messages.Add($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Reuqest:{keyValPairBattery.Key}({keyValPairBattery.Value})");
							break;
						case DisplayValType.Default:
							EolTestInfoLogs[begin.Channel].Messages.Add($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Receive:{keyValPairBattery.Key}({keyValPairBattery.Value})");
							break;
						}
					}
					TransmitToView(new SocketMessage
					{
						BindChannel = begin.Channel,
						MessageType = MessageType.DISPLAYVAL,
						Msg = JsonConvert.SerializeObject(e.Data)
					});
				};
				ProExecutes[begin.Channel].ProExceptionStop += delegate(object s, Result e)
				{
					EolTestInfoLogs[begin.Channel].Messages.Add(e.Msg);
					TransmitToView(new SocketMessage
					{
						BindChannel = begin.Channel,
						MessageType = MessageType.EXCEPTIONSTOP,
						Msg = e.Msg
					});
				};
				Result result = ProExecutes[begin.Channel].InitTest(begin, TokenPool[begin.Channel]);
				if (!result.IsSuccess)
				{
					return result;
				}
				if (!Log_FK.TryAdd(begin.Channel, Convert.ToString(result.Data)))
				{
					Log_FK[begin.Channel] = Convert.ToString(result.Data);
				}
				if (!EolTestInfoLogs.TryAdd(begin.Channel, new EolTestInfoLog
				{
					Barcode = begin.Barcode,
					Index_FK = Log_FK[begin.Channel]
				}))
				{
					EolTestInfoLogs[begin.Channel] = new EolTestInfoLog
					{
						Barcode = begin.Barcode,
						Index_FK = Log_FK[begin.Channel]
					};
				}
				return result;
			}
			if (!new List<ChanStatusType>
			{
				ChanStatusType.Testing,
				ChanStatusType.Pause
			}.Contains(ProExecutes[begin.Channel].Status))
			{
				ProExecutes[begin.Channel] = null;
				ProExecutes.Remove(begin.Channel);
				TokenPool.Remove(begin.Channel);
				return InitTest(begin);
			}
			if (ProExecutes[begin.Channel].Status == ChanStatusType.Testing)
			{
				return Result.SetErr(ErrCode.BatteryTestService_InitTest_Condition_Testting, $"Channel [{begin.Channel}] is running and cannot be initialized.", begin.Channel);
			}
			if (ProExecutes[begin.Channel].Status == ChanStatusType.Pause)
			{
				return Result.SetErr(ErrCode.BatteryTestService_InitTest_Condition_Pause, $"Channel [{begin.Channel}] is paused, please use the [Continue] command to continue the test.", begin.Channel);
			}
			return Result.SetErr(ErrCode.BatteryTestService_InitTest_Condition_UnexpectedSituations, $"Channel [{begin.Channel}] has an unexpected exception, use the [Reset] command to restore the channel.", begin.Channel);
		}

		private void TransmitToView(SocketMessage message)
		{
			WebSocketClientCollection.Client("Test").MessageSend(message);
		}

		public virtual Result BeginTest(BeginTestModel begin)
		{
			if (TokenPool.ContainsKey(begin.Channel) || ProExecutes.ContainsKey(begin.Channel))
			{
				EolTestInfoLogs[begin.Channel].TestStartTime = DateTime.Now;
				return ProExecutes[begin.Channel].BeginTest();
			}
			return Result.SetErr(ErrCode.BatteryTestService_BeginTest_Condition_InitError, $"Channel [{begin.Channel}] failed to start the test.", begin.Channel);
		}

		public virtual Result ProStop(BeginTestModel begin)
		{
			if (!ProExecutes.ContainsKey(begin.Channel))
			{
				return Result.SetErr(ErrCode.BatteryTestService_ProStop_Condition_NotFound, "ProStop error");
			}
			try
			{
				return ProExecutes[begin.Channel].ProStop();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.BatteryTestService_ProStop_Exception_StopTest, ex.Message);
			}
		}

		public virtual Result ProPause(BeginTestModel begin)
		{
			if (!ProExecutes.ContainsKey(begin.Channel))
			{
				return Result.SetErr(ErrCode.BatteryTestService_ProStop_Condition_NotFound, "ProPause error");
			}
			try
			{
				ProExecutes[begin.Channel].ProPause();
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.BatteryTestService_ProStop_Exception_PauseTest, ex.Message);
			}
		}

		public virtual Result ProContinue(BeginTestModel begin)
		{
			if (!ProExecutes.ContainsKey(begin.Channel))
			{
				return Result.SetErr(ErrCode.BatteryTestService_ProStop_Condition_NotFound, "ProContinue error");
			}
			try
			{
				ProExecutes[begin.Channel].ProContinue();
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.BatteryTestService_ProStop_Exception_ContinueTest, ex.Message);
			}
		}

		public virtual Result ConfirmMessagebox(BeginTestModel begin)
		{
			if (!ProExecutes.ContainsKey(begin.Channel))
			{
				return Result.SetErr(ErrCode.BatteryTestService_ConfirmMessagebox_Condition_NotFound, "ConfirmMessagebox error");
			}
			try
			{
				ProExecutes[begin.Channel].ConfirmMessagebox();
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.BatteryTestService_ConfirmMessagebox_Exception_Confirm, ex.Message);
			}
		}

		public virtual Result UpsertVariableCache(UpsertVariableModel model)
		{
			if (ProExecutes.TryGetValue(model.Channel, out var value))
			{
				value.UpsertVariableCache(model.Variable);
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.None, $"Channel [{model.Channel}] not found or not in testing");
		}

		public Result ChargeComplete(int status, int channel)
		{
			if (!ProExecutes.ContainsKey(channel))
			{
				return Result.SetErr(ErrCode.BatteryTestService_ChargeComplete_Condition_NotFound, "There is no testing available");
			}
			try
			{
				return ProExecutes[channel].ChargeComplete(status);
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.BatteryTestService_ChargeComplete_Exception_Complete, ex.Message);
			}
		}

		public Result ChargeDataReport(int channel, IEnumerable<ApiChargeData> datas)
		{
			if (!ProExecutes.ContainsKey(channel))
			{
				return Result.SetErr(ErrCode.BatteryTestService_ChargeDataReport_Condition_NotFound, "There is no testing available");
			}
			try
			{
				return ProExecutes[channel].ChargeDataReport(datas);
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.BatteryTestService_ChargeDataReport_Exception_Complete, ex.Message);
			}
		}
	}
	public class CanService : ICanService
	{
		private protected readonly IDbContext ctx;

		public CanService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public Result AnalyzeDBC(string filePath)
		{
			try
			{
				string fileName = Path.GetFileName(filePath);
				if (ctx.Db<DBC>().Any((DBC m) => m.Name == fileName))
				{
					return Result.SetErr(ErrCode.CanService_AnalyzeDBC_Condition_FileExist, "File [" + fileName + "] exist", fileName);
				}
				DBC dBC = new DBC
				{
					Name = fileName
				};
				List<string> list = new List<string>();
				using (StreamReader streamReader = new StreamReader(filePath, Encoding.ASCII))
				{
					string item;
					while ((item = streamReader.ReadLine()) != null)
					{
						list.Add(item);
					}
				}
				FrameContent frameContent = null;
				bool flag = false;
				foreach (string item2 in list)
				{
					if (item2.Contains("BO_ ") && item2.IndexOf("BO_ ") == 0)
					{
						frameContent = new FrameContent();
						ErrInfo<bool> frameId = GetFrameId(item2, out var bwid, out var description, out var isext);
						if (frameId.HasErr)
						{
							return frameId.Convert();
						}
						frameId = FindOver8(list, $"BA_ \"FrameFormat\" BO_ {bwid} 3;", $"BA_ \"VFrameFormat\" BO_ {bwid + 2147483648u} 3;");
						if (frameId.HasErr)
						{
							return frameId.Convert();
						}
						flag = frameId.Value;
						if (flag)
						{
							frameContent.FrameId = bwid.ToString("X2").PadLeft(8, '0').Substring(4, 4);
						}
						else
						{
							frameContent.FrameId = "0x" + bwid.ToString("X2").PadLeft(8, '0');
						}
						frameContent.Description = description;
						frameContent.FrameType = ((isext == 0) ? "Standard" : "Extend");
						dBC.FrameContents.Add(frameContent);
					}
					if (item2.Contains("SG_ ") && item2.Contains("@"))
					{
						FrameDetail value = GetFrameDetail(frameContent.FrameId, item2, flag).Value;
						frameContent.FrameDetails.Add(value);
					}
				}
				return ctx.Insert_Single(dBC) ? Result.SetSuccess(null, ErrCode.Success, "Import file [" + fileName + "] success") : Result.SetErr(ErrCode.CanService_AnalyzeDBC_Condition_InsertError, "Insertion [" + fileName + "] failure", fileName);
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.CanService_AnalyzeDBC_Exception_Analyze, ex.Message);
			}
		}

		private ErrInfo<bool> GetFrameId(string Line, out long bwid, out string description, out int isext)
		{
			bwid = 0L;
			description = string.Empty;
			isext = 0;
			try
			{
				isext = 0;
				Line = Line.Trim();
				int num = Line.IndexOf(" ");
				Line = Line.Substring(num + 1, Line.Length - num - 1);
				num = Line.IndexOf(" ");
				string value = Line.Substring(0, num);
				bwid = Convert.ToInt64(value);
				if (bwid > 2147483648u)
				{
					bwid -= 2147483648L;
					isext = 1;
				}
				Line = Line.Substring(num + 1, Line.Length - num - 1);
				num = Line.IndexOf(" ");
				description = Line.Substring(0, num - 1);
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.CanService_AnalyzeDBC_Exception_GetFrameId, ex.ToString());
				return ErrInfo<bool>.SetErr(ErrCode.CanService_AnalyzeDBC_Exception_GetFrameId, ex.StackTrace);
			}
		}

		private ErrInfo<bool> FindOver8(List<string> txtList, string compareStr1, string compareStr2)
		{
			bool data = false;
			try
			{
				for (int i = 0; i < txtList.Count; i++)
				{
					if (txtList[i].Equals(compareStr1, StringComparison.OrdinalIgnoreCase) || txtList[i].Equals(compareStr2, StringComparison.OrdinalIgnoreCase))
					{
						data = true;
						break;
					}
				}
				return ErrInfo<bool>.SetSuccess(data);
			}
			catch (Exception ex)
			{
				return ErrInfo<bool>.SetErr(ErrCode.CanService_AnalyzeDBC_Exception_FindOver8, ex.ToString());
			}
		}

		private ErrInfo<FrameDetail> GetFrameDetail(string bwid, string line, bool Ismuli)
		{
			try
			{
				FrameDetail frameDetail = new FrameDetail();
				line = line.Replace("SG_", "").Trim();
				int length = line.IndexOf(" ");
				int num = 0;
				if (Regex.IsMatch(line, "\\w+\\s+\\w+\\s*:"))
				{
					num = 1;
				}
				string[] array = Regex.Split(Regex.Replace(line, "[\\(\\)\\[\\]\\|\"@,:]", " "), "\\s+");
				string multiplex = ((num == 0) ? "Signal" : ((array[num][0] != 'M') ? ("Multiplexor=" + Convert.ToUInt32(array[num].Substring(1))) : "Multiplexor"));
				if (array[3].Contains('-'))
				{
					frameDetail.Signed = true;
				}
				else
				{
					frameDetail.Signed = false;
				}
				frameDetail.Multiplex = multiplex;
				frameDetail.Name = line.Substring(0, length);
				length = line.IndexOf(":");
				line = line.Substring(length, line.Length - length);
				line = line.Replace(":", "");
				line = line.Replace(" ", "");
				length = line.IndexOf('|');
				if (!int.TryParse(line.Substring(0, length), out var result))
				{
					result = 0;
				}
				line = line.Substring(length + 1, line.Length - length - 1);
				length = line.IndexOf('@');
				int num3 = (frameDetail.BitLen = Convert.ToInt32(line.Substring(0, length)));
				num3 = result + num3;
				length = line.IndexOf('@');
				string text = line.Substring(length + 1, 1);
				if (text == "1")
				{
					frameDetail.OrderBy = OrderBy_Can.LSB;
				}
				else
				{
					frameDetail.OrderBy = OrderBy_Can.MSB;
				}
				if (frameDetail.OrderBy == OrderBy_Can.MSB)
				{
					int num4 = result / 8;
					if (result - frameDetail.BitLen + 1 >= num4 * 8)
					{
						frameDetail.StartBit = result - frameDetail.BitLen + 1;
					}
					else
					{
						num3 = result - num4 * 8 + 1;
						if (num3 + 8 >= frameDetail.BitLen)
						{
							frameDetail.StartBit = (num4 + 2) * 8 - (frameDetail.BitLen - num3);
						}
						else if (num3 + 16 >= frameDetail.BitLen)
						{
							frameDetail.StartBit = (num4 + 3) * 8 - (frameDetail.BitLen - num3 - 8);
						}
						else if (num3 + 24 >= frameDetail.BitLen)
						{
							frameDetail.StartBit = (num4 + 4) * 8 - (frameDetail.BitLen - num3 - 8 - 8);
						}
						else if (num3 + 32 >= frameDetail.BitLen)
						{
							frameDetail.StartBit = (num4 + 5) * 8 - (frameDetail.BitLen - num3 - 8 - 8 - 8);
						}
						else
						{
							frameDetail.StartBit = (num4 + 6) * 8 - (frameDetail.BitLen - num3 - 8 - 8 - 8 - 8);
						}
					}
				}
				else if (Ismuli)
				{
					frameDetail.StartBit = result / 8;
					frameDetail.BitLen /= 8;
				}
				else
				{
					frameDetail.StartBit = result;
				}
				length = line.IndexOf("(");
				line = line.Substring(length, line.Length - length).Trim();
				line = line.Replace("(", "");
				length = line.IndexOf(',');
				if (double.TryParse(line.Substring(0, length), out var result2))
				{
					frameDetail.Factor = result2;
				}
				line = line.Substring(length + 1, line.Length - length - 1);
				if (double.TryParse(line[..line.IndexOf(')')], out var result3))
				{
					frameDetail.Offset = result3;
				}
				length = line.IndexOf('"');
				line = line.Substring(length + 1, line.Length - length - 1);
				frameDetail.Unit = line[..line.IndexOf('"')];
				return ErrInfo<FrameDetail>.SetSuccess(frameDetail);
			}
			catch (Exception ex)
			{
				return ErrInfo<FrameDetail>.SetErr(ErrCode.CanService_AnalyzeDBC_Exception_GetFrameDetail, ex.ToString());
			}
		}

		public ErrInfo<bool> MonitorCan(string devId, string dbcId)
		{
			try
			{
				IDevice device = DeviceManage.Instances.GetDevice(devId);
				if (device == null)
				{
					return ErrInfo<bool>.SetErr(ErrCode.CanService_MonitorCan_Condition_DeviceNotFound, "Device [" + DeviceManage.Instances.MapDeviceName(devId) + "] not found");
				}
				string name = device.GetType().Name;
				string text = name;
				if (text == "ZLGCanComm")
				{
					ZLGCanComm dev = device as ZLGCanComm;
					Thread thread = new Thread((ThreadStart)delegate
					{
						DBC dBC = ctx.Query_SingleExpression((DBC m) => ((object)m._id).ToString() == dbcId);
						ConcurrentQueue<FrameView> frames = new ConcurrentQueue<FrameView>();
						dev.OnCanFrameReceived += delegate(ZCAN_Receive_Data e)
						{
							frames.Enqueue(dev.BuilderFrame(e));
						};
						dev.OnCanFDFrameReceived += delegate(ZCAN_ReceiveFD_Data e)
						{
							frames.Enqueue(dev.BuilderFrame(e));
						};
						try
						{
							IntPtr value;
							while (GlobalCanDevice.Device_Handle_s.TryGetValue(dev.device_index_, out value))
							{
								if (frames.TryDequeue(out var result))
								{
									try
									{
										WebSocketClientCollection.Client("CanFrame").MessageSend(new SocketMessage
										{
											MessageType = MessageType.CANFRAME,
											Msg = $"{result.FrameId}|{JsonConvert.SerializeObject(AnalyzeMethod.AnalyzeCanFrame(result, dBC))}"
										});
									}
									catch
									{
									}
								}
							}
						}
						catch (Exception ex2)
						{
							ErrInfo<bool>.SetErr(ErrCode.CanService_MonitorCan_Exception_StopMonitor, ex2.ToString());
						}
					});
					thread.Start();
				}
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			catch (Exception ex)
			{
				return ErrInfo<bool>.SetErr(ErrCode.CanService_MonitorCan_Exception_StartMonitor, ex.ToString());
			}
		}

		public ErrInfo<bool> UnMonitorCan(string devId)
		{
			return DeviceManage.Instances.DisposeDevice(devId) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.CanService_UnMonitorCan_Condition_CloseErr);
		}

		public DBC QuerySingleDBC(string fileName)
		{
			return ctx.Query_SingleExpression((DBC m) => m.Name == fileName);
		}

		public DBC QuerySingleDBCById(string id)
		{
			return ctx.Query_SingleExpression((DBC m) => ((object)m._id).ToString() == id);
		}

		public IEnumerable<DBC> GetAllDBC()
		{
			return ctx.Db<DBC>();
		}

		public bool DeleteSingleDBC(string id)
		{
			return ctx.Delete_Single<DBC>(id);
		}

		public bool ClearDBC()
		{
			return ctx.Delete_Expression((DBC m) => true);
		}

		public bool SetSingleDBC(DBC dBC)
		{
			return ctx.SetEntity_Single(dBC);
		}

		public bool SetAllDBC(IEnumerable<DBC> list)
		{
			return ctx.SetEntity_Many(list);
		}

		public IEnumerable<string> GetDBCVariable(IEnumerable<string> ids)
		{
			IEnumerable<DBC> source = ctx.Query_Expression((DBC m) => ids.Contains<string>(((object)m._id).ToString()));
			if (source.Any())
			{
				return (from m in source.SelectMany((DBC m) => m.FrameContents).SelectMany((FrameContent m) => m.FrameDetails)
					where m.Checked
					select m.Name).ToList();
			}
			return new List<string>();
		}

		public byte[] DiagnosticSessionControl(Command command)
		{
			throw new NotImplementedException();
		}

		public byte[] ECUReset(Command command)
		{
			throw new NotImplementedException();
		}

		public byte[] SecurityAccess(Command command)
		{
			throw new NotImplementedException();
		}

		public byte[] WriteDataByIdentifier(Command command)
		{
			throw new NotImplementedException();
		}

		public byte[] ReadMemoryByAddress(Command command)
		{
			throw new NotImplementedException();
		}

		public byte[] RoutioneControl(Command command)
		{
			throw new NotImplementedException();
		}

		public byte[] ClearDiagnosticInfomation(Command command)
		{
			throw new NotImplementedException();
		}

		public byte[] ReadDTCInfomation(Command command)
		{
			throw new NotImplementedException();
		}

		public byte[] InputOutputControlByIdentifier(Command command)
		{
			throw new NotImplementedException();
		}
	}
	public class ChannelService : IChannelService
	{
		private protected readonly IDbContext ctx;

		public ChannelService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual ChannelStateInfo GetChannelState(ChannelQuery query)
		{
			return ctx.Query_SingleExpression((ChannelStateInfo m) => m.ChannelIndex == query.ChannelIndex && m.StationName == query.StationName);
		}

		public virtual IEnumerable<ChannelStateInfo> GetChannels()
		{
			return ctx.Db<ChannelStateInfo>();
		}

		public virtual ChannelStateInfo RegChannel(ChannelQuery query)
		{
			ChannelStateInfo channelStateInfo = GetChannelState(query);
			if (channelStateInfo == null)
			{
				channelStateInfo = new ChannelStateInfo
				{
					StationName = query.StationName,
					ChannelIndex = query.ChannelIndex,
					StationRunState = StationState.StandBy,
					StationAbnormalState = StationState.Normal
				};
				ctx.Insert_Single(channelStateInfo);
			}
			return channelStateInfo;
		}

		public virtual ErrInfo<bool> DeleteChannel(ChannelQuery query)
		{
			return ctx.Delete_Expression((ChannelStateInfo m) => m.StationName == query.StationName && m.ChannelIndex == query.ChannelIndex) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.ChannelService_DeleteChannel_Condition_Fail, "Delete channel fail");
		}

		public virtual ErrInfo<bool> DeleteAllChannel()
		{
			return ctx.Delete_Expression((ChannelStateInfo m) => true) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.ChannelService_DeleteAllChannel_Condition_Fail, "Delete all channel fail");
		}

		public virtual ChannelStateInfo Init(ChannelQuery query)
		{
			ChannelStateInfo channelState = GetChannelState(query);
			if (channelState == null)
			{
				return null;
			}
			channelState.Barcode = string.Empty;
			channelState.SchemeName = string.Empty;
			channelState.StationRunState = StationState.StandBy;
			channelState.StationAbnormalState = StationState.Normal;
			ctx.SetEntity_Single(channelState);
			return channelState;
		}

		public virtual ErrInfo<bool> InitAllChannel()
		{
			List<ChannelStateInfo> list = ctx.Query_Expression((ChannelStateInfo m) => true);
			foreach (ChannelStateInfo item in list)
			{
				item.Barcode = string.Empty;
				item.SchemeName = string.Empty;
				item.StationRunState = StationState.StandBy;
				item.StationAbnormalState = StationState.Normal;
			}
			return ctx.SetEntity_Many(list) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.ChannelService_InitAllChannel_Condition_Fail, "Init all channel fail");
		}

		public virtual ErrInfo<bool> SetChannelTestFlag(ChannelQuery query, bool isTesting)
		{
			ChannelStateInfo channelStateInfo = ctx.Query_SingleExpression((ChannelStateInfo m) => m.StationName == query.StationName && m.ChannelIndex == query.ChannelIndex);
			if (channelStateInfo != null)
			{
				channelStateInfo.StationRunState = (isTesting ? StationState.Testing : channelStateInfo.StationRunState);
				return ctx.SetEntity_Single(channelStateInfo) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.ChannelService_SetChannelTestFlag_Condition_Fail, $"Set channel[{query.ChannelIndex}] test flag fail");
			}
			return ErrInfo<bool>.SetErr(ErrCode.ChannelService_SetChannelTestFlag_Condition_NotFound, $"Channel[{query.ChannelIndex}] not found");
		}

		public virtual ErrInfo<bool> SetChannelPause(ChannelQuery query, bool isPause)
		{
			ChannelStateInfo channelStateInfo = ctx.Query_SingleExpression((ChannelStateInfo m) => m.StationName == query.StationName && m.ChannelIndex == query.ChannelIndex);
			if (channelStateInfo != null)
			{
				channelStateInfo.StationRunState = (isPause ? StationState.Pause : channelStateInfo.StationRunState);
				return ctx.SetEntity_Single(channelStateInfo) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.ChannelService_SetChannelPause_Condition_Fail, $"Set channel[{query.ChannelIndex}] pause flag fail");
			}
			return ErrInfo<bool>.SetErr(ErrCode.ChannelService_SetChannelPause_Condition_NotFound, $"Channel[{query.ChannelIndex}] not found");
		}

		public virtual ErrInfo<bool> SetChannelEmergencyStop(ChannelQuery query, bool isEmergencyStop)
		{
			ChannelStateInfo channelStateInfo = ctx.Query_SingleExpression((ChannelStateInfo m) => m.StationName == query.StationName && m.ChannelIndex == query.ChannelIndex);
			if (channelStateInfo != null)
			{
				channelStateInfo.StationAbnormalState = (isEmergencyStop ? StationState.EmergencyStop : channelStateInfo.StationAbnormalState);
				return ctx.SetEntity_Single(channelStateInfo) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.ChannelService_SetChannelEmergencyStop_Condition_Fail, $"Set channel[{query.ChannelIndex}] emergency stop flag fail");
			}
			return ErrInfo<bool>.SetErr(ErrCode.ChannelService_SetChannelEmergencyStop_Condition_NotFound, $"Channel[{query.ChannelIndex}] not found");
		}

		public virtual ErrInfo<bool> SetChannelManualStop(ChannelQuery query, bool isManualStop)
		{
			ChannelStateInfo channelStateInfo = ctx.Query_SingleExpression((ChannelStateInfo m) => m.StationName == query.StationName && m.ChannelIndex == query.ChannelIndex);
			if (channelStateInfo != null)
			{
				channelStateInfo.StationAbnormalState = (isManualStop ? StationState.ManualStop : channelStateInfo.StationAbnormalState);
				return ctx.SetEntity_Single(channelStateInfo) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.ChannelService_SetChannelManualStop_Condition_Fail, $"Set channel[{query.ChannelIndex}] emergency stop flag fail");
			}
			return ErrInfo<bool>.SetErr(ErrCode.ChannelService_SetChannelManualStop_Condition_NotFound, $"Channel[{query.ChannelIndex}] not found");
		}

		public virtual ErrInfo<bool> LoadScheme(ChannelQuery query, string schemeName)
		{
			ChannelStateInfo channelStateInfo = ctx.Query_SingleExpression((ChannelStateInfo m) => m.StationName == query.StationName && m.ChannelIndex == query.ChannelIndex);
			if (channelStateInfo != null)
			{
				channelStateInfo.SchemeName = schemeName;
				return ctx.SetEntity_Single(channelStateInfo) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.ChannelService_LoadScheme_Condition_Fail, $"channel[{query.ChannelIndex}] load test sequence fail");
			}
			return ErrInfo<bool>.SetErr(ErrCode.ChannelService_LoadScheme_Condition_NotFound, $"Channel[{query.ChannelIndex}] not found");
		}

		public virtual ErrInfo<bool> LoadBarcode(ChannelQuery query, string barcode)
		{
			ChannelStateInfo channelStateInfo = ctx.Query_SingleExpression((ChannelStateInfo m) => m.StationName == query.StationName && m.ChannelIndex == query.ChannelIndex);
			if (channelStateInfo != null)
			{
				channelStateInfo.Barcode = barcode;
				return ctx.SetEntity_Single(channelStateInfo) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.ChannelService_LoadBarcode_Condition_Fail, $"channel[{query.ChannelIndex}] load barcode fail");
			}
			return ErrInfo<bool>.SetErr(ErrCode.ChannelService_LoadBarcode_Condition_NotFound, $"Channel[{query.ChannelIndex}] not found");
		}
	}
	public class DashBoardService : IDashBoardService
	{
		private readonly IDbContext ctx;

		public DashBoardService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public Result GetDiskInfo()
		{
			string hardDiskName = AppDomain.CurrentDomain.BaseDirectory.Substring(0, 1) + ":\\";
			DriveInfo[] drives = DriveInfo.GetDrives();
			DriveInfo driveInfo = drives.ToList().FirstOrDefault((DriveInfo m) => m.Name == hardDiskName);
			if (driveInfo == null)
			{
				return Result.SetErr(ErrCode.DashBoardService_GetDiskInfo_Condition_Fail, "Disk info not found");
			}
			return Result.SetSuccess(new DiskInfo
			{
				TotalSize = driveInfo.TotalSize / 1048576,
				TotalFreeSpace = driveInfo.TotalFreeSpace / 1048576
			});
		}

		public Result GetCurrentDevicesStatus()
		{
			return Result.SetSuccess(DeviceManage.Instances.GetCurrentDevicesStatus());
		}

		public Result DeviceConnect(string devName)
		{
			if (DeviceManage.Instances.TryCreateDevice(devName, out var _))
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.DashBoardService_DeviceConnect_Condition_Fail, "Try connect device[" + devName + "] err", devName);
		}

		public Result DeviceDisconnect(string devName)
		{
			DeviceManage.Instances.DisposeDevice(devName);
			return Result.SetSuccess();
		}
	}
	public class DataReportService : IDataReportService
	{
		private protected readonly IDbContext ctx;

		public DataReportService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual IEnumerable<EolDataReport> GetEolDataList()
		{
			return ctx.Query_Expression((EolDataReport m) => m.Deleted == false);
		}

		public virtual DataQueryCondition<EolDataReport> GetEolDataWithCondition(DataQueryCondition<EolDataReport> condition)
		{
			Expression<Func<EolDataReport, bool>> expression = (EolDataReport m) => true;
			if (!string.IsNullOrWhiteSpace(condition.Barcode))
			{
				expression = expression.And((EolDataReport m) => m.Barcode.Contains(condition.Barcode));
			}
			if (condition.StartTime.HasValue)
			{
				expression = expression.And((EolDataReport m) => m.StartTime >= condition.StartTime);
			}
			if (condition.EndTime.HasValue)
			{
				expression = expression.And((EolDataReport m) => m.StartTime <= condition.EndTime);
			}
			if (!string.IsNullOrWhiteSpace(condition.TestResult))
			{
				expression = expression.And((EolDataReport m) => m.Result == condition.TestResult);
			}
			if (!string.IsNullOrWhiteSpace(condition.Tester))
			{
				expression = expression.And((EolDataReport m) => m.Tester == condition.Tester);
			}
			Task task = Task.Run(delegate
			{
				condition.TestResultSource = ctx.GroupByFieId((EolDataReport m) => true, (EolDataReport n) => n.Result).ToList();
				condition.TesterSource = ctx.GroupByFieId((EolDataReport m) => true, (EolDataReport n) => n.Tester).ToList();
			});
			condition.Data = new ObservableCollection<EolDataReport>(ctx.Query_PagePartition(expression, condition.PageInfo, (EolDataReport x) => x));
			Task.WaitAll(task);
			return condition;
		}

		public virtual ErrInfo<bool> DeleteEolData(IEnumerable<string> ids)
		{
			IEnumerable<EolDataReport> enumerable = QueryEolDataReportsById(ids);
			foreach (EolDataReport item in enumerable)
			{
				item.Deleted = true;
			}
			return ctx.SetEntity_Many(enumerable) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.DataReportService_DeleteEolData_Condition_InconsistentQuantity, "The actual number of deletions does not match the number that needs to be deleted");
		}

		public virtual ErrInfo<IEnumerable<EolDataReport>> RecoverEolData(IEnumerable<string> ids)
		{
			IEnumerable<EolDataReport> enumerable = QueryEolDataReportsById(ids);
			foreach (EolDataReport item in enumerable)
			{
				item.Deleted = false;
			}
			if (ctx.SetEntity_Many(enumerable))
			{
				enumerable = from m in QueryEolDataReportsById(ids)
					where m.Deleted = false
					select m;
				return ErrInfo<IEnumerable<EolDataReport>>.SetErr(ErrCode.DataReportService_RecoverEolData_Condition_InconsistentQuantity, enumerable, "The actual recovery quantity does not match the quantity that needs to be restored");
			}
			return ErrInfo<IEnumerable<EolDataReport>>.SetSuccess(enumerable);
		}

		public virtual IEnumerable<EolDataReport> QueryEolDataReportsById(IEnumerable<string> ids)
		{
			return ctx.Query_Expression((EolDataReport m) => ids.Contains<string>(((object)m._id).ToString()));
		}

		public virtual EolTestInfoLog QueryEolTestInfoLog(string fk)
		{
			return ctx.Query_SingleExpression((EolTestInfoLog m) => m.Index_FK == fk);
		}

		public virtual Result GetReport(string id)
		{
			try
			{
				return (Result)(typeof(CreateReport).GetMethod(id, BindingFlags.Static | BindingFlags.Public)?.Invoke(null, new object[1] { ctx }));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.DataReportService_GetReport_Exception_SystemErr, ex.ToString());
			}
		}

		public Result ExistCanFrame(string fk)
		{
			return Result.SetSuccess(ctx.Query_SingleExpression((EolDataReport x) => x.Index_FK == fk)?.HasCanLog ?? false);
		}

		public Result QueryCanFrame(string fk)
		{
			return Result.SetSuccess(AppDomain.CurrentDomain.BaseDirectory + "Cache\\CAN\\" + fk + ".ca");
		}

		public Result ExportCanFrame(ExportCanRequest request)
		{
			EolDataReport report = ctx.Query_SingleExpression((EolDataReport x) => x.Index_FK == request.FK);
			if (report == null || !report.HasCanLog)
			{
				return Result.SetErr(ErrCode.None, "Can frame is null");
			}
			Task[] array = new Task[report.Index_CAN.Count];
			int i = 0;
			foreach (string item in report.Index_CAN)
			{
				IEnumerable<FrameCache> frames = ctx.Extend().Db<FrameCache>(item);
				Task task = Task.Run(delegate
				{
					frames.SaveCanLogAsc($"{request.Path}\\{report.Barcode}_{report.StartTime.ToString("yyyy-MM-dd HHmmss")}_{report.Index_CAN[i]}.asc");
				});
				array[i] = task;
				int num = i;
				i = num + 1;
			}
			Task.WaitAll(array);
			return Result.SetSuccess(true);
		}

		public virtual IEnumerable<CoordinateModel> GetCoordinates()
		{
			return ctx.Db<CoordinateModel>();
		}

		public virtual bool SetCoordinate(CoordinateModel coord)
		{
			return ctx.SetEntity_Single(coord, isUpsert: true);
		}

		public virtual bool DeleteCoordinate(string id)
		{
			return ctx.Delete_Single<CoordinateModel>(id);
		}

		public virtual DataQueryCondition<ChargeDataReport> QueryChargeReport(DataQueryCondition<ChargeDataReport> condition)
		{
			Expression<Func<ChargeDataReport, bool>> expression = (ChargeDataReport m) => true;
			if (!string.IsNullOrWhiteSpace(condition.Barcode))
			{
				expression = expression.And((ChargeDataReport m) => m.Barcode == condition.Barcode);
			}
			if (condition.StartTime.HasValue)
			{
				expression = expression.And((ChargeDataReport m) => m.StartTime >= condition.StartTime);
			}
			if (condition.EndTime.HasValue)
			{
				expression = expression.And((ChargeDataReport m) => m.StartTime <= condition.EndTime);
			}
			if (!string.IsNullOrWhiteSpace(condition.TestResult))
			{
				expression = expression.And((ChargeDataReport m) => m.Status == int.Parse(condition.TestResult));
			}
			Task task = Task.Run(delegate
			{
				condition.TestResultSource = (from x in ctx.GroupByFieId((ChargeDataReport x) => true, (ChargeDataReport y) => y.Status)
					select x.ToString()).ToList();
			});
			condition.Data = new ObservableCollection<ChargeDataReport>(ctx.Query_PagePartition(expression, condition.PageInfo, (ChargeDataReport x) => x));
			Task.WaitAll(task);
			return condition;
		}

		public virtual List<ChargeStepDetailDataReport> QueryChargeReportDetail(string fk)
		{
			return ctx.Extend().Db<ChargeStepDetailDataReport>(fk).ToList();
		}
	}
	public class CreateReport
	{
		public static Result StatisticsOnTheNumberOfPersonnelTests(IDbContext ctx)
		{
			IOrderedEnumerable<IGrouping<int, EolDataReport>> orderedEnumerable = from _report in ctx.Db<EolDataReport>()
				where _report.Time.ToString("yyyy") == DateTime.Now.ToString("yyyy")
				group _report by Convert.ToInt32(_report.Time.ToString("MM")) into newReport
				orderby newReport.Key
				select newReport;
			Dictionary<string, Dictionary<int, int>> dictionary = new Dictionary<string, Dictionary<int, int>>();
			dictionary.Add("PASS", new Dictionary<int, int>());
			dictionary.Add("FAIL", new Dictionary<int, int>());
			dictionary.Add("Total", new Dictionary<int, int>());
			foreach (IGrouping<int, EolDataReport> item in orderedEnumerable)
			{
				dictionary["PASS"].Add(item.Key, item.ToList().Count((EolDataReport m) => m.Result == "PASS"));
				dictionary["FAIL"].Add(item.Key, item.ToList().Count((EolDataReport m) => m.Result != "PASS"));
				dictionary["Total"].Add(item.Key, item.ToList().Count());
			}
			return Result.SetSuccess(dictionary);
		}

		public static Result StatisticsOnTheProportionOfSuccessAndFailure(IDbContext ctx)
		{
			int num = (int)ctx.Query_CountExpression((EolDataReport m) => m.Result == "PASS");
			int num2 = (int)ctx.Query_CountExpression((EolDataReport m) => m.Result != "PASS");
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			dictionary.Add("PASS", (int)ctx.Query_CountExpression((EolDataReport m) => m.Result == "PASS"));
			dictionary.Add("FAIL", (int)ctx.Query_CountExpression((EolDataReport m) => m.Result != "PASS"));
			Dictionary<string, int> data = dictionary;
			return Result.SetSuccess(data);
		}
	}
	public class DataUploadService : IDataUploadService
	{
		private protected readonly IDbContext ctx;

		public DataUploadService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public FailedUploadDataQuery GetFailedUploadDatas(FailedUploadDataQuery dataQuery)
		{
			dataQuery.Data = new ObservableCollection<FailedUploadData>(ctx.Query_PagePartition((FailedUploadData m) => true, dataQuery.PageInfo, (FailedUploadData x) => x));
			dataQuery.Data.OrderByDescending((FailedUploadData m) => m.CreateTime);
			return dataQuery;
		}

		public Result PostFailedUploadData(FailedUploadData uploadData)
		{
			try
			{
				string setValue = ctx.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == "UploadAddress").SetValue;
				Uri uri = new Uri(setValue);
				if (uri == null)
				{
					return Result.SetErr(ErrCode.DataUploadService_PostFailedUploadData_Condition_UrlIsNull, "Uri is null");
				}
				string baseAddress = ((!uri.IsDefaultPort) ? $"{uri.Scheme}://{uri.Host}:{uri.Port}" : (uri.Scheme + "://" + uri.Host));
				string pathAndQuery = uri.PathAndQuery;
				Result result = HttpHelper.PostRequest(baseAddress, pathAndQuery, uploadData.JsonData);
				JObject jObject = (JObject)result.Data;
				if (result.IsSuccess && !string.IsNullOrWhiteSpace(uploadData.ConditionKey) && jObject[uploadData.ConditionKey]?.ToString() == uploadData.ConditionValue)
				{
					ctx.Delete_Expression((FailedUploadData m) => m._id == uploadData._id);
					result.Code = -1;
				}
				result.Data = result.Data.ToString();
				return result;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DataUploadService_PostFailedUploadData_Exception_PostFailedUploadData, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					OperateType = OperateType.Execute,
					LogType = LogType.SystemError,
					Content = ex.ToString(),
					Method = "PostFailedUploadData"
				});
				return Result.SetErr(ErrCode.DataUploadService_PostFailedUploadData_Exception_PostFailedUploadData, ex.Message);
			}
		}

		public ErrInfo<bool> DelSingleFailedUploadData(string id)
		{
			try
			{
				return ctx.Delete_Single<FailedUploadData>(id) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.DataUploadService_DelSingleFailedUploadData_Condition_DeleteFail, "Failed to delete uploaded data");
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					OperateType = OperateType.Del,
					LogType = LogType.SystemError,
					Content = ex.ToString(),
					Method = "DelSingleFailedUploadData"
				});
				return ErrInfo<bool>.SetErr(ErrCode.DataUploadService_DelSingleFailedUploadData_Exception_PostFailedUploadData, ex.ToString());
			}
		}

		public string ocv_multibarcodes(EolDataReport report)
		{
			OCV_Multi oCV_Multi = new OCV_Multi();
			List<string> list = report.Barcode.Split(',').ToList();
			List<EolData> list2 = report.EolStepDatas.SelectMany((EolStepData m) => m.EolDatas).ToList();
			int i;
			for (i = 0; i < list.Count; i++)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add($"Cell_code{i + 1}", list[i]);
				dictionary.Add("Voltage", list2.Find((EolData m) => m.UploadName == $"Voltage-{i + 1}"));
				dictionary.Add("Resistance", list2.Find((EolData m) => m.UploadName == $"Resistance-{i + 1}"));
				dictionary.Add("Shell_voltage", list2.Find((EolData m) => m.UploadName == $"Shell_voltage-{i + 1}"));
				oCV_Multi.Data.Add(dictionary);
			}
			return JsonConvert.SerializeObject(oCV_Multi);
		}

		public string enervenuepack(EolDataReport report)
		{
			StringBuilder jsStr = new StringBuilder("{");
			report.EolStepDatas.SelectMany((EolStepData x) => x.EolDatas).ToList().ForEach(delegate(EolData data)
			{
				if (data.IsUpload)
				{
					if (double.TryParse(data.VarValue, out var _) && data.UploadName.ToLower() != "barcode" && data.UploadName.ToLower() != "racksn" && data.UploadName.ToLower() != "packsn")
					{
						StringBuilder stringBuilder = jsStr;
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder);
						handler.AppendLiteral("\"");
						handler.AppendFormatted(data.UploadName);
						handler.AppendLiteral("\":");
						handler.AppendFormatted(data.VarValue);
						handler.AppendLiteral(",");
						stringBuilder2.Append(ref handler);
					}
					else
					{
						StringBuilder stringBuilder = jsStr;
						StringBuilder stringBuilder3 = stringBuilder;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 2, stringBuilder);
						handler.AppendLiteral("\"");
						handler.AppendFormatted(data.UploadName);
						handler.AppendLiteral("\":\"");
						handler.AppendFormatted(data.VarValue);
						handler.AppendLiteral("\",");
						stringBuilder3.Append(ref handler);
					}
				}
			});
			return jsStr.ToString().TrimEnd(',') + "}";
		}

		public string enervenuerack(EolDataReport report)
		{
			StringBuilder jsStr = new StringBuilder("{");
			report.EolStepDatas.SelectMany((EolStepData x) => x.EolDatas).ToList().ForEach(delegate(EolData data)
			{
				if (data.IsUpload)
				{
					if (double.TryParse(data.VarValue, out var _) && data.UploadName.ToLower() != "barcode" && data.UploadName.ToLower() != "racksn" && data.UploadName.ToLower() != "packsn")
					{
						StringBuilder stringBuilder = jsStr;
						StringBuilder stringBuilder2 = stringBuilder;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder);
						handler.AppendLiteral("\"");
						handler.AppendFormatted(data.UploadName);
						handler.AppendLiteral("\":");
						handler.AppendFormatted(data.VarValue);
						handler.AppendLiteral(",");
						stringBuilder2.Append(ref handler);
					}
					else
					{
						StringBuilder stringBuilder = jsStr;
						StringBuilder stringBuilder3 = stringBuilder;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 2, stringBuilder);
						handler.AppendLiteral("\"");
						handler.AppendFormatted(data.UploadName);
						handler.AppendLiteral("\":\"");
						handler.AppendFormatted(data.VarValue);
						handler.AppendLiteral("\",");
						stringBuilder3.Append(ref handler);
					}
				}
			});
			return jsStr.ToString().TrimEnd(',') + "}";
		}
	}
	public class DebugService : IDebugService
	{
		private protected readonly IDbContext ctx;

		public DebugService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public Result SingleStepDebug(Instruction debug)
		{
			return debug.DoMethod_SimpleSend_Instruction(isDebug: true);
		}

		public Result PingIPAdress(string testIP)
		{
			Ping ping = new Ping();
			try
			{
				PingReply pingReply = ping.Send(testIP);
				if (pingReply.Status == IPStatus.Success)
				{
					return Result.SetSuccess(null, ErrCode.Success, pingReply.Status.ToString() + "\nRound trip time:" + pingReply.RoundtripTime + "\nTime to live:" + pingReply.Options.Ttl + "\nDon't fragment:" + pingReply.Options.DontFragment + "\nBuffer size:" + pingReply.Buffer.Length);
				}
				return Result.SetSuccess(1, null, ErrCode.Success, "No response.");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DebugService_PingIPAdress_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DebugService_PingIPAdress_Exception_SystemError, ex.Message);
			}
		}

		public Result GetTemperatureHumidity()
		{
			try
			{
				string instructionId = ctx.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == "TemperatureInstruction")?.SetValue;
				if (!string.IsNullOrEmpty(instructionId))
				{
					Instruction instruction = ctx.Query_SingleExpression((Instruction m) => ((object)m._id).ToString() == instructionId);
					if (instruction != null)
					{
						return instruction.DoMethod_SimpleSend_Instruction();
					}
				}
				return Result.SetErr(ErrCode.DebugService_GetTemperatureHumidity_Condition_ConfigInstructionNotFound, "Instruction not found");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DebugService_GetTemperatureHumidity_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DebugService_GetTemperatureHumidity_Exception_SystemError, ex.Message);
			}
		}
	}
	public class GuidingProcessService : IGuidingProcessService
	{
		private protected readonly IDbContext ctx;

		private bool InProcess = false;

		public ConcurrentDictionary<string, string> Cache_Signal { get; set; } = new ConcurrentDictionary<string, string>();


		public CancellationTokenSource TokenSource { get; set; } = new CancellationTokenSource();


		public BackgroundWorker BackgroundWorker { get; set; } = new BackgroundWorker
		{
			WorkerSupportsCancellation = true
		};


		private GuidingProcess Process { get; set; }

		public GuidingProcessService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public bool GetGuidingProcessStatus()
		{
			return BackgroundWorker.IsBusy;
		}

		public void InitGuidingProcess(string id)
		{
			GuidingProcessStop();
			GuidingProcessRun(id);
		}

		private void GuidingProcess_DoWork(object? sender, DoWorkEventArgs e)
		{
			try
			{
				while (!BackgroundWorker.CancellationPending && !TokenSource.IsCancellationRequested && !TokenSource.IsCancellationRequested)
				{
					foreach (Instruction instruction in Process.Instructions)
					{
						if (!instruction.DoMethod_Guiding_SignalInstruction(this, Process.ProcessDetails))
						{
							continue;
						}
						if (TokenSource.IsCancellationRequested)
						{
							break;
						}
						try
						{
							Process.ProcessDetails.Where((GuidingProcessDetail m) => m.IsChanged).ToList().ForEach(delegate(GuidingProcessDetail detail)
							{
								if (!TokenSource.IsCancellationRequested)
								{
									Cache_Signal.AddOrUpdate(detail.Key, detail.Value, (string key, string val) => detail.Value);
									if (detail.Actions.Any())
									{
										Task.Run(delegate
										{
											try
											{
												foreach (GuidingAction action in detail.Actions)
												{
													if (TokenSource.IsCancellationRequested)
													{
														break;
													}
													if (CheckCondition(action.Condition))
													{
														foreach (Instruction instruction2 in action.Instructions)
														{
															if (!instruction2.DoMethod_Guiding_Instruction(this, new ObservableCollection<GuidingProcessDetail>()).Value)
															{
															}
														}
													}
												}
											}
											catch (Exception)
											{
											}
										});
									}
								}
							});
						}
						catch (Exception)
						{
						}
					}
					Thread.Sleep(10);
				}
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.GuidingProcessService_GuidingProcessRun_Exception_SystemError, ex2.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "GuidingProcessRun.Task.Run",
					LogType = LogType.SystemError,
					Content = ex2.Message
				});
			}
		}

		private void GuidingProcess_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
		{
			BackgroundWorker.DoWork -= GuidingProcess_DoWork;
			BackgroundWorker.RunWorkerCompleted -= GuidingProcess_RunWorkerCompleted;
		}

		public void GuidingProcessRun(string id)
		{
			if (!BackgroundWorker.IsBusy)
			{
				TokenSource = new CancellationTokenSource();
				Process = ctx.Query_SingleExpression((GuidingProcess m) => ((object)m._id).ToString() == id);
				if (Process != null)
				{
					BackgroundWorker.DoWork += GuidingProcess_DoWork;
					BackgroundWorker.RunWorkerCompleted += GuidingProcess_RunWorkerCompleted;
					BackgroundWorker.RunWorkerAsync();
				}
			}
		}

		private void SendMessage(string msg)
		{
			WebSocketClientCollection.Client("Signal").MessageSend(new SocketMessage
			{
				MessageType = MessageType.EXTERNAL,
				Msg = msg
			});
		}

		public ErrInfo<bool> GuidingProcessStop()
		{
			if (TokenSource.IsCancellationRequested)
			{
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			try
			{
				TokenSource.Cancel();
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.GuidingProcessService_GuidingProcessStop_Exception_SystemError, ex.ToString());
				return ErrInfo<bool>.SetErr(ErrCode.GuidingProcessService_GuidingProcessStop_Exception_SystemError, ex.Message);
			}
		}

		private bool CheckCondition(string expression)
		{
			expression = ExtensionServicesMethod.AnalyzeExpression_String(expression, Cache_Signal);
			if (expression.Contains('['))
			{
				return false;
			}
			try
			{
				using V8ScriptEngine v8ScriptEngine = new V8ScriptEngine();
				object value = v8ScriptEngine.Evaluate(expression.Replace("\r\n", string.Empty).Trim());
				return Convert.ToBoolean(value);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.GuidingProcessService_CheckCondition_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "CheckCondition",
					LogType = LogType.SystemError,
					Content = ex.Message,
					OperateType = OperateType.System
				});
				return false;
			}
		}

		public ErrInfo<bool> SetGuidingProcess(GuidingProcess process)
		{
			return ctx.SetEntity_Single(process, isUpsert: true) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.GuidingProcessService_SetGuidingProcess_Condition_SetError, "Set guiding process failed");
		}

		public ErrInfo<bool> DelGuidingProcess(string id)
		{
			return ctx.Delete_Single<GuidingProcess>(id) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.GuidingProcessService_DelGuidingProcess_Condition_DelError, "Delete guiding process failed");
		}

		public IEnumerable<GuidingProcess> GetGuidingProcesses()
		{
			return ctx.Db<GuidingProcess>();
		}

		public ErrInfo<bool> ImportGuidingProcesses(IEnumerable<GuidingProcess> processList)
		{
			return ctx.SetEntity_Many(processList, isUpsert: true) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.GuidingProcessService_ImportGuidingProcessess_Condition_ImportError, "Import guiding process failed");
		}
	}
	public class HMIService : IHMIService
	{
		protected readonly IDbContext ctx;

		private CancellationTokenSource tokenSource;

		private List<HMI> hMIList = new List<HMI>();

		private BackgroundWorker SignalMonitorBackground = new BackgroundWorker
		{
			WorkerSupportsCancellation = true
		};

		private PLC MonitorPLC;

		private Signal_PLC SignalMonitorProcess;

		private bool SignalMonitorProcessPause = false;

		private BackgroundWorker AlarmSignalMonitorBackground = new BackgroundWorker
		{
			WorkerSupportsCancellation = true
		};

		private PLC AlarmMonitorPLC;

		private AlarmSignal AlarmSignalMonitorProcess;

		public HMIService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public IEnumerable<HMI> GetHMIs()
		{
			return ctx.Db<HMI>();
		}

		public ErrInfo<bool> AppendHMI(string id)
		{
			try
			{
				hMIList.Add(ctx.Query_SingleExpression((HMI m) => ((object)m._id).ToString() == id));
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HMIService_AppendHMI_Exception_SystemError, ex.ToString());
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_AppendHMI_Exception_SystemError, ex.Message);
			}
			return ErrInfo<bool>.SetSuccess(data: true);
		}

		public ErrInfo<bool> Monitor(IEnumerable<string> ids)
		{
			try
			{
				hMIList.AddRange(FindHMI(ids.Except(hMIList.Select((HMI m) => m.BlockId))));
				if (tokenSource != null && !(tokenSource?.IsCancellationRequested).GetValueOrDefault(false))
				{
					return ErrInfo<bool>.SetSuccess(data: true);
				}
				Task.Run(async delegate
				{
					tokenSource = new CancellationTokenSource();
					try
					{
						while (!tokenSource.IsCancellationRequested)
						{
							List<HMI> tmps = hMIList.DeepClone<List<HMI>>();
							try
							{
								while (tmps.Count > 0)
								{
									HMI tmp = tmps.First();
									Transmit_HMI transmit = new Transmit_HMI
									{
										Title = tmp.Title
									};
									tmp.Switchs.ForEach(delegate(Entity.Table.Switch @switch)
									{
										if (@switch.Status != null)
										{
											foreach (Command item in @switch.Status?.Commands.Where((Command m) => m.BindChannel == 1))
											{
												if (!item.IsSystemMethod())
												{
													Result result2 = DeviceManage.Instances.Send(item, tokenSource);
													if (!result2.IsSuccess)
													{
														DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_Commnuication_DeviceNotFound, result2.Msg);
													}
													else if (result2.HasData && item.Variables.Any())
													{
														try
														{
															Variable variable2 = item.Variables.First();
															variable2.OriVal = ((byte[])result2.Data).BytesToBytesStr();
															if (!variable2.VarAnalyze())
															{
																DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_Condition_VarAnalyzeFail, "Variable[" + variable2.DisplayName + "] analyze failed");
															}
															else
															{
																bool isSwitch = variable2.Val == item.Description;
																transmit.Switchs.Add(new Entity.Models.HMI.Switch
																{
																	Name = @switch.Name,
																	IsSwitch = isSwitch
																});
															}
														}
														catch (Exception ex6)
														{
															DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_Exception_SystemError, ex6.ToString());
														}
													}
												}
											}
										}
									});
									tmp.MonitorValues.ToList().ForEach(delegate(Entity.Table.MonitorValue monitor)
									{
										Entity.Models.HMI.MonitorValue monitorValue = new Entity.Models.HMI.MonitorValue
										{
											Title = tmp.Title
										};
										if (monitor.RealTime)
										{
											foreach (Command item2 in monitor.MonitorInstruction.Commands.Where((Command m) => m.BindChannel == 1))
											{
												if (!item2.IsSystemMethod())
												{
													Result result = DeviceManage.Instances.Send(item2, tokenSource);
													if (!result.IsSuccess)
													{
														DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_Commnuication_DeviceNotFound, result.Msg);
													}
													else if (result.HasData && item2.Variables.Any())
													{
														try
														{
															Variable variable = item2.Variables.First();
															variable.OriVal = ((byte[])result.Data).BytesToBytesStr();
															if (!variable.VarAnalyze())
															{
																DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_Condition_VarAnalyzeFail, "Variable[" + variable.DisplayName + "] analyze failed");
															}
															else
															{
																monitorValue.Value = variable.Val;
															}
														}
														catch (Exception ex5)
														{
															DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_Exception_SystemError, ex5.ToString());
														}
													}
												}
											}
										}
										transmit.MonitorValues.Add(monitorValue);
									});
									ctx.Insert_Single(new OneEngineExceptionLog
									{
										Content = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "] Data:" + JsonConvert.SerializeObject(transmit, Formatting.Indented)
									});
									Transmit(transmit);
									tmps.RemoveAt(0);
								}
							}
							catch (Exception ex3)
							{
								DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_Exception_SystemError, ex3.ToString());
								LoggerAsync.Instances.InsertLogQueue(new LogInfo
								{
									Method = "HMI_Monitor",
									LogType = LogType.SystemError,
									OperateType = OperateType.System,
									Content = ex3.Message
								});
							}
							await Task.Delay(500);
						}
					}
					catch (Exception ex4)
					{
						Exception ex2 = ex4;
						DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_Exception_SystemError, ex2.ToString());
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "HMI_Monitor",
							LogType = LogType.SystemError,
							OperateType = OperateType.System,
							Content = ex2.Message
						});
					}
					finally
					{
						try
						{
							tokenSource.Cancel();
						}
						catch
						{
						}
						tokenSource = null;
					}
				});
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "HMI_Monitor",
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message
				});
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_Monitor_Exception_SystemError, ex.Message);
			}
		}

		public Result Trigger_MonitorValue(Entity.Table.MonitorValue monitor)
		{
			try
			{
				Command command = monitor.MonitorInstruction.Commands.FirstOrDefault((Command m) => m.BindChannel == 1);
				if (command != null)
				{
					Result result = DeviceManage.Instances.Send(command, tokenSource);
					if (!result.IsSuccess)
					{
						return result;
					}
					if (result.HasData && command.Variables.Any())
					{
						Variable variable = command.Variables.First();
						variable.OriVal = ((byte[])result.Data).BytesToBytesStr();
						if (!variable.VarAnalyze())
						{
							ctx.Insert_Single(new OneEngineExceptionLog
							{
								Content = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "] Command is null."
							});
							return Result.SetErr(ErrCode.HMIService_Trigger_MonitorValue_Condition_VarAnalyzeFail, "Variable[" + variable.DisplayName + "] analyz failed", variable.DisplayName);
						}
						return Result.SetSuccess(variable.Val);
					}
					return result;
				}
				ctx.Insert_Single(new OneEngineExceptionLog
				{
					Content = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "] Command is null."
				});
				return Result.SetErr(ErrCode.HMIService_Trigger_MonitorValue_Condition_CommandNotFound, "Instruction[" + monitor.MonitorInstruction.InstructionName + "] commands is null", monitor.MonitorInstruction.InstructionName);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Trigger_MonitorValue_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.HMIService_Trigger_MonitorValue_Exception_SystemError, ex.Message);
			}
		}

		public ErrInfo<bool> Trigger_Button(Entity.Table.Switch @switch)
		{
			try
			{
				foreach (Command item in @switch.IsSwitch ? @switch.On.Commands.Where((Command m) => m.BindChannel == 1) : @switch.Off.Commands.Where((Command m) => m.BindChannel == 1))
				{
					if (!item.IsSystemMethod())
					{
						Result result = DeviceManage.Instances.Send(item, tokenSource);
						if (!result.IsSuccess)
						{
							return ErrInfo<bool>.SetErr(result.ErrCode, result.Msg);
						}
					}
				}
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Trigger_Button_Exception_SystemError, ex.ToString());
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_Trigger_Button_Exception_SystemError, ex.Message);
			}
		}

		public bool Unmonitor()
		{
			try
			{
				hMIList.Clear();
				tokenSource.Cancel();
				return true;
			}
			catch
			{
			}
			return true;
		}

		private void Transmit(Transmit_HMI hMI)
		{
			WebSocketClientCollection.Client("Signal").MessageSend(new SocketMessage
			{
				MessageType = MessageType.HMI,
				Msg = JsonConvert.SerializeObject(hMI)
			});
		}

		private IEnumerable<HMI> FindHMI(IEnumerable<string> ids)
		{
			return ctx.Query_Expression((HMI m) => ids.Contains<string>(((object)m._id).ToString()));
		}

		public ErrInfo<bool> SetSignal(Signal_PLC signal)
		{
			return ctx.SetEntity_Single(signal, isUpsert: true) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.HMIService_SetSignal_Condition_SetError, "Set PLC signal failed");
		}

		public ErrInfo<bool> SetSignals(IEnumerable<Signal_PLC> signals)
		{
			return ctx.SetEntity_Many(signals, isUpsert: true) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.HMIService_SetSignals_Condition_SetError, "Set PLC signals failed");
		}

		public IEnumerable<Signal_PLC> GetSignals()
		{
			return ctx.Db<Signal_PLC>();
		}

		public ErrInfo<bool> DeleteSignal(string id)
		{
			return ctx.Delete_Single<Signal_PLC>(id) ? ErrInfo<bool>.SetSuccess(data: true) : ErrInfo<bool>.SetErr(ErrCode.HMIService_DeleteSignal_Condition_DelError, "Delete PLC signal failed");
		}

		public ErrInfo<bool> SignalMonitor_PLC(RequestSignalMonitor model)
		{
			try
			{
				if (SignalMonitorBackground.IsBusy)
				{
					return ErrInfo<bool>.SetSuccess(data: true);
				}
				MonitorPLC = DeviceManage.Instances.GetDevice(model.DeviceID) as PLC;
				if (MonitorPLC == null)
				{
					return ErrInfo<bool>.SetErr(ErrCode.HMIService_SignalMonitor_PLC_Commnuication_DeviceNotFound, "Device[" + DeviceManage.Instances.MapDeviceName(model.DeviceID) + "] not found");
				}
				SignalMonitorProcess = ctx.Query_SingleExpression((Signal_PLC m) => ((object)m._id).ToString() == model.SignalID);
				if (SignalMonitorProcess == null)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "SignalMonitor_PLC",
						LogType = LogType.SystemWarn,
						OperateType = OperateType.System,
						Content = "Signal PLC " + model.SignalID + " not found"
					});
					DataTools.SaveDebugModeToDisk(ErrCode.HMIService_SignalMonitor_PLC_Condition_MonitorProcessNotFound, "Monitor PLC signal process " + model.SignalID + " not found");
					return ErrInfo<bool>.SetErr(ErrCode.HMIService_SignalMonitor_PLC_Condition_MonitorProcessNotFound, "Monitor PLC signal process " + model.SignalID + " not found");
				}
				MonitorPLC.OnLostConnect += OnLostConnect;
				SignalMonitorBackground.RunWorkerCompleted += SignalMonitor_RunWorkerCompleted;
				SignalMonitorBackground.DoWork += SignalMonitor_DoWork;
				SignalMonitorBackground.RunWorkerAsync();
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HMIService_SignalMonitor_PLC_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "SignalMonitor_PLC",
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message
				});
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_SignalMonitor_PLC_Exception_SystemError, ex.Message);
			}
		}

		private void SignalMonitor_DoWork(object? sender, DoWorkEventArgs e)
		{
			try
			{
				while (!SignalMonitorBackground.CancellationPending)
				{
					foreach (Signal_Detail signal in SignalMonitorProcess.Signals)
					{
						if (SignalMonitorBackground.CancellationPending)
						{
							break;
						}
						if (SignalMonitorProcessPause)
						{
							Thread.Sleep(20);
							continue;
						}
						try
						{
							string text = MonitorPLC.Read(signal.ReadAddress, signal.DataType);
							if (!string.IsNullOrEmpty(text))
							{
								WebSocketClientCollection.Client("Signal").MessageSend(new SocketMessage
								{
									MessageType = MessageType.SIGNAL,
									Msg = JsonConvert.SerializeObject(new Transmit_PLC
									{
										Group = signal.Group,
										SignalName = signal.SignalName,
										ReadAddress = signal.ReadAddress,
										SignalValue = text
									})
								});
							}
						}
						catch (Exception ex)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.HMIService_SignalMonitor_PLC_Exception_SystemError, ex.ToString());
							LoggerAsync.Instances.InsertLogQueue(new LogInfo
							{
								Method = "SignalMonitor_PLC",
								LogType = LogType.SystemError,
								OperateType = OperateType.System,
								Content = ex.Message
							});
						}
					}
					Thread.Sleep(200);
				}
			}
			catch (Exception)
			{
			}
		}

		private void SignalMonitor_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
		{
			SignalMonitorBackground.DoWork -= SignalMonitor_DoWork;
			SignalMonitorBackground.RunWorkerCompleted -= SignalMonitor_RunWorkerCompleted;
		}

		public bool SignalUnmonitor_PLC()
		{
			if (!SignalMonitorBackground.IsBusy)
			{
				return true;
			}
			MonitorPLC.OnLostConnect -= OnLostConnect;
			SignalMonitorBackground.CancelAsync();
			return !SignalMonitorBackground.IsBusy;
		}

		public ErrInfo<bool> WriteMonitorPLC<T>(Button_Trigger<T> trigger)
		{
			Result result = ExtensionServicesMethod.CheckMaintenanceModel();
			if (!result.IsSuccess)
			{
				return ErrInfo<bool>.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Commnuication_SendMessageFail, "System warn: " + result.Msg);
			}
			result = MonitorPLC.Send(trigger.Address, trigger.Value);
			if (!result.IsSuccess)
			{
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_SendSignal_Commnuication_SendMessageFail, $"Device[{MonitorPLC.DevName}] send message[Address:{trigger.Address},Value:{trigger.Value}] faile");
			}
			return ErrInfo<bool>.SetSuccess(data: true);
		}

		private void OnLostConnect(IDevice dev)
		{
			WebSocketClientCollection.Client("Signal").MessageSend(new SocketMessage
			{
				MessageType = MessageType.SIGNAL,
				Msg = JsonConvert.SerializeObject(new Transmit_PLC
				{
					LostConnect = true
				})
			});
		}

		public string ReadMonitorPLC(Signal_Detail detail)
		{
			return MonitorPLC.Read(detail.ReadAddress, detail.DataType);
		}

		public bool SignalMonitor_PLC_Pause()
		{
			SignalMonitorProcessPause = true;
			return SignalMonitorProcessPause;
		}

		public bool SignalMonitor_PLC_Continue()
		{
			SignalMonitorProcessPause = false;
			return !SignalMonitorProcessPause;
		}

		public AlarmSignal GetAlarmSignal()
		{
			return ctx.Db<AlarmSignal>().FirstOrDefault();
		}

		public ErrInfo<bool> Monitor_AlarmSignal()
		{
			if (AlarmSignalMonitorBackground.IsBusy)
			{
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			AlarmSignalMonitorProcess = ctx.Db<AlarmSignal>().FirstOrDefault();
			if (AlarmSignalMonitorProcess == null)
			{
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_Monitor_AlarmSignal_Condition_AlarmSignalNotFound);
			}
			AlarmMonitorPLC = DeviceManage.Instances.GetDevice(AlarmSignalMonitorProcess.DeviceId) as PLC;
			if (AlarmMonitorPLC == null)
			{
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_Monitor_AlarmSignal_Commnuication_DeviceNotFound);
			}
			AlarmSignalMonitorBackground.RunWorkerCompleted += AlarmSignalMonitor_RunWorkerCompleted;
			AlarmSignalMonitorBackground.DoWork += AlarmSignalMonitor_DoWork;
			AlarmSignalMonitorBackground.RunWorkerAsync();
			return ErrInfo<bool>.SetSuccess(data: true);
		}

		private void AlarmSignalMonitor_DoWork(object? sender, DoWorkEventArgs e)
		{
			try
			{
				while (!AlarmSignalMonitorBackground.CancellationPending)
				{
					foreach (AlarmSignalDetail alarmSignal in AlarmSignalMonitorProcess.AlarmSignals)
					{
						try
						{
							if (AlarmSignalMonitorBackground.CancellationPending)
							{
								break;
							}
							string text = AlarmMonitorPLC.Read(alarmSignal.ReadAddress, alarmSignal.DataType);
							if (alarmSignal.HistoryKey != text)
							{
								alarmSignal.HistoryKey = text;
								WebSocketClientCollection.Client("Signal").MessageSend(new SocketMessage
								{
									MessageType = MessageType.AlARM,
									Msg = JsonConvert.SerializeObject(alarmSignal)
								});
								if (alarmSignal.IsDisplay)
								{
									ctx.Insert_SingleAsync(new PLCAlarm
									{
										Info = alarmSignal.DisplayValue
									});
								}
							}
							continue;
						}
						catch (Exception ex)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_AlarmSignal_Commnuication_SystemError, ex.Message);
							continue;
						}
					}
					Thread.Sleep(300);
				}
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HMIService_Monitor_AlarmSignal_Commnuication_SystemError, ex2.Message);
			}
		}

		private void AlarmSignalMonitor_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
		{
			AlarmSignalMonitorBackground.DoWork -= AlarmSignalMonitor_DoWork;
			AlarmSignalMonitorBackground.RunWorkerCompleted -= AlarmSignalMonitor_RunWorkerCompleted;
		}

		public ErrInfo<bool> UnMonitor_AlarmSignal()
		{
			try
			{
				if (AlarmSignalMonitorBackground.IsBusy)
				{
					AlarmSignalMonitorBackground.CancelAsync();
				}
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.HMIService_UnMonitor_AlarmSignal_Commnuication_SystemError, ex.ToString());
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_UnMonitor_AlarmSignal_Commnuication_SystemError, ex.ToString());
			}
		}

		public ErrInfo<bool> ImportAlarmSignal(AlarmSignal alarm)
		{
			UnMonitor_AlarmSignal();
			if (!ctx.Delete_Expression((AlarmSignal m) => true))
			{
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_ImportAlarmSignal_Condition_ClearHistoryFail);
			}
			if (!ctx.Insert_Single(alarm))
			{
				return ErrInfo<bool>.SetErr(ErrCode.HMIService_ImportAlarmSignal_Condition_CreateNewDataFail);
			}
			return Monitor_AlarmSignal();
		}

		public bool Monitor_AlarmSignalStatus()
		{
			return AlarmSignalMonitorBackground.IsBusy;
		}

		public void ClearAlarmSignal()
		{
			UnMonitor_AlarmSignal();
			ctx.Delete_Expression((AlarmSignal m) => true);
		}

		public virtual DataQueryCondition<PLCAlarm> QueryPLCAlarmWithCondition(DataQueryCondition<PLCAlarm> condition)
		{
			Expression<Func<PLCAlarm, bool>> expression = (PLCAlarm m) => true;
			if (condition.StartTime.HasValue)
			{
				expression = expression.And((PLCAlarm m) => m.CreateTime >= condition.StartTime);
			}
			if (condition.EndTime.HasValue)
			{
				expression = expression.And((PLCAlarm m) => m.CreateTime <= condition.EndTime);
			}
			condition.Data = new ObservableCollection<PLCAlarm>(ctx.Query_PagePartition(expression, condition.PageInfo, (PLCAlarm x) => x));
			return condition;
		}
	}
	public class ProExecuteService : IProExecuteService, IExecuteService, INotifyPropertyChanged
	{
		private protected readonly IDbContext ctx;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CancellationTokenSource <TokenSource>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChanStatusType <Status>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Instruction <CurrentInstruction>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Step <CurrentStep>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ConcurrentDictionary<string, string> <VariableCache>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CommandCache>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsMessageboxShow>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Channel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private EolDataReport <EolDataReport>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <CanCacheIds>k__BackingField;

		private LoopHelperModel loopHelperModel;

		private int StepCount = 1;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Scheme <TestScheme>k__BackingField;

		protected BeginTestModel begin;

		private object locker = new object();

		protected BackgroundWorker TestProcess_BgWork;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Dictionary<uint, List<FrameDetail>> <DBCMatch>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeStatusType <ChargeStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MappingId>k__BackingField;

		public string Barcode
		{
			[CompilerGenerated]
			get
			{
				return <Barcode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Barcode>k__BackingField, value, StringComparison.Ordinal))
				{
					<Barcode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Barcode);
				}
			}
		}

		public CancellationTokenSource TokenSource
		{
			[CompilerGenerated]
			get
			{
				return <TokenSource>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TokenSource>k__BackingField, value))
				{
					<TokenSource>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TokenSource);
				}
			}
		}

		public string Index_FK
		{
			[CompilerGenerated]
			get
			{
				return <Index_FK>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Index_FK>k__BackingField, value, StringComparison.Ordinal))
				{
					<Index_FK>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index_FK);
				}
			}
		} = string.Empty;


		public ChanStatusType Status
		{
			[CompilerGenerated]
			get
			{
				return <Status>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Status>k__BackingField != value)
				{
					<Status>k__BackingField = value;
					OnStatusChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Status);
				}
			}
		}

		public Instruction CurrentInstruction
		{
			[CompilerGenerated]
			get
			{
				return <CurrentInstruction>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CurrentInstruction>k__BackingField, value))
				{
					<CurrentInstruction>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentInstruction);
				}
			}
		}

		public Step CurrentStep
		{
			[CompilerGenerated]
			get
			{
				return <CurrentStep>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CurrentStep>k__BackingField, value))
				{
					<CurrentStep>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentStep);
				}
			}
		}

		public ConcurrentDictionary<string, string> VariableCache
		{
			[CompilerGenerated]
			get
			{
				return <VariableCache>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<VariableCache>k__BackingField, value))
				{
					<VariableCache>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VariableCache);
				}
			}
		} = new ConcurrentDictionary<string, string>();


		public string CommandCache
		{
			[CompilerGenerated]
			get
			{
				return <CommandCache>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CommandCache>k__BackingField, value, StringComparison.Ordinal))
				{
					<CommandCache>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommandCache);
				}
			}
		} = string.Empty;


		public bool IsMessageboxShow
		{
			[CompilerGenerated]
			get
			{
				return <IsMessageboxShow>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsMessageboxShow>k__BackingField != value)
				{
					<IsMessageboxShow>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsMessageboxShow);
				}
			}
		} = false;


		public int Channel
		{
			[CompilerGenerated]
			get
			{
				return <Channel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Channel>k__BackingField != value)
				{
					<Channel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channel);
				}
			}
		}

		public EolDataReport EolDataReport
		{
			[CompilerGenerated]
			get
			{
				return <EolDataReport>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<EolDataReport>k__BackingField, value))
				{
					<EolDataReport>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EolDataReport);
				}
			}
		}

		public List<string> CanCacheIds
		{
			[CompilerGenerated]
			get
			{
				return <CanCacheIds>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CanCacheIds>k__BackingField, value))
				{
					<CanCacheIds>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CanCacheIds);
				}
			}
		} = new List<string>();


		public Scheme TestScheme
		{
			[CompilerGenerated]
			get
			{
				return <TestScheme>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TestScheme>k__BackingField, value))
				{
					<TestScheme>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestScheme);
				}
			}
		}

		public Dictionary<uint, List<FrameDetail>> DBCMatch
		{
			[CompilerGenerated]
			get
			{
				return <DBCMatch>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<DBCMatch>k__BackingField, value))
				{
					<DBCMatch>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DBCMatch);
				}
			}
		} = new Dictionary<uint, List<FrameDetail>>();


		public ChargeStatusType ChargeStatus
		{
			[CompilerGenerated]
			get
			{
				return <ChargeStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChargeStatus>k__BackingField != value)
				{
					<ChargeStatus>k__BackingField = value;
					OnChargeStatusChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeStatus);
				}
			}
		}

		public string MappingId
		{
			[CompilerGenerated]
			get
			{
				return <MappingId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MappingId>k__BackingField, value, StringComparison.Ordinal))
				{
					<MappingId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MappingId);
				}
			}
		}

		public event IProExecuteService.ExecuteInfoEventHandler ExecuteInfo;

		event IProExecuteService.ExecuteInfoEventHandler IProExecuteService.ExecuteInfo
		{
			add
			{
				lock (locker)
				{
					ExecuteInfo += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ExecuteInfo -= value;
				}
			}
		}

		public event IProExecuteService.ProWarnEventHandler ProWarn;

		event IProExecuteService.ProWarnEventHandler IProExecuteService.ProWarn
		{
			add
			{
				lock (locker)
				{
					ProWarn += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProWarn -= value;
				}
			}
		}

		public event IProExecuteService.ProFailEventHandler ProFail;

		event IProExecuteService.ProFailEventHandler IProExecuteService.ProFail
		{
			add
			{
				lock (locker)
				{
					ProFail += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProFail -= value;
				}
			}
		}

		public event IProExecuteService.ProCompletedEventHandler ProComplete;

		event IProExecuteService.ProCompletedEventHandler IProExecuteService.ProCompleted
		{
			add
			{
				lock (locker)
				{
					ProComplete += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProComplete -= value;
				}
			}
		}

		public event IProExecuteService.DisplayValEventHandler DisplayVal;

		event IProExecuteService.DisplayValEventHandler IProExecuteService.DisplayVal
		{
			add
			{
				lock (locker)
				{
					DisplayVal += value;
				}
			}
			remove
			{
				lock (locker)
				{
					DisplayVal -= value;
				}
			}
		}

		public event IProExecuteService.ProExceptionStopEventHandler ProExceptionStop;

		event IProExecuteService.ProExceptionStopEventHandler IProExecuteService.ProExceptionStop
		{
			add
			{
				lock (locker)
				{
					ProExceptionStop += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProExceptionStop -= value;
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnStatusChanged()
		{
			switch (Status)
			{
			case ChanStatusType.TestOK:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Test OK===="
				});
				break;
			case ChanStatusType.Testing:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Begin test===="
				});
				break;
			case ChanStatusType.Pause:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Pause test===="
				});
				break;
			case ChanStatusType.Warn:
				this.ProWarn?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Test terminated===="
				});
				break;
			case ChanStatusType.TestNOK:
				this.ProFail?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Test NG===="
				});
				break;
			case ChanStatusType.ManualStop:
				this.ProWarn?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Manual stop===="
				});
				break;
			case ChanStatusType.EmergencyStop:
				this.ProExceptionStop?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Emergency stop===="
				});
				break;
			}
		}

		public void OnExecuteInfo(Result e)
		{
			this.ExecuteInfo?.Invoke(this, e);
		}

		protected void OnProWarn(Result e)
		{
			this.ProWarn?.Invoke(this, e);
		}

		protected void OnProFail(Result e)
		{
			this.ProFail?.Invoke(this, e);
		}

		protected void OnProComplete(Result e)
		{
			this.ProComplete?.Invoke(this, e);
		}

		protected void OnDisplayVal(Result e)
		{
			this.DisplayVal?.Invoke(this, e);
		}

		protected void OnProExceptionStop(Result e)
		{
			this.ProExceptionStop?.Invoke(this, e);
		}

		public ProExecuteService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual Result InitTest(BeginTestModel begin, CancellationTokenSource tokenSource)
		{
			this.begin = begin;
			Channel = begin.Channel;
			CommandCache = string.Empty;
			VariableCache.Clear();
			DBCMatch.Clear();
			SetBarcode(begin.Barcode);
			TokenSource = tokenSource;
			TestScheme = ctx.Query_SingleExpression((Scheme m) => ((object)m._id).ToString() == begin.SchemeId);
			if (TestScheme == null)
			{
				return Result.SetErr(ErrCode.ProExecuteService_InitTest_Condition_SchemeNotFound, "Process not found", begin.SchemeId);
			}
			(from m in TestScheme.Steps
				where !m.Enable
				select m.StepIndex into m
				orderby m descending
				select m).ToList().ForEach(delegate(int item)
			{
				TestScheme.Steps.RemoveAt(item - 1);
			});
			int num = 1;
			foreach (Step step in TestScheme.Steps)
			{
				step.StepIndex = num;
				num++;
			}
			VariableCache.AddOrUpdate("Barcode", begin.Barcode, (string key, string val) => begin.Barcode);
			Index_FK = Guid.NewGuid().ToString();
			Report_Init();
			return Result.SetSuccess(Index_FK);
		}

		public virtual DBC DbcDetail(string id)
		{
			return ctx.Query_SingleExpression((DBC x) => ((object)x._id).ToString() == id);
		}

		public virtual Result BeginTest()
		{
			TestProcess_BgWork = new BackgroundWorker
			{
				WorkerSupportsCancellation = true
			};
			TestProcess_BgWork.DoWork += delegate
			{
				try
				{
					int index = 0;
					Status = ChanStatusType.Testing;
					Report_SetStartTime();
					AppSettings.EolIsTesting[begin.Channel] = true;
					AppSettings.EolTestResult[begin.Channel] = 1;
					while (CheckSignal().IsSuccess && index < TestScheme.Steps.Count - 1)
					{
						try
						{
							CurrentStep = TestScheme.Steps[index];
							if (index != 0)
							{
								Report_AddEmptyStep();
							}
							DoStep(ref index);
						}
						catch (Exception ex)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_BeginTest_Exception_RunStepException, ex.ToString());
							this.ProWarn?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_BeginTest_Exception_RunStepException, ex.Message));
							Status = ChanStatusType.Warn;
							break;
						}
						finally
						{
							index++;
						}
					}
					if (AppSettings.EolEmergencyStop)
					{
						Status = ChanStatusType.EmergencyStop;
					}
				}
				catch (Exception ex2)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_BeginTest_Exception_BeginTestException, ex2.ToString());
					this.ProWarn?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_BeginTest_Exception_BeginTestException, ex2.Message));
					Status = ChanStatusType.Warn;
				}
				finally
				{
				}
			};
			TestProcess_BgWork.RunWorkerCompleted += TestCompleted;
			TestProcess_BgWork.RunWorkerAsync();
			AppSettings.ChannelNOK.AddOrUpdate(begin.Channel, addValue: false, (int key, bool val) => false);
			return Result.SetSuccess();
		}

		protected virtual void DoStep(ref int index)
		{
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Step {CurrentStep.StepName} begin===="
			});
			for (int i = 0; i < CurrentStep.Instructions.Count; i++)
			{
				CurrentInstruction = CurrentStep.Instructions[i];
				if (!CheckSignal().IsSuccess)
				{
					break;
				}
				Result result = Execute(CurrentInstruction);
				if (new List<int> { -1, -2, -3, -4 }.Contains(result.Code))
				{
					switch (result.Code)
					{
					case -1:
						OnProWarn(result);
						Status = ChanStatusType.Warn;
						break;
					case -2:
						OnProFail(result);
						if (CurrentStep.Method != "GoOn")
						{
							Status = ChanStatusType.TestNOK;
						}
						break;
					case -4:
					case -3:
						OnProExceptionStop(result);
						Status = (ChanStatusType)result.Code;
						break;
					}
				}
				if (result.Code == 1 && result.Data != null)
				{
					Step item = (Step)result.Data;
					index = TestScheme.Steps.IndexOf(item) - 1;
					if (index >= TestScheme.Steps.Count - 2)
					{
						break;
					}
				}
				if (result.Code == 2)
				{
					if ((loopHelperModel?.CanLoop).GetValueOrDefault(false))
					{
						Stopwatch stopwatch = Stopwatch.StartNew();
						while (stopwatch.ElapsedMilliseconds < loopHelperModel.Frequency && !TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop)
						{
							Thread.Sleep(1);
						}
						i--;
					}
					else
					{
						loopHelperModel = null;
					}
				}
				if (result.Code == -5)
				{
					i--;
				}
			}
			Report_SetStepTime();
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Step {CurrentStep.StepName} end===="
			});
		}

		protected Result Execute(Instruction instruction)
		{
			if (ExecutionCondition(instruction) != -1)
			{
				Result result = new Result();
				IEnumerable<Command> enumerable = (((from m in instruction.Commands
					group m by m.BindChannel into m
					select m.Key).ToList().Count > 1) ? instruction.Commands.Where((Command m) => m.BindChannel == begin.Channel) : instruction.Commands.Where((Command m) => m.BindChannel == 1));
				foreach (Command item in enumerable)
				{
					try
					{
						result = CheckSignal();
						if (!result.IsSuccess)
						{
							return result;
						}
						this.ExecuteInfo?.Invoke(this, new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {CurrentStep.StepName}-{instruction.InstructionName}-{item.CommandName}"
						});
						result = item.DoMethod_StdProcess(this);
						if (result.Code < 0)
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Command {item.CommandName} error"
							});
							return result;
						}
						if (result.Code == 1)
						{
							continue;
						}
						if (result.HasData)
						{
							string recByte = ((byte[])result.Data).BytesToBytesStr();
							result = AnalyzeCommandVar(instruction, item, recByte);
							if (result.Code < 0 || result.Code == 2)
							{
								return result;
							}
						}
						result = AnalyzeCusVar(instruction);
						if (result.Code < 0 || result.Code == 2)
						{
							return result;
						}
						while (!TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop && new List<ChargeStatusType>
						{
							ChargeStatusType.Running,
							ChargeStatusType.Pause
						}.Contains(ChargeStatus))
						{
							Thread.Sleep(100);
						}
						if (ChargeStatus < ChargeStatusType.StayBy)
						{
							switch (ChargeStatus)
							{
							case ChargeStatusType.Fault:
							case ChargeStatusType.Protect:
							case ChargeStatusType.Warn:
								return Result.SetErr(ErrCode.ProExecuteService_Execute_Condition_ManualStopCharge, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Abnormal stop of charging and discharging");
							case ChargeStatusType.ManualStop:
								return Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_ChargeSystemError, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Manual stop of charging and discharging", null, -3);
							case ChargeStatusType.EmergencyStop:
								return Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_ChargeSystemError, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Emergency stop of charging and discharging", null, -4);
							}
						}
					}
					catch (Exception ex)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Execute_Exception_SystemError, ex.ToString());
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "Execute",
							LogType = LogType.SystemError,
							OperateType = OperateType.System,
							Content = ex.Message
						});
						return Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_SystemError, ex.Message);
					}
				}
				return CheckInstructionJumpCondition(instruction);
			}
			return Result.SetSuccess(null, ErrCode.Success, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {instruction.InstructionName} non-execution, pass");
		}

		protected virtual void TestCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			try
			{
				CurrentStep = TestScheme.Steps.Last();
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Execute end step===="
				});
				if (Status == ChanStatusType.Testing && !EolDataReport.EolStepDatas.SelectMany((EolStepData m) => m.EolDatas).Any((EolData m) => m.Result == "FAIL"))
				{
					Status = ChanStatusType.TestOK;
				}
				VariableCache.AddOrUpdate("TestResult", Status.ToString(), (string key, string val) => Status.ToString());
				for (int i = 0; i < TestScheme.Steps[TestScheme.Steps.Count - 1].Instructions.Count; i++)
				{
					CurrentInstruction = CurrentStep.Instructions[i];
					Result result = Execute_StepEnd(TestScheme.Steps[TestScheme.Steps.Count - 1].Instructions[i]);
					if (result.Code == 2)
					{
						i--;
					}
				}
				AppSettings.EolIsTesting[begin.Channel] = false;
				AppSettings.EolTestResult[begin.Channel] = (int)Status;
				if (Status != 0)
				{
					AppSettings.ChannelNOK.AddOrUpdate(begin.Channel, addValue: true, (int key, bool val) => true);
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_BeginTest_Exception_FinallyStepException, ex.ToString());
			}
			finally
			{
				if (CanCacheIds.Any())
				{
					EolDataReport.Index_CAN = CanCacheIds;
				}
				Report_FinalCheck(Status != ChanStatusType.TestOK);
			}
			TokenSource.Cancel();
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Test process closed"
			});
			this.ProComplete?.Invoke(this, new Result
			{
				Msg = ((int)Status).ToString()
			});
		}

		public virtual void SetBarcode(string barcode)
		{
			Barcode = barcode;
			VariableCache.AddOrUpdate("Barcode", barcode, (string key, string val) => barcode);
			if (!barcode.Contains(','))
			{
				return;
			}
			string[] tmp = barcode.Split(',');
			int i;
			for (i = 0; i < tmp.Length; i++)
			{
				VariableCache.AddOrUpdate($"Barcoe{i + 1}", tmp[i], (string key, string val) => tmp[i]);
			}
		}

		public virtual Result AnalyzeCommandVar(Instruction instruction, Command command, string recByte)
		{
			if (command.Variables.Any())
			{
				try
				{
					foreach (Variable cmdVal in command.Variables)
					{
						Variable variable = instruction.Variables.FirstOrDefault((Variable m) => m.Key == cmdVal.Key);
						if (variable == null)
						{
							continue;
						}
						Variable _disVal = variable.DeepCopy();
						_disVal.Formula = ExtensionServicesMethod.AnalyzeExpression_String(_disVal.Formula, VariableCache);
						_disVal.OriVal = recByte;
						if (!_disVal.VarAnalyze())
						{
							return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Condition_VarAnalyzeFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Method({cmdVal.AnalyzeMethod}) exception", cmdVal.AnalyzeMethod);
						}
						VariableCache.AddOrUpdate(_disVal.DisplayName, _disVal.Val, (string key, string val) => _disVal.Val);
						this.ExecuteInfo?.Invoke(this, new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {_disVal.DisplayName} original: {_disVal.OriVal}"
						});
						Result result = CheckInstructionLoopCondition(instruction);
						if (result.Code == 2 && (loopHelperModel?.CanLoop).GetValueOrDefault(false))
						{
							return result;
						}
						if (_disVal.IsDisplay && !TokenSource.IsCancellationRequested)
						{
							Result result2 = CheckVariableCondition(_disVal);
							result2 = InstructionMethodInvoke(instruction, result2);
							if (result2.Code == -5)
							{
								return result2;
							}
							Report_AddToStep(CurrentStep.StepName, _disVal, (result2.Code == 0) ? "PASS" : "FAIL");
							DisplayValTransmit(new KeyValPairBattery
							{
								StepIndex = CurrentStep.StepIndex,
								StepName = CurrentStep.StepName,
								Key = _disVal.DisplayName,
								Value = _disVal.Val,
								Condition = _disVal.JudgmentConditions.FirstOrDefault()?.Condition,
								Uint = _disVal.Unit,
								IsPass = (result2.Code == 0)
							});
							if (result2.Code < 0 && CurrentStep.Method != "GoOn")
							{
								return result2;
							}
						}
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_AnalyzeCommandVar_Exception_SystemError, ex.ToString());
					return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Exception_SystemError, ex.Message);
				}
			}
			return Result.SetSuccess();
		}

		public virtual Result AnalyzeCusVar(Instruction instruction)
		{
			IEnumerable<Variable> enumerable = instruction.Variables.Where((Variable m) => string.IsNullOrWhiteSpace(m.Key)).DeepCopy();
			if (enumerable.Any())
			{
				try
				{
					List<Variable> list = new List<Variable>();
					foreach (Variable variable in enumerable)
					{
						string text = DynamicCalc(variable.CusValFormula);
						if (!string.IsNullOrEmpty(text))
						{
							variable.Val = text;
							VariableCache.AddOrUpdate(variable.DisplayName, variable.Val, (string key, string val) => variable.Val);
							variable.OriVal = Encoding.UTF8.GetBytes(text).BytesToBytesStr();
							variable.Formula = ExtensionServicesMethod.AnalyzeExpression_String(variable.Formula, VariableCache);
							if (!variable.VarAnalyze())
							{
								return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Condition_VarAnalyzeFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Method({variable.AnalyzeMethod}) exception", variable.AnalyzeMethod);
							}
							VariableCache.AddOrUpdate(variable.DisplayName, variable.Val, (string key, string val) => variable.Val);
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {variable.DisplayName} original: {variable.OriVal}"
							});
						}
						list.Add(variable);
					}
					if (!list.Any())
					{
						return Result.SetSuccess();
					}
					Result result = CheckInstructionLoopCondition(instruction);
					if (result.Code == 2 && (loopHelperModel?.CanLoop).GetValueOrDefault(false))
					{
						return result;
					}
					foreach (Variable item in list)
					{
						if (item.IsDisplay)
						{
							Result result2 = CheckVariableCondition(item);
							Report_AddToStep(CurrentStep.StepName, item, (result2.Code == -2) ? "FAIL" : "PASS");
							DisplayValTransmit(new KeyValPairBattery
							{
								StepIndex = CurrentStep.StepIndex,
								StepName = CurrentStep.StepName,
								Key = item.DisplayName,
								Value = item.Val,
								Condition = item.JudgmentConditions.FirstOrDefault()?.Condition,
								Uint = item.Unit,
								IsPass = (result2.Code != -2)
							});
							if (result2.Code == -2)
							{
								return result2;
							}
						}
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_AnalyzeCusVar_Exception_SystemError, ex.ToString());
					return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCusVar_Exception_SystemError, ex.Message);
				}
			}
			return Result.SetSuccess();
		}

		public virtual Result InstructionMethodInvoke(Instruction instruction, Result result)
		{
			if (string.IsNullOrWhiteSpace(instruction.Method))
			{
				return result;
			}
			string method = instruction.Method;
			string text = method;
			if (text == "RepTest")
			{
				if (result != null && result.Code == -2 && int.TryParse(instruction.Params, out var result2) && result2 > 0)
				{
					instruction.Params = (result2 - 1).ToString();
					this.ExecuteInfo?.Invoke(this, new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {result?.Msg}, do RepTest"
					});
					return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Condition_ReTest, "RepTest", null, -5);
				}
				return result;
			}
			return result;
		}

		public virtual void Report_Init()
		{
			try
			{
				StepCount = 1;
				EolDataReport = new EolDataReport
				{
					Barcode = VariableCache["Barcode"],
					Tester = AppSettings.OnlineUser,
					StationName = ctx.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == "StationName").SetValue,
					TestChannel = begin.Channel,
					Index_FK = Index_FK
				};
			}
			catch
			{
			}
		}

		public virtual void Report_SetStartTime()
		{
			EolDataReport.StartTime = DateTime.Now;
			VariableCache.AddOrUpdate("StartTime", EolDataReport.StartTime.ToString("yyyy-MM-dd HH:mm:ss"), (string key, string val) => EolDataReport.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
		}

		public virtual void Report_AddEmptyStep()
		{
			try
			{
				EolDataReport.EolStepDatas.Add(new EolStepData
				{
					StepIndex = StepCount,
					StepName = CurrentStep.StepName,
					StepTime = new TimeSpan(DateTime.Now.Ticks),
					EolDatas = new ObservableCollection<EolData>()
				});
			}
			catch (Exception)
			{
			}
			finally
			{
				StepCount++;
			}
		}

		public virtual void Report_SetStepTime()
		{
			if (EolDataReport.EolStepDatas.Any())
			{
				EolDataReport.EolStepDatas.Last().StepTime = new TimeSpan(DateTime.Now.Ticks - EolDataReport.EolStepDatas.Last().StepTime.Ticks);
			}
		}

		public virtual void Report_AddToStep(string stepName, Variable variable, string result)
		{
			if (string.IsNullOrWhiteSpace(variable.UploadName))
			{
				variable.UploadName = variable.DisplayName;
			}
			EolDataReport.EolStepDatas.Last((EolStepData m) => m.StepName == stepName).EolDatas.Add(new EolData
			{
				Condition = variable.JudgmentConditions.FirstOrDefault()?.Condition,
				Unit = variable.Unit,
				VarName = variable.DisplayName,
				UploadName = (string.IsNullOrWhiteSpace(variable.UploadName) ? variable.DisplayName : variable.UploadName),
				IsUpload = variable.IsUpload,
				VarValue = variable.Val,
				Result = result
			});
		}

		public virtual void Report_FinalCheck(bool hasErr)
		{
			try
			{
				for (int i = 0; i < EolDataReport.EolStepDatas.Count; i++)
				{
					EolDataReport.EolStepDatas[i].Result = (EolDataReport.EolStepDatas[i].EolDatas.ToList().Any((EolData m) => m.Result == "FAIL") ? "FAIL" : "PASS");
				}
				EolDataReport.Result = ((EolDataReport.EolStepDatas.ToList().Any((EolStepData m) => m.Result == "FAIL") || hasErr) ? "FAIL" : "PASS");
				EolDataReport.TotalTime = new TimeSpan(EolDataReport.EolStepDatas.Sum((EolStepData m) => m.StepTime.Ticks));
				ctx.Insert_SingleAsync(EolDataReport);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Report_FinalCheck_Exception_SysteException, ex.ToString());
			}
		}

		protected virtual void DisplayValTransmit(KeyValPairBattery mod)
		{
			this.DisplayVal?.Invoke(this, Result.SetSuccess(mod));
		}

		protected virtual int ExecutionCondition(Instruction instruction)
		{
			if (!instruction.HasExecutionCondition)
			{
				return 0;
			}
			return DynamicCondition(instruction.ExecutionConditions.FirstOrDefault()?.Condition) ? 1 : (-1);
		}

		protected virtual int LoopCondition(Instruction instruction)
		{
			try
			{
				if (!instruction.HasLoopCondition)
				{
					return 0;
				}
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: LoopCondition({instruction.LoopConditions.FirstOrDefault()?.Condition})"
				});
				return DynamicCondition(instruction.LoopConditions.First().Condition) ? 1 : (-1);
			}
			catch (Exception ex)
			{
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: LoopCondition({ex.Message})"
				});
				return 0;
			}
		}

		protected virtual int JumpCondition(Instruction instruction)
		{
			if (!instruction.HasJumpCondition)
			{
				return 0;
			}
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: JumpCondition({instruction.JumpConditions.FirstOrDefault()?.Condition})"
			});
			return DynamicCondition(instruction.JumpConditions.FirstOrDefault()?.Condition) ? 1 : (-1);
		}

		protected virtual int JudgmentCondition(Variable variable)
		{
			if (!variable.HasJudgmentCondition)
			{
				return 0;
			}
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: JudgmentCondition({variable.JudgmentConditions.FirstOrDefault()?.Condition})"
			});
			return DynamicCondition(variable.JudgmentConditions.FirstOrDefault()?.Condition) ? 1 : (-1);
		}

		protected virtual bool DynamicCondition(string expression)
		{
			expression = ExtensionServicesMethod.AnalyzeExpression_String(expression, VariableCache);
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: DynamicCondition({expression})"
			});
			if (expression.Contains('['))
			{
				return false;
			}
			try
			{
				using V8ScriptEngine v8ScriptEngine = new V8ScriptEngine();
				try
				{
					object value = v8ScriptEngine.Evaluate(expression.Replace("\r\n", string.Empty).Trim());
					this.ExecuteInfo?.Invoke(this, new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {expression}({(Convert.ToBoolean(value) ? "PASS" : "FAIL")})"
					});
					return Convert.ToBoolean(value);
				}
				catch (Exception ex)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "DynamicCondition",
						LogType = LogType.SystemError,
						Content = ex.ToString(),
						OperateType = OperateType.System
					});
					return false;
				}
			}
			catch
			{
				return false;
			}
		}

		protected virtual string DynamicCalc(string expression)
		{
			expression = ExtensionServicesMethod.AnalyzeExpression_String(expression, VariableCache);
			if (expression.Contains('['))
			{
				return string.Empty;
			}
			return expression;
		}

		protected virtual Result CheckSignal()
		{
			try
			{
				while (Status == ChanStatusType.Pause && !TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop && !TestProcess_BgWork.CancellationPending)
				{
					Thread.Sleep(200);
				}
				if (Status <= ChanStatusType.TestOK)
				{
					return Result.SetErr(ErrCode.ProcessStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Process stop====");
				}
				if (TokenSource.IsCancellationRequested || TestProcess_BgWork.CancellationPending)
				{
					Status = ChanStatusType.ManualStop;
					return Result.SetErr(ErrCode.ManualStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Manual stop====", null, -3);
				}
				if (AppSettings.EolEmergencyStop)
				{
					Status = ChanStatusType.EmergencyStop;
					return Result.SetErr(ErrCode.EmergencyStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Emergency stop====", null, -4);
				}
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_CheckSignalError, ex.Message);
			}
		}

		protected Result Execute_StepEnd(Instruction instruction)
		{
			if (ExecutionCondition(instruction) != -1)
			{
				Result result = new Result();
				if (!instruction.IsSystemMethod())
				{
					foreach (Command item in ((from m in instruction.Commands
						group m by m.BindChannel into m
						select m.Key).ToList().Count > 1) ? instruction.Commands.Where((Command m) => m.BindChannel == begin.Channel) : instruction.Commands.Where((Command m) => m.BindChannel == 1))
					{
						try
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {CurrentStep.StepName}-{instruction.InstructionName}-{item.CommandName}"
							});
							result = item.DoMethod_StdProcess(this);
							if (result.Code != 1)
							{
								if (result.Code < 0)
								{
									return result;
								}
								if (result.HasData)
								{
									string recByte = ((byte[])result.Data).BytesToBytesStr();
									AnalyzeCommandVar(instruction, item, recByte);
									AnalyzeCusVar(instruction);
								}
							}
						}
						catch (Exception ex)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Execute_StepEnd_Exception_SystemError, ex.ToString());
							LoggerAsync.Instances.InsertLogQueue(new LogInfo
							{
								Method = "Execute_StepEnd",
								LogType = LogType.SystemError,
								OperateType = OperateType.System,
								Content = ex.Message
							});
						}
					}
				}
				else
				{
					foreach (Command item2 in ((from m in instruction.Commands
						group m by m.BindChannel into m
						select m.Key).ToList().Count > 1) ? instruction.Commands.Where((Command m) => m.BindChannel == begin.Channel) : instruction.Commands.Where((Command m) => m.BindChannel == 1))
					{
						try
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {CurrentStep.StepName}-{instruction.InstructionName}-{item2.CommandName}"
							});
							result = item2.DoMethod_Cus<Result>(this);
							if (!result.IsSuccess)
							{
								return Result.SetErr(result.ErrCode, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Command {item2.CommandName} error", item2.CommandName);
							}
						}
						catch (Exception ex2)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Execute_StepEnd_Exception_CusInstructionError, ex2.ToString());
							LoggerAsync.Instances.InsertLogQueue(new LogInfo
							{
								Method = "Execute_StepEnd",
								LogType = LogType.SystemError,
								OperateType = OperateType.System,
								Content = ex2.Message
							});
						}
					}
				}
				return CheckInstructionLoopCondition(instruction);
			}
			return Result.SetSuccess(null, ErrCode.Success, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {instruction.InstructionName} non-execution, pass");
		}

		public virtual Result CheckVariableCondition(Variable variable)
		{
			if (JudgmentCondition(variable) == -1)
			{
				return Result.SetErr(ErrCode.JudgmentFailed, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {variable.JudgmentConditions.FirstOrDefault()?.Condition} failed", null, -2);
			}
			return Result.SetSuccess();
		}

		protected virtual Result CheckInstructionJumpCondition(Instruction instruction)
		{
			switch (JumpCondition(instruction))
			{
			case 1:
				if (instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True != null)
				{
					this.ExecuteInfo?.Invoke(this, new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump to step " + instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True.StepName
					});
					return Result.SetSuccess(1, instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True, ErrCode.Success, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump to step " + instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True.StepName);
				}
				break;
			case -1:
				if (instruction.JumpConditions.FirstOrDefault()?.JumpToStep_False != null)
				{
					this.ExecuteInfo?.Invoke(this, new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump to step " + instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True.StepName
					});
					return Result.SetSuccess(1, instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True, ErrCode.Success, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump to step " + instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True.StepName);
				}
				break;
			}
			return Result.SetSuccess(0);
		}

		protected virtual Result CheckInstructionLoopCondition(Instruction instruction)
		{
			switch (LoopCondition(instruction))
			{
			case 1:
				if (loopHelperModel == null)
				{
					loopHelperModel = new LoopHelperModel
					{
						LoopLimit = instruction.LoopConditions[0].LoopLimit,
						LoopTimeout = instruction.LoopConditions[0].Timeout,
						Frequency = instruction.LoopConditions[0].Frequency
					};
				}
				return Result.SetSuccess(2, null, ErrCode.Success, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Loop instruction " + CurrentInstruction.InstructionName);
			case -1:
				loopHelperModel = null;
				break;
			}
			return Result.SetSuccess(null, ErrCode.Success, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {CurrentInstruction.InstructionName} pass");
		}

		public virtual void ProPause()
		{
			if (Status == ChanStatusType.Testing)
			{
				Status = ChanStatusType.Pause;
				loopHelperModel?.PauseLoop();
			}
		}

		public virtual void ProContinue()
		{
			if (Status == ChanStatusType.Pause)
			{
				Status = ChanStatusType.Testing;
				loopHelperModel?.ContinueLoop();
			}
		}

		public virtual Result ProStop()
		{
			try
			{
				Status = ChanStatusType.ManualStop;
				TokenSource.Cancel();
				TestProcess_BgWork?.CancelAsync();
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_ProStop_Exception_SystemError, ex.ToString());
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Manual stop failed, msg:\r\n" + ex.Message
				});
				return Result.SetErr(ErrCode.ProExecuteService_ProStop_Exception_SystemError, ex.Message);
			}
		}

		public virtual void ConfirmMessagebox()
		{
			try
			{
				IsMessageboxShow = false;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_ConfirmMessagebox_Exception_Confirm, ex.ToString());
			}
		}

		public virtual void UpsertVariableCache(SimpleModel variable)
		{
			VariableCache.AddOrUpdate(variable.Key, variable.Value, (string key, string val) => variable.Value);
		}

		private void OnChargeStatusChanged()
		{
			switch (ChargeStatus)
			{
			case ChargeStatusType.Completed:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Charging and discharging process completed"
				});
				break;
			case ChargeStatusType.Pause:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Charging and discharging process pause"
				});
				break;
			case ChargeStatusType.Running:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Charging and discharging in process"
				});
				break;
			case ChargeStatusType.Fault:
			case ChargeStatusType.Protect:
			case ChargeStatusType.Warn:
				this.ProExceptionStop?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_Execute_Condition_ManualStopCharge, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Abnormal stop of charging and discharging"));
				break;
			case ChargeStatusType.ManualStop:
				this.ProExceptionStop?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_ChargeSystemError, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Manual stop of charging and discharging"));
				break;
			case ChargeStatusType.EmergencyStop:
				this.ProExceptionStop?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_ChargeSystemError, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Emergency stop of charging and discharging"));
				break;
			case ChargeStatusType.StayBy:
				break;
			}
		}

		public virtual Result ChargeComplete(int status)
		{
			ChargeStatus = (ChargeStatusType)status;
			return Result.SetSuccess();
		}

		public virtual Result ChargeDataReport(IEnumerable<ApiChargeData> datas)
		{
			if (!datas.Any())
			{
				return Result.SetErr(ErrCode.ProExecuteService_ChargeDataReport_Condition_DataIsNull, "Datas is null");
			}
			foreach (ApiChargeData data in datas)
			{
				VariableCache.AddOrUpdate(data.Key, data.Value, (string key, string val) => data.Value);
			}
			return Result.SetSuccess();
		}

		public void TaskWait(string taskName)
		{
			throw new NotImplementedException();
		}

		public void TaskWaitAll()
		{
			throw new NotImplementedException();
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class RoleService : IRoleService
	{
		private protected readonly IDbContext ctx;

		public RoleService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual IList<Permission> QueryPermissionsList(Expression<Func<Role, bool>> match)
		{
			return (from m in (from m in ctx.Query_Expression(match).SelectMany((Role m) => m.Permissions)
					group m by m.PermissionId).ToList()
				select m.FirstOrDefault()).ToList();
		}

		public virtual IEnumerable<Role> GetRoleList()
		{
			return ctx.Db<Role>();
		}

		public virtual IEnumerable<PageConfig> GetAllPageConfig()
		{
			return ctx.Db<PageConfig>();
		}

		public virtual IEnumerable<ActionEntity> GetAllActionEntity()
		{
			return ctx.Db<ActionEntity>();
		}

		public virtual void AddOneRole(Role role)
		{
			ctx.Insert_Single(role);
		}

		public virtual bool DeleteRoles(IEnumerable<string> ids)
		{
			return ctx.Delete_Many<Role>(ids);
		}

		public virtual bool ReplaceOneRole(Role role)
		{
			return ctx.SetEntity_Single(role);
		}

		public virtual IEnumerable<Role> QueryRolesById(IEnumerable<string> ids)
		{
			return ctx.Query_Expression((Role m) => ids.Contains<string>(((object)m._id).ToString()));
		}

		public virtual Role GetOneRoleByName(Role role)
		{
			return ctx.Query_SingleExpression((Role m) => m.Name == role.Name);
		}
	}
	public class SchemeService : ISchemeService
	{
		private IDbContext ctx;

		public SchemeService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual IEnumerable<string> GetSchemeNames()
		{
			return (from m in ctx.Db<Scheme>()
				select m.SchemeName).ToList();
		}

		public IEnumerable<string> GetFunctionalMethods()
		{
			return new List<string> { "GoOn", "RepTest", "RepTest&GoOn" };
		}

		public virtual IEnumerable<Scheme> GetSchemeList()
		{
			return ctx.Db<Scheme>();
		}

		public virtual IEnumerable<Scheme> QuerySchemeList(Expression<Func<Scheme, bool>> match)
		{
			return ctx.Query_Expression(match);
		}

		public virtual Scheme GetSingleSchemeByName(string schemeName)
		{
			return ctx.Query_SingleExpression((Scheme m) => m.SchemeName == schemeName);
		}

		public virtual Scheme GetSingleSchemeByPN(string pn)
		{
			return ctx.Query_SingleExpression((Scheme m) => m.PN == pn);
		}

		public virtual Scheme GetSingleSchemeByBarcodeRule(string rule)
		{
			return ctx.Query_SingleExpression((Scheme m) => m.BarcodeRule == rule);
		}

		public virtual bool SetSingleScheme(Scheme scheme)
		{
			return ctx.SetEntity_Single(scheme, isUpsert: true);
		}

		public virtual bool SetSchemeCategory(IEnumerable<Scheme> schemes)
		{
			return ctx.SetEntity_Many(schemes, isUpsert: true);
		}

		public virtual bool DelSingleScheme(Scheme scheme)
		{
			return ctx.Delete_Single<Scheme>(scheme.BlockId);
		}

		public virtual bool DelManySchemeByCategory(string category)
		{
			return ctx.Delete_Expression((Scheme m) => m.Category == category);
		}

		public virtual IEnumerable<string> GetChargeSchemeNames()
		{
			return (from m in ctx.Db<ChargeScheme>()
				select m.SchemeName).ToList();
		}

		public virtual IEnumerable<ChargeScheme> GetChargeSchemeList()
		{
			return ctx.Db<ChargeScheme>();
		}

		public virtual IEnumerable<ChargeScheme> QueryChargeSchemeList(Expression<Func<ChargeScheme, bool>> match)
		{
			return ctx.Query_Expression(match);
		}

		public virtual ChargeScheme GetSingleChargeSchemeByName(string schemeName)
		{
			return ctx.Query_SingleExpression((ChargeScheme m) => m.SchemeName == schemeName);
		}

		public virtual ChargeScheme GetSingleChargeSchemeByPN(string pn)
		{
			return ctx.Query_SingleExpression((ChargeScheme m) => m.PN == pn);
		}

		public virtual ChargeScheme GetSingleChargeSchemeByBarcodeRule(string rule)
		{
			return ctx.Query_SingleExpression((ChargeScheme m) => m.BarcodeRule == rule);
		}

		public virtual bool SetSingleChargeScheme(ChargeScheme scheme)
		{
			return ctx.SetEntity_Single(scheme, isUpsert: true);
		}

		public virtual bool SetChargeSchemeCategory(IEnumerable<ChargeScheme> schemes)
		{
			return ctx.SetEntity_Many(schemes, isUpsert: true);
		}

		public virtual bool DelSingleChargeScheme(ChargeScheme scheme)
		{
			return ctx.Delete_Single<ChargeScheme>(scheme.BlockId);
		}

		public virtual bool DelManyChargeSchemeByCategory(string category)
		{
			return ctx.Delete_Expression((ChargeScheme m) => m.Category == category);
		}

		public virtual IEnumerable<DeviceViewModel> GetAllEnableDevices()
		{
			List<DeviceViewModel> list = new List<DeviceViewModel>();
			try
			{
				List<Device> list2 = ctx.Query_Expression((Device m) => m.IsEnable);
				foreach (Device item in list2)
				{
					list.Add(new DeviceViewModel
					{
						DeviceId = item._id,
						_DeviceId = item._id.ToString(),
						DeviceName = item.DevName,
						CommnuicationType = item.CommnuicationType
					});
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SchemeService_GetAllEnableDevices_Exception_SystemError, ex.ToString());
			}
			return list;
		}

		public Instruction GetSingleInstructionById(string id)
		{
			return ctx.Query_SingleExpression((Instruction m) => ((object)m._id).ToString() == id);
		}

		public virtual IEnumerable<Instruction> GetInstructions()
		{
			IEnumerable<Instruction> enumerable = from idx in ctx.Db<Instruction_Index>()
				join data in ctx.Db<Instruction>() on idx.InstructionId equals data.BlockId
				orderby idx.Index
				select data;
			if (enumerable.Any())
			{
				return enumerable;
			}
			return ctx.Db<Instruction>();
		}

		public virtual IEnumerable<Instruction> QueryInstructions(Expression<Func<Instruction, bool>> match)
		{
			return ctx.Query_Expression(match);
		}

		public virtual IEnumerable<string> GetAnalyzeMethods()
		{
			return AnalyzeMethod.AnalyzeMethods();
		}

		public virtual bool SetInstruction(Instruction instruction)
		{
			Instruction_Index instruction_Index = ctx.Query_SingleExpression((Instruction_Index m) => m.InstructionId == ((object)instruction._id).ToString());
			if (instruction_Index == null)
			{
				ctx.Insert_Single(new Instruction_Index
				{
					InstructionId = instruction.BlockId,
					Index = ctx.Db<Instruction_Index>().Count()
				});
			}
			return ctx.SetEntity_Single(instruction, isUpsert: true);
		}

		public virtual bool SetInstructions(IEnumerable<Instruction> instructions)
		{
			ctx.Delete_Expression((Instruction_Index m) => true);
			List<Instruction_Index> index = new List<Instruction_Index>();
			int idx = 0;
			instructions = instructions.Union(ctx.Db<Instruction>());
			IEnumerable<string> enumerable = instructions.Select((Instruction m) => m.Category).Distinct();
			foreach (string item2 in enumerable)
			{
				instructions.Where((Instruction m) => m.Category == item2).ToList().ForEach(delegate(Instruction item)
				{
					index.Add(new Instruction_Index
					{
						InstructionId = item.BlockId,
						Index = idx
					});
					idx++;
				});
			}
			ctx.SetEntity_Many(index, isUpsert: true);
			return ctx.SetEntity_Many(instructions, isUpsert: true);
		}

		public virtual bool DelInstruction(Instruction instruction)
		{
			return ctx.Delete_Single<Instruction>(instruction.BlockId);
		}

		public virtual bool ReNameInstructionCategory(IEnumerable<Instruction> instructions)
		{
			return ctx.SetEntity_Many(instructions);
		}

		public virtual bool DelInstructionCategory(IEnumerable<Instruction> instructions)
		{
			return ctx.Delete_Many(instructions);
		}
	}
	public class SxChargeExecuteService : IChargeExecuteService, IExecuteService, INotifyPropertyChanged
	{
		private protected readonly IDbContext ctx;

		private protected readonly Temp_MySql mySql;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsOnline>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MappingId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CancellationTokenSource <TokenSource>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private TimeSpan <TotalTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CommandCache>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsMessageboxShow>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Channel>k__BackingField;

		private SXChargeComm chargeDevice;

		private string masterIp = string.Empty;

		private string addr = string.Empty;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MappingName>k__BackingField;

		private int timeout = 2000;

		protected ChargeBeginTest begin;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CurrentStepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeScheme <TestScheme>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SxChargeScheme <SxScheme>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Dictionary<int, List<SxCutContditionParameter>> <CusCutConditions>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private GlobalCondition <GlobalCondition>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ConcurrentDictionary<string, string> <VariableCache>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeStatusType <ChargeStatus>k__BackingField;

		protected List<ChargeInstruction> CycleInstructions = new List<ChargeInstruction>();

		private object locker = new object();

		public IChargeExecuteService.ProCompletedEventHandler ProCompleted;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <CanCacheIds>k__BackingField;

		private bool InCtrl = false;

		private SemaphoreSlim Semaphore_Control = new SemaphoreSlim(0);

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SxResultOfExecution <ControlResult>k__BackingField;

		private SemaphoreSlim Semaphore_StepInfo = new SemaphoreSlim(0);

		private SemaphoreSlim Semaphore_DeviceInfo = new SemaphoreSlim(0);

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SxChargeStepInfo <StepInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SxDeviceInfo <DeviceInfo>k__BackingField;

		public bool IsOnline
		{
			[CompilerGenerated]
			get
			{
				return <IsOnline>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsOnline>k__BackingField != value)
				{
					<IsOnline>k__BackingField = value;
					OnIsOnlineChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsOnline);
				}
			}
		}

		public string MappingId
		{
			[CompilerGenerated]
			get
			{
				return <MappingId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MappingId>k__BackingField, value, StringComparison.Ordinal))
				{
					<MappingId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MappingId);
				}
			}
		}

		public CancellationTokenSource TokenSource
		{
			[CompilerGenerated]
			get
			{
				return <TokenSource>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TokenSource>k__BackingField, value))
				{
					<TokenSource>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TokenSource);
				}
			}
		}

		public DateTime StartTime
		{
			[CompilerGenerated]
			get
			{
				return <StartTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<StartTime>k__BackingField, value))
				{
					<StartTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTime);
				}
			}
		}

		public TimeSpan TotalTime
		{
			[CompilerGenerated]
			get
			{
				return <TotalTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!TimeSpan.Equals(<TotalTime>k__BackingField, value))
				{
					<TotalTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalTime);
				}
			}
		}

		public string CommandCache
		{
			[CompilerGenerated]
			get
			{
				return <CommandCache>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CommandCache>k__BackingField, value, StringComparison.Ordinal))
				{
					<CommandCache>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommandCache);
				}
			}
		}

		public bool IsMessageboxShow
		{
			[CompilerGenerated]
			get
			{
				return <IsMessageboxShow>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsMessageboxShow>k__BackingField != value)
				{
					<IsMessageboxShow>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsMessageboxShow);
				}
			}
		}

		public int Channel
		{
			[CompilerGenerated]
			get
			{
				return <Channel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Channel>k__BackingField != value)
				{
					<Channel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channel);
				}
			}
		}

		public string MappingName
		{
			[CompilerGenerated]
			get
			{
				return <MappingName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MappingName>k__BackingField, value, StringComparison.Ordinal))
				{
					<MappingName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MappingName);
				}
			}
		}

		public string Index_FK
		{
			[CompilerGenerated]
			get
			{
				return <Index_FK>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Index_FK>k__BackingField, value, StringComparison.Ordinal))
				{
					<Index_FK>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index_FK);
				}
			}
		} = string.Empty;


		private int CurrentStepIndex
		{
			[CompilerGenerated]
			get
			{
				return <CurrentStepIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CurrentStepIndex>k__BackingField != value)
				{
					<CurrentStepIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentStepIndex);
				}
			}
		} = 0;


		public ChargeScheme TestScheme
		{
			[CompilerGenerated]
			get
			{
				return <TestScheme>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TestScheme>k__BackingField, value))
				{
					<TestScheme>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestScheme);
				}
			}
		}

		public SxChargeScheme SxScheme
		{
			[CompilerGenerated]
			get
			{
				return <SxScheme>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<SxScheme>k__BackingField, value))
				{
					<SxScheme>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SxScheme);
				}
			}
		}

		public string Barcode
		{
			[CompilerGenerated]
			get
			{
				return <Barcode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Barcode>k__BackingField, value, StringComparison.Ordinal))
				{
					<Barcode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Barcode);
				}
			}
		}

		public Dictionary<int, List<SxCutContditionParameter>> CusCutConditions
		{
			[CompilerGenerated]
			get
			{
				return <CusCutConditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CusCutConditions>k__BackingField, value))
				{
					<CusCutConditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CusCutConditions);
				}
			}
		} = new Dictionary<int, List<SxCutContditionParameter>>();


		public GlobalCondition GlobalCondition
		{
			[CompilerGenerated]
			get
			{
				return <GlobalCondition>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<GlobalCondition>k__BackingField, value))
				{
					<GlobalCondition>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.GlobalCondition);
				}
			}
		}

		public ConcurrentDictionary<string, string> VariableCache
		{
			[CompilerGenerated]
			get
			{
				return <VariableCache>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<VariableCache>k__BackingField, value))
				{
					<VariableCache>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VariableCache);
				}
			}
		} = new ConcurrentDictionary<string, string>();


		public ChargeStatusType ChargeStatus
		{
			[CompilerGenerated]
			get
			{
				return <ChargeStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChargeStatus>k__BackingField != value)
				{
					<ChargeStatus>k__BackingField = value;
					OnChargeStatusChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeStatus);
				}
			}
		}

		public List<string> CanCacheIds
		{
			[CompilerGenerated]
			get
			{
				return <CanCacheIds>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CanCacheIds>k__BackingField, value))
				{
					<CanCacheIds>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CanCacheIds);
				}
			}
		} = new List<string>();


		private SxResultOfExecution ControlResult
		{
			[CompilerGenerated]
			get
			{
				return <ControlResult>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ControlResult>k__BackingField, value))
				{
					<ControlResult>k__BackingField = value;
					OnControlResultChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ControlResult);
				}
			}
		}

		private SxChargeStepInfo StepInfo
		{
			[CompilerGenerated]
			get
			{
				return <StepInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<StepInfo>k__BackingField, value))
				{
					<StepInfo>k__BackingField = value;
					OnStepInfoChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepInfo);
				}
			}
		}

		private SxDeviceInfo DeviceInfo
		{
			[CompilerGenerated]
			get
			{
				return <DeviceInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<DeviceInfo>k__BackingField, value))
				{
					<DeviceInfo>k__BackingField = value;
					OnDeviceInfoChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceInfo);
				}
			}
		}

		public ChanStatusType Status
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				if (Status == value)
				{
					return;
				}
				throw new NotImplementedException();
			}
		}

		public event IChargeExecuteService.ResultOfExecutionEventHandler ResultOfExecution;

		event IChargeExecuteService.ResultOfExecutionEventHandler IChargeExecuteService.ResultOfExecution
		{
			add
			{
				lock (locker)
				{
					ResultOfExecution += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ResultOfExecution -= value;
				}
			}
		}

		public event IChargeExecuteService.ExecuteInfoEventHandler ExecuteInfo;

		event IChargeExecuteService.ExecuteInfoEventHandler IChargeExecuteService.ExecuteInfo
		{
			add
			{
				lock (locker)
				{
					ExecuteInfo += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ExecuteInfo -= value;
				}
			}
		}

		public event IChargeExecuteService.ProWarnEventHandler ProWarn;

		event IChargeExecuteService.ProWarnEventHandler IChargeExecuteService.ProWarn
		{
			add
			{
				lock (locker)
				{
					ProWarn += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProWarn -= value;
				}
			}
		}

		public event IChargeExecuteService.ProtectEventHandler Protect;

		event IChargeExecuteService.ProtectEventHandler IChargeExecuteService.Protect
		{
			add
			{
				lock (locker)
				{
					Protect += value;
				}
			}
			remove
			{
				lock (locker)
				{
					Protect -= value;
				}
			}
		}

		public event IChargeExecuteService.FaultEventHandler Fault;

		event IChargeExecuteService.FaultEventHandler IChargeExecuteService.Fault
		{
			add
			{
				lock (locker)
				{
					Fault += value;
				}
			}
			remove
			{
				lock (locker)
				{
					Fault -= value;
				}
			}
		}

		event IChargeExecuteService.ProCompletedEventHandler IChargeExecuteService.ProCompleted
		{
			add
			{
				lock (locker)
				{
					ProCompleted = (IChargeExecuteService.ProCompletedEventHandler)Delegate.Combine(ProCompleted, value);
				}
			}
			remove
			{
				lock (locker)
				{
					ProCompleted = (IChargeExecuteService.ProCompletedEventHandler)Delegate.Remove(ProCompleted, value);
				}
			}
		}

		public event IChargeExecuteService.DisplayValEventHandler DisplayVal;

		event IChargeExecuteService.DisplayValEventHandler IChargeExecuteService.DisplayVal
		{
			add
			{
				lock (locker)
				{
					DisplayVal += value;
				}
			}
			remove
			{
				lock (locker)
				{
					DisplayVal -= value;
				}
			}
		}

		public event IChargeExecuteService.DataReportEventHandler DataReport;

		event IChargeExecuteService.DataReportEventHandler IChargeExecuteService.DataReport
		{
			add
			{
				lock (locker)
				{
					DataReport += value;
				}
			}
			remove
			{
				lock (locker)
				{
					DataReport -= value;
				}
			}
		}

		public event IChargeExecuteService.DoStdMethodEventHandler DoStdMethod;

		event IChargeExecuteService.DoStdMethodEventHandler IChargeExecuteService.DoStdMethod
		{
			add
			{
				lock (locker)
				{
					DoStdMethod += value;
				}
			}
			remove
			{
				lock (locker)
				{
					DoStdMethod -= value;
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public SxChargeExecuteService(IDbContext ctx, Temp_MySql mySql)
		{
			this.ctx = ctx;
			this.mySql = mySql;
		}

		public SxChargeExecuteService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		private void OnChargeStatusChanged()
		{
			if (new List<ChargeStatusType>
			{
				ChargeStatusType.Completed,
				ChargeStatusType.Warn,
				ChargeStatusType.Protect,
				ChargeStatusType.Fault,
				ChargeStatusType.ManualStop,
				ChargeStatusType.EmergencyStop
			}.Contains(ChargeStatus))
			{
				TokenSource.Cancel();
				if (ChargeStatus == ChargeStatusType.Completed)
				{
					ProCompleted?.Invoke(this, new ChargeTransmitDataModel
					{
						DataType = ChargeTransmitDataType.Completed,
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Process completed"
					});
				}
			}
		}

		private void OnSchemeChanged()
		{
			GlobalCondition = SxScheme?.GlobalCondition;
		}

		private void OnIsOnlineChanged()
		{
			if (IsOnline)
			{
			}
		}

		public Result RegisterChargeChannel(ChargeDeviceMapping mapping)
		{
			if (chargeDevice != null)
			{
				return Result.SetSuccess();
			}
			lock (locker)
			{
				chargeDevice = DeviceManage.Instances.GetDevice(mapping.ChargeDevice._DeviceId) as SXChargeComm;
				if (chargeDevice == null)
				{
					return Result.SetErr(ErrCode.SxChargeService_RegisterChargeChannel_Commnuication_DeviceNotFound, "Charge device [" + mapping.ChargeDevice.DeviceName + "] not found");
				}
				IsOnline = true;
				TokenSource = new CancellationTokenSource();
				masterIp = chargeDevice.MasterIp;
				addr = chargeDevice.Address;
				if (int.TryParse(chargeDevice.Channel, out var result))
				{
					Channel = result;
					MappingId = mapping.BlockId;
				}
				MappingName = mapping.MappingMaster + "_" + mapping.MappingName;
				MountEvent();
				return Result.SetSuccess();
			}
		}

		public Result UnregisterChargeChannel()
		{
			TokenSource?.Cancel();
			if (chargeDevice != null)
			{
				UnmountEvent();
				DeviceManage.Instances.DisposeDevice(chargeDevice.DevID);
			}
			return Result.SetSuccess();
		}

		public Result Online()
		{
			IsOnline = true;
			return Result.SetSuccess();
		}

		public Result Offline()
		{
			IsOnline = false;
			return Result.SetSuccess();
		}

		public virtual DBC DbcDetail(string id)
		{
			return ctx.Query_SingleExpression((DBC x) => ((object)x._id).ToString() == id);
		}

		protected void GloablProtected(SxRealTimeData data)
		{
			if (!new List<ChargeStatusType>
			{
				ChargeStatusType.Running,
				ChargeStatusType.Pause,
				ChargeStatusType.WaitForTemperature
			}.Contains(ChargeStatus))
			{
				return;
			}
			List<GlobalCondition.GlobalConditionItem> list = GlobalCondition?.GlobalConditionItems.Where((GlobalCondition.GlobalConditionItem x) => x.Enable || !string.IsNullOrWhiteSpace(x.Value)).ToList();
			if (list == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = data.Current >= 0.0;
			foreach (GlobalCondition.GlobalConditionItem item in list)
			{
				switch (item.Key)
				{
				case "Volt_UpperLimit":
					if (data.Voltage >= double.Parse(item.Value))
					{
						this.Protect?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.ProtectInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Global: Voltage( {data.Voltage} V ) exceeds the upper limit( {item.Value} V )"
						});
						flag = true;
					}
					break;
				case "Volt_LowerLimit":
					if (data.Voltage <= double.Parse(item.Value))
					{
						this.Protect?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.ProtectInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Global: Voltage( {data.Voltage} V ) below lower limit( {item.Value} V )"
						});
						flag = true;
					}
					break;
				case "Curr_UpperLimit":
					if (data.Current >= double.Parse(item.Value))
					{
						this.Protect?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.ProtectInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Global: Current( {data.Current} A ) exceeds the upper limit( {item.Value} A )"
						});
						flag = true;
					}
					break;
				case "Curr_LowerLimit":
					if (data.Current <= double.Parse(item.Value))
					{
						this.Protect?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.ProtectInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Global: Current( {data.Current} A ) exceeds the upper limitit( {item.Value} A )"
						});
						flag = true;
					}
					break;
				case "Power_UpperLimit":
					if (data.Voltage * data.Current >= double.Parse(item.Value))
					{
						this.Protect?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.ProtectInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Global: Power( {data.Voltage * data.Current} W ) exceeds the upper limit( {item.Value} W )"
						});
						flag = true;
					}
					break;
				case "Power_LowerLimit":
					if (data.Voltage * data.Current <= double.Parse(item.Value))
					{
						this.Protect?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.ProtectInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Global: Power( {data.Voltage * data.Current} W ) below lower limit( {item.Value} W )"
						});
						flag = true;
					}
					break;
				case "VoltFall_CC":
					if (data.Stepname == 17)
					{
					}
					break;
				case "VoltRamp_CCD":
					if (data.Stepname == 33)
					{
					}
					break;
				case "CurrRamp_CV":
					if (data.Stepname == 18)
					{
					}
					break;
				case "Volt_RampLimit":
					if (data.Stepname == 1)
					{
					}
					break;
				case "Volt_FallLimit":
					if (data.Stepname == 1)
					{
					}
					break;
				case "Capacity_UpperLimit_Charge":
					if (!new List<int> { 17, 18, 19, 20, 21 }.Contains(data.Stepname) && flag2)
					{
					}
					break;
				case "Capacity_UpperLimit_Discharge":
					if (!(!new List<int> { 33, 34, 35, 36, 37 }.Contains(data.Stepname) && flag2))
					{
					}
					break;
				}
				if (flag)
				{
					ChargeStatus = ChargeStatusType.Protect;
					break;
				}
			}
		}

		protected async void CutCondition()
		{
			if (!new List<ChargeStatusType>
			{
				ChargeStatusType.Running,
				ChargeStatusType.Pause,
				ChargeStatusType.WaitForTemperature
			}.Contains(ChargeStatus) || CusCutConditions == null || !CusCutConditions.TryGetValue(CurrentStepIndex, out var conditions))
			{
				return;
			}
			bool result = false;
			decimal v1 = default(decimal);
			decimal v2 = default(decimal);
			StringBuilder formula = new StringBuilder();
			List<SxCutContditionParameter> _conditions = conditions.DeepClone<List<SxCutContditionParameter>>();
			_conditions.Reverse();
			foreach (SxCutContditionParameter condition in conditions)
			{
				if (VariableCache.TryGetValue(condition.MainCutPara.Replace("[", string.Empty).Replace("]", string.Empty), out var val))
				{
					switch (condition.CutSign)
					{
					case CutSignType.大于:
						if (decimal.TryParse(val, out v1) && decimal.TryParse(condition.Value1, out v2))
						{
							result = v1 > v2;
							formula.Insert(0, $"{((condition.CutLogic == CutLogicType.OR) ? string.Empty : " && ")}[{condition.MainCutPara}]: {val} > {condition.Value1}");
							break;
						}
						this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.WarnInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Abnormal judgment formula '[{condition.MainCutPara}] > {condition.Value1}'"
						});
						return;
					case CutSignType.小于:
						if (decimal.TryParse(val, out v1) && decimal.TryParse(condition.Value1, out v2))
						{
							result = v1 < v2;
							formula.Insert(0, $"{((condition.CutLogic == CutLogicType.OR) ? string.Empty : " && ")}[{condition.MainCutPara}]: {val} < {condition.Value1}");
							break;
						}
						this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.WarnInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Abnormal judgment formula '[{condition.MainCutPara}] < {condition.Value1}'"
						});
						return;
					case CutSignType.大于等于:
						if (decimal.TryParse(val, out v1) && decimal.TryParse(condition.Value1, out v2))
						{
							result = v1 >= v2;
							formula.Insert(0, $"{((condition.CutLogic == CutLogicType.OR) ? string.Empty : " && ")}[{condition.MainCutPara}]: {val} >= {condition.Value1}");
							break;
						}
						this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.WarnInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Abnormal judgment formula '[{condition.MainCutPara}] >= {condition.Value1}'"
						});
						return;
					case CutSignType.小于等于:
						if (decimal.TryParse(val, out v1) && decimal.TryParse(condition.Value1, out v2))
						{
							result = v1 <= v2;
							formula.Insert(0, $"{((condition.CutLogic == CutLogicType.OR) ? string.Empty : " && ")}[{condition.MainCutPara}]: {val} <= {condition.Value1}");
							break;
						}
						this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.WarnInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Abnormal judgment formula '[{condition.MainCutPara}] <= {condition.Value1}'"
						});
						return;
					case CutSignType.等于:
						result = val == condition.Value1 || (decimal.TryParse(val, out v1) && decimal.TryParse(condition.Value1, out v2) && v1 == v2);
						formula.Insert(0, $"{((condition.CutLogic == CutLogicType.OR) ? string.Empty : " && ")}[{condition.MainCutPara}]: {val} = {condition.Value1}");
						break;
					}
					if (!result)
					{
						formula.Clear();
						continue;
					}
					if (condition.CutLogic == CutLogicType.AND)
					{
						continue;
					}
					this.ExecuteInfo?.Invoke(this, new ChargeTransmitDataModel
					{
						DataType = ChargeTransmitDataType.ExecuteInfo,
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {formula}({result}), execute logic '{condition.CutLogic}'"
					});
					this.ExecuteInfo?.Invoke(this, new ChargeTransmitDataModel
					{
						DataType = ChargeTransmitDataType.ExecuteInfo,
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Start executing preset actions [{condition.StepNext}]"
					});
					if (condition.StepNext == StepNextType.Instruction)
					{
						await ExecuteChargeInstruction(condition.Instruction);
					}
					else
					{
						switch (condition.StepNext)
						{
						case StepNextType.Next:
							if (InCtrl)
							{
								return;
							}
							InCtrl = true;
							if (!JumpChargeStep(CurrentStepIndex + 1).IsSuccess)
							{
							}
							InCtrl = false;
							break;
						case StepNextType.End:
							if (InCtrl)
							{
								return;
							}
							InCtrl = true;
							if (!StopChargeProcess().IsSuccess)
							{
								return;
							}
							InCtrl = false;
							ChargeStatus = ChargeStatusType.Completed;
							break;
						case StepNextType.Pause:
							if (!PauseChargeProcess().IsSuccess)
							{
								return;
							}
							ChargeStatus = ChargeStatusType.Pause;
							break;
						case StepNextType.Protect:
							if (!StopChargeProcess().IsSuccess)
							{
								return;
							}
							ChargeStatus = ChargeStatusType.Protect;
							this.Protect?.Invoke(this, new ChargeTransmitDataModel
							{
								DataType = ChargeTransmitDataType.ProtectInfo,
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: CutCondition: {formula}"
							});
							break;
						case StepNextType.Step:
						{
							if (InCtrl)
							{
								return;
							}
							InCtrl = true;
							if (int.TryParse(condition.Value2, out var des) && !JumpChargeStep(des).IsSuccess)
							{
								return;
							}
							InCtrl = false;
							break;
						}
						}
					}
				}
				val = null;
			}
		}

		public virtual Result AnalyzeCommandVar(Instruction instruction, Command command, string recByte)
		{
			if (command.Variables.Any())
			{
				try
				{
					foreach (Variable cmdVal in command.Variables)
					{
						Variable disVal = instruction.Variables.FirstOrDefault((Variable m) => m.Key == cmdVal.Key);
						if (disVal != null)
						{
							disVal.OriVal = recByte;
							if (!disVal.VarAnalyze())
							{
								return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Condition_VarAnalyzeFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Method({cmdVal.AnalyzeMethod}) exception", cmdVal.AnalyzeMethod);
							}
							this.ExecuteInfo?.Invoke(this, new ChargeTransmitDataModel
							{
								DataType = ChargeTransmitDataType.ExecuteInfo,
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {disVal.DisplayName} original: {disVal.OriVal}"
							});
							VariableCache.AddOrUpdate(disVal.DisplayName, disVal.Val, (string key, string val) => disVal.Val);
							this.ExecuteInfo?.Invoke(this, new ChargeTransmitDataModel
							{
								DataType = ChargeTransmitDataType.ExecuteInfo,
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {disVal.DisplayName}: {disVal.Val}"
							});
							if (disVal.IsDisplay)
							{
								this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.Peripheral,
									JsonData = JsonConvert.SerializeObject(new ChargePeripheralData
									{
										DeviceId = command.DeviceId,
										Key = disVal.Key,
										Value = disVal.Val + " " + disVal.Unit
									})
								});
							}
						}
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
					return Result.SetErr(ErrCode.None, ex.Message);
				}
			}
			return Result.SetSuccess();
		}

		public virtual Result AnalyzeCusVar(Instruction instruction)
		{
			IEnumerable<Variable> enumerable = instruction.Variables.Where((Variable m) => string.IsNullOrWhiteSpace(m.Key));
			if (enumerable.Any())
			{
				try
				{
					foreach (Variable variable in enumerable)
					{
						string text = DynamicCalc(variable.CusValFormula);
						this.ExecuteInfo?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.ExecuteInfo,
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {variable.DisplayName} original: {text}"
						});
						if (double.TryParse(text, out var result))
						{
							text = result.ToString(variable.Reserved);
						}
						if (!string.IsNullOrEmpty(text))
						{
							variable.Val = text;
							VariableCache.AddOrUpdate(variable.DisplayName, variable.Val, (string key, string val) => variable.Val);
						}
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_AnalyzeCusVar_Exception_SystemError, ex.ToString());
					return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCusVar_Exception_SystemError, ex.Message);
				}
			}
			return Result.SetSuccess();
		}

		private string DynamicCalc(string expression)
		{
			expression = ExtensionServicesMethod.AnalyzeExpression_String(expression, VariableCache);
			if (expression.Contains('['))
			{
				return string.Empty;
			}
			try
			{
				using V8ScriptEngine v8ScriptEngine = new V8ScriptEngine();
				object obj = v8ScriptEngine.Evaluate(expression);
				return Convert.ToString(obj);
			}
			catch
			{
				return string.Empty;
			}
		}

		private Result CheckControlResult(bool waitResult = true, int _timeout = 0)
		{
			if (!waitResult)
			{
				return Result.SetSuccess();
			}
			if (Semaphore_Control.Wait((_timeout > 0) ? _timeout : timeout))
			{
				return ControlResult.IsOK ? Result.SetSuccess() : Result.SetErr(ErrCode.None, ControlResult.Message);
			}
			return Result.SetErr(ErrCode.None, "Timeout");
		}

		private void OnControlResultChanged()
		{
			if (ControlResult != null)
			{
				Semaphore_Control.Release();
			}
		}

		private Result CheckStepInfoResult(bool waitResult = true)
		{
			if (!waitResult)
			{
				return Result.SetSuccess();
			}
			if (Semaphore_StepInfo.Wait(timeout, TokenSource.Token))
			{
				return Result.SetSuccess(StepInfo);
			}
			return Result.SetErr(ErrCode.None, "Timeout");
		}

		private Result CheckDeviceInfoResult(bool waitResult = true)
		{
			if (!waitResult)
			{
				return Result.SetSuccess();
			}
			if (Semaphore_DeviceInfo.Wait(timeout, TokenSource.Token))
			{
				return Result.SetSuccess(DeviceInfo);
			}
			return Result.SetErr(ErrCode.None, "Timeout");
		}

		private void OnStepInfoChanged()
		{
			if (StepInfo != null)
			{
				Semaphore_StepInfo.Release();
			}
		}

		private void OnDeviceInfoChanged()
		{
			if (DeviceInfo != null)
			{
				Semaphore_DeviceInfo.Release();
			}
		}

		public Result InitProcess(ChargeBeginTest beginTest)
		{
			if (!IsOnline || new List<ChargeStatusType>
			{
				ChargeStatusType.Protect,
				ChargeStatusType.Fault,
				ChargeStatusType.EmergencyStop
			}.Contains(ChargeStatus))
			{
				return Result.SetErr(ErrCode.None, $"{ChargeStatus}");
			}
			CusCutConditions.Clear();
			begin = beginTest;
			if (TokenSource.IsCancellationRequested)
			{
				TokenSource = new CancellationTokenSource();
			}
			Index_FK = Guid.NewGuid().ToString();
			TestScheme = ctx.Query_SingleExpression((ChargeScheme x) => ((object)x._id).ToString() == begin.SchemeId);
			if (TestScheme == null)
			{
				return Result.SetErr(ErrCode.None, "Process[" + begin.SchemeId + "] not found");
			}
			SxScheme = JsonConvert.DeserializeObject<SxChargeScheme>(TestScheme.ChargeSteps, new JsonSerializerSettings
			{
				ObjectCreationHandling = ObjectCreationHandling.Replace
			});
			if (SxScheme == null)
			{
				return Result.SetErr(ErrCode.None, "Process[" + TestScheme.SchemeName + "] exception");
			}
			if (!string.IsNullOrWhiteSpace(begin.Barcode))
			{
				Barcode = beginTest.Barcode;
				VariableCache.AddOrUpdate("Barcode", Barcode, (string key, string val) => Barcode);
				SxScheme.Barcode = Barcode;
			}
			SxScheme.Steps = new ObservableCollection<SxChargeStep>(from x in SxScheme.Steps
				where x.Enable
				orderby x.StepIndex
				select x);
			int num = 1;
			foreach (SxChargeStep step in SxScheme.Steps)
			{
				step.StepIndex = num++;
			}
			if (!ConvertProcess())
			{
				return Result.SetErr(ErrCode.None, "Process[" + TestScheme.SchemeName + "] analyze exception");
			}
			return Result.SetSuccess(Index_FK);
		}

		public virtual async Task ExecuteTrigger()
		{
			if (!CycleInstructions.Any())
			{
				await Task.CompletedTask;
				return;
			}
			for (int i = 0; i < CycleInstructions.Count; i++)
			{
				if (DateTime.Now >= CycleInstructions[i].NextTime)
				{
					ExecuteChargeInstruction(CycleInstructions[i]);
				}
			}
		}

		public virtual async Task ExecuteChargeInstruction(ChargeInstruction instruction)
		{
			switch (instruction.ExecuteType)
			{
			case ChargeInstructionType.Once:
				await Execute(instruction);
				break;
			case ChargeInstructionType.Abort:
				CycleInstructions.RemoveAll((ChargeInstruction x) => x.Instruction._id == instruction.Instruction._id);
				await Task.CompletedTask;
				break;
			case ChargeInstructionType.Cycle:
				if (!CycleInstructions.Any((ChargeInstruction x) => x.Instruction.InstructionName == instruction.Instruction.InstructionName))
				{
					instruction.NextTime = DateTime.Now;
					CycleInstructions.Add(instruction);
				}
				if (DateTime.Now >= instruction.NextTime)
				{
					await Execute(instruction);
					instruction.NextTime = DateTime.Now.AddMilliseconds(instruction.Cycle);
				}
				await Task.CompletedTask;
				break;
			}
		}

		protected async Task Execute(ChargeInstruction chargeIns)
		{
			IEnumerable<Command> commands = (((from m in chargeIns.Instruction.Commands
				group m by m.BindChannel into m
				select m.Key).ToList().Count > 1) ? chargeIns.Instruction.Commands.Where((Command m) => m.BindChannel == chargeIns.BindChannel) : chargeIns.Instruction.Commands.Where((Command m) => m.BindChannel == 1));
			foreach (Command command in commands)
			{
				if (AppSettings.EolEmergencyStop)
				{
					ChargeStatus = ChargeStatusType.EmergencyStop;
					return;
				}
				this.ExecuteInfo?.Invoke(this, new ChargeTransmitDataModel
				{
					DataType = ChargeTransmitDataType.ExecuteInfo,
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {chargeIns.Instruction.InstructionName}-{command.CommandName}"
				});
				Result reIns3 = command.DoMethod_StdProcess(this);
				if (reIns3.Code < 0)
				{
					ChargeStatus = ChargeStatusType.Warn;
					this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
					{
						DataType = ChargeTransmitDataType.WarnInfo,
						Msg = $"Command [{command.CommandName}], content: {command.Content}, send fail"
					});
					return;
				}
				if (reIns3.Code == 1)
				{
					continue;
				}
				if (reIns3.HasData)
				{
					reIns3 = AnalyzeCommandVar(recByte: ((byte[])reIns3.Data).BytesToBytesStr(), instruction: chargeIns.Instruction, command: command);
					if (reIns3.Code < 0)
					{
						ChargeStatus = ChargeStatusType.Warn;
						this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.WarnInfo,
							Msg = reIns3.Msg
						});
						return;
					}
				}
				reIns3 = AnalyzeCusVar(chargeIns.Instruction);
				if (reIns3.Code >= 0)
				{
					continue;
				}
				ChargeStatus = ChargeStatusType.Warn;
				this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
				{
					DataType = ChargeTransmitDataType.WarnInfo,
					Msg = reIns3.Msg
				});
				return;
			}
			await Task.CompletedTask;
		}

		private bool ConvertProcess()
		{
			try
			{
				foreach (SxChargeStep step in SxScheme.Steps)
				{
					int num = 0;
					while (num < step.CutConditionPara.Count)
					{
						if (!Enum.TryParse<MainCutParaType>(step.CutConditionPara[num].MainCutPara, out var result))
						{
							if (!CusCutConditions.ContainsKey(step.StepIndex))
							{
								CusCutConditions.Add(step.StepIndex, new List<SxCutContditionParameter>());
								CusCutConditions[step.StepIndex].Add(step.CutConditionPara[num]);
								step.CutConditionPara.Remove(step.CutConditionPara[num]);
								continue;
							}
						}
						else
						{
							step.CutConditionPara[num].MainCutPara = ConstValue.SxMainCutParaType[(int)result];
						}
						num++;
					}
				}
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public Result StartChargeProcess(bool waitResult = true, int _timeout = 0)
		{
			Semaphore_Control = new SemaphoreSlim(0);
			Result result = chargeDevice.StartProcess(SxScheme);
			if (!result.IsSuccess)
			{
				return result;
			}
			return CheckControlResult(waitResult, _timeout);
		}

		public Result StopChargeProcess(bool waitResult = true, int _timeout = 0)
		{
			Semaphore_Control = new SemaphoreSlim(0);
			Result result = chargeDevice.StopProcess();
			if (!result.IsSuccess)
			{
				return result;
			}
			return CheckControlResult(waitResult, _timeout);
		}

		public Result PauseChargeProcess(bool waitResult = true, int _timeout = 0)
		{
			Semaphore_Control = new SemaphoreSlim(0);
			Result result = chargeDevice.PauseProcess();
			if (!result.IsSuccess)
			{
				return result;
			}
			return CheckControlResult(waitResult, _timeout);
		}

		public Result ContinueChargeProcess(bool waitResult = true, int _timeout = 0)
		{
			Semaphore_Control = new SemaphoreSlim(0);
			Result result = chargeDevice.ContinueProcess();
			if (!result.IsSuccess)
			{
				return result;
			}
			return CheckControlResult(waitResult, _timeout);
		}

		public Result JumpChargeStep(int stepIndex, bool waitResult = true, int _timeout = 0)
		{
			Semaphore_Control = new SemaphoreSlim(0);
			Result result = chargeDevice.JumpStep(stepIndex);
			if (!result.IsSuccess)
			{
				return result;
			}
			return CheckControlResult(waitResult, _timeout);
		}

		public Result ResetChargeDevice(bool waitResult = true, int _timeout = 0)
		{
			Semaphore_Control = new SemaphoreSlim(0);
			Result result = chargeDevice.ResetDevice();
			if (!result.IsSuccess)
			{
				return result;
			}
			result = CheckControlResult(waitResult, _timeout);
			if (result.IsSuccess)
			{
				ChargeStatus = ChargeStatusType.StayBy;
			}
			return result;
		}

		public Result QueryDeviceInfo(bool waitResult = true)
		{
			Semaphore_DeviceInfo = new SemaphoreSlim(0);
			Result deviceInfo = chargeDevice.GetDeviceInfo();
			if (!deviceInfo.IsSuccess)
			{
				return deviceInfo;
			}
			return CheckDeviceInfoResult(waitResult);
		}

		public Result QueryStepInfo(bool waitResult = true)
		{
			Semaphore_StepInfo = new SemaphoreSlim(0);
			Result stepInfo = chargeDevice.GetStepInfo();
			if (!stepInfo.IsSuccess)
			{
				return stepInfo;
			}
			return CheckStepInfoResult(waitResult);
		}

		private void DataConvert(object sender, byte[] data)
		{
			if (!IsOnline)
			{
				return;
			}
			string @string = Encoding.UTF8.GetString(data);
			if (string.IsNullOrWhiteSpace(@string))
			{
				return;
			}
			string[] array = @string.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					if (string.IsNullOrWhiteSpace(array[i]))
					{
						continue;
					}
					SxChargeDataExchange sxChargeDataExchange = JsonConvert.DeserializeObject<SxChargeDataExchange>(array[i]);
					SxResultOfExecution sxResultOfExecution = new SxResultOfExecution();
					SxBasicRealData sxBasicRealData = new SxBasicRealData();
					string empty = string.Empty;
					switch (sxChargeDataExchange.Cmd)
					{
					case "0301":
					case "0302":
					case "0303":
					case "0304":
					case "0305":
					case "0306":
						try
						{
							sxResultOfExecution = JsonConvert.DeserializeObject<SxResultOfExecution>(sxChargeDataExchange.Jstring);
							if (sxResultOfExecution != null && CheckDataOwn(sxResultOfExecution))
							{
								string text = string.Empty;
								switch (sxChargeDataExchange.Cmd)
								{
								case "0301":
									text = "Start";
									break;
								case "0302":
									text = "Stop";
									break;
								case "0303":
									text = "Pause";
									break;
								case "0304":
									text = "Continue";
									break;
								case "0305":
									text = "Jump";
									break;
								case "0306":
									text = "Reset";
									break;
								}
								this.ExecuteInfo?.Invoke(this, new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.ResultOfExecution,
									ResultOfExecution = new ResultOfExecution
									{
										ExecutionCommand = text,
										IsSuccessfully = sxResultOfExecution.IsOK,
										Message = sxResultOfExecution.Message
									},
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: C&D, {text}: {(sxResultOfExecution.IsOK ? "successfuly" : sxResultOfExecution.Message)}"
								});
								if (sxResultOfExecution.IsOK)
								{
									sxResultOfExecution.Message = text + ": " + (sxResultOfExecution.IsOK ? "successfuly" : sxResultOfExecution.Message);
								}
								ControlResult = sxResultOfExecution;
							}
						}
						catch (Exception ex6)
						{
							this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
							{
								DataType = ChargeTransmitDataType.WarnInfo,
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex6.Message
							});
						}
						break;
					case "0101":
					case "0102":
					case "0103":
						try
						{
							sxBasicRealData = JsonConvert.DeserializeObject<SxBasicRealData>(sxChargeDataExchange.Jstring);
							if (sxBasicRealData == null)
							{
								break;
							}
							if (sxChargeDataExchange.Cmd == "0101")
							{
								sxBasicRealData.ConvertToRealTimeDatas(masterIp).ForEach(delegate(SxRealTimeData data)
								{
									if (CheckDataOwn(data))
									{
										CacheVariable_BasicRealData(data);
										this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
										{
											DataType = ChargeTransmitDataType.SxRealTimeData,
											JsonData = JsonConvert.SerializeObject(data)
										});
									}
								});
							}
							if (sxChargeDataExchange.Cmd == "0102")
							{
								sxBasicRealData.ConvertToAuxRealDatas().ForEach(delegate(SxAuxRealData data)
								{
									if (CheckDataOwn(data))
									{
										CacheVariable_AuxRealData(data);
										this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
										{
											DataType = ChargeTransmitDataType.SxAuxRealData,
											JsonData = JsonConvert.SerializeObject(data)
										});
									}
								});
							}
							if (!(sxChargeDataExchange.Cmd == "0103"))
							{
								break;
							}
							sxBasicRealData.ConvertToBmsRealDatas().ForEach(delegate(SxBmsRealData data)
							{
								if (CheckDataOwn(data))
								{
									Dictionary<string, string> transmitData = CacheVariable_BmsRealData(data);
									this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
									{
										DataType = ChargeTransmitDataType.BmsRealData,
										TransmitData = transmitData
									});
								}
							});
						}
						catch (Exception ex5)
						{
							this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
							{
								DataType = ChargeTransmitDataType.WarnInfo,
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex5.Message
							});
						}
						break;
					case "0401":
						try
						{
							SxDcirRealData sxDcirRealData = JsonConvert.DeserializeObject<SxDcirRealData>(sxChargeDataExchange.Jstring);
							if (sxDcirRealData != null && CheckDataOwn(sxDcirRealData))
							{
								CacheVariable_DcirRealData(sxDcirRealData);
								this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.SxDcirRealData,
									JsonData = JsonConvert.SerializeObject(sxDcirRealData)
								});
							}
						}
						catch (Exception ex4)
						{
							this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
							{
								DataType = ChargeTransmitDataType.WarnInfo,
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex4.Message
							});
						}
						break;
					case "0402":
						try
						{
							SxChargeStepInfo sxChargeStepInfo = JsonConvert.DeserializeObject<SxChargeStepInfo>(sxChargeDataExchange.Jstring);
							if (sxChargeStepInfo != null && CheckDataOwn(sxChargeStepInfo))
							{
								this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.SxChargeStepInfo,
									TransmitData = sxChargeStepInfo.Steps.Select((ChargeStepType x, int idx) => new
									{
										Index = idx.ToString(),
										Value = x.ToString()
									}).ToDictionary(item => item.Index, item => item.Value),
									JsonData = JsonConvert.SerializeObject(sxChargeStepInfo)
								});
								StepInfo = sxChargeStepInfo;
							}
						}
						catch (Exception ex3)
						{
							this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
							{
								DataType = ChargeTransmitDataType.WarnInfo,
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex3.Message
							});
						}
						break;
					case "0404":
						try
						{
							SxRealVoltData sxRealVoltData = JsonConvert.DeserializeObject<SxRealVoltData>(sxChargeDataExchange.Jstring);
							if (sxRealVoltData != null && CheckDataOwn(sxRealVoltData))
							{
								CacheVariable_VoltRealData(sxRealVoltData);
								this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.SxRealVoltData,
									JsonData = JsonConvert.SerializeObject(sxRealVoltData)
								});
							}
						}
						catch (Exception ex2)
						{
							this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
							{
								DataType = ChargeTransmitDataType.WarnInfo,
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex2.Message
							});
						}
						break;
					case "0300":
						try
						{
							SxDeviceInfo sxDeviceInfo = JsonConvert.DeserializeObject<SxDeviceInfo>(sxChargeDataExchange.Jstring);
							if (sxDeviceInfo != null && CheckDataOwn(sxDeviceInfo))
							{
								this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.SxDeviceInfo,
									JsonData = JsonConvert.SerializeObject(sxDeviceInfo)
								});
								DeviceInfo = sxDeviceInfo;
							}
						}
						catch (Exception ex)
						{
							this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
							{
								DataType = ChargeTransmitDataType.WarnInfo,
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex.Message
							});
						}
						break;
					}
				}
				catch (Exception ex7)
				{
					this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
					{
						DataType = ChargeTransmitDataType.WarnInfo,
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex7.Message
					});
				}
			}
		}

		private void DeviceInfoEventHandler(object sender, ChargeArgs<ChargeTransmitDataModel> e)
		{
			this.DisplayVal?.Invoke(this, e.Args);
			try
			{
				DeviceInfo = JsonConvert.DeserializeObject<SxDeviceInfo>(e.Args.JsonData);
			}
			catch (Exception ex)
			{
				this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
				{
					DataType = ChargeTransmitDataType.WarnInfo,
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex.Message
				});
			}
		}

		private void ChargeStepInfoEventHandler(object sender, ChargeArgs<ChargeTransmitDataModel> e)
		{
			this.DisplayVal?.Invoke(this, e.Args);
			try
			{
				StepInfo = JsonConvert.DeserializeObject<SxChargeStepInfo>(e.Args.JsonData);
			}
			catch (Exception ex)
			{
				this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
				{
					DataType = ChargeTransmitDataType.WarnInfo,
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex.Message
				});
			}
		}

		private void ResultOfExecutionEventHandler(object sender, ChargeArgs<ChargeTransmitDataModel> e)
		{
			this.ExecuteInfo?.Invoke(this, e.Args);
			if (e.Args.ResultOfExecution.IsSuccessfully)
			{
				e.Args.ResultOfExecution.Message = e.Args.ResultOfExecution.ExecutionCommand + ": " + (e.Args.ResultOfExecution.IsSuccessfully ? "successfuly" : e.Args.ResultOfExecution.Message);
			}
			try
			{
				ControlResult = JsonConvert.DeserializeObject<SxResultOfExecution>(e.Args.JsonData);
			}
			catch (Exception ex)
			{
				this.ProWarn?.Invoke(this, new ChargeTransmitDataModel
				{
					DataType = ChargeTransmitDataType.WarnInfo,
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex.Message
				});
			}
		}

		private void RealTimeDataEventHandler(object sender, ChargeArgs<SxRealTimeData> e)
		{
			CacheVariable_BasicRealData(e.Args);
			this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
			{
				DataType = ChargeTransmitDataType.SxRealTimeData,
				JsonData = JsonConvert.SerializeObject(e.Args)
			});
		}

		private void DcirRealDataEventHandler(object sender, ChargeArgs<SxDcirRealData> e)
		{
			CacheVariable_DcirRealData(e.Args);
			this.DisplayVal?.Invoke(this, new ChargeTransmitDataModel
			{
				DataType = ChargeTransmitDataType.SxDcirRealData,
				JsonData = JsonConvert.SerializeObject(e.Args)
			});
		}

		private void MountEvent()
		{
			chargeDevice.OnDeviceInfo += DeviceInfoEventHandler;
			chargeDevice.OnChargeStepInfo += ChargeStepInfoEventHandler;
			chargeDevice.OnResultOfExecution += ResultOfExecutionEventHandler;
			chargeDevice.OnSxRealTimeData += RealTimeDataEventHandler;
			chargeDevice.OnDcirRealData += DcirRealDataEventHandler;
		}

		private void UnmountEvent()
		{
			chargeDevice.OnDeviceInfo -= DeviceInfoEventHandler;
			chargeDevice.OnChargeStepInfo -= ChargeStepInfoEventHandler;
			chargeDevice.OnResultOfExecution -= ResultOfExecutionEventHandler;
			chargeDevice.OnSxRealTimeData -= RealTimeDataEventHandler;
			chargeDevice.OnDcirRealData -= DcirRealDataEventHandler;
		}

		private void CacheVariable_BasicRealData(SxRealTimeData data)
		{
			VariableCache.AddOrUpdate("Status", data.Status.ToString(), (string key, string val) => data.Status.ToString());
			switch (data.Status)
			{
			case 0:
				ChargeStatus = ChargeStatusType.Offline;
				IsOnline = false;
				break;
			case 1:
			case 2:
			case 3:
				ChargeStatus = ChargeStatusType.Running;
				break;
			case 4:
				ChargeStatus = ChargeStatusType.Protect;
				this.Protect?.Invoke(this, new ChargeTransmitDataModel
				{
					DataType = ChargeTransmitDataType.ProtectInfo
				});
				break;
			case 5:
				ChargeStatus = ChargeStatusType.Pause;
				break;
			case 6:
				ChargeStatus = ChargeStatusType.ManualStop;
				break;
			case 7:
				ChargeStatus = ChargeStatusType.Completed;
				break;
			case 67:
				ChargeStatus = ChargeStatusType.WaitForTemperature;
				break;
			case 255:
			case int.MaxValue:
				ChargeStatus = ChargeStatusType.Warn;
				break;
			}
			if (!TokenSource.IsCancellationRequested)
			{
				StartTime = DateTimeOffset.FromUnixTimeMilliseconds((long)data.Starttime).DateTime;
				VariableCache.AddOrUpdate("Starttime", StartTime.ToString("yyyy-MM-dd HH:mm:ss:fff"), (string key, string val) => StartTime.ToString("yyyy-MM-dd HH:mm:ss:fff"));
				VariableCache.AddOrUpdate("Stepruntime", data.Stepruntime.ToString(), (string key, string val) => data.Stepruntime.ToString());
				VariableCache.AddOrUpdate("Runtime", data.Runtime.ToString(), (string key, string val) => data.Runtime.ToString());
				VariableCache.AddOrUpdate("Cycleid", data.Cycleid.ToString(), (string key, string val) => data.Cycleid.ToString());
				VariableCache.AddOrUpdate("Stepid", data.Stepid.ToString(), (string key, string val) => data.Stepid.ToString());
				CurrentStepIndex = data.Stepnum;
				VariableCache.AddOrUpdate("Stepnum", data.Stepnum.ToString(), (string key, string val) => data.Stepnum.ToString());
				VariableCache.AddOrUpdate("Voltage", data.Voltage.ToString(), (string key, string val) => data.Voltage.ToString());
				VariableCache.AddOrUpdate("Current", data.Current.ToString(), (string key, string val) => data.Current.ToString());
				VariableCache.AddOrUpdate("Power", (data.Current * data.Voltage).ToString(), (string key, string val) => (data.Current * data.Voltage).ToString());
				VariableCache.AddOrUpdate("Temperature", data.Temperature.ToString(), (string key, string val) => data.Temperature.ToString());
				VariableCache.AddOrUpdate("Capacity", data.Capacity.ToString(), (string key, string val) => data.Capacity.ToString());
				VariableCache.AddOrUpdate("Energy", data.Energy.ToString(), (string key, string val) => data.Energy.ToString());
				VariableCache.AddOrUpdate("Resistance", data.Resistance.ToString(), (string key, string val) => data.Resistance.ToString());
				VariableCache.AddOrUpdate("CycChagerCapacity", data.CycChagerCapacity.ToString(), (string key, string val) => data.CycChagerCapacity.ToString());
				VariableCache.AddOrUpdate("CycChagerEnergy", data.CycChagerEnergy.ToString(), (string key, string val) => data.CycChagerEnergy.ToString());
				VariableCache.AddOrUpdate("CycDischagerCapacity", data.CycDischagerCapacity.ToString(), (string key, string val) => data.CycDischagerCapacity.ToString());
				VariableCache.AddOrUpdate("CycDischagerEnergy", data.CycDischagerEnergy.ToString(), (string key, string val) => data.CycDischagerEnergy.ToString());
				VariableCache.AddOrUpdate("Dcalarm", data.Dcalarm.ToString(), (string key, string val) => data.Dcalarm.ToString());
				VariableCache.AddOrUpdate("Acalarm", data.Acalarm.ToString(), (string key, string val) => data.Acalarm.ToString());
				CutCondition();
				GloablProtected(data);
				this.DataReport?.Invoke(this, VariableCache.Select((KeyValuePair<string, string> x) => new ChargeDataReport
				{
					CreateTime = StartTime.AddMilliseconds(data.Runtime),
					Index_FK = Index_FK,
					Key = x.Key,
					Value = x.Value
				}).ToList());
				FaultConvert(data.Acalarm, data.Dcalarm);
			}
		}

		private void FaultConvert(long ac, long dc)
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			if (ac != 0)
			{
				dictionary.Add("AC", new List<string>());
				BitArray bitArray2 = new BitArray(BitConverter.GetBytes(ac));
				List<int> list = (from x in Enumerable.Range(0, bitArray2.Count)
					where bitArray2[x]
					select x).ToList();
				foreach (int item in list)
				{
					if (ConstValue.SxFault_AC.TryGetValue(item, out var value))
					{
						dictionary["AC"].Add(value);
					}
				}
			}
			if (dc != 0)
			{
				dictionary.Add("DC", new List<string>());
				BitArray bitArray = new BitArray(BitConverter.GetBytes(ac));
				List<int> list2 = (from x in Enumerable.Range(0, bitArray.Count)
					where bitArray[x]
					select x).ToList();
				foreach (int item2 in list2)
				{
					if (ConstValue.SxFault_DC.TryGetValue(item2, out var value2))
					{
						dictionary["DC"].Add(value2);
					}
				}
			}
			if (dictionary.Any())
			{
				ChargeStatus = ChargeStatusType.Fault;
				this.Fault?.Invoke(this, new ChargeTransmitDataModel
				{
					DataType = ChargeTransmitDataType.FaultDetail,
					JsonData = JsonConvert.SerializeObject(dictionary)
				});
			}
		}

		private void CacheVariable_AuxRealData(SxAuxRealData data)
		{
			if (TokenSource.IsCancellationRequested)
			{
				return;
			}
			VariableCache.AddOrUpdate("CellNum", data.VNum.ToString(), (string key, string val) => data.VNum.ToString());
			int j;
			for (j = 0; j < data.VNum; j++)
			{
				VariableCache.AddOrUpdate($"Cell_{j + 1}", data.AuxV[j].ToString(), (string key, string val) => data.AuxV[j].ToString());
			}
			VariableCache.AddOrUpdate("TempNum", data.TNum.ToString(), (string key, string val) => data.TNum.ToString());
			int i;
			for (i = 0; i < data.TNum; i++)
			{
				VariableCache.AddOrUpdate($"Cell_{i + 1}", data.AuxT[i].ToString(), (string key, string val) => data.AuxT[i].ToString());
			}
		}

		private Dictionary<string, string> CacheVariable_BmsRealData(SxBmsRealData data)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (TokenSource.IsCancellationRequested)
			{
				return dictionary;
			}
			foreach (SxBmsDataDetail item in data.bmsDatas)
			{
				VariableCache.AddOrUpdate(item.ParaName, item.ParaValue, (string key, string val) => item.ParaValue);
				if (!dictionary.TryAdd(item.ParaName, item.ParaValue))
				{
					dictionary[item.ParaName] = item.ParaValue;
				}
			}
			return dictionary;
		}

		private void CacheVariable_DcirRealData(SxDcirRealData data)
		{
			if (!TokenSource.IsCancellationRequested)
			{
				VariableCache.AddOrUpdate("DCIR", data.dcirResult, (string key, string val) => data.dcirResult);
			}
		}

		private void CacheVariable_VoltRealData(SxRealVoltData data)
		{
			if (!TokenSource.IsCancellationRequested)
			{
				VariableCache.AddOrUpdate("Volt", data.voltResult.ToString(), (string key, string val) => data.voltResult.ToString());
			}
		}

		private bool CheckDataOwn(SxResultOfExecution ctrl)
		{
			return ctrl.MasterIp == masterIp && ctrl.Adrr == addr && ctrl.Channel == Channel.ToString();
		}

		private bool CheckDataOwn(SxRealTimeData real)
		{
			return real.masterIp == masterIp && real.Adrr == addr && real.Channel == Channel.ToString();
		}

		private bool CheckDataOwn(SxAuxRealData aux)
		{
			return aux.Adrr == addr && aux.Chid == Channel.ToString();
		}

		private bool CheckDataOwn(SxBmsRealData bms)
		{
			return bms.adrr == addr && bms.channel == Channel.ToString();
		}

		private bool CheckDataOwn(SxDcirRealData dcir)
		{
			return dcir.masterIp == masterIp && ((dcir.adrr == addr) & (dcir.channel == Channel.ToString()));
		}

		private bool CheckDataOwn(SxChargeStepInfo stepInfo)
		{
			return stepInfo.Addr == addr && stepInfo.Channel == Channel.ToString();
		}

		private bool CheckDataOwn(SxRealVoltData realVolt)
		{
			return realVolt.masterIp == masterIp && realVolt.adrr == addr && realVolt.channel == Channel.ToString();
		}

		private bool CheckDataOwn(SxDeviceInfo devInfo)
		{
			return devInfo.MasterIp == masterIp && devInfo.Addr == addr && devInfo.Chanel == Channel.ToString();
		}

		public void OnExecuteInfo(Result data)
		{
			this.ExecuteInfo?.Invoke(this, new ChargeTransmitDataModel
			{
				DataType = ChargeTransmitDataType.ExecuteInfo,
				Msg = data.Msg
			});
		}

		public void TaskWait(string taskName)
		{
			throw new NotImplementedException();
		}

		public void TaskWaitAll()
		{
			throw new NotImplementedException();
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SystemConfigService : ISystemCongfigService
	{
		private protected readonly IDbContext ctx;

		public SystemConfigService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual IEnumerable<SystemConfig> GetConfig()
		{
			return ctx.Db<SystemConfig>();
		}

		public virtual bool SetConfig(List<SystemConfig> configs)
		{
			return ctx.SetEntity_Many(configs, isUpsert: true);
		}

		public bool SetSingleSystemConfig(SystemConfig config)
		{
			return ctx.SetEntity_Expression((SystemConfig m) => m.ConfigurationItem == config.ConfigurationItem, config, isUpsert: true);
		}

		public bool SetSingleSystemConfig(SimpleModel item)
		{
			return ctx.UpdateEntity_Expression((SystemConfig m) => m.ConfigurationItem == item.Key, new Dictionary<string, object> { { item.Key, item.Value } });
		}

		public virtual SystemConfig GetSystemConfigByItem(SystemConfig model)
		{
			return ctx.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == model.ConfigurationItem);
		}

		public Dictionary<string, string> GetSystemConfigByItemStrings(IEnumerable<string> items)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			List<SystemConfig> list = ctx.Query_Expression((SystemConfig m) => items.Contains(m.ConfigurationItem));
			foreach (SystemConfig item in list)
			{
				dictionary.TryAdd(item.ConfigurationItem, item.SetValue);
			}
			return dictionary;
		}

		public SystemConfig GetSingleSystemConfigByItem(string item)
		{
			return ctx.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == item);
		}

		public virtual string GetUnicode()
		{
			return ctx.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == "Unicode")?.SetValue;
		}

		public virtual bool UnicodeChanged(string language)
		{
			SystemConfig systemConfig = ctx.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == "Unicode");
			if (systemConfig != null)
			{
				systemConfig.SetValue = language;
				return ctx.SetEntity_Expression((SystemConfig m) => m.ConfigurationItem == "Unicode", systemConfig);
			}
			return false;
		}

		public virtual Dictionary<string, string> GetSupportUnicode()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			try
			{
				SoftwareRunTime softwareRunTime = ctx.Query_SingleExpression((SoftwareRunTime m) => m.Key == "SupportUnicode");
				string[] array = softwareRunTime.Value.Split(',');
				string[] array2 = softwareRunTime.ValueDescription.Split(",");
				for (int i = 0; i < array.Length; i++)
				{
					dictionary.Add(array[i], array2[i]);
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_GetSupportUnicode_Exception_SystemException, ex.ToString());
			}
			return dictionary;
		}

		public Result GetCusMethods()
		{
			return Result.SetSuccess(AppSettings.CusMethods);
		}

		public IEnumerable<Device> GetDevices()
		{
			return ctx.Db<Device>();
		}

		public IEnumerable<Device> GetDevicesByName(IEnumerable<string> names)
		{
			return ctx.Query_Expression((Device m) => names.Contains(m.DevName));
		}

		public bool SetDevice(Device device)
		{
			return ctx.SetEntity_Single(device, isUpsert: true);
		}

		public bool SetDevices(IEnumerable<Device> devices)
		{
			try
			{
				DeviceManage.Instances.DisposeAllDevicesWithoutCan();
				return ctx.SetEntity_Many(devices, isUpsert: true);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_SetDevices_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "SetDevices",
					LogType = LogType.SystemError,
					Content = ex.Message
				});
				return false;
			}
		}

		public bool ImportDevices(IEnumerable<Device> devices)
		{
			try
			{
				return ctx.SetEntity_Many(devices, isUpsert: true);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_ImportDevices_Exception_SystemException, ex.ToString());
				return false;
			}
		}

		public bool DelDevice(Device device)
		{
			DeviceManage.Instances.DisposeDevice(device.BlockId);
			return ctx.Delete_Single<Device>(device.BlockId);
		}

		public IEnumerable<Device> GetEnableCanDevices()
		{
			return ctx.Query_Expression((Device m) => m.IsEnable && new List<CommnuicationType>
			{
				CommnuicationType.ZCAN,
				CommnuicationType.VECTOR,
				CommnuicationType.PCAN
			}.Contains(m.CommnuicationType));
		}

		public IEnumerable<string> FormatChannelName_PCAN()
		{
			return DeviceManage.Instances.FormatChannelName_PCAN();
		}

		public IEnumerable<PN_CodeFilter> GetPN_CodeFilters()
		{
			return ctx.Db<PN_CodeFilter>();
		}

		public bool SetPN_CodeFilters(IEnumerable<PN_CodeFilter> PN_CodeFilters)
		{
			return ctx.SetEntity_Many(PN_CodeFilters, isUpsert: true);
		}

		public bool DelSinglePN_CodeFilterById(string id)
		{
			return ctx.Delete_Single<PN_CodeFilter>(id);
		}

		public virtual long GetDatabaseSize()
		{
			return ctx.Query_DatabaseSize();
		}

		public virtual DBBackupInfo GetDatabaseBackupInfo()
		{
			return ctx.Db<DBBackupInfo>().FirstOrDefault();
		}

		public virtual int UpdateBackupInfo(DBBackupInfo backupInfo)
		{
			return Convert.ToInt32(ctx.SetEntity_SingleAsync(backupInfo));
		}

		public Result DatabaseBackup(string path)
		{
			string fileName = Path.GetFileName(ctx.ConnectionString);
			string text = path + "\\" + fileName;
			string environmentVariable = Environment.GetEnvironmentVariable("MongoTools", EnvironmentVariableTarget.User);
			using (Process process = new Process())
			{
				process.StartInfo.FileName = environmentVariable + "\\mongodump.exe";
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.Arguments = $"--uri \"{ctx.ConnectionString}\" --out \"{path}\"";
				process.StartInfo.CreateNoWindow = true;
				try
				{
					if (!process.Start())
					{
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "DatabaseBackup",
							LogType = LogType.SystemError,
							Content = "Fail to start the new process."
						});
						DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_DatabaseBackup_Condition_FailedToStart, "Fail to start the new process.");
						return Result.SetErr(ErrCode.SystemConfigService_DatabaseBackup_Condition_DatabaseBackupFailed, "Fail to start the new process.");
					}
					process.WaitForExit();
					if (process.ExitCode != 0)
					{
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "DatabaseBackup",
							LogType = LogType.SystemError,
							Content = process.StandardError.ReadToEnd()
						});
						return Result.SetErr(ErrCode.SystemConfigService_DatabaseBackup_Condition_DatabaseBackupFailed, process.StandardError.ReadToEnd());
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_DatabaseBackup_Exception_SystemError, ex.ToString());
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "DatabaseBackup",
						LogType = LogType.SystemError,
						Content = ex.Message
					});
					return Result.SetErr(ErrCode.None, ex.Message);
				}
			}
			string text2 = path + $"\\{fileName}_Backup_{DateTime.Now.ToString("yyyy-MM-dd HHmmss")}.dback";
			try
			{
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
				ZipFile.CreateFromDirectory(text, text2, CompressionLevel.Optimal, includeBaseDirectory: false);
				DeleteFileByDirectory(new DirectoryInfo(text));
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_DatabaseBackup_Exception_CreateBackupFileError, ex2.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "DatabaseBackup",
					LogType = LogType.SystemError,
					Content = ex2.Message
				});
				return Result.SetErr(ErrCode.None, ex2.Message);
			}
			return Result.SetSuccess(text2);
		}

		public bool DatabaseRestore(string path)
		{
			string environmentVariable = Environment.GetEnvironmentVariable("MongoTools");
			string text = AppDomain.CurrentDomain.BaseDirectory + "dump";
			DirectoryInfo info = new DirectoryInfo(text);
			try
			{
				if (File.Exists(text))
				{
					DeleteFileByDirectory(info);
				}
				ZipFile.ExtractToDirectory(path, text);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_DatabaseRestore_Exception_ExtractToDirectoryError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "DatabaseRestore",
					LogType = LogType.SystemError,
					Content = ex.Message
				});
				return false;
			}
			using (Process process = new Process())
			{
				process.StartInfo.FileName = environmentVariable + "\\mongorestore.exe";
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.Arguments = text ?? "";
				process.StartInfo.CreateNoWindow = true;
				try
				{
					if (!process.Start())
					{
						DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_DatabaseRestore_Condition_FailedToStart, "Fail to start the new process.");
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "DatabaseRestore",
							LogType = LogType.SystemError,
							Content = "Fail to start the new process."
						});
						return false;
					}
					process.WaitForExit();
				}
				catch (Exception ex2)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_DatabaseRestore_Exception_SystemError, ex2.ToString());
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "DatabaseRestore",
						LogType = LogType.SystemError,
						Content = ex2.Message
					});
					return false;
				}
			}
			DeleteFileByDirectory(info);
			return true;
		}

		public void DeleteFileByDirectory(DirectoryInfo info)
		{
			DirectoryInfo[] directories = info.GetDirectories();
			foreach (DirectoryInfo info2 in directories)
			{
				DeleteFileByDirectory(info2);
			}
			FileInfo[] files = info.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				fileInfo.Attributes &= ~(FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.Archive);
				fileInfo.Delete();
			}
			info.Attributes &= ~(FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.Archive);
			info.Delete();
		}

		public Result SetBurnRobotConfig(BurnRobot burn)
		{
			if (ctx.SetEntity_Single(burn, isUpsert: true))
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SystemConfigService_SetBurnRobotConfig_Condition_UpdateFailed, "Set failed. name:" + burn.Name, burn.Name);
		}

		public Result DelBurnRobotConfig(string id)
		{
			if (ctx.Delete_Single<BurnRobot>(id))
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SystemConfigService_DelBurnRobotConfig_Condition_DeleteFailed, "Delete failed. id:" + id, id);
		}

		public Result GetBurnRobotConfigs()
		{
			return Result.SetSuccess(ctx.Db<BurnRobot>());
		}

		public Result QuerySingleBurnRobotConfig(string id)
		{
			return Result.SetSuccess(ctx.Query_SingleExpression((BurnRobot m) => ((object)m._id).ToString() == id));
		}

		public Result GetOneEngineRemoteStartParameters()
		{
			SoftwareRunTime softwareRunTime = ctx.Query_SingleExpression((SoftwareRunTime m) => m.Key == "RemoteOE_IPAddress");
			if (softwareRunTime == null)
			{
				return Result.SetErr(ErrCode.SystemConfigService_GetOneEngineRemoteStartParameters_Condition_IPNotFound, "IP is Null");
			}
			string value = softwareRunTime.Value;
			softwareRunTime = ctx.Query_SingleExpression((SoftwareRunTime m) => m.Key == "RemoteOE_Port");
			if (softwareRunTime == null)
			{
				return Result.SetErr(ErrCode.SystemConfigService_GetOneEngineRemoteStartParameters_Condition_RemotePortNotFound, "Remote port is Null");
			}
			if (!int.TryParse(softwareRunTime.Value, out var result))
			{
				return Result.SetErr(ErrCode.SystemConfigService_GetOneEngineRemoteStartParameters_Condition_IPNotFound, "Remote port set err");
			}
			Volvo_RemoteStartParameter data = new Volvo_RemoteStartParameter
			{
				Address = value,
				Port = result
			};
			return Result.SetSuccess(data);
		}

		public Result SetOneEngineRemoteStartParameters(Volvo_RemoteStartParameter parameter)
		{
			string empty = string.Empty;
			try
			{
				List<SoftwareRunTime> list = ctx.Query_Expression((SoftwareRunTime m) => m.Key.Contains("RemoteOE_")).ToList();
				if (list.Any())
				{
					list.First((SoftwareRunTime m) => m.Key == "RemoteOE_IPAddress").Value = parameter.Address;
					list.First((SoftwareRunTime m) => m.Key == "RemoteOE_Port").Value = parameter.Port.ToString();
				}
				else
				{
					list = new List<SoftwareRunTime>
					{
						new SoftwareRunTime
						{
							Key = "RemoteOE_IPAddress",
							Value = parameter.Address
						},
						new SoftwareRunTime
						{
							Key = "RemoteOE_Port",
							Value = parameter.Port.ToString()
						}
					};
				}
				return ctx.SetEntity_Many(list) ? Result.SetSuccess() : Result.SetErr(ErrCode.SystemConfigService_SetOneEngineRemoteStartParameters_Condition_UpdateFailed, "Setting failed. 0 data was updated this time.");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SystemConfigService_SetOneEngineRemoteStartParameters_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.SystemConfigService_SetOneEngineRemoteStartParameters_Exception_SystemError, ex.Message);
			}
		}

		public Result VerifyServiceSoftwareVersion(string version)
		{
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(AppDomain.CurrentDomain.BaseDirectory + AppDomain.CurrentDomain.FriendlyName + ".dll");
			FileInfo fileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + AppDomain.CurrentDomain.FriendlyName + ".dll");
			if (versionInfo == null || fileInfo == null)
			{
				return Result.SetErr(ErrCode.None, "Failed to obtain version number");
			}
			if (string.Join(string.Empty, versionInfo.FileVersion.Split('.').Take(3)) != version)
			{
				Result.SetErr(ErrCode.SystemConfigService_VerifyServiceSoftwareVersion_Condition_VersionMismatch, $"The program version is inconsistent with the server version. Please unify the program version before attempting to start the program.\r\nCurrent program version [{version}], server version [{versionInfo.FileVersion}]", versionInfo.FileVersion);
			}
			return Result.SetSuccess(versionInfo.FileVersion + "," + fileInfo.LastWriteTime.ToString("yyyy-MM-dd"));
		}

		public Result RuntimeExists()
		{
			SystemConfig systemConfig = ctx.Query_SingleExpression((SystemConfig x) => x.ConfigurationItem == "RunTime");
			if (systemConfig == null)
			{
				systemConfig = new SystemConfig
				{
					ConfigurationItem = "RunTime",
					SetValue = "0"
				};
				ctx.Insert_Single(systemConfig);
			}
			return Result.SetSuccess();
		}

		public Result QueryRuntime()
		{
			try
			{
				SystemConfig systemConfig = ctx.Query_SingleExpression((SystemConfig x) => x.ConfigurationItem == "RunTime");
				return Result.SetSuccess(Convert.ToInt64(systemConfig.SetValue));
			}
			catch (Exception)
			{
				return Result.SetSuccess(-1, ErrCode.Success, "Successfully");
			}
		}

		public Result UpdateRuntime(long runtime)
		{
			if (ctx.UpdateEntity_Expression((SystemConfig x) => x.ConfigurationItem == "RunTime", new Dictionary<string, object> { 
			{
				"SetValue",
				runtime.ToString()
			} }))
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.None);
		}

		public Result EnableProbeLimit()
		{
			string value = ctx.Query_SingleExpression((SystemConfig x) => x.ConfigurationItem == "EnableProbeLimit")?.SetValue;
			if (string.IsNullOrWhiteSpace(value))
			{
				Result.SetErr(ErrCode.None);
			}
			if (bool.TryParse(value, out var result))
			{
				return result ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
			}
			return Result.SetErr(ErrCode.None);
		}

		public Result ProbeLimits()
		{
			return Result.SetSuccess(ctx.Db<ProbeLimit>());
		}

		public Result SetProbeLimit(ProbeLimit probeLimit)
		{
			return ctx.SetEntity_Single(probeLimit) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}

		public Result SetProbeLimits(List<ProbeLimit> probeLimits)
		{
			bool flag = true;
			foreach (ProbeLimit probeLimit in probeLimits)
			{
				ProbeLimit probeLimit2 = ctx.Query_SingleExpression((ProbeLimit x) => x._id == probeLimit._id);
				if (probeLimit2 == null)
				{
					flag &= ctx.Insert_Single(probeLimit);
					continue;
				}
				probeLimit2.ProbeName = probeLimit.ProbeName;
				probeLimit2.Limit = probeLimit.Limit;
				probeLimit2.Tips = probeLimit.Tips;
				probeLimit2.BindChannel = probeLimit.BindChannel;
				flag &= ctx.SetEntity_Single(probeLimit2);
			}
			return flag ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}

		public Result QueryProbeLimit(ProbeRequest request)
		{
			Expression<Func<ProbeLimit, bool>> expression = (ProbeLimit x) => x.BindChannel == request.BindChannel;
			if (!string.IsNullOrWhiteSpace(request.ProbeName))
			{
				expression = expression.And((ProbeLimit x) => x.ProbeName == request.ProbeName);
			}
			return Result.SetSuccess(ctx.Query_SingleExpression(expression));
		}

		public Result ClearProbeICount(ProbeRequest request)
		{
			ProbeLimit probeLimit = ctx.Query_SingleExpression((ProbeLimit x) => x.ProbeName == request.ProbeName && x.BindChannel == request.BindChannel);
			probeLimit.ICount = 0;
			return ctx.SetEntity_Single(probeLimit) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}

		public Result DelProbeLimit(ProbeLimit probeLimit)
		{
			return ctx.Delete_Single<ProbeLimit>(probeLimit.BlockId) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}

		public Result ComparisonTables()
		{
			return Result.SetSuccess(from x in ctx.GetBsonDocuments("ComparisonTable").AsQueryable().ToList()
				select new SimpleModel
				{
					Key = x.GetValue("Name").AsString
				});
		}

		public Result DeleteComparisonTable(string tableName)
		{
			return ctx.Delete_Expression((ComparisonTable x) => x.Name == tableName) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}

		public Result ComparisonTableDetails<T>() where T : ComparisonTableBasic
		{
			try
			{
				string text = ctx.GetBsonDocuments<ComparisonTable>().Find((BsonDocument x) => x["Name"].AsString == typeof(T).Name).FirstOrDefault()?.ToJson();
				if (string.IsNullOrWhiteSpace(text))
				{
					return Result.SetSuccess(new List<T>());
				}
				JObject jObject = JObject.Parse(text);
				return Result.SetSuccess(JsonConvert.DeserializeObject<List<T>>(jObject["Entities"].ToString()));
			}
			catch (Exception)
			{
				return Result.SetSuccess(new List<T>());
			}
		}

		public Result ImportComparisonTable<T>(IEnumerable<T> details) where T : ComparisonTableBasic, new()
		{
			if (ctx.GetBsonDocuments<ComparisonTable>().Find((BsonDocument x) => x["Name"].AsString == typeof(T).Name) != null)
			{
				ctx.Delete_Expression((ComparisonTable x) => x.Name == typeof(T).Name);
			}
			return ctx.Insert_Single(new ComparisonTable
			{
				Name = typeof(T).Name,
				Entities = new List<ComparisonTableBasic>(details)
			}) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}

		public Result GetMasterInfo()
		{
			return Result.SetSuccess(ctx.Db<MasterLimit>().FirstOrDefault());
		}

		public Result SetMasterInfo(MasterLimit master)
		{
			return ctx.SetEntity_Single(master, isUpsert: true) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}

		public Result MasterCompleted()
		{
			return (ctx.Db<MasterLimit>().FirstOrDefault()?.ExCompleted()).GetValueOrDefault(true) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}
	}
	public class SystemLogService : ISystemLogService
	{
		private protected readonly IDbContext ctx;

		public SystemLogService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual LogQueryCondition QueryLogInfos(LogQueryCondition condition)
		{
			Expression<Func<LogInfo, bool>> expression = (LogInfo m) => true;
			if (condition.logType.HasValue)
			{
				expression = expression.And((LogInfo m) => (int?)m.LogType == (int?)condition.logType);
			}
			if (condition.operateType.HasValue && condition.logType.GetValueOrDefault() == LogType.OperateInfo)
			{
				expression = expression.And((LogInfo m) => (int?)m.OperateType == (int?)condition.operateType);
			}
			if (!string.IsNullOrWhiteSpace(condition.User))
			{
				expression = expression.And((LogInfo m) => m.OperateUser == condition.User);
			}
			if (condition.StartTime.HasValue)
			{
				expression = expression.And((LogInfo m) => m.CreateTime >= condition.StartTime);
			}
			if (condition.EndTime.HasValue)
			{
				expression = expression.And((LogInfo m) => m.CreateTime <= condition.EndTime);
			}
			Task<List<string>> task = ctx.GroupByFieIdAsync((LogInfo m) => true, (LogInfo n) => n.OperateUser);
			Task<List<SystemLogView>> task2 = ctx.Query_PagePartitionAsync(expression, condition.PageInfo, (LogInfo x) => new SystemLogView
			{
				BlockId = ((object)x._id).ToString(),
				CreateTime = x.CreateTime,
				LogType = x.LogType,
				Method = x.Method,
				OperateType = x.OperateType,
				OperateUser = x.OperateUser
			});
			Task.WaitAll(task, task2);
			condition.UserSource = task.Result;
			condition.LogInfos = task2.Result;
			return condition;
		}

		public virtual LogInfo QueryLogInfoDetail(string id)
		{
			return ctx.Query_SingleExpression((LogInfo m) => ((object)m._id).ToString() == id);
		}

		public virtual IEnumerable<FaultRecord> GetFaultRecordForTheDay()
		{
			return ctx.Query_Expression((FaultRecord m) => m.CreateTime.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"));
		}

		public virtual Result SetFaultRecords(IEnumerable<FaultRecord> records)
		{
			if (!ctx.SetEntity_Many(records, isUpsert: true))
			{
				return Result.SetErr(ErrCode.SystemLogService_SetFaultRecords_Condition_SetFaultRecordsFailed);
			}
			return Result.SetSuccess();
		}

		public virtual Result ClearLog(LogType logType)
		{
			return ctx.Delete_Expression((LogInfo x) => (int)x.LogType == (int)logType) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}
	}
	public class UserService : IUserService
	{
		private protected readonly IDbContext ctx;

		public UserService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual User GetUserByUserId(string userId)
		{
			return ctx.Query_SingleExpression((User m) => m.UserId == userId);
		}

		public virtual bool GetOnlineUserById(ref OnlineUser online)
		{
			try
			{
				string userId = online.UserId;
				User user = ctx.Query_SingleExpression((User m) => m.UserId == userId);
				online.Roles = ctx.Query_Expression((Role m) => user.RoleIds.Contains(((object)m._id).ToString()));
				return true;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.UserService_GetOnlineUserById_Exception_SystemError, ex.ToString());
				return false;
			}
		}

		public virtual bool CreateUser(User user, out string err)
		{
			err = string.Empty;
			try
			{
				if (ctx.Db<User>().Any((User m) => m.UserId == user.UserId))
				{
					err = $"UserID:{user._id} existed";
					return false;
				}
				ctx.Insert_Single(user);
				return true;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.UserService_CreateUser_Exception_SystemError, ex.ToString());
				err = ex.Message;
			}
			return false;
		}

		public virtual bool UpdateOrCreateUser(User user)
		{
			User user2 = ctx.Query_SingleExpression((User m) => m.UserId == user.UserId);
			if (user2 == null)
			{
				ctx.Insert_Single(user);
				return true;
			}
			user2.UserName = user.UserName;
			user2.RoleIds = user.RoleIds;
			user2.Status = user.Status;
			user2.Password = (string.IsNullOrWhiteSpace(user.Password) ? user2.Password : user.Password);
			return ctx.SetEntity_Single(user, isUpsert: true);
		}

		public virtual IEnumerable<User> GetUserList()
		{
			return ctx.Db<User>();
		}

		public virtual bool SetUser(User user)
		{
			return ctx.SetEntity_Single(user);
		}

		public virtual int DeleteUser(IEnumerable<string> ids)
		{
			int num = 0;
			foreach (string id in ids)
			{
				if (ctx.Delete_Single<User>(id))
				{
					num++;
				}
			}
			return num;
		}

		public virtual IEnumerable<User> QueryUsersById(IEnumerable<string> ids)
		{
			return ctx.Query_Expression((User m) => ids.Contains<string>(((object)m._id).ToString()));
		}
	}
	public class WebSocketService : IWebSocketService
	{
		private RequestDelegate next;

		private readonly Thread thread;

		private static int i = 1;

		public WebSocketService(RequestDelegate next)
		{
			this.next = next;
		}

		public async Task Invoke(HttpContext httpContext)
		{
			if (httpContext.Request.Path.Value.Contains("/ws/"))
			{
				if (httpContext.WebSockets.IsWebSocketRequest)
				{
					WebSocket webSocket = await httpContext.WebSockets.AcceptWebSocketAsync();
					await Handle(webSocket: new WebSocketClient
					{
						Id = httpContext.Request.GetHashCode().ToString(),
						WebSocket = webSocket
					}, key: httpContext.Request.Path.Value.Replace("/ws/", string.Empty));
				}
				else
				{
					httpContext.Response.StatusCode = 404;
				}
			}
			else
			{
				await next(httpContext);
			}
		}

		public virtual async Task Handle(string key, WebSocketClient webSocket)
		{
			WebSocketClientCollection.Add(key, webSocket);
			while (webSocket.WebSocket.State == WebSocketState.Open)
			{
				Thread.Sleep(1000);
			}
		}
	}
}
namespace SystemServices.ProcessMethod
{
	public static class CusMethod
	{
		private static string CachePath = AppDomain.CurrentDomain.BaseDirectory + "Cache";

		public static int beat_int;

		public static byte beat_byte;

		private static SemaphoreSlim DefaultSemaphoreSlim { get; set; } = new SemaphoreSlim(1, 1);


		private static ConcurrentDictionary<string, SemaphoreSlim> SemaphoreSlims { get; set; } = new ConcurrentDictionary<string, SemaphoreSlim>();


		public static T DoMethod_Cus<T>(this Command cmd, IExecuteService sender)
		{
			try
			{
				if (cmd.DelayTime > 0)
				{
					sender?.OnExecuteInfo(new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {cmd.CommandName}, Delay execution {cmd.DelayTime} ms"
					});
					Stopwatch stopwatch = Stopwatch.StartNew();
					while (stopwatch.ElapsedMilliseconds <= cmd.DelayTime && !(sender?.TokenSource.IsCancellationRequested).GetValueOrDefault(false) && !AppSettings.EolEmergencyStop)
					{
						Thread.Sleep(1);
					}
				}
				return (T)(typeof(CusMethod).GetMethod(cmd.Description, BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public)?.Invoke(null, new object[2] { sender, cmd }));
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_Exception_SystemError, ex.ToString());
				return default(T);
			}
		}

		public static Result DoMethod_Cus(this Command cmd, IExecuteService sender)
		{
			try
			{
				if (cmd.DelayTime > 0)
				{
					sender?.OnExecuteInfo(new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {cmd.CommandName}, Delay execution {cmd.DelayTime} ms"
					});
					Stopwatch stopwatch = Stopwatch.StartNew();
					while (stopwatch.ElapsedMilliseconds <= cmd.DelayTime && !(sender?.TokenSource.IsCancellationRequested).GetValueOrDefault(false) && !AppSettings.EolEmergencyStop)
					{
						Thread.Sleep(1);
					}
				}
				return (Result)typeof(CusMethod).GetMethod(cmd.Description, BindingFlags.Static | BindingFlags.Public).Invoke(null, new object[2] { sender, cmd });
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_Exception_SystemError, ex.ToString());
				return null;
			}
		}

		public static Result Wait(IExecuteService sender, Command cmd)
		{
			int num = 0;
			try
			{
				num = ((!int.TryParse(cmd.Content, out var result)) ? cmd.Timeout : result);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_Wait_Exception_SystemError, ex.ToString());
			}
			sender?.OnExecuteInfo(new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Wait {num} ms"
			});
			Stopwatch stopwatch = Stopwatch.StartNew();
			try
			{
				while ((sender == null || !sender.TokenSource.IsCancellationRequested) && !AppSettings.EolEmergencyStop && stopwatch.ElapsedMilliseconds < num)
				{
					if (sender != null && sender.Status == ChanStatusType.Pause)
					{
						stopwatch.Stop();
					}
					else
					{
						stopwatch.Start();
					}
					Thread.Sleep(1);
				}
			}
			catch
			{
			}
			return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
		}

		public static Result Delay(IExecuteService sender, Command cmd)
		{
			int num = 0;
			try
			{
				num = ((!int.TryParse(cmd.Content, out var result)) ? cmd.Timeout : result);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_Wait_Exception_SystemError, ex.ToString());
			}
			sender?.OnExecuteInfo(new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Wati {num} ms"
			});
			Stopwatch stopwatch = Stopwatch.StartNew();
			try
			{
				while ((sender == null || !sender.TokenSource.IsCancellationRequested) && stopwatch.ElapsedMilliseconds < num)
				{
					Thread.Sleep(1);
				}
			}
			catch
			{
			}
			return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
		}

		public static Result Pci_OpenAll(IExecuteService sender, Command cmd)
		{
			try
			{
				if (!(DeviceManage.Instances.GetDevice(cmd.DeviceId) is PciComm pciComm))
				{
					return Result.SetErr(ErrCode.DoMethod_Cus_Pci_Openall_Commnuication_DeviceNotFound, "Device:[" + DeviceManage.Instances.MapDeviceName(cmd.DeviceId) + "] communication abnormality");
				}
				return pciComm.WriteAllDo(0, 4, 0);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_Pci_Openall_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message,
					Method = "PCI_OpenAll"
				});
				return Result.SetErr(ErrCode.DoMethod_Cus_Pci_Openall_Exception_SystemError, ex.Message);
			}
		}

		public static Result EmergencyStop(IExecuteService sender, Command cmd)
		{
			AppSettings.EolEmergencyStop = true;
			return Result.SetSuccess(Encoding.ASCII.GetBytes("OK"));
		}

		public static Result UnemergencyStop(IExecuteService sender, Command cmd)
		{
			AppSettings.EolEmergencyStop = false;
			return Result.SetSuccess(Encoding.ASCII.GetBytes("OK"));
		}

		public static Result EOLProcessStart(IExecuteService sender, Command cmd)
		{
			try
			{
				string[] array = cmd.Content.Split(";");
				if (int.TryParse(array[0], out var result))
				{
					if (AppSettings.EolIsTesting[result])
					{
						return Result.SetSuccess(Encoding.UTF8.GetBytes($"Channel[{result}] in testting"));
					}
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.EOLSTART,
						BindChannel = result,
						Msg = ((array.Length > 1) ? array[1] : "Remote boot")
					});
					return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
				}
				return Result.SetErr(ErrCode.DoMethod_Cus_RemoteBoot_Condition_ParameterError, "Parameter[" + cmd.Content + "] err");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_RemoteBoot_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message,
					Method = "remoteboot"
				});
				return Result.SetErr(ErrCode.DoMethod_Cus_RemoteBoot_Exception_SystemError, ex.Message);
			}
		}

		public static Result EOLProcessPause(IExecuteService sender, Command cmd)
		{
			if (!int.TryParse(cmd.Content, out var result))
			{
				return Result.SetErr(ErrCode.None, "Parameter [" + cmd.Content + "] err");
			}
			if (!BatteryTestService.ProExecutes.TryGetValue(result, out var value))
			{
				return Result.SetErr(ErrCode.None, $"EOL channel [{result}] not found");
			}
			value.ProPause();
			return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
		}

		public static Result EOLProcessContinue(IExecuteService sender, Command cmd)
		{
			if (!int.TryParse(cmd.Content, out var result))
			{
				return Result.SetErr(ErrCode.None, "Parameter [" + cmd.Content + "] err");
			}
			if (!BatteryTestService.ProExecutes.TryGetValue(result, out var value))
			{
				return Result.SetErr(ErrCode.None, $"EOL channel [{result}] not found");
			}
			value.ProContinue();
			return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
		}

		public static Result EOLProcessStop(IExecuteService sender, Command cmd)
		{
			if (!int.TryParse(cmd.Content, out var result))
			{
				return Result.SetErr(ErrCode.None, "Parameter [" + cmd.Content + "] err");
			}
			if (!BatteryTestService.ProExecutes.TryGetValue(result, out var value))
			{
				return Result.SetErr(ErrCode.None, $"EOL channel [{result}] not found");
			}
			value.ProStop();
			return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
		}

		public static Result EOLTeststatus(IExecuteService sender, Command cmd)
		{
			if (int.TryParse(cmd.Content, out var result))
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes(AppSettings.EolIsTesting[result].ToString()));
			}
			return Result.SetErr(ErrCode.DoMethod_Cus_QueryTestStatus_Condition_ParameterError, "Parameter[" + cmd.Content + "] err");
		}

		public static Result EOLTestResult(IExecuteService sender, Command cmd)
		{
			if (int.TryParse(cmd.Content, out var result))
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes(AppSettings.EolTestResult[result].ToString()));
			}
			return Result.SetErr(ErrCode.DoMethod_Cus_QueryTestStatus_Condition_ParameterError, "Parameter[" + cmd.Content + "] err");
		}

		public static Result EOLBarcodeCache(IExecuteService sender, Command cmd)
		{
			try
			{
				if (!int.TryParse(cmd.Content, out var result))
				{
					return Result.SetErr(ErrCode.None, "Parameter [" + cmd.Content + "] err");
				}
				if (!BatteryTestService.ProExecutes.TryGetValue(result, out var _))
				{
					return Result.SetErr(ErrCode.None, $"EOL channel [{result}] not found");
				}
				if (!Directory.Exists(CachePath))
				{
					Directory.CreateDirectory(CachePath);
				}
				File.WriteAllText($"{CachePath}\\Chan{result}.ca", sender.Barcode);
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public static Result EOLBarcodeReload(IExecuteService sender, Command cmd)
		{
			try
			{
				if (!int.TryParse(cmd.Content, out var result))
				{
					return Result.SetErr(ErrCode.None, "Parameter [" + cmd.Content + "] err");
				}
				string value = File.ReadAllText($"{CachePath}\\Chan{result}.ca");
				IProExecuteService value2;
				while (BatteryTestService.ProExecutes.TryGetValue(result, out value2) && AppSettings.EolIsTesting[result])
				{
					Thread.Sleep(200);
				}
				return EOLBarcodeInput(sender, new Command
				{
					Content = $"{result};{value}"
				});
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public static Result EOLBarcodeInput(IExecuteService sender, Command cmd)
		{
			string[] array = cmd.Content.Split(";");
			if (array.Length < 2)
			{
				return Result.SetErr(ErrCode.None, "Parameter [" + cmd.Content + "] err");
			}
			if (int.TryParse(array[0], out var result))
			{
				if (AppSettings.EolIsTesting[result])
				{
					return Result.SetSuccess(Encoding.UTF8.GetBytes($"Channel[{result}] in testting"));
				}
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.SETBARCODE,
					BindChannel = result,
					Msg = array[1]
				});
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			return Result.SetErr(ErrCode.DoMethod_Cus_RemoteBoot_Condition_ParameterError, "Parameter[" + cmd.Content + "] err");
		}

		public static Result EOLCheckNOK(IExecuteService sender, Command cmd)
		{
			if (!AppSettings.ChannelNOK.Any())
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes("False"));
			}
			return Result.SetSuccess(Encoding.UTF8.GetBytes(AppSettings.ChannelNOK.ToList().Any((KeyValuePair<int, bool> x) => x.Value).ToString()));
		}

		public static Result PN_EOLFilterTestSequence(IExecuteService sender, Command cmd)
		{
			try
			{
				if (AppSettings.GetDatabaseData_Single((SystemConfig m) => m.ConfigurationItem == "StartWithPN")?.SetValue != "True")
				{
					return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
				}
				string[] param = cmd.Content.Split(";");
				if (int.TryParse(param[0], out var result))
				{
					string msg = (string.IsNullOrWhiteSpace(param[1]) ? string.Empty : AppSettings.GetDatabaseData_Single((PN_CodeFilter m) => m.PN == param[1] && m.IsEnable)?.Scheme);
					if (AppSettings.EolIsTesting[result])
					{
						return Result.SetSuccess(Encoding.UTF8.GetBytes($"NOK: channel{result} is in testing process"));
					}
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.EOLPN,
						BindChannel = result,
						Msg = msg
					});
					return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
				}
				return Result.SetErr(ErrCode.DoMethod_Cus_AutoSelectScheme_Condition_ParameterError, "Parameter[" + cmd.Content + "] err");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_AutoSelectScheme_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message,
					Method = "autoselectscheme"
				});
				return Result.SetErr(ErrCode.DoMethod_Cus_AutoSelectScheme_Exception_SystemError, ex.Message);
			}
		}

		public static Result Messagebox(IExecuteService sender, Command cmd)
		{
			try
			{
				sender.IsMessageboxShow = true;
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.MESSAGEBOX,
					BindChannel = sender.Channel,
					MappingId = sender.MappingId,
					Msg = cmd.Content
				});
				while (sender.IsMessageboxShow && !sender.TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop)
				{
					Thread.Sleep(1);
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public static Result InputBox(IExecuteService sender, Command cmd)
		{
			try
			{
				if (!cmd.Variables.Any())
				{
					return Result.SetErr(ErrCode.None, "If this function needs to be used, variables need to be set in the instruction");
				}
				sender.IsMessageboxShow = true;
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.INPUTBOX,
					BindChannel = sender.Channel,
					MappingId = sender.MappingId,
					Msg = JsonConvert.SerializeObject(cmd)
				});
				while (sender.IsMessageboxShow && !sender.TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop)
				{
					Thread.Sleep(1);
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes(sender.VariableCache.GetOrAdd(cmd.Variables.First().Key, string.Empty)));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public static Result CatchMutex(IExecuteService sender, Command cmd)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(cmd.Content))
				{
					if (DefaultSemaphoreSlim.Wait(cmd.Timeout, sender?.TokenSource.Token ?? CancellationToken.None))
					{
						return Result.SetSuccess(Encoding.UTF8.GetBytes("Lock"));
					}
					return Result.SetErr(ErrCode.DoMethod_Cus_GetLock_Condition_Timeout, "Timeout");
				}
				SemaphoreSlim orAdd = SemaphoreSlims.GetOrAdd(cmd.Content, new SemaphoreSlim(1, 1));
				sender?.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: CatchMutex {cmd.Content}, current count: {orAdd.CurrentCount}"
				});
				if (orAdd.Wait(cmd.Timeout, sender?.TokenSource.Token ?? CancellationToken.None))
				{
					sender?.OnExecuteInfo(new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: CatchMutex {cmd.Content} successfully"
					});
					return Result.SetSuccess(Encoding.UTF8.GetBytes("Lock"));
				}
				return Result.SetErr(ErrCode.DoMethod_Cus_GetLock_Condition_Timeout, "Timeout");
			}
			catch (SemaphoreFullException ex)
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes(ex.Message));
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_GetLock_Exception_SystemError, ex2.ToString());
				return Result.SetSuccess(Encoding.UTF8.GetBytes(ex2.Message));
			}
		}

		public static Result ReleaseMutex(IExecuteService sender, Command cmd)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(cmd.Content))
				{
					DefaultSemaphoreSlim.Release();
					return Result.SetSuccess(Encoding.UTF8.GetBytes("Unlock"));
				}
				SemaphoreSlim orAdd = SemaphoreSlims.GetOrAdd(cmd.Content, new SemaphoreSlim(0, 1));
				sender?.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Begin ReleaseMutex {cmd.Content}, current count: {orAdd.CurrentCount}"
				});
				orAdd.Release();
				sender?.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: ReleaseMutex {cmd.Content}, current count: {orAdd.CurrentCount}"
				});
				return Result.SetSuccess(Encoding.UTF8.GetBytes("Unlock"));
			}
			catch (SemaphoreFullException ex)
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes(ex.Message));
			}
			catch (Exception ex2)
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes(ex2.Message));
			}
		}

		public static Result InitMutex(IExecuteService sender, Command cmd)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(cmd.Content))
				{
					DefaultSemaphoreSlim = new SemaphoreSlim(1, 1);
					return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
				}
				SemaphoreSlims.AddOrUpdate(cmd.Content, new SemaphoreSlim(1, 1), (string key, SemaphoreSlim val) => new SemaphoreSlim(1));
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public static Result DisplayValue(IExecuteService sender, Command cmd)
		{
			return Result.SetSuccess();
		}

		public static Result ChargeProcessStart(IExecuteService sender, Command cmd)
		{
			try
			{
				string text = AppSettings.GetDatabaseData((SoftwareRunTime m) => m.Key == "ChangeProcess").FirstOrDefault()?.Value;
				if (string.IsNullOrWhiteSpace(text))
				{
					return Result.SetErr(ErrCode.DoMethod_Cus_ChargeStart_Condition_ClassNotFound, "ChangeProcess not found");
				}
				Type type = Type.GetType("SystemServices.ProcessMethod.Charge." + text);
				ICharge charge = Activator.CreateInstance(type) as ICharge;
				return charge.ChargeStart(sender as IProExecuteService, cmd);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_ChargeStart_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_Cus_ChargeStart_Exception_SystemError, ex.Message);
			}
		}

		public static Result ChargeProcessPause(IExecuteService sender, Command cmd)
		{
			try
			{
				string text = AppSettings.GetDatabaseData((SoftwareRunTime m) => m.Key == "ChangeProcess").FirstOrDefault()?.Value;
				if (string.IsNullOrWhiteSpace(text))
				{
					return Result.SetErr(ErrCode.DoMethod_Cus_ChargePause_Condition_ClassNotFound, "ChangeProcess not found");
				}
				Type type = Type.GetType("SystemServices.ProcessMethod.Charge." + text);
				ICharge charge = Activator.CreateInstance(type) as ICharge;
				return charge.ChargePause(sender as IProExecuteService, cmd);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_ChargePause_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_Cus_ChargePause_Exception_SystemError, ex.Message);
			}
		}

		public static Result ChargeProcessContinue(IExecuteService sender, Command cmd)
		{
			try
			{
				string text = AppSettings.GetDatabaseData((SoftwareRunTime m) => m.Key == "ChangeProcess").FirstOrDefault()?.Value;
				if (string.IsNullOrWhiteSpace(text))
				{
					return Result.SetErr(ErrCode.DoMethod_Cus_ChargeContinuation_Condition_ClassNotFound, "ChangeProcess not found");
				}
				Type type = Type.GetType("SystemServices.ProcessMethod.Charge." + text);
				ICharge charge = Activator.CreateInstance(type) as ICharge;
				return charge.ChargeContinuation(sender as IProExecuteService, cmd);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_chargeContinuation_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_Cus_chargeContinuation_Exception_SystemError, ex.Message);
			}
		}

		public static Result ChargeProcessJumpStep(IExecuteService sender, Command cmd)
		{
			try
			{
				string text = AppSettings.GetDatabaseData((SoftwareRunTime m) => m.Key == "ChangeProcess").FirstOrDefault()?.Value;
				if (string.IsNullOrWhiteSpace(text))
				{
					return Result.SetErr(ErrCode.DoMethod_Cus_ChargeJumpStep_Condition_ClassNotFound, "ChangeProcess not found");
				}
				Type type = Type.GetType("SystemServices.ProcessMethod.Charge." + text);
				ICharge charge = Activator.CreateInstance(type) as ICharge;
				return charge.ChargeJumpStep(sender as IProExecuteService, cmd);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_ChargeJumpStep_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_Cus_ChargeJumpStep_Exception_SystemError, ex.Message);
			}
		}

		public static Result ChargeProcessStop(IExecuteService sender, Command cmd)
		{
			try
			{
				string text = AppSettings.GetDatabaseData((SoftwareRunTime m) => m.Key == "ChangeProcess").FirstOrDefault()?.Value;
				if (string.IsNullOrWhiteSpace(text))
				{
					return Result.SetErr(ErrCode.DoMethod_Cus_ChargeStop_Condition_ClassNotFound, "ChangeProcess not found");
				}
				Type type = Type.GetType("SystemServices.ProcessMethod.Charge." + text);
				ICharge charge = Activator.CreateInstance(type) as ICharge;
				return charge.ChargeStop(sender as IProExecuteService, cmd);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_ChargeStop_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_Cus_ChargeStop_Exception_SystemError, ex.Message);
			}
		}

		public static Result ChargeDeviceReset(IExecuteService sender, Command cmd)
		{
			try
			{
				string text = AppSettings.GetDatabaseData((SoftwareRunTime m) => m.Key == "ChangeProcess").FirstOrDefault()?.Value;
				if (string.IsNullOrWhiteSpace(text))
				{
					return Result.SetErr(ErrCode.DoMethod_Cus_ChargeReset_Condition_ClassNotFound, "ChangeProcess not found");
				}
				Type type = Type.GetType("SystemServices.ProcessMethod.Charge." + text);
				ICharge charge = Activator.CreateInstance(type) as ICharge;
				return charge.ChargeReset(sender as IProExecuteService, cmd);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_ChargeReset_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_Cus_ChargeReset_Exception_SystemError, ex.Message);
			}
		}

		public static Result QueryChargeData(IExecuteService sender, Command cmd)
		{
			try
			{
				string text = AppSettings.GetDatabaseData((SoftwareRunTime m) => m.Key == "ChangeProcess").FirstOrDefault()?.Value;
				if (string.IsNullOrWhiteSpace(text))
				{
					return Result.SetErr(ErrCode.DoMethod_Cus_ChargeQueryData_Condition_ClassNotFound, "ChangeProcess not found");
				}
				Type type = Type.GetType("SystemServices.ProcessMethod.Charge." + text);
				ICharge charge = Activator.CreateInstance(type) as ICharge;
				return charge.ChargeQueryData(sender as IProExecuteService, cmd);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_ChargeQueryData_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_Cus_ChargeQueryData_Exception_SystemError, ex.Message);
			}
		}

		public static Result PostData(IExecuteService sender, Command cmd)
		{
			try
			{
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.Upload,
					BindChannel = sender.Channel,
					Msg = "Uploading"
				});
				Variable variable = cmd.Variables.FirstOrDefault();
				string uriString = AppSettings.GetDatabaseData((SystemConfig m) => m.ConfigurationItem == "UploadAddress")?.First()?.SetValue;
				Uri uri = new Uri(uriString);
				string text = ((!(cmd.Content == "origindata") && !string.IsNullOrWhiteSpace(cmd.Content)) ? Convert.ToString(typeof(DataUploadService).GetMethod(cmd.Content.ToLower())?.Invoke(new DataUploadService(null), new object[1] { (sender as IProExecuteService)?.EolDataReport })) : JsonConvert.SerializeObject((sender as IProExecuteService)?.EolDataReport));
				FailedUploadData failedUploadData = new FailedUploadData(uri, (sender as IProExecuteService)?.EolDataReport, variable, text);
				int num = 0;
				bool flag = false;
				byte[] data = null;
				Result result;
				do
				{
					sender?.OnExecuteInfo(new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: PostRequest({num + 1}) {failedUploadData.BaseAddress},{failedUploadData.Action}"
					});
					result = ((!cmd.Content.ToLower().Contains("enervenue")) ? HttpHelper.PostRequest(failedUploadData.BaseAddress, failedUploadData.Action, text) : HttpHelper.PostRequest(failedUploadData.BaseAddress, failedUploadData.Action, text, "", "", new Dictionary<string, string> { { "semiAuto_MEPER-TOKEN", "23c5b471-d51b-4fd1-a755-c1e9d5907671" } }));
					if (result.IsSuccess && cmd.Variables != null && ((JObject)result.Data)[variable.Key]?.ToString() == variable.Formula)
					{
						data = Encoding.UTF8.GetBytes(((JObject)result.Data)[variable.Key]?.ToString());
						flag = true;
						sender?.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Postdata success"
						});
						WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
						{
							MessageType = MessageType.Upload,
							BindChannel = sender.Channel,
							Msg = "UploadSuccess"
						});
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							LogType = LogType.SystemInfo,
							OperateType = OperateType.System,
							Content = "Postdata success",
							OriData = result.Data.ToString(),
							CurData = text,
							Method = "postdata"
						});
						break;
					}
					num++;
				}
				while (num <= cmd.Timeout && !(sender?.TokenSource.IsCancellationRequested).GetValueOrDefault(false));
				if (!flag)
				{
					if (result.Data != null)
					{
						data = Encoding.UTF8.GetBytes(((JObject)result.Data)[variable.Key]?.ToString());
						sender?.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Postdata failed " + ((JObject)result.Data)[variable.Key]
						});
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							LogType = LogType.SystemInfo,
							OperateType = OperateType.System,
							Content = "Postdata failed",
							CurData = text,
							OriData = result.Data.ToString(),
							Method = "postdata"
						});
					}
					else
					{
						sender?.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Postdata failed,reply is null"
						});
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							LogType = LogType.SystemInfo,
							OperateType = OperateType.System,
							CurData = text,
							Content = "Postdata failed",
							Method = "postdata"
						});
					}
					AppSettings.SetDatabaseData_Single(failedUploadData, isUpsert: true);
					result.Code = -1;
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.Upload,
						BindChannel = sender.Channel,
						Msg = "UploadFail"
					});
				}
				result.Data = data;
				return result;
			}
			catch (Exception ex)
			{
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.Upload,
					BindChannel = sender.Channel,
					Msg = "UploadFail"
				});
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_PostData_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message,
					Method = "postdata"
				});
				return Result.SetErr(ErrCode.DoMethod_Cus_PostData_Exception_SystemError, ex.Message);
			}
		}

		public static Result PostDataExt(IExecuteService sender, Command cmd)
		{
			try
			{
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.Upload,
					BindChannel = sender.Channel,
					Msg = "Uploading"
				});
				string[] array = cmd.Content.Split(';');
				if (array.Length < 2)
				{
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.Upload,
						BindChannel = sender.Channel,
						Msg = "UploadFail"
					});
					return Result.SetErr(ErrCode.DoMethod_Cus_PostData_Exception_SystemError, "Params format err");
				}
				Variable variable = cmd.Variables.FirstOrDefault();
				Uri uri = new Uri(array[0]);
				string text = ((!(array[1] == "origindata") && !string.IsNullOrWhiteSpace(array[1])) ? Convert.ToString(typeof(DataUploadService).GetMethod(array[1].ToLower())?.Invoke(new DataUploadService(null), new object[1] { (sender as IProExecuteService)?.EolDataReport })) : JsonConvert.SerializeObject((sender as IProExecuteService)?.EolDataReport));
				FailedUploadData failedUploadData = new FailedUploadData(uri, (sender as IProExecuteService)?.EolDataReport, variable, text);
				int num = 0;
				bool flag = false;
				byte[] data = null;
				Result result;
				do
				{
					sender?.OnExecuteInfo(new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: PostRequest({num + 1}) {failedUploadData.BaseAddress},{failedUploadData.Action}"
					});
					result = ((!cmd.Content.ToLower().Contains("enervenue")) ? HttpHelper.PostRequest(failedUploadData.BaseAddress, failedUploadData.Action, text) : HttpHelper.PostRequest(failedUploadData.BaseAddress, failedUploadData.Action, text, "", "", new Dictionary<string, string> { { "semiAuto_MEPER-TOKEN", "23c5b471-d51b-4fd1-a755-c1e9d5907671" } }));
					if (result.IsSuccess && cmd.Variables != null && ((JObject)result.Data)[variable.Key]?.ToString() == variable.Formula)
					{
						data = Encoding.UTF8.GetBytes(((JObject)result.Data)[variable.Key]?.ToString());
						flag = true;
						sender?.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Postdata success"
						});
						WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
						{
							MessageType = MessageType.Upload,
							BindChannel = sender.Channel,
							Msg = "UploadSuccess"
						});
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							LogType = LogType.SystemInfo,
							OperateType = OperateType.System,
							Content = "Postdata success",
							OriData = result.Data.ToString(),
							CurData = text,
							Method = "postdataext"
						});
						break;
					}
					num++;
				}
				while (num <= cmd.Timeout && !(sender?.TokenSource.IsCancellationRequested).GetValueOrDefault(false));
				if (!flag)
				{
					if (result.Data != null)
					{
						data = Encoding.UTF8.GetBytes(((JObject)result.Data)[variable.Key]?.ToString());
						sender?.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Postdata failed " + ((JObject)result.Data)[variable.Key]
						});
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							LogType = LogType.SystemInfo,
							OperateType = OperateType.System,
							CurData = text,
							Content = "Postdata failed",
							OriData = result.Data.ToString(),
							Method = "postdataext"
						});
					}
					else
					{
						sender?.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Postdata failed,reply is null"
						});
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							LogType = LogType.SystemInfo,
							OperateType = OperateType.System,
							CurData = text,
							Content = "Postdata failed",
							Method = "postdataext"
						});
					}
					AppSettings.SetDatabaseData_Single(failedUploadData, isUpsert: true);
					result.Code = -1;
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.Upload,
						BindChannel = sender.Channel,
						Msg = "UploadFail"
					});
				}
				result.Data = data;
				return result;
			}
			catch (Exception ex)
			{
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.Upload,
					BindChannel = sender.Channel,
					Msg = "UploadFail"
				});
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_PostData_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message,
					Method = "postdataext"
				});
				return Result.SetErr(ErrCode.DoMethod_Cus_PostData_Exception_SystemError, ex.Message);
			}
		}

		public static Result PLCHeartbeat(IExecuteService sender, Command cmd)
		{
			try
			{
				if (beat_int == 0)
				{
					beat_int = 1;
				}
				else
				{
					beat_int = 0;
				}
				if (beat_byte == byte.MaxValue)
				{
					beat_byte = 0;
				}
				else
				{
					beat_byte++;
				}
				Command command = cmd.DeepCopy();
				switch (command.Content)
				{
				case "int":
				case "bool":
					command.Content = beat_int.ToString();
					break;
				case "byte":
					command.Content = beat_byte.ToString();
					break;
				default:
					command.Content = beat_int.ToString();
					break;
				}
				Result result = DeviceManage.Instances.Send(command, sender?.TokenSource);
				if (result.IsSuccess)
				{
					return Result.SetSuccess(Encoding.UTF8.GetBytes(command.Content));
				}
				return Result.SetErr(ErrCode.DoMethod_Cus_SendHeartbeat_Commnuication_SendMessageFail, "", result.Msg);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_SendHeartbeat_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_Cus_SendHeartbeat_Exception_SystemError, ex.Message);
			}
		}

		public static Result UpsertVariableCache(IExecuteService sender, Command cmd)
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(cmd.Content))
				{
					string[] array = cmd.Content.Split(';');
					if (array.Length == 2)
					{
						string key2 = array[0];
						string value = array[1];
						sender.VariableCache.AddOrUpdate(key2, value, (string key, string val) => value);
						return Result.SetSuccess();
					}
				}
				return Result.SetErr(ErrCode.DoMethod_Cus_SetCache_Condition_ParameterError, "Parameters error");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_SetCache_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message,
					Method = "SetCache"
				});
				return Result.SetErr(ErrCode.DoMethod_Cus_SetCache_Exception_SystemError, ex.Message);
			}
		}

		public static Result ProbeCumulative(IExecuteService sender, Command cmd)
		{
			ProbeLimit probeLimit = AppSettings.DbContext.Query_SingleExpression((ProbeLimit x) => x.ProbeName == cmd.Content && x.BindChannel == cmd.Timeout);
			if (probeLimit == null)
			{
				AppSettings.DbContext.Insert_Single(new ProbeLimit
				{
					ProbeName = cmd.Content,
					ICount = 1,
					BindChannel = cmd.Timeout
				});
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			probeLimit.ICount++;
			return AppSettings.DbContext.SetEntity_Single(probeLimit) ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
		}

		public static Result MasterCompleted(IExecuteService sender, Command cmd)
		{
			MasterLimit masterLimit = AppSettings.DbContext.Db<MasterLimit>().FirstOrDefault();
			if (masterLimit == null)
			{
				return AppSettings.DbContext.Insert_Single(new MasterLimit
				{
					LastTime = DateTime.Now
				}) ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			masterLimit.LastTime = DateTime.Now;
			return AppSettings.DbContext.SetEntity_Single(masterLimit) ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
		}

		public static Result TaskMasterState(IExecuteService sender, Command cmd)
		{
			return (AppSettings.DbContext.Db<MasterLimit>().FirstOrDefault()?.ExCompleted()).GetValueOrDefault(true) ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
		}

		public static Result MountCanDevice(IExecuteService sender, Command cmd)
		{
			try
			{
				IDevice device = DeviceManage.Instances.GetDevice(cmd.DeviceId);
				if (device == null)
				{
					return Result.SetErr(ErrCode.None, "NOK: device [" + DeviceManage.Instances.MapDeviceName(cmd.DeviceId) + "] communication abnormality");
				}
				IProExecuteService proExecuteService = null;
				IChargeExecuteService chargeExecuteService = null;
				ZLGCanComm zLGCanComm = null;
				CommnuicationType commnuicationType = device.CommnuicationType;
				CommnuicationType commnuicationType2 = commnuicationType;
				if (commnuicationType2 == CommnuicationType.ZCAN)
				{
					proExecuteService = sender as IProExecuteService;
					chargeExecuteService = sender as IChargeExecuteService;
					if (device is ZLGCanComm zLGCanComm2)
					{
						CreateDbcMatch(proExecuteService, zLGCanComm2);
						CreateDbcMatch(chargeExecuteService, zLGCanComm2);
						zLGCanComm2.UDSService.TransferBurnInfo += delegate(string e)
						{
							sender.OnExecuteInfo(new Result
							{
								Msg = e
							});
						};
						return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
					}
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, "NOK: " + ex.Message);
			}
		}

		public static Result SaveCanLog(IExecuteService sender, Command cmd)
		{
			try
			{
				IDevice device = DeviceManage.Instances.GetDevice(cmd.DeviceId);
				if (device == null)
				{
					return Result.SetErr(ErrCode.None, "Device:[" + DeviceManage.Instances.MapDeviceName(cmd.DeviceId) + "] communication abnormality");
				}
				IProExecuteService proExecuteService = null;
				IChargeExecuteService chargeExecuteService = null;
				ZLGCanComm zLGCanComm = null;
				CommnuicationType commnuicationType = device.CommnuicationType;
				CommnuicationType commnuicationType2 = commnuicationType;
				if (commnuicationType2 == CommnuicationType.ZCAN)
				{
					proExecuteService = sender as IProExecuteService;
					chargeExecuteService = sender as IChargeExecuteService;
					if (device is ZLGCanComm zLGCanComm2)
					{
						proExecuteService?.CanCacheIds.Add(zLGCanComm2.CacheId);
						chargeExecuteService?.CanCacheIds.Add(zLGCanComm2.CacheId);
						return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
					}
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			catch (Exception ex)
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK: " + ex.Message));
			}
		}

		public static Result UnmountCanDevice(IExecuteService sender, Command cmd)
		{
			try
			{
				if (DeviceManage.Instances.DisposeDevice(cmd.DeviceId))
				{
					return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			catch (Exception ex)
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK: " + ex.Message));
			}
		}

		private static void CreateDbcMatch(IProExecuteService sender, ZLGCanComm can)
		{
			if (sender == null || !sender.TestScheme.MountCanDevices.Any())
			{
				return;
			}
			MountCanDevice mountCanDevice = sender.TestScheme.MountCanDevices.FirstOrDefault((MountCanDevice x) => x.DeviceId == can.DevID && x.BindChan == sender.Channel);
			if (mountCanDevice == null)
			{
				return;
			}
			DBC dBC = sender.DbcDetail(mountCanDevice.DBCId);
			if (dBC == null)
			{
				return;
			}
			List<string> list = new List<string>();
			var enumerable = from m in dBC.FrameContents
				from n in from x in m.FrameDetails
					where x.Checked
					select x
				select new
				{
					id = m.FrameId,
					content = n
				};
			foreach (var item in enumerable)
			{
				if (!sender.DBCMatch.TryAdd(Convert.ToUInt32(item.id, 16), new List<FrameDetail> { item.content }))
				{
					sender.DBCMatch[Convert.ToUInt32(item.id, 16)].Add(item.content);
				}
				sender.VariableCache.AddOrUpdate(item.content.Name, string.Empty, (string key, string val) => string.Empty);
			}
			if (!sender.DBCMatch.Any())
			{
				return;
			}
			can.OnCanFrameReceived += delegate(ZCAN_Receive_Data e)
			{
				if (sender.DBCMatch.ContainsKey(GetId(e.frame.can_id)))
				{
					string text3 = string.Empty;
					string text4 = string.Empty;
					byte[] data2 = e.frame.data;
					foreach (byte b2 in data2)
					{
						text3 = Convert.ToString(b2, 2).PadLeft(8, '0') + text3;
						text4 += Convert.ToString(b2, 2).PadLeft(8, '0');
					}
					foreach (FrameDetail item2 in sender.DBCMatch[GetId(e.frame.can_id)])
					{
						string _tmp2 = AnalyzeMethod.AnalyzeSignal(item2, (item2.OrderBy == OrderBy_Can.LSB) ? text3 : text4);
						sender.VariableCache.AddOrUpdate(item2.Name, _tmp2, (string key, string val) => _tmp2);
					}
				}
			};
			can.OnCanFDFrameReceived += delegate(ZCAN_ReceiveFD_Data e)
			{
				if (sender.DBCMatch.ContainsKey(GetId(e.frame.can_id)))
				{
					string text = string.Empty;
					string text2 = string.Empty;
					byte[] data = e.frame.data;
					foreach (byte b in data)
					{
						text = Convert.ToString(b, 2).PadLeft(8, '0') + text;
						text2 += Convert.ToString(b, 2).PadLeft(8, '0');
					}
					foreach (FrameDetail item3 in sender.DBCMatch[GetId(e.frame.can_id)])
					{
						string _tmp = AnalyzeMethod.AnalyzeSignal(item3, (item3.OrderBy == OrderBy_Can.LSB) ? text : text2);
						sender.VariableCache.AddOrUpdate(item3.Name, _tmp, (string key, string val) => _tmp);
					}
				}
			};
		}

		private static uint GetId(uint id)
		{
			return id & 0x1FFFFFFFu;
		}

		private static void CreateDbcMatch(IChargeExecuteService sender, ZLGCanComm can)
		{
			if (sender == null || !sender.TestScheme.MountCanDevices.Any())
			{
				return;
			}
			MountCanDevice mountCanDevice = sender.TestScheme.MountCanDevices.FirstOrDefault((MountCanDevice x) => x.DeviceId == can.DevID && x.BindChan == sender.Channel);
			if (mountCanDevice == null)
			{
				return;
			}
			DBC dBC = sender.DbcDetail(mountCanDevice.DBCId);
			if (dBC == null)
			{
				return;
			}
			Dictionary<uint, List<FrameDetail>> dbcMatch = new Dictionary<uint, List<FrameDetail>>();
			var enumerable = from m in dBC.FrameContents
				from n in m.FrameDetails
				select new
				{
					id = m.FrameId,
					content = n
				} into detail
				join key in from x in sender.TestScheme.VariableDBCs
					select x.OriginalName on detail.content.Name equals key
				select detail;
			foreach (var item in enumerable)
			{
				if (!dbcMatch.TryAdd(Convert.ToUInt32(item.id, 16), new List<FrameDetail> { item.content }))
				{
					dbcMatch[Convert.ToUInt32(item.id, 16)].Add(item.content);
				}
				sender.VariableCache.AddOrUpdate(item.content.Name, string.Empty, (string key, string val) => string.Empty);
			}
			if (!dbcMatch.Any())
			{
				return;
			}
			can.OnCanFrameReceived += delegate(ZCAN_Receive_Data e)
			{
				if (dbcMatch.ContainsKey(e.frame.can_id))
				{
					string text3 = string.Empty;
					string text4 = string.Empty;
					byte[] data2 = e.frame.data;
					foreach (byte b2 in data2)
					{
						text3 = Convert.ToString(b2, 2).PadLeft(8, '0') + text3;
						text4 += Convert.ToString(b2, 2).PadLeft(8, '0');
					}
					foreach (FrameDetail item2 in dbcMatch[e.frame.can_id])
					{
						string _tmp2 = AnalyzeMethod.AnalyzeSignal(item2, (item2.OrderBy == OrderBy_Can.LSB) ? text3 : text4);
						sender.VariableCache.AddOrUpdate(item2.Name, _tmp2, (string key, string val) => _tmp2);
					}
				}
			};
			can.OnCanFDFrameReceived += delegate(ZCAN_ReceiveFD_Data e)
			{
				if (dbcMatch.ContainsKey(e.frame.can_id))
				{
					string text = string.Empty;
					string text2 = string.Empty;
					byte[] data = e.frame.data;
					foreach (byte b in data)
					{
						text = Convert.ToString(b, 2).PadLeft(8, '0') + text;
						text2 += Convert.ToString(b, 2).PadLeft(8, '0');
					}
					foreach (FrameDetail item3 in dbcMatch[e.frame.can_id])
					{
						string _tmp = AnalyzeMethod.AnalyzeSignal(item3, (item3.OrderBy == OrderBy_Can.LSB) ? text : text2);
						sender.VariableCache.AddOrUpdate(item3.Name, _tmp, (string key, string val) => _tmp);
					}
				}
			};
		}

		public static Result AppendCycleMessage(IExecuteService sender, Command cmd)
		{
			try
			{
				IDevice device = DeviceManage.Instances.GetDevice(cmd.DeviceId);
				if (device == null)
				{
					return Result.SetErr(ErrCode.None, "NOK: device [" + DeviceManage.Instances.MapDeviceName(cmd.DeviceId) + "] communication abnormality");
				}
				ZLGCanComm zLGCanComm = null;
				Command command = null;
				CommnuicationType commnuicationType = device.CommnuicationType;
				CommnuicationType commnuicationType2 = commnuicationType;
				if (commnuicationType2 == CommnuicationType.ZCAN)
				{
					zLGCanComm = device as ZLGCanComm;
					command = cmd.DeepCopy();
					if (AppSettings.Others.TryGetValue("Project", out JToken value))
					{
						command.Description = value.Value<string>();
					}
					if (zLGCanComm != null)
					{
						return zLGCanComm.UDSService.AppendCycleMessage(command);
					}
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, "NOK: " + ex.Message);
			}
		}

		public static Result RemoveCycleMessage(IExecuteService sender, Command cmd)
		{
			try
			{
				IDevice device = DeviceManage.Instances.GetDevice(cmd.DeviceId);
				if (device == null)
				{
					return Result.SetErr(ErrCode.None, "NOK: device [" + DeviceManage.Instances.MapDeviceName(cmd.DeviceId) + "] communication abnormality");
				}
				ZLGCanComm zLGCanComm = null;
				CommnuicationType commnuicationType = device.CommnuicationType;
				CommnuicationType commnuicationType2 = commnuicationType;
				if (commnuicationType2 == CommnuicationType.ZCAN && device is ZLGCanComm zLGCanComm2)
				{
					return zLGCanComm2.UDSService.RemoveCycleMessage(cmd);
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, "NOK: " + ex.Message);
			}
		}

		public static Result StartCycleMessage(IExecuteService sender, Command cmd)
		{
			try
			{
				IDevice device = DeviceManage.Instances.GetDevice(cmd.DeviceId);
				if (device == null)
				{
					return Result.SetErr(ErrCode.None, "NOK: device [" + DeviceManage.Instances.MapDeviceName(cmd.DeviceId) + "] communication abnormality");
				}
				ZLGCanComm zLGCanComm = null;
				CommnuicationType commnuicationType = device.CommnuicationType;
				CommnuicationType commnuicationType2 = commnuicationType;
				if (commnuicationType2 == CommnuicationType.ZCAN && device is ZLGCanComm zLGCanComm2)
				{
					return zLGCanComm2.UDSService.StartCycleMessage();
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, "NOK: " + ex.Message);
			}
		}

		public static Result StopCycleMessage(IExecuteService sender, Command cmd)
		{
			try
			{
				IDevice device = DeviceManage.Instances.GetDevice(cmd.DeviceId);
				if (device == null)
				{
					return Result.SetErr(ErrCode.None, "NOK: device [" + DeviceManage.Instances.MapDeviceName(cmd.DeviceId) + "] communication abnormality");
				}
				ZLGCanComm zLGCanComm = null;
				CommnuicationType commnuicationType = device.CommnuicationType;
				CommnuicationType commnuicationType2 = commnuicationType;
				if (commnuicationType2 == CommnuicationType.ZCAN && device is ZLGCanComm zLGCanComm2)
				{
					return zLGCanComm2.UDSService.StopCycleMessage();
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, "NOK: " + ex.Message);
			}
		}

		public static Result ControlCycleMessage(IExecuteService sender, Command cmd)
		{
			try
			{
				IDevice device = DeviceManage.Instances.GetDevice(cmd.DeviceId);
				if (device == null)
				{
					return Result.SetErr(ErrCode.None, "NOK: device [" + DeviceManage.Instances.MapDeviceName(cmd.DeviceId) + "] communication abnormality");
				}
				ZLGCanComm zLGCanComm = null;
				CommnuicationType commnuicationType = device.CommnuicationType;
				CommnuicationType commnuicationType2 = commnuicationType;
				if (commnuicationType2 == CommnuicationType.ZCAN && device is ZLGCanComm zLGCanComm2)
				{
					return zLGCanComm2.UDSService.ControlCycleMessage(cmd);
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, "NOK: " + ex.Message);
			}
		}

		public static Result WriteBarcode_UDS(IExecuteService sender, Command cmd)
		{
			try
			{
				string text = AppSettings.GetDatabaseData((SystemConfig m) => m.ConfigurationItem == "ProjectID").FirstOrDefault().SetValue;
				if (text == "F85020")
				{
					text = "F85017";
				}
				Type type = Type.GetType("SystemServices.ProcessMethod.Project." + text + "_CustomizedMethod");
				ICustomizedMethod customizedMethod = Activator.CreateInstance(type) as ICustomizedMethod;
				return customizedMethod.WriteBarcode_UDS(sender, cmd);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_WriteBarcode_UDS_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message,
					Method = "WriteBarcode"
				});
				return Result.SetErr(ErrCode.DoMethod_Cus_WriteBarcode_UDS_Exception_SystemError, ex.Message);
			}
		}

		public static Result CheckCanData(IExecuteService sender, Command cmd)
		{
			try
			{
				string text = AppSettings.GetDatabaseData((SystemConfig m) => m.ConfigurationItem == "ProjectID").FirstOrDefault().SetValue;
				if (text == "F85020")
				{
					text = "F85017";
				}
				Type type = Type.GetType("SystemServices.ProcessMethod.Project." + text + "_CustomizedMethod");
				ICustomizedMethod customizedMethod = Activator.CreateInstance(type) as ICustomizedMethod;
				return customizedMethod.CheckCanBusData(sender, cmd);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_CheckCanbusData_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message,
					Method = "CheckCanBusData"
				});
				return Result.SetErr(ErrCode.DoMethod_Cus_CheckCanbusData_Exception_SystemError, ex.Message);
			}
		}

		public static Result TaskBegin(IExecuteService sender, Command cmd)
		{
			return Result.SetSuccess(Encoding.UTF8.GetBytes("Task [" + cmd.Content + "] created"));
		}

		public static Result TaskEnd(IExecuteService sender, Command cmd)
		{
			return Result.SetSuccess(Encoding.UTF8.GetBytes("Task [" + cmd.Content + "] completed"));
		}

		public static Result TaskWait(IExecuteService sender, Command cmd)
		{
			sender.TaskWait(cmd.Content);
			return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
		}

		public static Result TaskWaitAll(IExecuteService sender, Command cmd)
		{
			sender.TaskWaitAll();
			return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
		}

		public static Result RmoteProcessOE(IExecuteService sender, Command cmd)
		{
			try
			{
				string[] array = cmd.Content.Split(";");
				if (int.TryParse(array[0], out var result))
				{
					if (AppSettings.EolIsTesting[result + 998])
					{
						return Result.SetSuccess();
					}
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.OESTART,
						BindChannel = result + 998,
						Msg = ((array.Length > 1) ? array[1] : "Remote boot OE")
					});
					return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
				}
				return Result.SetErr(ErrCode.DoMethod_Cus_RemoteBoot_Condition_ParameterError, "Parameter[" + cmd.Content + "] err");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_RemoteBoot_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					OperateType = OperateType.System,
					Content = ex.Message,
					Method = "RmoteProcessOE"
				});
				return Result.SetErr(ErrCode.DoMethod_Cus_RemoteBoot_Exception_SystemError, ex.Message);
			}
		}

		public static Result BindByte(IExecuteService sender, Command cmd)
		{
			ProExecuteService_Volvo_OneEngine proExecuteService_Volvo_OneEngine = sender as ProExecuteService_Volvo_OneEngine;
			Volvo_OneEngine_Tx_Item volvo_OneEngine_Tx_Item = proExecuteService_Volvo_OneEngine.Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_TxDetails.FirstOrDefault((Volvo_OneEngine_Tx_Item m) => m.Description == cmd.CommandName);
			if (volvo_OneEngine_Tx_Item == null)
			{
				return Result.SetErr(ErrCode.DoMethod_Cus_BindByte_Condition_BtyeNameNotFound, "Byte[" + cmd.CommandName + "] not found");
			}
			string text = cmd.Content.DynamicCalc(proExecuteService_Volvo_OneEngine.VariableCache);
			if (!string.IsNullOrEmpty(text))
			{
				string value = string.Empty;
				if (volvo_OneEngine_Tx_Item.FormatType == Volvo_FormatType.Motorola)
				{
					value = float.Parse(text).FloatToIntString().PadLeft(volvo_OneEngine_Tx_Item.Len * 2, '0');
				}
				volvo_OneEngine_Tx_Item.Value = value;
				proExecuteService_Volvo_OneEngine.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Respond:MeasurementAlways=>{volvo_OneEngine_Tx_Item.Description}({value})"
				});
				proExecuteService_Volvo_OneEngine.OnDisplayVal(Result.SetSuccess(new KeyValPairBattery
				{
					StepIndex = volvo_OneEngine_Tx_Item.StartByte,
					StepName = volvo_OneEngine_Tx_Item.Description,
					Key = volvo_OneEngine_Tx_Item.Description,
					Value = volvo_OneEngine_Tx_Item.Value,
					IsPass = true,
					DisplayValType = DisplayValType.BasicInfo
				}));
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			return Result.SetErr(ErrCode.DoMethod_Cus_BindByte_Condition_VariableNotFound, "Variable[" + cmd.Content + "] not found");
		}

		public static Result RemoteOE(IExecuteService sender, Command cmd)
		{
			string text = AppSettings.GetDatabaseData_Single((SoftwareRunTime m) => m.Key == "RemoteOE_IPAddress")?.Value;
			if (string.IsNullOrWhiteSpace(text))
			{
				return Result.SetErr(ErrCode.DoMethod_Cus_RemoteOE_Condition_ParameterErrorIP, "IPAddress is null");
			}
			string text2 = AppSettings.GetDatabaseData_Single((SoftwareRunTime m) => m.Key == "RemoteOE_Port")?.Value;
			if (string.IsNullOrWhiteSpace(text2))
			{
				return Result.SetErr(ErrCode.DoMethod_Cus_RemoteOE_Condition_ParameterErrorRemotePort, "Remote port is null");
			}
			try
			{
				using UdpClient udpClient = new UdpClient(65514);
				IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(text), int.Parse(text2));
				udpClient.Client.ReceiveTimeout = 20000;
				string text3 = Encoding.ASCII.GetBytes(cmd.Content).ByteToHexString();
				string text4 = ("00 02 " + text3 + " 20 20 20 20 20 20 20 20 20 20").Replace(" ", string.Empty);
				byte[] array = new byte[text4.Length / 2];
				for (int i = 0; i < text4.Length / 2; i++)
				{
					array[i] = (byte)Convert.ToInt32(text4[2 * i].ToString() + text4[2 * i + 1], 16);
				}
				if (udpClient.Send(array, array.Length, remoteEP) > 0)
				{
					byte[] array2 = udpClient.Receive(ref remoteEP);
					string text5 = string.Empty;
					for (int j = 0; j < array2.Length; j++)
					{
						text5 = text5 + array2[j].ToString("X2") + " ";
					}
					return Result.SetSuccess(Encoding.ASCII.GetBytes(text5.TrimEnd()));
				}
				return Result.SetErr(ErrCode.DoMethod_Cus_RemoteOE_Commnuication_SendMessageFail, "Send message err");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_Cus_RemoteOE_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_Cus_RemoteOE_Exception_SystemError, ex.Message);
			}
		}

		public static Result TaskScheduler(IExecuteService sender, Command cmd)
		{
			string taskName = string.Empty;
			if (string.IsNullOrWhiteSpace(cmd.Content) && AppSettings.Others.TryGetValue("TaskScheduler", out JToken value))
			{
				taskName = value.Value<string>();
			}
			else
			{
				taskName = cmd.Content;
			}
			if (string.IsNullOrEmpty(taskName))
			{
				return Result.SetErr(ErrCode.None, "Task name is empty");
			}
			Task.Run(delegate
			{
				bool getOnce = false;
				while (!sender.TokenSource.IsCancellationRequested)
				{
					string text = taskName;
					string text2 = text;
					if (text2 == "VF status report")
					{
						ChargeAndDischargeStautsReport(sender, ref getOnce);
					}
					Thread.Sleep(cmd.Timeout);
				}
			});
			return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
		}

		private static void ChargeAndDischargeStautsReport(IExecuteService service, ref bool getOnce)
		{
			try
			{
				if (!(service is IProExecuteService { ChargeStatus: ChargeStatusType.Running } proExecuteService))
				{
					return;
				}
				if (!getOnce && double.TryParse(proExecuteService.VariableCache.GetOrAdd("ChargeRuntime", "0"), out var result) && TimeSpan.FromMilliseconds(result) > TimeSpan.FromSeconds(60.0))
				{
					string _current = proExecuteService.VariableCache.GetOrAdd("Current", "0");
					string _currentBMS = proExecuteService.VariableCache.GetOrAdd("BMS_PackCur_MEAS", "0");
					proExecuteService.VariableCache.AddOrUpdate("CurrentRecord", _current, (string key, string val) => _current);
					proExecuteService.VariableCache.AddOrUpdate("BMSCurrentRecord", _currentBMS, (string key, string val) => _currentBMS);
					getOnce = true;
				}
				if (AppSettings.Others.TryGetValue("ApiBaseAddress", out JToken value))
				{
					HttpHelper.PostRequest(value.Value<string>(), "Charge.progress", new[]
					{
						new
						{
							sn = proExecuteService.VariableCache.GetOrAdd("Barcode", string.Empty),
							val = proExecuteService.VariableCache.GetOrAdd("BMS_SocActual_EST", "0"),
							ocv = proExecuteService.VariableCache.GetOrAdd("Voltage", "0")
						}
					});
				}
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemError,
					Method = "ChargeAndDischargeStautsReport",
					Content = ex.Message
				});
			}
		}

		public static Result CustomTask(IExecuteService sender, Command cmd)
		{
			return (Result)(typeof(CusMethod).GetMethod(cmd.Content, BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.NonPublic)?.Invoke(null, new object[2] { sender, cmd }));
		}

		private static Result VF_QueryTemperature(IExecuteService sender, Command cmd)
		{
			if (!AppSettings.Others.TryGetValue("ApiBaseAddress", out JToken value))
			{
				return Result.SetErr(ErrCode.None, "API base address not found");
			}
			try
			{
				ApiResult<string> apiResult = HttpHelper.HttpGetRequest(value.Value<string>(), "Charge.queryTemp?id=1");
				if (apiResult.StatusCode != HttpStatusCode.OK)
				{
					return Result.SetErr(ErrCode.None, apiResult.Msg);
				}
				if (apiResult.Data[1].ToString() != "0")
				{
					return Result.SetErr(ErrCode.None, apiResult.Data[1].ToString());
				}
				string text = JsonConvert.DeserializeObject<TemperatureInfo>(apiResult.Data.Replace(" ", "").Replace("\n", "").Substring(3, apiResult.Data.LastIndexOf("]") - 4))?.LocationList.FirstOrDefault((Temperautre x) => x.LocationCode == StationInfo.VF_Index_Station[$"{4 * (AppSettings.Others["WorkStationNumber"].Value<int>() - 1) + (sender?.Channel ?? 1)}"])?.Temperature;
				if (text == null)
				{
					return Result.SetErr(ErrCode.None, $"Station {AppSettings.Others["WorkStationNumber"].Value<int>()}, channel {sender?.Channel}, temperature info not found");
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes(text));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		private static Result VF_ResultReport(IExecuteService sender, Command cmd)
		{
			WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
			{
				MessageType = MessageType.Upload,
				BindChannel = sender.Channel,
				Msg = "Uploading"
			});
			if (!AppSettings.Others.TryGetValue("ApiBaseAddress", out JToken value))
			{
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.Upload,
					BindChannel = sender.Channel,
					Msg = "UploadFail"
				});
				return Result.SetErr(ErrCode.None, "API base address not found");
			}
			try
			{
				IEnumerable<EolData> enumerable = (from x in (sender as IProExecuteService)?.EolDataReport.EolStepDatas.SelectMany((EolStepData x) => x.EolDatas)
					where x.IsUpload
					select x);
				if (enumerable == null || !enumerable.Any())
				{
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.Upload,
						BindChannel = sender.Channel,
						Msg = "UploadFail"
					});
					return Result.SetErr(ErrCode.None, "No data found to upload");
				}
				ApiResult<string> apiResult = HttpHelper.HttpPostRequest(value.Value<string>(), "Charge.result?sn=" + sender.Barcode, $"{{{string.Join(',', enumerable.Select((EolData x) => $"\"{x.UploadName}\":\"{x.VarValue}\""))},\"NG_Flag\":{((enumerable.Any((EolData x) => x.Result == "FAIL") || sender == null || sender.Status != 0) ? 1 : 0)}}}");
				if (apiResult.StatusCode != HttpStatusCode.OK)
				{
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.Upload,
						BindChannel = sender.Channel,
						Msg = "UploadFail"
					});
					return Result.SetErr(ErrCode.None, apiResult.Msg);
				}
				if (apiResult.Data[1].ToString() != "0")
				{
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.Upload,
						BindChannel = sender.Channel,
						Msg = "UploadFail"
					});
					return Result.SetSuccess(Encoding.UTF8.GetBytes(apiResult.Data.Replace("[", string.Empty).Replace("]", string.Empty).Split(',')[1]));
				}
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.Upload,
					BindChannel = sender.Channel,
					Msg = "UploadSuccess"
				});
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.Upload,
					BindChannel = sender.Channel,
					Msg = "UploadFail"
				});
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public static Result EISProcessStart(IExecuteService sender, Command cmd)
		{
			return EIS01A_30Methods.Instance.CusMethodStart(cmd);
		}

		public static Result EISMasterStart(IExecuteService sender, Command cmd)
		{
			return EIS01A_30Methods.Instance.CusMethodStart(cmd, isExt: true);
		}

		public static Result EISProcessRunDetail(IExecuteService sender, Command cmd)
		{
			if (string.IsNullOrWhiteSpace(cmd.DeviceId))
			{
				return Result.SetErr(ErrCode.None, "DeviceId is null");
			}
			EISComm eis = DeviceManage.Instances.GetDevice(cmd.DeviceId) as EISComm;
			if (eis == null)
			{
				return Result.SetSuccess("DeviceId is null");
			}
			Action<string, string> action = null;
			action = delegate(string s, string e)
			{
				if (s == eis.DevID)
				{
					sender?.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + e
					});
				}
			};
			EIS01A_30Methods.Instance.DetailRecord += action;
			Result result = EIS01A_30Methods.Instance.CusMethodRunDetail(cmd, sender?.TokenSource);
			EIS01A_30Methods.Instance.DetailRecord -= action;
			return result;
		}

		public static Result EISQueryRealResistance(IExecuteService sender, Command cmd)
		{
			return EIS01A_30Methods.Instance.CusMethodQueryRealResistance(cmd);
		}

		public static Result EISQueryFrequencyResistance(IExecuteService sender, Command cmd)
		{
			return EIS01A_30Methods.Instance.CusMethodQueryFrequencyResistance(cmd);
		}

		public static Result EISProcessPause(IExecuteService sender, Command cmd)
		{
			return EIS01A_30Methods.Instance.CusMethodPause(cmd);
		}

		public static Result EISProcessResume(IExecuteService sender, Command cmd)
		{
			return EIS01A_30Methods.Instance.CusMethodResume(cmd);
		}

		public static Result EISProcessAbort(IExecuteService sender, Command cmd)
		{
			return EIS01A_30Methods.Instance.CusMethodStop(cmd);
		}

		public static Result EISResetDevice(IExecuteService sender, Command cmd)
		{
			return EIS01A_30Methods.Instance.CusMethodReset(cmd);
		}
	}
	public static class StdMethod
	{
		public static Result DoMethod_StdProcess(this Command cmd, IExecuteService sender)
		{
			try
			{
				if (!cmd.IsSystemMethod())
				{
					if (!AnalyzeCommand(cmd, sender.VariableCache, out var cmd2))
					{
						sender.OnExecuteInfo(new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Analyze command [{cmd.CommandName}] error, {cmd.Content}"
						});
						return Result.SetErr(ErrCode.DoMethod_StdProcess_Condition_AnalyzeCommandFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Command [{cmd.CommandName}] error, {cmd.Content}");
					}
					Command command = cmd.DeepClone<Command>();
					command.Content = cmd2;
					if (command.AppendQualifier == AppendQualifier.AND)
					{
						sender.CommandCache += command.Content;
						return new Result
						{
							Code = 1
						};
					}
					command.Content = sender.CommandCache + command.Content;
					sender.CommandCache = string.Empty;
					if (command.DelayTime > 0)
					{
						sender.OnExecuteInfo(new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {command.CommandName}, Delay execution {command.DelayTime} ms"
						});
						Stopwatch stopwatch = Stopwatch.StartNew();
						while (stopwatch.ElapsedMilliseconds <= command.DelayTime && !sender.TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop)
						{
							Thread.Sleep(1);
						}
					}
					sender.OnExecuteInfo(new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Transmit({command.Content})"
					});
					Result result = DeviceManage.Instances.Send(command, sender.TokenSource);
					if (!result.IsSuccess)
					{
						return result;
					}
					if (result.HasData)
					{
						sender.OnExecuteInfo(new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Receive bytes({((byte[])result.Data).BytesToBytesStr()})"
						});
					}
					return result;
				}
				return cmd.DoMethod_Cus<Result>(sender);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DoMethod_StdProcess_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DoMethod_StdProcess_Exception_SystemError, ex.Message);
			}
		}

		private static bool AnalyzeCommand(Command command, ConcurrentDictionary<string, string> variableCache, out string cmd)
		{
			cmd = string.Empty;
			if (string.IsNullOrWhiteSpace(command.Content))
			{
				return true;
			}
			cmd = ExtensionServicesMethod.AnalyzeExpression_String(command.Content, variableCache);
			if (cmd.Contains("not found") || cmd.Contains("["))
			{
				return false;
			}
			return true;
		}

		public static bool IsSystemMethod(this Instruction instruction)
		{
			return new List<string> { "FUNCTION", "SYSTEM" }.Contains(instruction.Category.ToUpper());
		}

		public static bool IsSystemMethod(this Command cmd)
		{
			return AppSettings.CusMethods.Contains(cmd.Description);
		}

		public static Result DoMethod_SimpleSend_Instruction(this Instruction instruction, bool isDebug = false)
		{
			InstructionDebug_Result instructionDebug_Result = new InstructionDebug_Result
			{
				InstructionName = instruction.InstructionName
			};
			if (isDebug)
			{
				Result result = ExtensionServicesMethod.CheckMaintenanceModel();
				if (!result.IsSuccess)
				{
					instructionDebug_Result.Infos.Add(new Info
					{
						Tx = new CommandTx
						{
							CommandName = instruction.Commands.FirstOrDefault()?.CommandName,
							CommandContent = instruction.Commands.FirstOrDefault()?.Content
						},
						Errinfo = "System warn: " + result.Msg
					});
					return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Commnuication_SendMessageFail, "System warn: " + result.Msg, instructionDebug_Result);
				}
			}
			ConcurrentDictionary<string, string> concurrentDictionary = new ConcurrentDictionary<string, string>();
			foreach (Command command2 in instruction.Commands)
			{
				CommandTx commandTx = new CommandTx
				{
					CommandName = command2.CommandName,
					CommandContent = command2.Content
				};
				if (!AnalyzeCommand(command2, concurrentDictionary, out var cmd))
				{
					instructionDebug_Result.Infos.Add(new Info
					{
						Tx = commandTx,
						Errinfo = "Command [" + command2.CommandName + "] error, " + command2.Content
					});
					return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Condition_AnalyzeCommandFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Command [{command2.CommandName}] error, {command2.Content}", instructionDebug_Result);
				}
				Command command = command2.DeepClone<Command>();
				command.Content = cmd;
				Result result2;
				if (!command2.IsSystemMethod())
				{
					IDevice device = DeviceManage.Instances.GetDevice(command2.DeviceId);
					if (command.DelayTime > 0)
					{
						Stopwatch stopwatch = Stopwatch.StartNew();
						while (stopwatch.ElapsedMilliseconds <= command.DelayTime && !AppSettings.EolEmergencyStop)
						{
							Thread.Sleep(1);
						}
					}
					if (device == null)
					{
						instructionDebug_Result.Infos.Add(new Info
						{
							Tx = commandTx,
							Errinfo = "Device:[" + DeviceManage.Instances.MapDeviceName(command2.DeviceId) + "] communication abnormality"
						});
						return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Commnuication_DeviceNotFound, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Device:[{DeviceManage.Instances.MapDeviceName(command2.DeviceId)}] communication abnormality", instructionDebug_Result);
					}
					commandTx.DeviceName = device.DevName;
					result2 = DeviceManage.Instances.Send(command2, null);
				}
				else
				{
					result2 = command2.DoMethod_Cus<Result>(null);
				}
				if (!result2.IsSuccess)
				{
					instructionDebug_Result.Infos.Add(new Info
					{
						Tx = commandTx,
						Errinfo = "System warn: " + result2.Msg
					});
					return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Commnuication_SendMessageFail, "System warn: " + result2.Msg, instructionDebug_Result);
				}
				if (result2.HasData)
				{
					string text = ((byte[])result2.Data).BytesToBytesStr();
					if (command2.Variables.Any())
					{
						foreach (Variable cmdVal in command2.Variables)
						{
							cmdVal.OriVal = ((byte[])result2.Data).BytesToBytesStr();
							if (!cmdVal.VarAnalyze())
							{
								instructionDebug_Result.Infos.Add(new Info
								{
									Tx = commandTx,
									Errinfo = "System warn: function [" + cmdVal.AnalyzeMethod + "] exception  " + cmdVal.ErrInfo
								});
								return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Condition_VarAnalyzeFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Method({cmdVal.AnalyzeMethod}) exception", instructionDebug_Result);
							}
							commandTx.Rx.Add(cmdVal);
							concurrentDictionary.AddOrUpdate(cmdVal.Key, cmdVal.Val, (string key, string val) => cmdVal.Val);
						}
					}
				}
				instructionDebug_Result.Infos.Add(new Info
				{
					Tx = commandTx
				});
			}
			return isDebug ? Result.SetSuccess(instructionDebug_Result) : Result.SetSuccess(concurrentDictionary);
		}

		public static Result DoMethod_SimpleSend_Instruction_HasUnit(this Instruction instruction)
		{
			ConcurrentDictionary<string, string> concurrentDictionary = new ConcurrentDictionary<string, string>();
			List<VariableDetail> list = new List<VariableDetail>();
			foreach (Command command2 in instruction.Commands)
			{
				CommandTx commandTx = new CommandTx
				{
					CommandName = command2.CommandName,
					CommandContent = command2.Content
				};
				if (!AnalyzeCommand(command2, concurrentDictionary, out var cmd))
				{
					return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Condition_AnalyzeCommandFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Command [{command2.CommandName}] error, {command2.Content}");
				}
				Command command = command2.DeepClone<Command>();
				command.Content = cmd;
				Result result;
				if (!command2.IsSystemMethod())
				{
					IDevice device = DeviceManage.Instances.GetDevice(command2.DeviceId);
					if (device == null)
					{
						return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Commnuication_DeviceNotFound, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Device:[{DeviceManage.Instances.MapDeviceName(command2.DeviceId)}] communication abnormality");
					}
					commandTx.DeviceName = device.DevName;
					result = DeviceManage.Instances.Send(command2, null);
				}
				else
				{
					result = command2.DoMethod_Cus<Result>(null);
				}
				if (!result.IsSuccess)
				{
					return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Commnuication_SendMessageFail, "System warn: " + result.Msg);
				}
				if (!result.HasData)
				{
					continue;
				}
				string text = ((byte[])result.Data).BytesToBytesStr();
				if (!command2.Variables.Any())
				{
					continue;
				}
				foreach (Variable cmdVal in command2.Variables)
				{
					cmdVal.OriVal = ((byte[])result.Data).BytesToBytesStr();
					if (!cmdVal.VarAnalyze())
					{
						return Result.SetErr(ErrCode.DoMethod_SimpleSend_Instruction_Condition_VarAnalyzeFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Method({cmdVal.AnalyzeMethod}) exception");
					}
					commandTx.Rx.Add(cmdVal);
					concurrentDictionary.AddOrUpdate(cmdVal.Key, cmdVal.Val, (string key, string val) => cmdVal.Val);
					list.Add(new VariableDetail
					{
						Name = cmdVal.Key,
						Value = cmdVal.Val,
						Unit = cmdVal.Unit
					});
				}
			}
			return Result.SetSuccess(list);
		}

		public static bool DoMethod_Guiding_SignalInstruction(this Instruction instruction, IGuidingProcessService sender, ObservableCollection<GuidingProcessDetail> details)
		{
			try
			{
				foreach (Command command2 in instruction.Commands)
				{
					if (!AnalyzeCommand(command2, sender.Cache_Signal, out var cmd))
					{
						return false;
					}
					Command command = command2.DeepClone<Command>();
					command.Content = cmd;
					if (!command.IsSystemMethod())
					{
						Result result = DeviceManage.Instances.Send(command, sender.TokenSource);
						if (!result.IsSuccess && command2.Variables.Any())
						{
							foreach (Variable cmdVal4 in command.Variables)
							{
								GuidingProcessDetail guidingProcessDetail = details.FirstOrDefault((GuidingProcessDetail m) => m.Key == cmdVal4.Key);
								if (guidingProcessDetail != null)
								{
									guidingProcessDetail.Value = "Error Signal";
								}
								sender.Cache_Signal.AddOrUpdate(cmdVal4.Key, "Error Signal", (string key, string val) => "Error Signal");
							}
							return true;
						}
						if (!result.HasData || !command.Variables.Any())
						{
							continue;
						}
						foreach (Variable cmdVal3 in command.Variables)
						{
							cmdVal3.OriVal = ((byte[])result.Data).BytesToBytesStr();
							if (!cmdVal3.VarAnalyze())
							{
								sender.Cache_Signal.AddOrUpdate(cmdVal3.Key, "Error Signal", (string key, string val) => "Error Signal");
								continue;
							}
							GuidingProcessDetail guidingProcessDetail2 = details.FirstOrDefault((GuidingProcessDetail m) => m.Key == cmdVal3.Key);
							if (guidingProcessDetail2 != null)
							{
								guidingProcessDetail2.Value = cmdVal3.Val;
							}
							sender.Cache_Signal.AddOrUpdate(cmdVal3.Key, cmdVal3.Val, (string key, string val) => cmdVal3.Val);
						}
						continue;
					}
					Result result2 = command.DoMethod_Cus<Result>(null);
					if (!result2.IsSuccess && command2.Variables.Any())
					{
						foreach (Variable cmdVal2 in command.Variables)
						{
							cmdVal2.OriVal = ((byte[])result2.Data).BytesToBytesStr();
							if (!cmdVal2.VarAnalyze())
							{
								GuidingProcessDetail guidingProcessDetail3 = details.FirstOrDefault((GuidingProcessDetail m) => m.Key == cmdVal2.Key);
								if (guidingProcessDetail3 != null)
								{
									guidingProcessDetail3.Value = "Error Signal";
								}
								sender.Cache_Signal.AddOrUpdate(cmdVal2.Key, "Error Signal", (string key, string val) => "Error Signal");
							}
							else
							{
								GuidingProcessDetail guidingProcessDetail4 = details.FirstOrDefault((GuidingProcessDetail m) => m.Key == cmdVal2.Key);
								if (guidingProcessDetail4 != null)
								{
									guidingProcessDetail4.Value = cmdVal2.Val;
								}
							}
						}
						return true;
					}
					if (!command.Variables.Any())
					{
						continue;
					}
					foreach (Variable cmdVal in command.Variables)
					{
						cmdVal.OriVal = ((byte[])result2.Data).BytesToBytesStr();
						if (!cmdVal.VarAnalyze())
						{
							GuidingProcessDetail guidingProcessDetail5 = details.FirstOrDefault((GuidingProcessDetail m) => m.Key == cmdVal.Key);
							if (guidingProcessDetail5 != null)
							{
								guidingProcessDetail5.Value = "Error Signal";
							}
							sender.Cache_Signal.AddOrUpdate(cmdVal.Key, "Error Signal", (string key, string val) => "Error Signal");
						}
						else
						{
							GuidingProcessDetail guidingProcessDetail6 = details.FirstOrDefault((GuidingProcessDetail m) => m.Key == cmdVal.Key);
							if (guidingProcessDetail6 != null)
							{
								guidingProcessDetail6.Value = cmdVal.Val;
							}
						}
					}
				}
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public static ErrInfo<bool> DoMethod_Guiding_Instruction(this Instruction instruction, IGuidingProcessService sender, ObservableCollection<GuidingProcessDetail> details)
		{
			try
			{
				foreach (Command command2 in instruction.Commands)
				{
					if (!AnalyzeCommand(command2, sender.Cache_Signal, out var cmd))
					{
						return ErrInfo<bool>.SetErr(ErrCode.DoMethod_Guiding_Instruction_Condition_AnalyzeCommandFail, "Command [" + command2.CommandName + "] error, " + command2.Content);
					}
					Command command = command2.DeepClone<Command>();
					command.Content = cmd;
					if (!command2.IsSystemMethod())
					{
						Result result = DeviceManage.Instances.Send(command, sender.TokenSource);
						if (!result.IsSuccess)
						{
							return ErrInfo<bool>.SetErr(ErrCode.DoMethod_Guiding_Instruction_Commnuication_SendMessageFail, result.Msg);
						}
						if (!result.HasData || !command2.Variables.Any())
						{
							continue;
						}
						foreach (Variable cmdVal2 in command2.Variables)
						{
							cmdVal2.OriVal = ((byte[])result.Data).BytesToBytesStr();
							if (!cmdVal2.VarAnalyze())
							{
								return ErrInfo<bool>.SetErr(ErrCode.DoMethod_Guiding_Instruction_Condition_VarAnalyzeFail, "Method(" + cmdVal2.AnalyzeMethod + ") exception");
							}
							GuidingProcessDetail guidingProcessDetail = details.FirstOrDefault((GuidingProcessDetail m) => m.Key == cmdVal2.Key);
							if (guidingProcessDetail != null)
							{
								guidingProcessDetail.Value = cmdVal2.Val;
							}
							sender.Cache_Signal.AddOrUpdate(cmdVal2.Key, cmdVal2.Val, (string key, string val) => cmdVal2.Val);
						}
						continue;
					}
					Result result2 = command.DoMethod_Cus<Result>(null);
					if (!result2.IsSuccess)
					{
						return ErrInfo<bool>.SetErr(ErrCode.DoMethod_Guiding_Instruction_Condition_DoCusInstructionFail, "Do Command[" + command.CommandName + "] failed");
					}
					if (!command2.Variables.Any())
					{
						continue;
					}
					foreach (Variable cmdVal in command2.Variables)
					{
						cmdVal.OriVal = ((byte[])result2.Data).BytesToBytesStr();
						if (!cmdVal.VarAnalyze())
						{
							return ErrInfo<bool>.SetErr(ErrCode.DoMethod_Guiding_Instruction_Condition_VarAnalyzeFail, "Method(" + cmdVal.AnalyzeMethod + ") exception");
						}
						GuidingProcessDetail guidingProcessDetail2 = details.FirstOrDefault((GuidingProcessDetail m) => m.Key == cmdVal.Key);
						if (guidingProcessDetail2 != null)
						{
							guidingProcessDetail2.Value = cmdVal.Val;
						}
					}
				}
				return ErrInfo<bool>.SetSuccess(data: true);
			}
			catch (Exception ex)
			{
				return ErrInfo<bool>.SetErr(ErrCode.DoMethod_Guiding_Instruction_Exception_SystemError, ex.ToString());
			}
		}
	}
}
namespace SystemServices.ProcessMethod.Project
{
	public class F85017_CustomizedMethod : BaseCustomizedMethod
	{
		public override Result WriteBarcode_UDS(IExecuteService sender, Command cmd)
		{
			if (sender == null)
			{
				return Result.SetErr(ErrCode.CustomizedMethod_WriteBarcode_UDS_Condition_BarcodeNotFound, "This instruction can only be used in the test sequence and cannot be debugged");
			}
			Match match = Regex.Match(cmd.Content, "\\[(.*?)\\]");
			string value = string.Empty;
			if (match.Success)
			{
				if (sender.VariableCache.TryGetValue(match.Groups[0].Value.Replace("[", string.Empty).Replace("]", string.Empty), out value))
				{
					Command command = cmd.DeepCopy();
					value = value.PadRight(30, '0');
					command.Content = command.Content.Replace(match.Groups[0].Value, string.Empty).TrimEnd(' ') + " " + Encoding.ASCII.GetBytes(value).ByteToHexString();
					return DeviceManage.Instances.Send(command, sender.TokenSource);
				}
				return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteBarcode_UDS_Condition_VariableNotFound, "Variable " + match.Groups[0].Value + " not found", match.Groups[0].Value);
			}
			return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteBarcode_UDS_Condition_VariableIsNull, "Variable is null");
		}

		public override Result WriteProduceID_UDS(IExecuteService sender, Command cmd)
		{
			if (sender == null)
			{
				return Result.SetErr(ErrCode.CustomizedMethod_WriteBarcode_UDS_Condition_BarcodeNotFound, "This instruction can only be used in the test sequence and cannot be debugged");
			}
			Match match = Regex.Match(cmd.Content, "\\[(.*?)\\]");
			string value = string.Empty;
			if (match.Success)
			{
				if (sender.VariableCache.TryGetValue(match.Groups[0].Value.Replace("[", string.Empty).Replace("]", string.Empty), out value))
				{
					Command command = cmd.DeepCopy();
					value = value.PadRight(16, '0');
					command.Content = command.Content.Replace(match.Groups[0].Value, string.Empty).TrimEnd(' ') + " " + Encoding.ASCII.GetBytes(value).ByteToHexString();
					return DeviceManage.Instances.Send(command, sender.TokenSource);
				}
				return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteProduceID_UDS_Condition_VariableNotFound, "Variable " + match.Groups[0].Value + " not found", match.Groups[0].Value);
			}
			return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteProduceID_UDS_Condition_VariableIsNull, "Variable is null");
		}

		public override Result WriteShuntCalibration_UDS(IExecuteService sender, Command cmd)
		{
			if (sender == null)
			{
				return Result.SetErr(ErrCode.CustomizedMethod_WriteBarcode_UDS_Condition_BarcodeNotFound, "This instruction can only be used in the test sequence and cannot be debugged");
			}
			Match match = Regex.Match(cmd.Content, "\\[(.*?)\\]");
			string value = string.Empty;
			if (match.Success)
			{
				if (sender.VariableCache.TryGetValue(match.Groups[0].Value.Replace("[", string.Empty).Replace("]", string.Empty), out value))
				{
					string value2 = match.Groups[0].Value;
					match = Regex.Match(value, "([\\d\\.]+)R([\\d\\.]+)n(\\+|-)([\\d\\.]+)(\\+|-)([\\d\\.]+)(\\+|-)([\\d\\.]+)");
					if (match.Success)
					{
						try
						{
							Command command = cmd.DeepCopy();
							string value3 = Convert.ToInt32(match.Groups[2].Value).ToString("X2").PadLeft(4, '0')
								.InsertFormat(2);
							string value4 = Convert.ToInt16(string.Empty + match.Groups[4].Value.Replace("0.", string.Empty)).ToString("X2").PadLeft(4, '0')
								.InsertFormat(2);
							string value5 = Convert.ToInt32(match.Groups[5].Value + match.Groups[6].Value.Replace("0.", string.Empty)).ToString("X2").PadLeft(6, '0')
								.InsertFormat(2);
							string value6 = Convert.ToInt32(match.Groups[7].Value + match.Groups[8].Value.Replace("0.", string.Empty)).ToString("X2").PadLeft(8, '0')
								.InsertFormat(2);
							command.Content = $"{command.Content.Replace(value2, string.Empty).TrimEnd(' ')} {value3} {value4} {value5} {value6}";
							return DeviceManage.Instances.Send(command, sender.TokenSource);
						}
						catch (Exception ex)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.F85017_CustomizedMethod_WriteShuntCalibration_UDS_Exception_SystemError, ex.ToString());
							return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteShuntCalibration_UDS_Exception_SystemError, ex.Message);
						}
					}
					return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteShuntCalibration_UDS_Condition_FormatError, "[" + value + "] format err", value);
				}
				return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteShuntCalibration_UDS_Condition_VariableNotFound, "Variable " + match.Groups[0].Value + " not found", match.Groups[0].Value);
			}
			return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteShuntCalibration_UDS_Condition_VariableIsNull, "Variable is null");
		}

		public override Result WriteShuntTraceabilityCode_UDS(IExecuteService sender, Command cmd)
		{
			if (sender == null)
			{
				return Result.SetErr(ErrCode.CustomizedMethod_WriteBarcode_UDS_Condition_BarcodeNotFound, "This instruction can only be used in the test sequence and cannot be debugged");
			}
			Match match = Regex.Match(cmd.Content, "\\[(.*?)\\]");
			string value = string.Empty;
			if (match.Success)
			{
				if (sender.VariableCache.TryGetValue(match.Groups[0].Value.Replace("[", string.Empty).Replace("]", string.Empty), out value))
				{
					string value2 = match.Groups[0].Value;
					match = Regex.Match(value, "([\\d\\.]+)R([\\d\\.]+)n(\\+|-)([\\d\\.]+)(\\+|-)([\\d\\.]+)(\\+|-)([\\d\\.]+)");
					if (match.Success)
					{
						try
						{
							string text = match.Groups[1].Value.PadRight(16, '0');
							Command command = cmd.DeepCopy();
							string text2 = string.Empty;
							string text3 = text;
							foreach (char c in text3)
							{
								text2 = text2 + Encoding.ASCII.GetBytes(c.ToString())[0].ToString("X2") + " ";
							}
							command.Content = command.Content.Replace(value2, string.Empty).TrimEnd(' ') + " " + text2.TrimEnd();
							return DeviceManage.Instances.Send(command, sender.TokenSource);
						}
						catch (Exception ex)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.F85017_CustomizedMethod_WriteShuntTraceabilityCode_UDS_Exception_SystemError, ex.ToString());
							return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteShuntTraceabilityCode_UDS_Exception_SystemError, ex.Message);
						}
					}
					return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteShuntTraceabilityCode_UDS_Condition_FormatError, "[" + value + "] format err", value);
				}
				return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteShuntTraceabilityCode_UDS_Condition_VariableNotFound, "Variable " + match.Groups[0].Value + " not found", match.Groups[0].Value);
			}
			return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteShuntTraceabilityCode_UDS_Condition_VariableIsNull, "Variable is null");
		}

		public override Result WriteBatteryPackType_UDS(IExecuteService sender, Command cmd)
		{
			if (sender == null)
			{
				return Result.SetErr(ErrCode.CustomizedMethod_WriteBarcode_UDS_Condition_BarcodeNotFound, "This instruction can only be used in the test sequence and cannot be debugged");
			}
			Match match = Regex.Match(cmd.Content, "\\[(.*?)\\]");
			string value = string.Empty;
			string text = string.Empty;
			if (match.Success)
			{
				if (sender.VariableCache.TryGetValue(match.Groups[0].Value.Replace("[", string.Empty).Replace("]", string.Empty), out value))
				{
					switch (value)
					{
					case "HF31":
						text = "07 00 00 00";
						break;
					case "QX01":
						text = "08 00 00 00";
						break;
					case "QS03":
						text = "09 00 00 00";
						break;
					case "QS13":
						text = "0A 00 00 00";
						break;
					case "QB41":
						text = "14 00 00 00";
						break;
					case "HFR1":
						text = "15 00 00 00";
						break;
					case "HFR2":
						text = "16 00 00 00";
						break;
					}
					if (string.IsNullOrEmpty(text))
					{
						Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteBatteryPackType_UDS_Condition_TypeNotFound, "Type " + value + " not found", value);
					}
					Command command = cmd.DeepCopy();
					command.Content = command.Content.Replace(match.Groups[0].Value, string.Empty).TrimEnd(' ') + " " + text;
					return DeviceManage.Instances.Send(command, sender.TokenSource);
				}
				return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteBatteryPackType_UDS_Condition_VariableNotFound, "Variable " + match.Groups[0].Value + " not found", match.Groups[0].Value);
			}
			return Result.SetErr(ErrCode.F85017_CustomizedMethod_WriteBatteryPackType_UDS_Condition_VariableIsNull, "Variable is null");
		}

		public override Result CheckCanBusData(IExecuteService sender, Command cmd)
		{
			IDevice device = DeviceManage.Instances.GetDevice(cmd.DeviceId);
			if (device == null)
			{
				Result.SetErr(ErrCode.F85017_CustomizedMethod_CheckCanBusData_Commnuication_DeviceNotFound, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: DeviceID:[{DeviceManage.Instances.MapDeviceName(cmd.DeviceId)}] not found", cmd.DeviceId);
			}
			string name = device.GetType().Name;
			string text = name;
			if (text == "ZLGCanComm")
			{
				ZLGCanComm zLGCanComm = device as ZLGCanComm;
				return zLGCanComm.QueryFrameData(cmd.Content, cmd.Timeout);
			}
			return Result.SetErr(ErrCode.F85017_CustomizedMethod_CheckCanBusData_Condition_DeviceTypeError, "Device type " + device.GetType().Name + " not ZLGCAN");
		}
	}
}
namespace SystemServices.ProcessMethod.IMethod
{
	public class BaseCustomizedMethod : ICustomizedMethod
	{
		public virtual Result WriteBarcode_UDS(IExecuteService sender, Command cmd)
		{
			if (sender == null)
			{
				return Result.SetErr(ErrCode.CustomizedMethod_WriteBarcode_UDS_Condition_BarcodeNotFound, "This instruction can only be used in the test sequence and cannot be debugged");
			}
			if (sender.VariableCache.TryGetValue("Barcode", out var value))
			{
				Command command = cmd.DeepCopy();
				command.Content = command.Content.TrimEnd(' ') + " " + Encoding.ASCII.GetBytes(value).ByteToHexString();
				return DeviceManage.Instances.Send(cmd, sender.TokenSource);
			}
			return Result.SetErr(ErrCode.CustomizedMethod_WriteBarcode_UDS_Condition_BarcodeNotFound, "Barcode not found");
		}

		public virtual Result WriteShuntCalibration_UDS(IExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public virtual Result WriteDateTime_UDS(IExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public virtual Result WriteProduceID_UDS(IExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public virtual Result WriteShuntTraceabilityCode_UDS(IExecuteService service, Command cmd)
		{
			throw new NotImplementedException();
		}

		public virtual Result WriteBatteryPackType_UDS(IExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public virtual Result CheckCanBusData(IExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}
	}
	public interface ICustomizedMethod
	{
		Result WriteBarcode_UDS(IExecuteService service, Command cmd);

		Result WriteShuntCalibration_UDS(IExecuteService service, Command cmd);

		Result WriteShuntTraceabilityCode_UDS(IExecuteService service, Command cmd);

		Result WriteDateTime_UDS(IExecuteService service, Command cmd);

		Result WriteProduceID_UDS(IExecuteService sender, Command cmd);

		Result WriteBatteryPackType_UDS(IExecuteService sender, Command cmd);

		Result CheckCanBusData(IExecuteService sender, Command cmd);
	}
}
namespace SystemServices.ProcessMethod.Charge
{
	public class DPCharge : ICharge
	{
		public Result ChargeContinuation(IProExecuteService sender, Command cmd)
		{
			try
			{
				ReData reData = HttpHelper.PostRequest<ApiResult>("http://192.168.10.100:35000/", "ApiHandler/ActionProject", new ReqActionProject
				{
					Action = 3,
					ChannelNum = sender.Channel
				});
				if (reData.StatusCode == HttpStatusCode.OK)
				{
					ApiResult apiResult = reData.Data as ApiResult;
					if (apiResult != null && apiResult.Success)
					{
						sender.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Continuation successfully"
						});
						return Result.SetSuccess();
					}
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Continuation failed, message: " + apiResult.Message
					});
					return Result.SetErr(ErrCode.DPCharge_ChargeContinuation_Condition_ContinuationFailed, "Continuation failed, message: " + apiResult.Message, apiResult.Message);
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode}"
				});
				return Result.SetErr(ErrCode.DPCharge_ChargeContinuation_Commnuication_APIConnectFailed, $"API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode} ", reData.StatusCode.ToString());
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DPCharge_ChargeContinuation_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DPCharge_ChargeContinuation_Exception_SystemError, ex.Message);
			}
		}

		public Result ChargePause(IProExecuteService sender, Command cmd)
		{
			try
			{
				ReData reData = HttpHelper.PostRequest<ApiResult>("http://192.168.10.100:35000/", "ApiHandler/ActionProject", new ReqActionProject
				{
					Action = 2,
					ChannelNum = sender.Channel
				});
				if (reData.StatusCode == HttpStatusCode.OK)
				{
					ApiResult apiResult = reData.Data as ApiResult;
					if (apiResult != null && apiResult.Success)
					{
						sender.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Pause successfully"
						});
						return Result.SetSuccess();
					}
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Pause failed, message: " + apiResult.Message
					});
					return Result.SetErr(ErrCode.DPCharge_ChargePause_Condition_PauseFailed, "Pause failed, message: " + apiResult.Message, apiResult.Message);
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode}"
				});
				return Result.SetErr(ErrCode.DPCharge_ChargePause_Commnuication_APIConnectFailed, $"API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode} ", reData.StatusCode.ToString());
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DPCharge_ChargePause_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DPCharge_ChargePause_Exception_SystemError, ex.Message);
			}
		}

		public Result ChargeStart(IProExecuteService sender, Command cmd)
		{
			try
			{
				string[] array = cmd.Content.Split(',');
				ReData reData = HttpHelper.PostRequest<ApiResult>("http://192.168.10.100:35000/", "ApiHandler/ActionProject", new ReqActionProject
				{
					Action = 1,
					BarCode = sender.VariableCache["Barcode"],
					ChannelNum = sender.Channel,
					StepNum = int.Parse(array[0]),
					ProjectName = array[1]
				});
				if (reData.StatusCode == HttpStatusCode.OK)
				{
					ApiResult apiResult = reData.Data as ApiResult;
					if (apiResult != null && apiResult.Success)
					{
						sender.ChargeStatus = ChargeStatusType.Running;
						sender.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Start successfully"
						});
						return Result.SetSuccess(Encoding.UTF8.GetBytes("Start successfully"));
					}
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Start failed, message: " + apiResult.Message
					});
					return Result.SetErr(ErrCode.DPCharge_ChargeStart_Condition_StartFailed, "Start failed, message: " + apiResult.Message, apiResult.Message);
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode}"
				});
				return Result.SetErr(ErrCode.DPCharge_ChargeStart_Commnuication_APIConnectFailed, $"API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode} ", reData.StatusCode.ToString());
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DPCharge_ChargeStart_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DPCharge_ChargeStart_Exception_SystemError, ex.Message);
			}
		}

		public Result ChargeStop(IProExecuteService sender, Command cmd)
		{
			try
			{
				ReData reData = HttpHelper.PostRequest<ApiResult>("http://192.168.10.100:35000/", "ApiHandler/ActionProject", new ReqActionProject
				{
					Action = 5,
					ChannelNum = sender.Channel
				});
				if (reData.StatusCode == HttpStatusCode.OK)
				{
					ApiResult apiResult = reData.Data as ApiResult;
					if (apiResult != null && apiResult.Success)
					{
						sender.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Stop successfully"
						});
						return Result.SetSuccess();
					}
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Stop failed, message: " + apiResult.Message
					});
					return Result.SetErr(ErrCode.DPCharge_ChargeStop_Condition_StopFailed, "Stop failed, message: " + apiResult.Message + " ", apiResult.Message);
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode}"
				});
				return Result.SetErr(ErrCode.DPCharge_ChargeStop_Commnuication_APIConnectFailed, $"API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode} ", reData.StatusCode.ToString());
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DPCharge_ChargeStop_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DPCharge_ChargeStop_Exception_SystemError, ex.Message);
			}
		}

		public Result ChargeQueryData(IProExecuteService sender, Command cmd)
		{
			try
			{
				ReData reData = HttpHelper.PostRequest<ApiResult>("http://192.168.10.100:35000/", "ApiHandler/GetTestData", new ReqActionProject
				{
					ChannelNum = sender.Channel
				});
				if (reData.StatusCode == HttpStatusCode.OK)
				{
					ApiResult apiResult = reData.Data as ApiResult;
					if (apiResult != null && apiResult.Success)
					{
						ApiDataModel data = apiResult.Data;
						return Result.SetSuccess(Encoding.UTF8.GetBytes(data.GetType().GetProperty(cmd.Content).GetValue(data, null)?.ToString()));
					}
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: QueryData failed, message: " + apiResult.Message
					});
					return Result.SetErr(ErrCode.DPCharge_ChargeQueryData_Condition_QueryDataFailed, "QueryData failed, message: " + apiResult.Message + " ", apiResult.Message);
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: API interface[ApiHandler/GetTestData] communication failed, HttpStatusCode: {reData.StatusCode}"
				});
				return Result.SetErr(ErrCode.DPCharge_ChargeQueryData_Commnuication_APIConnectFailed, $"API interface[ApiHandler/GetTestData] communication failed, HttpStatusCode: {reData.StatusCode} ", reData.StatusCode.ToString());
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DPCharge_ChargeQueryData_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DPCharge_ChargeQueryData_Exception_SystemError, ex.Message);
			}
		}

		public Result ChargeJumpStep(IProExecuteService sender, Command cmd)
		{
			try
			{
				ReData reData = HttpHelper.PostRequest<ApiResult>("http://192.168.10.100:35000/", "ApiHandler/ActionProject", new ReqActionProject
				{
					Action = 4,
					ChannelNum = sender.Channel,
					StepNum = int.Parse(cmd.Content)
				});
				if (reData.StatusCode == HttpStatusCode.OK)
				{
					ApiResult apiResult = reData.Data as ApiResult;
					if (apiResult != null && apiResult.Success)
					{
						sender.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump step successfully"
						});
						return Result.SetSuccess();
					}
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump step failed, message: " + apiResult.Message
					});
					return Result.SetErr(ErrCode.DPCharge_ChargeJumpStep_Condition_JumpStepFailed, "Stop failed, message: " + apiResult.Message + " ", apiResult.Message);
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode}"
				});
				return Result.SetErr(ErrCode.DPCharge_ChargeJumpStep_Commnuication_APIConnectFailed, $"API interface[ApiHandler/ActionProject] communication failed, HttpStatusCode: {reData.StatusCode} ", reData.StatusCode.ToString());
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DPCharge_ChargeJumpStep_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DPCharge_ChargeJumpStep_Exception_SystemError, ex.Message);
			}
		}

		public Result ChargeReset(IProExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public Result ChargeResult(IProExecuteService sender, Command cmd)
		{
			try
			{
				ReData reData = HttpHelper.PostRequest<ApiResult>("http://192.168.10.100:35000/", "ApiHandler/GetTestData", new ReqActionProject
				{
					ChannelNum = sender.Channel
				});
				if (reData.StatusCode == HttpStatusCode.OK)
				{
					ApiResult apiResult = reData.Data as ApiResult;
					if (apiResult != null && apiResult.Success)
					{
						ApiDataModel data = apiResult.Data;
						return Result.SetSuccess(Encoding.UTF8.GetBytes(data.SplicingAttributeValues()));
					}
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump step failed, message: " + apiResult.Message
					});
					return Result.SetErr(ErrCode.DPCharge_ChargeResult_Condition_ChargeResultFailed, "Stop failed, message: " + apiResult.Message + " ", apiResult.Message);
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: API interface[ApiHandler/GetTestData] communication failed, HttpStatusCode: {reData.StatusCode}"
				});
				return Result.SetErr(ErrCode.DPCharge_ChargeResult_Commnuication_APIConnectFailed, $"API interface[ApiHandler/GetTestData] communication failed, HttpStatusCode: {reData.StatusCode} ", reData.StatusCode.ToString());
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DPCharge_ChargeResult_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.DPCharge_ChargeResult_Exception_SystemError, ex.Message);
			}
		}
	}
	internal interface ICharge
	{
		Result ChargeStart(IProExecuteService sender, Command cmd);

		Result ChargePause(IProExecuteService sender, Command cmd);

		Result ChargeContinuation(IProExecuteService sender, Command cmd);

		Result ChargeJumpStep(IProExecuteService sender, Command cmd);

		Result ChargeStop(IProExecuteService sender, Command cmd);

		Result ChargeReset(IProExecuteService sender, Command cmd);

		Result ChargeQueryData(IProExecuteService sender, Command cmd);

		Result ChargeResult(IProExecuteService sender, Command cmd);
	}
	public class KWCharge : ICharge
	{
		private string fileStatus = AppDomain.CurrentDomain.BaseDirectory + "Interactive\\Charge_Status_CH{0}.ini";

		private string fileCmd = AppDomain.CurrentDomain.BaseDirectory + "Interactive\\EOL_Command_CH{0}.ini";

		private string fileData = AppDomain.CurrentDomain.BaseDirectory + "Interactive\\Ch{0}IniImple.ini";

		public Result ChargeContinuation(IProExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public Result ChargeJumpStep(IProExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public Result ChargePause(IProExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public Result ChargeQueryData(IProExecuteService sender, Command cmd)
		{
			ErrInfo<string[]> errInfo = CheckParameters(cmd.Content);
			if (errInfo.HasErr)
			{
				return errInfo.Convert();
			}
			return Result.SetSuccess(Encoding.UTF8.GetBytes(IniFileHelper.GetFileData(string.Format(fileData, errInfo.Value[0]))["CH"][errInfo.Value[1]]));
		}

		public Result ChargeStart(IProExecuteService sender, Command cmd)
		{
			try
			{
				ErrInfo<string[]> errInfo = CheckParameters(cmd.Content);
				if (errInfo.HasErr)
				{
					return errInfo.Convert();
				}
				int chan = Convert.ToInt32(errInfo.Value[0]);
				IniData iniData = InitStatus(chan);
				Thread.Sleep(500);
				iniData["EOL_Command"]["SN"] = errInfo.Value[1];
				iniData["EOL_Command"]["PN"] = errInfo.Value[2];
				iniData["EOL_Command"]["Init"] = "1";
				IniFileHelper.SaveFileData(string.Format(fileCmd, chan), iniData);
				if (CheckStatus("Init", chan, out var status, cmd.Timeout))
				{
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Init successfully"
					});
					iniData["EOL_Command"]["Start"] = "1";
					IniFileHelper.SaveFileData(string.Format(fileCmd, chan), iniData);
					if (CheckStatus("Start", chan, out status, cmd.Timeout))
					{
						try
						{
							sender.OnExecuteInfo(new Result
							{
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Start successfully"
							});
							sender.ChargeStatus = ChargeStatusType.Running;
							return Result.SetSuccess(Encoding.UTF8.GetBytes(StatusConvert(chan, status)));
						}
						finally
						{
							Task.Run(delegate
							{
								CheckProRun(sender, chan);
							});
						}
					}
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Start failed current status is " + StatusConvert(chan, status)
					});
					return Result.SetErr(ErrCode.KWCharge_ChargeStart_Condition_StartFailed, "Start failed current status is " + StatusConvert(chan, status), StatusConvert(chan, status));
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Init failed current status is " + StatusConvert(chan, status)
				});
				return Result.SetErr(ErrCode.KWCharge_ChargeStart_Condition_InitFailed, "Init failed current status is " + StatusConvert(chan, status), StatusConvert(chan, status));
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.KWCharge_ChargeStart_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.KWCharge_ChargeStart_Exception_SystemError, ex.Message);
			}
		}

		public Result ChargeStop(IProExecuteService sender, Command cmd)
		{
			try
			{
				ErrInfo<string[]> errInfo = CheckParameters(cmd.Content);
				if (errInfo.HasErr)
				{
					return errInfo.Convert();
				}
				int num = Convert.ToInt32(errInfo.Value[0]);
				IniData iniData = InitStatus(num);
				iniData["EOL_Command"]["Stop"] = "1";
				IniFileHelper.SaveFileData(string.Format(fileCmd, num), iniData);
				if (CheckStatus("Stop", num, out var status, cmd.Timeout))
				{
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Stop successfully"
					});
					return Result.SetSuccess(Encoding.UTF8.GetBytes(StatusConvert(num, status)));
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Stop failed current status is " + StatusConvert(num, status)
				});
				return Result.SetErr(ErrCode.KWCharge_ChargeStop_Condition_StopFailed, "Stop failed current status is " + StatusConvert(num, status), StatusConvert(num, status));
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.KWCharge_ChargeStop_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.KWCharge_ChargeStop_Exception_SystemError, ex.Message);
			}
		}

		public Result ChargeReset(IProExecuteService sender, Command cmd)
		{
			try
			{
				ErrInfo<string[]> errInfo = CheckParameters(cmd.Content);
				if (errInfo.HasErr)
				{
					return errInfo.Convert();
				}
				int num = Convert.ToInt32(errInfo.Value[0]);
				IniData iniData = InitStatus(num);
				iniData["EOL_Command"]["Reset"] = "1";
				IniFileHelper.SaveFileData(string.Format(fileCmd, num), iniData);
				if (CheckStatus("Reset", num, out var status, cmd.Timeout))
				{
					sender.OnExecuteInfo(new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Reset successfully"
					});
					return Result.SetSuccess(Encoding.UTF8.GetBytes(StatusConvert(num, status)));
				}
				sender.OnExecuteInfo(new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Reset failed current status is " + StatusConvert(num, status)
				});
				return Result.SetErr(ErrCode.KWCharge_ChargeReset_Condition_StopFailed, "Reset failed current status is " + StatusConvert(num, status), StatusConvert(num, status));
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.KWCharge_ChargeReset_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.KWCharge_ChargeReset_Exception_SystemError, ex.Message);
			}
		}

		private bool CheckProRun(IProExecuteService sender, int chan)
		{
			try
			{
				string text = IniFileHelper.GetFileData(string.Format(fileStatus, chan))["Charge_Status"]["Status"];
				while (!sender.TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop && text.Trim() == "1")
				{
					try
					{
						text = IniFileHelper.GetFileData(string.Format(fileStatus, chan))["Charge_Status"]["Status"];
					}
					catch (Exception ex)
					{
						sender.OnExecuteInfo(new Result
						{
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Check charge and discharge process exception: " + ex.Message
						});
						DataTools.SaveDebugModeToDisk(ErrCode.KWCharge_CheckProRun_Exception_SystemError, ex.ToString());
						break;
					}
					Thread.Sleep(200);
				}
				sender.ChargeStatus = ChargeStatusType.StayBy;
				InitStatus(chan);
				text = IniFileHelper.GetFileData(string.Format(fileStatus, chan))["Charge_Status"]["Status"].Trim();
				return text == "4" || text == "5";
			}
			catch (Exception ex2)
			{
				sender.OnExecuteInfo(new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Check charge and discharge process exception: " + ex2.Message
				});
				DataTools.SaveDebugModeToDisk(ErrCode.KWCharge_CheckProRun_Exception_SystemError, ex2.ToString());
				return false;
			}
		}

		private ErrInfo<string[]> CheckParameters(string content)
		{
			string[] array = content.Split(',');
			if (array.Length != 0)
			{
				return ErrInfo<string[]>.SetSuccess(array);
			}
			return ErrInfo<string[]>.SetErr(ErrCode.KWCharge_CheckParameters_Condition_ParameterLengthError, "Parameter err");
		}

		private IniData InitStatus(int channel)
		{
			try
			{
				IniData iniData = IniFileHelper.GetFileData(string.Format(fileCmd, channel));
				iniData["EOL_Command"]["Init"] = "0";
				iniData["EOL_Command"]["Start"] = "0";
				iniData["EOL_Command"]["Reset"] = "0";
				iniData["EOL_Command"]["Stop"] = "0";
				IniFileHelper.SaveFileData(string.Format(fileCmd, channel), iniData);
				return iniData;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.KWCharge_InitStatus_Exception_SystemError, ex.ToString());
				return null;
			}
		}

		private bool CheckStatus(string key, int channel, out string status, int timeOut = 1000)
		{
			status = "0";
			try
			{
				bool result = false;
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Restart();
				while (stopwatch.ElapsedMilliseconds < timeOut)
				{
					status = IniFileHelper.GetFileData(string.Format(fileStatus, channel))["Charge_Status"]["Status"];
					if (key == "Init" && status == "7")
					{
						result = true;
						break;
					}
					if (key == "Start" && status == "1")
					{
						result = true;
						break;
					}
					if (key == "Reset" && status == "4")
					{
						result = true;
						break;
					}
					if (key == "Stop" && status == "4")
					{
						result = true;
						break;
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.KWCharge_CheckStatus_Exception_SystemError, ex.ToString());
				return false;
			}
		}

		private string StatusConvert(int channel, string status)
		{
			IniData iniData = IniFileHelper.GetFileData(string.Format(fileStatus, channel));
			return iniData["Charge_Status"]["Status"] switch
			{
				"1" => "运行", 
				"2" => "故障", 
				"3" => "启动失败", 
				"4" => "停止", 
				"5" => "测试完成", 
				"6" => "设备未连接", 
				"7" => "初始化成功", 
				"8" => "初始化失败", 
				"9" => "无效PN", 
				_ => "异常", 
			};
		}

		public Result ChargeResult(IProExecuteService sender, Command cmd)
		{
			ErrInfo<string[]> errInfo = CheckParameters(cmd.Content);
			if (errInfo.HasErr)
			{
				return errInfo.Convert();
			}
			int num = Convert.ToInt32(errInfo.Value[0]);
			string status = IniFileHelper.GetFileData(string.Format(fileStatus, num))["Charge_Status"]["Status"].Trim();
			return Result.SetSuccess(Encoding.UTF8.GetBytes(StatusConvert(num, status)));
		}
	}
	public class SXCharge : ICharge
	{
		public Result ChargeContinuation(IProExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public Result ChargeJumpStep(IProExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public Result ChargePause(IProExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public Result ChargeQueryData(IProExecuteService sender, Command cmd)
		{
			SXChargeComm device = GetOrAddDeviceMap(cmd.DeviceId);
			if (device == null)
			{
				return Result.SetErr(ErrCode.CommMGT_CommnuicationCreate_Exception_SystemError, "Device id [" + cmd.DeviceId + "] not found");
			}
			ManualResetEventSlim resetEvent = new ManualResetEventSlim(initialState: false);
			try
			{
				EventHandler<ChargeArgs<SxRealTimeData>> eventHandler = null;
				eventHandler = delegate(object? s, ChargeArgs<SxRealTimeData> e)
				{
					if (!(device.MappingId != e.MappingId))
					{
						sender.VariableCache.AddOrUpdate("Voltage", e.Args.Voltage.ToString("0.000"), (string key, string val) => e.Args.Voltage.ToString("0.000"));
						sender.VariableCache.AddOrUpdate("Current", e.Args.Current.ToString("0.000"), (string key, string val) => e.Args.Current.ToString("0.000"));
						sender.VariableCache.AddOrUpdate("ChargeRuntime", e.Args.Runtime.ToString(), (string key, string val) => e.Args.Runtime.ToString());
						sender.VariableCache.AddOrUpdate("CycleNum", e.Args.Cycleid.ToString(), (string key, string val) => e.Args.Cycleid.ToString());
						sender.VariableCache.AddOrUpdate("StepNum", e.Args.Stepnum.ToString(), (string key, string val) => e.Args.Stepnum.ToString());
						sender.VariableCache.AddOrUpdate("ChargeTemperature", e.Args.Temperature.ToString(), (string key, string val) => e.Args.Temperature.ToString());
						sender.VariableCache.AddOrUpdate("Capacity", e.Args.Capacity.ToString(), (string key, string val) => e.Args.Capacity.ToString());
						sender.VariableCache.AddOrUpdate("Energy", e.Args.Energy.ToString(), (string key, string val) => e.Args.Energy.ToString());
						sender.VariableCache.AddOrUpdate("ChagerCapacity", e.Args.CycChagerCapacity.ToString(), (string key, string val) => e.Args.CycChagerCapacity.ToString());
						sender.VariableCache.AddOrUpdate("ChagerEnergy", e.Args.CycChagerEnergy.ToString(), (string key, string val) => e.Args.CycChagerEnergy.ToString());
						sender.VariableCache.AddOrUpdate("DischagerCapacity", e.Args.CycDischagerCapacity.ToString(), (string key, string val) => e.Args.CycDischagerCapacity.ToString());
						sender.VariableCache.AddOrUpdate("DischagerEnergy", e.Args.CycDischagerEnergy.ToString(), (string key, string val) => e.Args.CycDischagerEnergy.ToString());
						resetEvent.Set();
					}
				};
				device.OnSxRealTimeData += eventHandler;
				try
				{
					if (resetEvent.Wait(TimeSpan.FromSeconds(3.0)))
					{
						return Result.SetSuccess(Encoding.UTF8.GetBytes(sender.VariableCache.GetOrAdd(cmd.Content, "")));
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes("Timeout"));
				}
				catch (Exception ex)
				{
					return Result.SetErr(ErrCode.None, ex.Message);
				}
				finally
				{
					device.OnSxRealTimeData -= eventHandler;
				}
			}
			finally
			{
				if (resetEvent != null)
				{
					((IDisposable)resetEvent).Dispose();
				}
			}
		}

		public Result ChargeReset(IProExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public Result ChargeResult(IProExecuteService sender, Command cmd)
		{
			throw new NotImplementedException();
		}

		public Result ChargeStart(IProExecuteService sender, Command cmd)
		{
			SXChargeComm device = GetOrAddDeviceMap(cmd.DeviceId);
			if (device == null)
			{
				return Result.SetErr(ErrCode.CommMGT_CommnuicationCreate_Exception_SystemError, "Device id [" + cmd.DeviceId + "] not found");
			}
			ManualResetEventSlim resetEvent = new ManualResetEventSlim(initialState: false);
			try
			{
				EventHandler<ChargeArgs<ChargeTransmitDataModel>> handler = null;
				bool rExe = false;
				string empty = string.Empty;
				handler = delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
				{
					if (!(device.MappingId != e.MappingId))
					{
						SxResultOfExecution sxResultOfExecution = JsonConvert.DeserializeObject<SxResultOfExecution>(e.Args.JsonData);
						rExe = sxResultOfExecution.IsOK;
						resetEvent.Set();
						device.OnResultOfExecution -= handler;
					}
				};
				device.OnResultOfExecution += handler;
				try
				{
					device.StartProcess(cmd, sender.Barcode);
					if (resetEvent.Wait(TimeSpan.FromSeconds(3.0)))
					{
						if (rExe)
						{
							Task.Run(delegate
							{
								ProcessRunning(sender, device);
							});
							Stopwatch stopwatch = Stopwatch.StartNew();
							while (sender.ChargeStatus != ChargeStatusType.Running && !sender.TokenSource.IsCancellationRequested)
							{
								if (stopwatch.ElapsedMilliseconds > 5000)
								{
									return Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
								}
							}
							return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
						}
						return Result.SetErr(ErrCode.None, "Process start failed. " + empty);
					}
					return Result.SetErr(ErrCode.None, "Timeout");
				}
				catch (Exception ex)
				{
					return Result.SetErr(ErrCode.None, ex.Message);
				}
				finally
				{
					device.OnResultOfExecution -= handler;
				}
			}
			finally
			{
				if (resetEvent != null)
				{
					((IDisposable)resetEvent).Dispose();
				}
			}
		}

		public Result ChargeStop(IProExecuteService sender, Command cmd)
		{
			SXChargeComm device = GetOrAddDeviceMap(cmd.DeviceId);
			if (device == null)
			{
				return Result.SetErr(ErrCode.CommMGT_CommnuicationCreate_Exception_SystemError, "Device id [" + cmd.DeviceId + "] not found");
			}
			ManualResetEventSlim resetEvent = new ManualResetEventSlim(initialState: false);
			try
			{
				EventHandler<ChargeArgs<ChargeTransmitDataModel>> handler = null;
				bool rExe = false;
				handler = delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
				{
					if (!(device.MappingId != e.MappingId))
					{
						SxResultOfExecution sxResultOfExecution = JsonConvert.DeserializeObject<SxResultOfExecution>(e.Args.JsonData);
						rExe = sxResultOfExecution.IsOK;
						resetEvent.Set();
						device.OnResultOfExecution -= handler;
					}
				};
				device.OnResultOfExecution += handler;
				try
				{
					device.StopProcess();
					if (resetEvent.Wait(TimeSpan.FromSeconds(3.0)))
					{
						if (rExe)
						{
							sender.ChargeStatus = ChargeStatusType.Running;
							return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
						}
						return Result.SetErr(ErrCode.None, "Process stop failed");
					}
					return Result.SetErr(ErrCode.None, "Timeout");
				}
				catch (Exception ex)
				{
					return Result.SetErr(ErrCode.None, ex.Message);
				}
				finally
				{
					device.OnResultOfExecution -= handler;
				}
			}
			finally
			{
				if (resetEvent != null)
				{
					((IDisposable)resetEvent).Dispose();
				}
			}
		}

		private SXChargeComm GetOrAddDeviceMap(string deviceId)
		{
			Device device = DeviceManage.Instances.DbContext.Query_SingleExpression((Device x) => ((object)x._id).ToString() == deviceId);
			if (device == null)
			{
				return null;
			}
			return DeviceManage.Instances.GetDevice(device.BlockId) as SXChargeComm;
		}

		private void ProcessRunning(IProExecuteService sender, SXChargeComm device)
		{
			EventHandler<ChargeArgs<SxRealTimeData>> eventHandler = null;
			EventHandler<ChargeArgs<SxDcirRealData>> eventHandler2 = null;
			IDevice.LostConnectEventHandler lostConnectEventHandler = null;
			CancellationTokenSource tokenSource = new CancellationTokenSource();
			int _chargeTask = -1;
			Thread.Sleep(2000);
			Stopwatch sw = Stopwatch.StartNew();
			eventHandler2 = delegate(object? s, ChargeArgs<SxDcirRealData> e)
			{
				sender.VariableCache.AddOrUpdate("DCIR", e.Args.dcirResult, (string key, string val) => e.Args.dcirResult);
			};
			eventHandler = delegate(object? s, ChargeArgs<SxRealTimeData> e)
			{
				if (!(device.MappingId != e.MappingId))
				{
					sender.VariableCache.AddOrUpdate("Voltage", e.Args.Voltage.ToString("0.000"), (string key, string val) => e.Args.Voltage.ToString("0.000"));
					sender.VariableCache.AddOrUpdate("Current", e.Args.Current.ToString("0.000"), (string key, string val) => e.Args.Current.ToString("0.000"));
					sender.VariableCache.AddOrUpdate("ChargeRuntime", e.Args.Runtime.ToString(), (string key, string val) => e.Args.Runtime.ToString());
					sender.VariableCache.AddOrUpdate("CycleNum", e.Args.Cycleid.ToString(), (string key, string val) => e.Args.Cycleid.ToString());
					sender.VariableCache.AddOrUpdate("StepNum", e.Args.Stepnum.ToString(), (string key, string val) => e.Args.Stepnum.ToString());
					sender.VariableCache.AddOrUpdate("ChargeTemperature", e.Args.Temperature.ToString(), (string key, string val) => e.Args.Temperature.ToString());
					sender.VariableCache.AddOrUpdate("Capacity", e.Args.Capacity.ToString(), (string key, string val) => e.Args.Capacity.ToString());
					sender.VariableCache.AddOrUpdate("Energy", e.Args.Energy.ToString(), (string key, string val) => e.Args.Energy.ToString());
					sender.VariableCache.AddOrUpdate("ChagerCapacity", e.Args.CycChagerCapacity.ToString(), (string key, string val) => e.Args.CycChagerCapacity.ToString());
					sender.VariableCache.AddOrUpdate("ChagerEnergy", e.Args.CycChagerEnergy.ToString(), (string key, string val) => e.Args.CycChagerEnergy.ToString());
					sender.VariableCache.AddOrUpdate("DischagerCapacity", e.Args.CycDischagerCapacity.ToString(), (string key, string val) => e.Args.CycDischagerCapacity.ToString());
					sender.VariableCache.AddOrUpdate("DischagerEnergy", e.Args.CycDischagerEnergy.ToString(), (string key, string val) => e.Args.CycDischagerEnergy.ToString());
					if (_chargeTask != e.Args.Status)
					{
						_chargeTask = e.Args.Status;
						switch (e.Args.Status)
						{
						case 1:
							sw.Reset();
							sender.ChargeStatus = ChargeStatusType.Running;
							sender.OnExecuteInfo(new Result
							{
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Current task Charge"
							});
							break;
						case 2:
							sw.Reset();
							sender.ChargeStatus = ChargeStatusType.Running;
							sender.OnExecuteInfo(new Result
							{
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Current task Discharge"
							});
							break;
						case 3:
							sw.Reset();
							sender.ChargeStatus = ChargeStatusType.Running;
							sender.OnExecuteInfo(new Result
							{
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Current task Shelve"
							});
							break;
						case 5:
							sw.Reset();
							sender.ChargeStatus = ChargeStatusType.Running;
							sender.OnExecuteInfo(new Result
							{
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Current task Pause"
							});
							break;
						}
					}
					if (sw.ElapsedMilliseconds > 2000 && sender.ChargeStatus != ChargeStatusType.Running)
					{
						tokenSource.Cancel();
					}
					if (new List<int>
					{
						0,
						4,
						6,
						7,
						255,
						int.MaxValue
					}.Contains(e.Args.Status))
					{
						switch (e.Args.Status)
						{
						case 7:
							sender.ChargeStatus = ChargeStatusType.Completed;
							break;
						case 0:
						case 4:
							sender.ChargeStatus = ChargeStatusType.Protect;
							break;
						case 255:
							sender.ChargeStatus = ChargeStatusType.Warn;
							break;
						case int.MaxValue:
							sender.ChargeStatus = ChargeStatusType.Offline;
							break;
						}
						tokenSource.Cancel();
					}
				}
			};
			lostConnectEventHandler = delegate(IDevice s)
			{
				sender.OnExecuteInfo(new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Charge device {s.DevName} lost connect"
				});
			};
			try
			{
				device.OnSxRealTimeData += eventHandler;
				device.OnDcirRealData += eventHandler2;
				device.OnLostConnect += lostConnectEventHandler;
				while (!sender.TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop && !tokenSource.IsCancellationRequested)
				{
					Thread.Sleep(500);
				}
			}
			finally
			{
				device.OnSxRealTimeData -= eventHandler;
				device.OnDcirRealData -= eventHandler2;
				device.OnLostConnect -= lostConnectEventHandler;
			}
		}
	}
}
namespace SystemServices.IServices
{
	public interface IApiService
	{
	}
	public interface IBaseExtPLC_Process
	{
		void StartProcess()
		{
		}

		void StopProcess()
		{
		}

		void Finish(int channel)
		{
		}
	}
	public interface IBatteryChargeService
	{
		Result RegisterChargeChannel(ChargeDeviceMapping mapping);

		Result UnregisterChargeChannel();

		Result InitProcess(ChargeBeginTest beginTest);

		Result StartProcess(ChargeBeginTest beginTest);

		Result StopProcess(ChargeBeginTest beginTest);

		Result PauseProcess(ChargeBeginTest beginTest);

		Result ContinueProcess(ChargeBeginTest beginTest);

		Result JumpStep(ChargeBeginTest beginTest);

		Result ResetChargeDevice(ChargeBeginTest beginTest);

		Result SetChargeDeviceMapping(IEnumerable<ChargeDeviceMapping> maps);

		IEnumerable<ChargeDeviceMapping> GetChargeDeviceMappings();
	}
	public interface IBatteryTestService
	{
		bool CheckBarcode(string barcode);

		Result InitTest(BeginTestModel begin);

		Result BeginTest(BeginTestModel begin);

		Result ProStop(BeginTestModel begin);

		Result ProPause(BeginTestModel begin);

		Result ProContinue(BeginTestModel begin);

		Result ConfirmMessagebox(BeginTestModel begin);

		Result UpsertVariableCache(UpsertVariableModel model);

		Result ChargeComplete(int status, int channel);

		Result ChargeDataReport(int channel, IEnumerable<ApiChargeData> datas);
	}
	public interface ICanService
	{
		Result AnalyzeDBC(string filePath);

		DBC QuerySingleDBC(string fileName);

		DBC QuerySingleDBCById(string id);

		IEnumerable<DBC> GetAllDBC();

		bool DeleteSingleDBC(string id);

		bool ClearDBC();

		bool SetSingleDBC(DBC dBC);

		bool SetAllDBC(IEnumerable<DBC> list);

		IEnumerable<string> GetDBCVariable(IEnumerable<string> ids);

		ErrInfo<bool> MonitorCan(string devId, string dbcId);

		ErrInfo<bool> UnMonitorCan(string devId);

		byte[] DiagnosticSessionControl(Command command);

		byte[] ECUReset(Command command);

		byte[] SecurityAccess(Command command);

		byte[] WriteDataByIdentifier(Command command);

		byte[] ReadMemoryByAddress(Command command);

		byte[] RoutioneControl(Command command);

		byte[] ClearDiagnosticInfomation(Command command);

		byte[] ReadDTCInfomation(Command command);

		byte[] InputOutputControlByIdentifier(Command command);
	}
	public interface IChannelService
	{
		ChannelStateInfo RegChannel(ChannelQuery query);

		IEnumerable<ChannelStateInfo> GetChannels();

		ChannelStateInfo Init(ChannelQuery query);

		ErrInfo<bool> InitAllChannel();

		ChannelStateInfo GetChannelState(ChannelQuery query);

		ErrInfo<bool> SetChannelTestFlag(ChannelQuery query, bool isTesting);

		ErrInfo<bool> SetChannelPause(ChannelQuery query, bool isPause);

		ErrInfo<bool> SetChannelEmergencyStop(ChannelQuery query, bool isEmergencyStop);

		ErrInfo<bool> DeleteChannel(ChannelQuery query);

		ErrInfo<bool> DeleteAllChannel();

		ErrInfo<bool> SetChannelManualStop(ChannelQuery query, bool isManualStop);

		ErrInfo<bool> LoadScheme(ChannelQuery query, string schemeName);

		ErrInfo<bool> LoadBarcode(ChannelQuery query, string barcode);
	}
	public interface IChargeExecuteService : IExecuteService
	{
		public delegate void ResultOfExecutionEventHandler(object sender, ChargeTransmitDataModel info);

		public delegate void ExecuteInfoEventHandler(object sender, ChargeTransmitDataModel info);

		public delegate void ProWarnEventHandler(object sender, ChargeTransmitDataModel info);

		public delegate void ProtectEventHandler(object sender, ChargeTransmitDataModel info);

		public delegate void FaultEventHandler(object sender, ChargeTransmitDataModel info);

		public delegate void ProCompletedEventHandler(object sender, ChargeTransmitDataModel info);

		public delegate void DisplayValEventHandler(object sender, ChargeTransmitDataModel info);

		public delegate void DataReportEventHandler(object sender, List<ChargeDataReport> infos);

		public delegate Result DoStdMethodEventHandler(Instruction instruction);

		string MappingName { get; set; }

		bool IsOnline { get; set; }

		new ChargeStatusType ChargeStatus { get; set; }

		DateTime StartTime { get; set; }

		TimeSpan TotalTime { get; set; }

		ChargeScheme TestScheme { get; set; }

		List<string> CanCacheIds { get; set; }

		event ResultOfExecutionEventHandler ResultOfExecution;

		event ExecuteInfoEventHandler ExecuteInfo;

		event ProWarnEventHandler ProWarn;

		event ProtectEventHandler Protect;

		event FaultEventHandler Fault;

		event ProCompletedEventHandler ProCompleted;

		event DisplayValEventHandler DisplayVal;

		event DataReportEventHandler DataReport;

		event DoStdMethodEventHandler DoStdMethod;

		DBC DbcDetail(string id);

		Result RegisterChargeChannel(ChargeDeviceMapping mapping);

		Result UnregisterChargeChannel();

		Result InitProcess(ChargeBeginTest beginTest);

		Result Online();

		Result Offline();

		Result StartChargeProcess(bool waitResult = true, int _timeout = 0);

		Result StopChargeProcess(bool waitResult = true, int _timeout = 0);

		Result PauseChargeProcess(bool waitResult = true, int _timeout = 0);

		Result ContinueChargeProcess(bool waitResult = true, int _timeout = 0);

		Result JumpChargeStep(int stepIndex, bool waitResult = true, int _timeout = 0);

		Result ResetChargeDevice(bool waitResult = true, int _timeout = 0);

		Task ExecuteChargeInstruction(ChargeInstruction instruction);

		Task ExecuteTrigger();
	}
	public interface IDashBoardService
	{
		Result GetDiskInfo();

		Result GetCurrentDevicesStatus();

		Result DeviceConnect(string devName);

		Result DeviceDisconnect(string devName);
	}
	public interface IDataReportService
	{
		IEnumerable<EolDataReport> GetEolDataList();

		DataQueryCondition<EolDataReport> GetEolDataWithCondition(DataQueryCondition<EolDataReport> condition);

		ErrInfo<bool> DeleteEolData(IEnumerable<string> ids);

		ErrInfo<IEnumerable<EolDataReport>> RecoverEolData(IEnumerable<string> ids);

		IEnumerable<EolDataReport> QueryEolDataReportsById(IEnumerable<string> ids);

		EolTestInfoLog QueryEolTestInfoLog(string fk);

		Result GetReport(string id);

		Result ExistCanFrame(string fk);

		Result QueryCanFrame(string fk);

		Result ExportCanFrame(ExportCanRequest request);

		IEnumerable<CoordinateModel> GetCoordinates();

		bool SetCoordinate(CoordinateModel coord);

		bool DeleteCoordinate(string id);

		DataQueryCondition<ChargeDataReport> QueryChargeReport(DataQueryCondition<ChargeDataReport> condition);

		List<ChargeStepDetailDataReport> QueryChargeReportDetail(string fk);
	}
	public interface IDataUploadService
	{
		FailedUploadDataQuery GetFailedUploadDatas(FailedUploadDataQuery dataQuery);

		Result PostFailedUploadData(FailedUploadData uploadData);

		ErrInfo<bool> DelSingleFailedUploadData(string id);
	}
	public interface IDebugService
	{
		Result SingleStepDebug(Instruction debug);

		Result PingIPAdress(string testIP);

		Result GetTemperatureHumidity();
	}
	public interface IExecuteService
	{
		string Barcode { get; set; }

		CancellationTokenSource TokenSource { get; set; }

		ConcurrentDictionary<string, string> VariableCache { get; set; }

		string CommandCache { get; set; }

		bool IsMessageboxShow { get; set; }

		int Channel { get; set; }

		string MappingId { get; set; }

		string Index_FK { get; set; }

		ChanStatusType Status { get; set; }

		ChargeStatusType ChargeStatus { get; set; }

		void OnExecuteInfo(Result data);

		void TaskWait(string taskName);

		void TaskWaitAll();
	}
	public interface IExtPLC_Process
	{
		Result Init();

		void StartProcess();

		void Finish(int channel);

		void StopProcess();
	}
	public interface IExtProtocolService
	{
		Result GetProtocolTx();

		Result QueryProtocolTxById(string id);

		Result GetProtocolRx();

		Result QueryProtocolRxById(string id);

		Result SetProtocolTx(string jsonStr);

		Result SetProtocolRx(string jsonStr);

		Result DelProtocolTx(string id);

		Result DelProtocolRx(string id);

		Result GetProtocol();

		Result QueryProtocolById(string id);

		Result SetProtocol(string jsonStr);

		Result DelProtocol(string id);

		Result ClearProtocolRx();

		Result ClearProtocolTx();

		Result ClearProtocol();

		Result CreateEolDataReport(string fk);

		Result QueryOneEngineLog(string fk);
	}
	public interface IGuidingProcessService
	{
		ConcurrentDictionary<string, string> Cache_Signal { get; set; }

		CancellationTokenSource TokenSource { get; set; }

		bool GetGuidingProcessStatus();

		void GuidingProcessRun(string id);

		void InitGuidingProcess(string id);

		ErrInfo<bool> GuidingProcessStop();

		ErrInfo<bool> SetGuidingProcess(GuidingProcess process);

		ErrInfo<bool> DelGuidingProcess(string id);

		IEnumerable<GuidingProcess> GetGuidingProcesses();

		ErrInfo<bool> ImportGuidingProcesses(IEnumerable<GuidingProcess> processList);
	}
	public interface IHMIService
	{
		IEnumerable<HMI> GetHMIs();

		ErrInfo<bool> AppendHMI(string id);

		ErrInfo<bool> Monitor(IEnumerable<string> ids);

		Result Trigger_MonitorValue(Entity.Table.MonitorValue monitor);

		ErrInfo<bool> Trigger_Button(Entity.Table.Switch @switch);

		bool Unmonitor();

		ErrInfo<bool> SignalMonitor_PLC(RequestSignalMonitor model);

		bool SignalUnmonitor_PLC();

		ErrInfo<bool> WriteMonitorPLC<T>(Button_Trigger<T> trigger);

		string ReadMonitorPLC(Signal_Detail detail);

		bool SignalMonitor_PLC_Pause();

		bool SignalMonitor_PLC_Continue();

		AlarmSignal GetAlarmSignal();

		ErrInfo<bool> ImportAlarmSignal(AlarmSignal alarm);

		ErrInfo<bool> Monitor_AlarmSignal();

		ErrInfo<bool> UnMonitor_AlarmSignal();

		bool Monitor_AlarmSignalStatus();

		void ClearAlarmSignal();

		DataQueryCondition<PLCAlarm> QueryPLCAlarmWithCondition(DataQueryCondition<PLCAlarm> condition);

		ErrInfo<bool> SetSignal(Signal_PLC signal);

		ErrInfo<bool> SetSignals(IEnumerable<Signal_PLC> signals);

		IEnumerable<Signal_PLC> GetSignals();

		ErrInfo<bool> DeleteSignal(string id);
	}
	public interface IMESService
	{
		bool InboundCheck(string barcode);

		string GetBatteryPnByBarcode(string barcode);
	}
	public interface IProExecuteService : IExecuteService
	{
		public delegate void ExecuteInfoEventHandler(object sender, Result data);

		public delegate void ProWarnEventHandler(object sender, Result data);

		public delegate void ProFailEventHandler(object sender, Result data);

		public delegate void ProCompletedEventHandler(object sender, Result data);

		public delegate void DisplayValEventHandler(object sender, Result data);

		public delegate void ProExceptionStopEventHandler(object sender, Result data);

		Instruction CurrentInstruction { get; set; }

		Scheme TestScheme { get; set; }

		Step CurrentStep { get; set; }

		EolDataReport EolDataReport { get; set; }

		List<string> CanCacheIds { get; set; }

		Dictionary<uint, List<FrameDetail>> DBCMatch { get; set; }

		new ChargeStatusType ChargeStatus { get; set; }

		event ExecuteInfoEventHandler ExecuteInfo;

		event ProWarnEventHandler ProWarn;

		event ProFailEventHandler ProFail;

		event ProCompletedEventHandler ProCompleted;

		event DisplayValEventHandler DisplayVal;

		event ProExceptionStopEventHandler ProExceptionStop;

		DBC DbcDetail(string id);

		Result InitTest(BeginTestModel begin, CancellationTokenSource tokenSource);

		Result BeginTest();

		void ProPause();

		void ProContinue();

		void ConfirmMessagebox();

		Result ProStop();

		void UpsertVariableCache(SimpleModel variable);

		Result ChargeComplete(int status);

		Result ChargeDataReport(IEnumerable<ApiChargeData> datas);
	}
	public interface IRoleService
	{
		IList<Permission> QueryPermissionsList(Expression<Func<Role, bool>> match);

		IEnumerable<Role> GetRoleList();

		IEnumerable<PageConfig> GetAllPageConfig();

		IEnumerable<ActionEntity> GetAllActionEntity();

		void AddOneRole(Role role);

		bool DeleteRoles(IEnumerable<string> ids);

		bool ReplaceOneRole(Role role);

		IEnumerable<Role> QueryRolesById(IEnumerable<string> ids);

		Role GetOneRoleByName(Role role);
	}
	public interface ISchemeService
	{
		IEnumerable<string> GetSchemeNames();

		IEnumerable<string> GetFunctionalMethods();

		IEnumerable<Scheme> QuerySchemeList(Expression<Func<Scheme, bool>> match);

		IEnumerable<Scheme> GetSchemeList();

		Scheme GetSingleSchemeByName(string schemeName);

		Scheme GetSingleSchemeByPN(string pn);

		Scheme GetSingleSchemeByBarcodeRule(string rule);

		bool SetSingleScheme(Scheme scheme);

		bool DelSingleScheme(Scheme scheme);

		bool SetSchemeCategory(IEnumerable<Scheme> schemes);

		bool DelManySchemeByCategory(string category);

		IEnumerable<string> GetChargeSchemeNames();

		IEnumerable<ChargeScheme> GetChargeSchemeList();

		IEnumerable<ChargeScheme> QueryChargeSchemeList(Expression<Func<ChargeScheme, bool>> match);

		ChargeScheme GetSingleChargeSchemeByName(string schemeName);

		ChargeScheme GetSingleChargeSchemeByPN(string pn);

		ChargeScheme GetSingleChargeSchemeByBarcodeRule(string rule);

		bool SetSingleChargeScheme(ChargeScheme scheme);

		bool SetChargeSchemeCategory(IEnumerable<ChargeScheme> schemes);

		bool DelSingleChargeScheme(ChargeScheme scheme);

		bool DelManyChargeSchemeByCategory(string category);

		IEnumerable<DeviceViewModel> GetAllEnableDevices();

		Instruction GetSingleInstructionById(string id);

		IEnumerable<Instruction> GetInstructions();

		IEnumerable<Instruction> QueryInstructions(Expression<Func<Instruction, bool>> match);

		IEnumerable<string> GetAnalyzeMethods();

		bool SetInstruction(Instruction instruction);

		bool SetInstructions(IEnumerable<Instruction> instructions);

		bool DelInstruction(Instruction instruction);

		bool ReNameInstructionCategory(IEnumerable<Instruction> instructions);

		bool DelInstructionCategory(IEnumerable<Instruction> instructions);
	}
	public interface ISystemCongfigService
	{
		IEnumerable<SystemConfig> GetConfig();

		bool SetConfig(List<SystemConfig> configs);

		bool SetSingleSystemConfig(SystemConfig config);

		bool SetSingleSystemConfig(SimpleModel item);

		SystemConfig GetSystemConfigByItem(SystemConfig model);

		SystemConfig GetSingleSystemConfigByItem(string item);

		Dictionary<string, string> GetSystemConfigByItemStrings(IEnumerable<string> items);

		string GetUnicode();

		bool UnicodeChanged(string unicode);

		Dictionary<string, string> GetSupportUnicode();

		IEnumerable<Device> GetDevices();

		IEnumerable<Device> GetDevicesByName(IEnumerable<string> names);

		bool SetDevice(Device device);

		bool SetDevices(IEnumerable<Device> devices);

		bool ImportDevices(IEnumerable<Device> devices);

		bool DelDevice(Device device);

		IEnumerable<Device> GetEnableCanDevices();

		IEnumerable<string> FormatChannelName_PCAN();

		IEnumerable<PN_CodeFilter> GetPN_CodeFilters();

		bool SetPN_CodeFilters(IEnumerable<PN_CodeFilter> PN_CodeFilters);

		bool DelSinglePN_CodeFilterById(string id);

		long GetDatabaseSize();

		DBBackupInfo GetDatabaseBackupInfo();

		int UpdateBackupInfo(DBBackupInfo backupInfo);

		Result DatabaseBackup(string path);

		bool DatabaseRestore(string path);

		Result SetBurnRobotConfig(BurnRobot burn);

		Result DelBurnRobotConfig(string id);

		Result GetBurnRobotConfigs();

		Result QuerySingleBurnRobotConfig(string id);

		Result GetCusMethods();

		Result GetOneEngineRemoteStartParameters();

		Result SetOneEngineRemoteStartParameters(Volvo_RemoteStartParameter parameter);

		Result VerifyServiceSoftwareVersion(string version);

		Result RuntimeExists();

		Result QueryRuntime();

		Result UpdateRuntime(long runtime);

		Result ProbeLimits();

		Result EnableProbeLimit();

		Result SetProbeLimit(ProbeLimit probeLimit);

		Result SetProbeLimits(List<ProbeLimit> probeLimits);

		Result QueryProbeLimit(ProbeRequest request);

		Result ClearProbeICount(ProbeRequest request);

		Result DelProbeLimit(ProbeLimit probeLimit);

		Result ComparisonTables();

		Result DeleteComparisonTable(string tableName);

		Result ComparisonTableDetails<T>() where T : ComparisonTableBasic;

		Result ImportComparisonTable<T>(IEnumerable<T> details) where T : ComparisonTableBasic, new();

		Result GetMasterInfo();

		Result SetMasterInfo(MasterLimit master);

		Result MasterCompleted();
	}
	public interface ISystemLogService
	{
		LogQueryCondition QueryLogInfos(LogQueryCondition condition);

		LogInfo QueryLogInfoDetail(string id);

		IEnumerable<FaultRecord> GetFaultRecordForTheDay();

		Result SetFaultRecords(IEnumerable<FaultRecord> records);

		Result ClearLog(LogType logType);
	}
	public interface IUnifiedDiagnosticService
	{
	}
	public interface IUserService
	{
		User GetUserByUserId(string userId);

		bool GetOnlineUserById(ref OnlineUser online);

		bool CreateUser(User user, out string err);

		bool UpdateOrCreateUser(User user);

		IEnumerable<User> GetUserList();

		bool SetUser(User user);

		int DeleteUser(IEnumerable<string> ids);

		IEnumerable<User> QueryUsersById(IEnumerable<string> ids);
	}
	public interface IWebSocketService
	{
	}
}
namespace SystemServices.ExtServices
{
	public class ProExecuteService_OCV_Multi : ProExecuteService
	{
		private List<string> barcodes = new List<string>();

		private List<int> ocvSteps = new List<int>();

		private List<int> varCounts = new List<int>();

		private string IsV;

		public ProExecuteService_OCV_Multi(IDbContext ctx)
			: base(ctx)
		{
		}

		public override Result BeginTest()
		{
			Thread thread = new Thread((ThreadStart)delegate
			{
				bool hasErr = false;
				try
				{
					int num = 0;
					OnExecuteInfo(new Result
					{
						Msg = "====Begin special test process===="
					});
					Report_SetStartTime();
					AppSettings.EolIsTesting[begin.Channel] = true;
					AppSettings.EolTestResult[begin.Channel] = 1;
					while (CheckSignal().IsSuccess)
					{
						try
						{
							base.CurrentStep = base.TestScheme.Steps[num];
							Report_AddEmptyStep();
							for (int i = 0; i < base.CurrentStep.Instructions.Count; i++)
							{
								Result result = CheckSignal();
								if (!result.IsSuccess)
								{
									break;
								}
								base.CurrentInstruction = base.CurrentStep.Instructions[i];
								result = Execute(base.CurrentInstruction);
								if (new List<int> { -1, -2, -3, -4 }.Contains(result.Code))
								{
									switch (result.Code)
									{
									case -1:
										OnProWarn(result);
										base.Status = ChanStatusType.Warn;
										break;
									case -2:
										if (base.CurrentStep.Method != "GoOn")
										{
											OnProFail(result);
											base.Status = ChanStatusType.TestNOK;
										}
										break;
									case -4:
									case -3:
										OnProExceptionStop(result);
										base.Status = (ChanStatusType)result.Code;
										break;
									}
								}
								if (result.Code == 1 && result.Data != null)
								{
									Step item2 = (Step)result.Data;
									num = base.TestScheme.Steps.IndexOf(item2) - 1;
									if (num >= base.TestScheme.Steps.Count - 2)
									{
										break;
									}
								}
								if (result.Code == 2)
								{
									i--;
								}
								if (result.Code == -5)
								{
									i--;
								}
							}
						}
						catch (Exception ex)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_BeginTest_Exception_RunStepException, ex.ToString());
							OnProWarn(Result.SetErr(ErrCode.ProExecuteService_BeginTest_Exception_RunStepException, ex.Message));
							base.Status = ChanStatusType.Warn;
							break;
						}
						finally
						{
							num++;
						}
					}
					if (AppSettings.EolEmergencyStop)
					{
						base.Status = ChanStatusType.EmergencyStop;
						OnProExceptionStop(Result.SetErr(ErrCode.EmergencyStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Emergency stop", null, -4));
					}
				}
				catch (Exception ex2)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_BeginTest_Exception_BeginTestException, ex2.ToString());
					OnProWarn(Result.SetErr(ErrCode.ProExecuteService_BeginTest_Exception_BeginTestException, ex2.Message));
					base.Status = ChanStatusType.Warn;
				}
				finally
				{
					OnExecuteInfo(new Result
					{
						Msg = "====Execute end step===="
					});
					if (base.Status == ChanStatusType.TestOK && base.EolDataReport.EolStepDatas.SelectMany((EolStepData m) => m.EolDatas).Any((EolData m) => m.Result == "FAIL"))
					{
						base.Status = ChanStatusType.TestNOK;
					}
					base.VariableCache.AddOrUpdate("TestResult", base.Status.ToString(), (string key, string val) => base.Status.ToString());
					Report_FinalCheck(hasErr);
					foreach (Instruction instruction in base.TestScheme.Steps[base.TestScheme.Steps.Count - 1].Instructions)
					{
						Execute_StepEnd(instruction);
					}
					AppSettings.EolIsTesting[begin.Channel] = false;
					AppSettings.EolTestResult[begin.Channel] = (int)base.Status;
					OnProComplete(new Result
					{
						Msg = base.Status.ToString()
					});
					if (base.TestScheme.MountCanDevices.Any())
					{
						base.TestScheme.MountCanDevices.Select((MountCanDevice m) => m.DeviceId).ToList().ForEach(delegate(string item)
						{
							DeviceManage.Instances.DisposeDevice(item);
						});
					}
					if (!base.TokenSource.IsCancellationRequested)
					{
						base.TokenSource.Cancel();
					}
				}
			});
			thread.IsBackground = true;
			thread.Name = "Th1";
			thread.Start();
			return Result.SetSuccess();
		}

		public override void SetBarcode(string barcode)
		{
			barcodes = barcode.Split(',').ToList();
			barcodes = barcodes.Where((string m) => !string.IsNullOrWhiteSpace(m)).ToList();
			base.VariableCache.AddOrUpdate("Barcode", barcode, (string key, string val) => barcode);
			int i;
			for (i = 0; i < barcodes.Count; i++)
			{
				base.VariableCache.AddOrUpdate($"Barcode{i + 1}", barcodes[i], (string key, string val) => barcodes[i]);
			}
		}

		public override Result AnalyzeCommandVar(Instruction instruction, Command command, string recByte)
		{
			if (instruction.Variables.Any())
			{
				if (instruction.Variables.Any((Variable m) => m.AnalyzeMethod == "OCV MultiResult"))
				{
					ocvSteps.Add(base.CurrentStep.StepIndex);
					varCounts.Add(instruction.Variables.Count((Variable m) => m.IsDisplay));
				}
				for (int num = instruction.Variables.Count; num != 0; num--)
				{
					if (!(instruction.Variables.FirstOrDefault()?.AnalyzeMethod != "OCV MultiResult"))
					{
						Variable variable = instruction.Variables.FirstOrDefault();
						IsV = (variable.Unit.Contains("V") ? "V" : "O");
						for (int i = 0; i < barcodes.Count; i++)
						{
							base.VariableCache.TryGetValue($"Cus_Offset{i + 1}", out var value);
							ObservableCollection<BaseCondition> observableCollection = new ObservableCollection<BaseCondition>
							{
								new BaseCondition()
							};
							observableCollection[0].Condition = variable.JudgmentConditions[0].Condition?.Replace(variable.DisplayName, variable.DisplayName + $"-{i + 1}");
							Variable item = new Variable
							{
								Key = variable.Key + $"-{i + 1}",
								DisplayName = variable.DisplayName + $"-{i + 1}",
								UploadName = variable.UploadName,
								AnalyzeMethod = variable.AnalyzeMethod,
								Formula = $"{i}-{IsV}|" + variable.Formula + value,
								Unit = variable.Unit,
								Reserved = variable.Reserved,
								IsDisplay = variable.IsDisplay,
								JudgmentConditions = observableCollection,
								IsUpload = variable.IsUpload
							};
							instruction.Variables.Add(item);
							command.Variables.Add(item);
						}
						instruction.Variables.RemoveAt(0);
						command.Variables.RemoveAt(0);
					}
				}
				foreach (Variable cmdVal in command.Variables)
				{
					Variable disVal = instruction.Variables.FirstOrDefault((Variable m) => m.Key == cmdVal.Key);
					if (disVal == null)
					{
						continue;
					}
					disVal.OriVal = recByte;
					if (!disVal.VarAnalyze())
					{
						return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Condition_VarAnalyzeFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Method({cmdVal.AnalyzeMethod}) exception", cmdVal.AnalyzeMethod);
					}
					base.VariableCache.AddOrUpdate(disVal.DisplayName, disVal.Val, (string key, string val) => disVal.Val);
					if (disVal.IsDisplay)
					{
						Result result = CheckVariableCondition(disVal);
						Report_AddToStep(base.CurrentStep.StepName, disVal, (result.Code == 0) ? "FAIL" : "PASS");
						OnDisplayVal(Result.SetSuccess(new KeyValPairBattery
						{
							StepIndex = base.CurrentStep.StepIndex,
							StepName = base.CurrentStep.StepName,
							Key = disVal.DisplayName,
							Value = disVal.Val,
							Condition = disVal.JudgmentConditions.FirstOrDefault()?.Condition,
							Uint = disVal.Unit,
							IsPass = (result.Code != -2)
						}));
						if (result.Code < 0 && base.CurrentStep.Method != "GoOn")
						{
							return result;
						}
					}
				}
			}
			return Result.SetSuccess();
		}

		public override void Report_FinalCheck(bool hasErr)
		{
			for (int j = 0; j < base.EolDataReport.EolStepDatas.Count; j++)
			{
				base.EolDataReport.EolStepDatas[j].Result = (base.EolDataReport.EolStepDatas[j].EolDatas.ToList().Any((EolData m) => m.Result == "FAIL") ? "FAIL" : "PASS");
			}
			base.EolDataReport.Result = ((base.EolDataReport.EolStepDatas.ToList().Any((EolStepData m) => m.Result == "FAIL") || hasErr) ? "FAIL" : "PASS");
			try
			{
				if (barcodes.Count > 1)
				{
					List<EolDataReport> list = new List<EolDataReport>();
					if (ocvSteps.Count > 0)
					{
						for (int k = 0; k < barcodes.Count; k++)
						{
							EolDataReport eolDataReport = base.EolDataReport.DeepClone<EolDataReport>();
							eolDataReport._id = ObjectId.GenerateNewId();
							eolDataReport.Barcode = barcodes[k];
							int i;
							for (i = 0; i < ocvSteps.Count; i++)
							{
								ObservableCollection<EolData> observableCollection = base.EolDataReport.EolStepDatas.FirstOrDefault((EolStepData m) => m.StepIndex == ocvSteps[i])?.EolDatas;
								if (observableCollection != null)
								{
									ObservableCollection<EolData> observableCollection2 = new ObservableCollection<EolData>();
									for (int l = 0; l < varCounts[i] && k + l * barcodes.Count < observableCollection.Count; l++)
									{
										observableCollection2.Add(observableCollection[k + l * barcodes.Count]);
									}
									eolDataReport.EolStepDatas.FirstOrDefault((EolStepData m) => m.StepIndex == ocvSteps[i]).EolDatas = observableCollection2;
								}
							}
							list.Add(eolDataReport);
						}
						ctx.Insert_ManyAsync(list);
						ocvSteps.Clear();
						varCounts.Clear();
						return;
					}
					base.EolDataReport.Barcode = barcodes[0];
					ctx.Insert_SingleAsync(base.EolDataReport);
					ocvSteps.Clear();
					varCounts.Clear();
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Report_FinalCheck_Exception_SysteException, ex.ToString());
				base.Status = ChanStatusType.Warn;
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "Report_FinalCheck",
					LogType = LogType.SystemError,
					Content = ex.Message
				});
			}
			ctx.Insert_SingleAsync(base.EolDataReport);
		}
	}
	public class ProExecuteTaskService : IProExecuteService, IExecuteService, INotifyPropertyChanged
	{
		private protected readonly IDbContext ctx;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CancellationTokenSource <TokenSource>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChanStatusType <Status>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Instruction <CurrentInstruction>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Step <CurrentStep>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ConcurrentDictionary<string, string> <VariableCache>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CommandCache>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsMessageboxShow>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Channel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private EolDataReport <EolDataReport>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <CanCacheIds>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ConcurrentDictionary<string, Task> <StepTasks>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ConcurrentDictionary<string, List<Step>> <TaskExecuteSteps>k__BackingField;

		private bool InTaskCreating = false;

		public int StepIndex = 0;

		private ConcurrentDictionary<string, LoopHelperModel> LoopHelperModels = new ConcurrentDictionary<string, LoopHelperModel>();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Scheme <TestScheme>k__BackingField;

		protected BeginTestModel begin;

		private object locker = new object();

		protected BackgroundWorker TestProcess_BgWork;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Dictionary<uint, List<FrameDetail>> <DBCMatch>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <tmpTaskName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeStatusType <ChargeStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MappingId>k__BackingField;

		public string Barcode
		{
			[CompilerGenerated]
			get
			{
				return <Barcode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Barcode>k__BackingField, value, StringComparison.Ordinal))
				{
					<Barcode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Barcode);
				}
			}
		}

		public CancellationTokenSource TokenSource
		{
			[CompilerGenerated]
			get
			{
				return <TokenSource>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TokenSource>k__BackingField, value))
				{
					<TokenSource>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TokenSource);
				}
			}
		}

		public string Index_FK
		{
			[CompilerGenerated]
			get
			{
				return <Index_FK>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Index_FK>k__BackingField, value, StringComparison.Ordinal))
				{
					<Index_FK>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index_FK);
				}
			}
		} = string.Empty;


		public ChanStatusType Status
		{
			[CompilerGenerated]
			get
			{
				return <Status>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Status>k__BackingField != value)
				{
					<Status>k__BackingField = value;
					OnStatusChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Status);
				}
			}
		}

		public Instruction CurrentInstruction
		{
			[CompilerGenerated]
			get
			{
				return <CurrentInstruction>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CurrentInstruction>k__BackingField, value))
				{
					<CurrentInstruction>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentInstruction);
				}
			}
		}

		public Step CurrentStep
		{
			[CompilerGenerated]
			get
			{
				return <CurrentStep>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CurrentStep>k__BackingField, value))
				{
					<CurrentStep>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentStep);
				}
			}
		}

		public ConcurrentDictionary<string, string> VariableCache
		{
			[CompilerGenerated]
			get
			{
				return <VariableCache>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<VariableCache>k__BackingField, value))
				{
					<VariableCache>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VariableCache);
				}
			}
		} = new ConcurrentDictionary<string, string>();


		public string CommandCache
		{
			[CompilerGenerated]
			get
			{
				return <CommandCache>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CommandCache>k__BackingField, value, StringComparison.Ordinal))
				{
					<CommandCache>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommandCache);
				}
			}
		} = string.Empty;


		public bool IsMessageboxShow
		{
			[CompilerGenerated]
			get
			{
				return <IsMessageboxShow>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsMessageboxShow>k__BackingField != value)
				{
					<IsMessageboxShow>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsMessageboxShow);
				}
			}
		} = false;


		public int Channel
		{
			[CompilerGenerated]
			get
			{
				return <Channel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Channel>k__BackingField != value)
				{
					<Channel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channel);
				}
			}
		}

		public EolDataReport EolDataReport
		{
			[CompilerGenerated]
			get
			{
				return <EolDataReport>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<EolDataReport>k__BackingField, value))
				{
					<EolDataReport>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EolDataReport);
				}
			}
		}

		public List<string> CanCacheIds
		{
			[CompilerGenerated]
			get
			{
				return <CanCacheIds>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CanCacheIds>k__BackingField, value))
				{
					<CanCacheIds>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CanCacheIds);
				}
			}
		} = new List<string>();


		public ConcurrentDictionary<string, Task> StepTasks
		{
			[CompilerGenerated]
			get
			{
				return <StepTasks>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<StepTasks>k__BackingField, value))
				{
					<StepTasks>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepTasks);
				}
			}
		} = new ConcurrentDictionary<string, Task>();


		public ConcurrentDictionary<string, List<Step>> TaskExecuteSteps
		{
			[CompilerGenerated]
			get
			{
				return <TaskExecuteSteps>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TaskExecuteSteps>k__BackingField, value))
				{
					<TaskExecuteSteps>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TaskExecuteSteps);
				}
			}
		} = new ConcurrentDictionary<string, List<Step>>();


		public Scheme TestScheme
		{
			[CompilerGenerated]
			get
			{
				return <TestScheme>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TestScheme>k__BackingField, value))
				{
					<TestScheme>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestScheme);
				}
			}
		}

		public Dictionary<uint, List<FrameDetail>> DBCMatch
		{
			[CompilerGenerated]
			get
			{
				return <DBCMatch>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<DBCMatch>k__BackingField, value))
				{
					<DBCMatch>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DBCMatch);
				}
			}
		} = new Dictionary<uint, List<FrameDetail>>();


		private string tmpTaskName
		{
			[CompilerGenerated]
			get
			{
				return <tmpTaskName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<tmpTaskName>k__BackingField, value, StringComparison.Ordinal))
				{
					<tmpTaskName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.tmpTaskName);
				}
			}
		}

		public ChargeStatusType ChargeStatus
		{
			[CompilerGenerated]
			get
			{
				return <ChargeStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChargeStatus>k__BackingField != value)
				{
					<ChargeStatus>k__BackingField = value;
					OnChargeStatusChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeStatus);
				}
			}
		}

		public string MappingId
		{
			[CompilerGenerated]
			get
			{
				return <MappingId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MappingId>k__BackingField, value, StringComparison.Ordinal))
				{
					<MappingId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MappingId);
				}
			}
		}

		public event IProExecuteService.ExecuteInfoEventHandler ExecuteInfo;

		event IProExecuteService.ExecuteInfoEventHandler IProExecuteService.ExecuteInfo
		{
			add
			{
				lock (locker)
				{
					ExecuteInfo += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ExecuteInfo -= value;
				}
			}
		}

		public event IProExecuteService.ProWarnEventHandler ProWarn;

		event IProExecuteService.ProWarnEventHandler IProExecuteService.ProWarn
		{
			add
			{
				lock (locker)
				{
					ProWarn += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProWarn -= value;
				}
			}
		}

		public event IProExecuteService.ProFailEventHandler ProFail;

		event IProExecuteService.ProFailEventHandler IProExecuteService.ProFail
		{
			add
			{
				lock (locker)
				{
					ProFail += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProFail -= value;
				}
			}
		}

		public event IProExecuteService.ProCompletedEventHandler ProComplete;

		event IProExecuteService.ProCompletedEventHandler IProExecuteService.ProCompleted
		{
			add
			{
				lock (locker)
				{
					ProComplete += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProComplete -= value;
				}
			}
		}

		public event IProExecuteService.DisplayValEventHandler DisplayVal;

		event IProExecuteService.DisplayValEventHandler IProExecuteService.DisplayVal
		{
			add
			{
				lock (locker)
				{
					DisplayVal += value;
				}
			}
			remove
			{
				lock (locker)
				{
					DisplayVal -= value;
				}
			}
		}

		public event IProExecuteService.ProExceptionStopEventHandler ProExceptionStop;

		event IProExecuteService.ProExceptionStopEventHandler IProExecuteService.ProExceptionStop
		{
			add
			{
				lock (locker)
				{
					ProExceptionStop += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProExceptionStop -= value;
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnStatusChanged()
		{
			switch (Status)
			{
			case ChanStatusType.TestOK:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Test OK===="
				});
				break;
			case ChanStatusType.Testing:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Begin test===="
				});
				break;
			case ChanStatusType.Pause:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Pause test===="
				});
				break;
			case ChanStatusType.Warn:
				this.ProWarn?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Test terminated===="
				});
				break;
			case ChanStatusType.TestNOK:
				this.ProFail?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Test NG===="
				});
				break;
			case ChanStatusType.ManualStop:
				this.ProWarn?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Manual stop===="
				});
				break;
			case ChanStatusType.EmergencyStop:
				this.ProExceptionStop?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Emergency stop===="
				});
				break;
			}
		}

		public void OnExecuteInfo(Result e)
		{
			this.ExecuteInfo?.Invoke(this, e);
		}

		protected void OnProWarn(Result e)
		{
			this.ProWarn?.Invoke(this, e);
		}

		protected void OnProFail(Result e)
		{
			this.ProFail?.Invoke(this, e);
		}

		protected void OnProComplete(Result e)
		{
			this.ProComplete?.Invoke(this, e);
		}

		protected void OnDisplayVal(Result e)
		{
			this.DisplayVal?.Invoke(this, e);
		}

		protected void OnProExceptionStop(Result e)
		{
			this.ProExceptionStop?.Invoke(this, e);
		}

		public ProExecuteTaskService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public virtual Result InitTest(BeginTestModel begin, CancellationTokenSource tokenSource)
		{
			this.begin = begin;
			Channel = begin.Channel;
			CommandCache = string.Empty;
			VariableCache.Clear();
			DBCMatch.Clear();
			StepTasks.Clear();
			TaskExecuteSteps.Clear();
			tmpTaskName = string.Empty;
			InTaskCreating = false;
			StepIndex = 0;
			SetBarcode(begin.Barcode);
			TokenSource = tokenSource;
			TestScheme = ctx.Query_SingleExpression((Scheme m) => ((object)m._id).ToString() == begin.SchemeId);
			if (TestScheme == null)
			{
				return Result.SetErr(ErrCode.ProExecuteService_InitTest_Condition_SchemeNotFound, "Process not found", begin.SchemeId);
			}
			(from m in TestScheme.Steps
				where !m.Enable
				select m.StepIndex into m
				orderby m descending
				select m).ToList().ForEach(delegate(int item)
			{
				TestScheme.Steps.RemoveAt(item - 1);
			});
			int num = 1;
			foreach (Step step in TestScheme.Steps)
			{
				step.StepIndex = num;
				num++;
			}
			VariableCache.AddOrUpdate("Barcode", begin.Barcode, (string key, string val) => begin.Barcode);
			Index_FK = Guid.NewGuid().ToString();
			Report_Init();
			return Result.SetSuccess(Index_FK);
		}

		public virtual DBC DbcDetail(string id)
		{
			return ctx.Query_SingleExpression((DBC x) => ((object)x._id).ToString() == id);
		}

		public virtual Result BeginTest()
		{
			TestProcess_BgWork = new BackgroundWorker
			{
				WorkerSupportsCancellation = true
			};
			TestProcess_BgWork.DoWork += delegate
			{
				try
				{
					Status = ChanStatusType.Testing;
					Report_SetStartTime();
					AppSettings.EolIsTesting[begin.Channel] = true;
					AppSettings.EolTestResult[begin.Channel] = 1;
					while (CheckSignal().IsSuccess && StepIndex < TestScheme.Steps.Count - 1)
					{
						try
						{
							if (StepIndex < TestScheme.Steps.Count - 1)
							{
								if (StepIndex != 0)
								{
									Report_AddEmptyStep(TestScheme.Steps[StepIndex]);
								}
								if (!CreateStepTask(TestScheme.Steps[StepIndex]))
								{
									DoStep(TestScheme.Steps[StepIndex], ref StepIndex);
								}
								continue;
							}
						}
						catch (Exception ex)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_BeginTest_Exception_RunStepException, ex.ToString());
							this.ProWarn?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_BeginTest_Exception_RunStepException, ex.Message));
							Status = ChanStatusType.Warn;
						}
						finally
						{
							StepIndex++;
						}
						break;
					}
					if (AppSettings.EolEmergencyStop)
					{
						Status = ChanStatusType.EmergencyStop;
					}
				}
				catch (Exception ex2)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_BeginTest_Exception_BeginTestException, ex2.ToString());
					this.ProWarn?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_BeginTest_Exception_BeginTestException, ex2.Message));
					Status = ChanStatusType.Warn;
				}
				finally
				{
				}
			};
			TestProcess_BgWork.RunWorkerCompleted += TestCompleted;
			TestProcess_BgWork.RunWorkerAsync();
			AppSettings.ChannelNOK.AddOrUpdate(begin.Channel, addValue: false, (int key, bool val) => false);
			return Result.SetSuccess();
		}

		protected virtual void DoStep(Step step, ref int index)
		{
			try
			{
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Step {step.StepName} begin===="
				});
				for (int i = 0; i < step.Instructions.Count; i++)
				{
					Instruction instruction = step.Instructions[i];
					if (!CheckSignal().IsSuccess)
					{
						break;
					}
					Result result = Execute(step, instruction);
					if (new List<int> { -1, -2, -3, -4 }.Contains(result.Code))
					{
						switch (result.Code)
						{
						case -1:
							OnProWarn(result);
							Status = ChanStatusType.Warn;
							break;
						case -2:
							OnProFail(result);
							if (!new List<string> { "GoOn", "RepTest&GoOn" }.Contains(step.Method))
							{
								Status = ChanStatusType.TestNOK;
							}
							break;
						case -4:
						case -3:
							OnProExceptionStop(result);
							Status = (ChanStatusType)result.Code;
							break;
						}
					}
					if (result.Code == 1 && result.Data != null)
					{
						Step item = (Step)result.Data;
						index = TestScheme.Steps.IndexOf(item) - 1;
						if (index >= TestScheme.Steps.Count - 2)
						{
							break;
						}
					}
					if (result.Code == 2 && ((result.Data as LoopHelperModel)?.CanLoop).GetValueOrDefault(false))
					{
						Stopwatch stopwatch = Stopwatch.StartNew();
						while (stopwatch.ElapsedMilliseconds < ((result.Data as LoopHelperModel)?.Frequency).GetValueOrDefault(0) && !TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop)
						{
							Thread.Sleep(1);
						}
						i--;
					}
					if (result.Code == -5)
					{
						i--;
					}
					if (result.Code == -6)
					{
						Report_RepTestClearDatas(step);
						DisplayValTransmit(new KeyValPairBattery
						{
							StepIndex = step.StepIndex,
							StepName = step.StepName,
							DisplayValType = DisplayValType.StepRepTest
						});
						this.ExecuteInfo?.Invoke(this, new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Step {step.StepName} RepTest===="
						});
						DoStep(step, ref index);
						return;
					}
				}
				Report_SetStepTime(step);
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Step {step.StepName} end===="
				});
			}
			catch (Exception ex)
			{
				File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + "Debug.log", ex.ToString() + "\r\n");
			}
		}

		protected virtual bool DoStep_Task(Step step, ref int index)
		{
			try
			{
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Step {step.StepName} begin===="
				});
				for (int i = 0; i < step.Instructions.Count; i++)
				{
					Instruction instruction = step.Instructions[i];
					if (!CheckSignal().IsSuccess)
					{
						break;
					}
					Result result = Execute(step, instruction);
					if (new List<int> { -1, -2, -3, -4 }.Contains(result.Code))
					{
						switch (result.Code)
						{
						case -1:
							OnProWarn(result);
							Status = ChanStatusType.Warn;
							break;
						case -2:
							OnProFail(result);
							if (step.Method != "GoOn")
							{
								Status = ChanStatusType.TestNOK;
							}
							break;
						case -4:
						case -3:
							OnProExceptionStop(result);
							Status = (ChanStatusType)result.Code;
							break;
						}
						return false;
					}
					if (result.Code == 1 && result.Data != null)
					{
						Step item = (Step)result.Data;
						index = TestScheme.Steps.IndexOf(item) - 1;
						if (index >= TestScheme.Steps.Count - 2)
						{
							break;
						}
					}
					if (result.Code == 2 && ((result.Data as LoopHelperModel)?.CanLoop).GetValueOrDefault(false))
					{
						Stopwatch stopwatch = Stopwatch.StartNew();
						while (stopwatch.ElapsedMilliseconds < ((result.Data as LoopHelperModel)?.Frequency).GetValueOrDefault(0) && !TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop)
						{
							Thread.Sleep(1);
						}
						i--;
					}
					if (result.Code == -5)
					{
						i--;
					}
					if (result.Code == -6)
					{
						Report_RepTestClearDatas(step);
						DisplayValTransmit(new KeyValPairBattery
						{
							StepIndex = step.StepIndex,
							StepName = step.StepName,
							DisplayValType = DisplayValType.StepRepTest
						});
						this.ExecuteInfo?.Invoke(this, new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Step {step.StepName} RepTest===="
						});
						return DoStep_Task(step, ref index);
					}
				}
				Report_SetStepTime(step);
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Step {step.StepName} end===="
				});
				return true;
			}
			catch (Exception ex)
			{
				File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + "Debug.log", ex.ToString() + "\r\n");
				return false;
			}
		}

		protected virtual bool CreateStepTask(Step step)
		{
			if (!step.Instructions.SelectMany((Instruction x) => x.Commands).Any((Command x) => x.Description == "TaskBegin") && !InTaskCreating)
			{
				return false;
			}
			InTaskCreating = true;
			Command command = step.Instructions.SelectMany((Instruction x) => x.Commands).FirstOrDefault((Command x) => x.Description == "TaskBegin");
			if (command != null)
			{
				tmpTaskName = command.Content;
			}
			TaskExecuteSteps.GetOrAdd(tmpTaskName, new List<Step>()).Add(step);
			InTaskCreating = !step.Instructions.SelectMany((Instruction x) => x.Commands).Any((Command x) => x.Description == "TaskEnd");
			if (!InTaskCreating)
			{
				Task task = new Task(delegate(object? name)
				{
					try
					{
						string key2 = Convert.ToString(name);
						foreach (Step item in TaskExecuteSteps.GetOrAdd(key2, new List<Step>()))
						{
							if (!DoStep_Task(item, ref StepIndex))
							{
								this.ExecuteInfo?.Invoke(this, new Result
								{
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:====Task {name} result failed, task end===="
								});
								TokenSource.Cancel();
								break;
							}
						}
					}
					catch (Exception ex)
					{
						File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + "Debug.log", ex.ToString() + "\r\n");
					}
				}, tmpTaskName);
				StepTasks.AddOrUpdate(tmpTaskName, task, (string key, Task val) => task);
				tmpTaskName = string.Empty;
				task.Start();
			}
			return true;
		}

		protected Result Execute(Step step, Instruction instruction)
		{
			if (ExecutionCondition(instruction) != -1)
			{
				Result result = new Result();
				IEnumerable<Command> enumerable = (((from m in instruction.Commands
					group m by m.BindChannel into m
					select m.Key).ToList().Count > 1) ? instruction.Commands.Where((Command m) => m.BindChannel == begin.Channel) : instruction.Commands.Where((Command m) => m.BindChannel == 1));
				foreach (Command item in enumerable)
				{
					try
					{
						result = CheckSignal();
						if (!result.IsSuccess)
						{
							return result;
						}
						this.ExecuteInfo?.Invoke(this, new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {step.StepName}-{instruction.InstructionName}-{item.CommandName}"
						});
						result = item.DoMethod_StdProcess(this);
						if (result.Code < 0)
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Command {item.CommandName} error"
							});
							return result;
						}
						if (result.Code == 1)
						{
							continue;
						}
						if (result.HasData)
						{
							string recByte = ((byte[])result.Data).BytesToBytesStr();
							result = AnalyzeCommandVar(step, instruction, item, recByte);
							if (result.Code < 0 || result.Code == 2)
							{
								return result;
							}
						}
						result = AnalyzeCusVar(step, instruction);
						if (result.Code < 0 || result.Code == 2)
						{
							return result;
						}
						while (!TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop && new List<ChargeStatusType>
						{
							ChargeStatusType.Running,
							ChargeStatusType.Pause
						}.Contains(ChargeStatus))
						{
							Thread.Sleep(100);
						}
						if (ChargeStatus < ChargeStatusType.StayBy)
						{
							switch (ChargeStatus)
							{
							case ChargeStatusType.Fault:
							case ChargeStatusType.Protect:
							case ChargeStatusType.Warn:
								return Result.SetErr(ErrCode.ProExecuteService_Execute_Condition_ManualStopCharge, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Abnormal stop of charging and discharging");
							case ChargeStatusType.ManualStop:
								return Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_ChargeSystemError, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Manual stop of charging and discharging", null, -3);
							case ChargeStatusType.EmergencyStop:
								return Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_ChargeSystemError, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Emergency stop of charging and discharging", null, -4);
							}
						}
					}
					catch (Exception ex)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Execute_Exception_SystemError, ex.ToString());
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "Execute",
							LogType = LogType.SystemError,
							OperateType = OperateType.System,
							Content = ex.Message
						});
						return Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_SystemError, ex.Message);
					}
				}
				return CheckInstructionJumpCondition(instruction);
			}
			return Result.SetSuccess(null, ErrCode.Success, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {instruction.InstructionName} non-execution, pass");
		}

		protected virtual void TestCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			try
			{
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Execute end step===="
				});
				if (Status == ChanStatusType.Testing && !EolDataReport.EolStepDatas.SelectMany((EolStepData m) => m.EolDatas).Any((EolData m) => m.Result == "FAIL"))
				{
					Status = ChanStatusType.TestOK;
				}
				else if (Status == ChanStatusType.Testing && EolDataReport.EolStepDatas.SelectMany((EolStepData m) => m.EolDatas).Any((EolData m) => m.Result == "FAIL"))
				{
					Status = ChanStatusType.TestNOK;
				}
				VariableCache.AddOrUpdate("TestResult", Status.ToString(), (string key, string val) => Status.ToString());
				VariableCache.AddOrUpdate("EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), (string key, string val) => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
				for (int i = 0; i < TestScheme.Steps[TestScheme.Steps.Count - 1].Instructions.Count; i++)
				{
					Instruction instruction = TestScheme.Steps[TestScheme.Steps.Count - 1].Instructions[i];
					Result result = Execute_StepEnd(TestScheme.Steps[TestScheme.Steps.Count - 1].Instructions[i]);
					if (result.Code == 2)
					{
						i--;
					}
				}
				AppSettings.EolIsTesting[begin.Channel] = false;
				AppSettings.EolTestResult[begin.Channel] = (int)Status;
				if (Status != 0)
				{
					AppSettings.ChannelNOK.AddOrUpdate(begin.Channel, addValue: true, (int key, bool val) => true);
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_BeginTest_Exception_FinallyStepException, ex.ToString());
			}
			finally
			{
				if (CanCacheIds.Any())
				{
					EolDataReport.Index_CAN = CanCacheIds;
				}
				Report_FinalCheck(Status != ChanStatusType.TestOK);
			}
			TokenSource.Cancel();
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Test process closed"
			});
			this.ProComplete?.Invoke(this, new Result
			{
				Msg = ((int)Status).ToString()
			});
		}

		public virtual void SetBarcode(string barcode)
		{
			Barcode = barcode;
			VariableCache.AddOrUpdate("Barcode", barcode, (string key, string val) => barcode);
			if (!barcode.Contains(','))
			{
				return;
			}
			string[] tmp = barcode.Split(',');
			int i;
			for (i = 0; i < tmp.Length; i++)
			{
				VariableCache.AddOrUpdate($"Barcoe{i + 1}", tmp[i], (string key, string val) => tmp[i]);
			}
		}

		public virtual Result AnalyzeCommandVar(Step step, Instruction instruction, Command command, string recByte)
		{
			if (command.Variables.Any())
			{
				try
				{
					foreach (Variable cmdVal in command.Variables)
					{
						Variable disVal = instruction.Variables.FirstOrDefault((Variable m) => m.Key == cmdVal.Key)?.DeepCopy();
						if (disVal == null)
						{
							continue;
						}
						disVal.Formula = ExtensionServicesMethod.AnalyzeExpression_String(disVal.Formula, VariableCache);
						disVal.OriVal = recByte;
						if (!disVal.VarAnalyze())
						{
							return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Condition_VarAnalyzeFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Method({cmdVal.AnalyzeMethod}) exception", cmdVal.AnalyzeMethod);
						}
						VariableCache.AddOrUpdate(disVal.DisplayName, disVal.Val, (string key, string val) => disVal.Val);
						this.ExecuteInfo?.Invoke(this, new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {disVal.DisplayName} original: {disVal.OriVal}"
						});
						if (!string.IsNullOrWhiteSpace(disVal.ComparisonInfo))
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + disVal.ComparisonInfo
							});
						}
						Result result = CheckInstructionLoopCondition(instruction, disVal.DisplayName);
						if (result.Code == 2 && ((result.Data as LoopHelperModel)?.CanLoop).GetValueOrDefault(false))
						{
							return result;
						}
						if (disVal.IsDisplay && !TokenSource.IsCancellationRequested)
						{
							Result result2 = CheckVariableCondition(disVal);
							result2 = InstructionMethodInvoke(step, instruction, result2);
							if (new List<int> { -5, -6 }.Contains(result2.Code))
							{
								return result2;
							}
							Report_AddToStep(step, disVal, (result2.Code == 0) ? "PASS" : "FAIL");
							DisplayValTransmit(new KeyValPairBattery
							{
								StepIndex = step.StepIndex,
								StepName = step.StepName,
								Key = disVal.DisplayName,
								Value = disVal.Val,
								Condition = disVal.JudgmentConditions.FirstOrDefault()?.Condition,
								Uint = disVal.Unit,
								IsPass = (result2.Code == 0)
							});
							if (result2.Code < 0 && step.Method != "GoOn")
							{
								return result2;
							}
						}
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_AnalyzeCommandVar_Exception_SystemError, ex.ToString());
					return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Exception_SystemError, ex.Message);
				}
			}
			return Result.SetSuccess();
		}

		public virtual Result AnalyzeCusVar(Step step, Instruction instruction)
		{
			IEnumerable<Variable> enumerable = instruction.Variables.Where((Variable m) => string.IsNullOrWhiteSpace(m.Key)).DeepCopy();
			if (enumerable.Any())
			{
				try
				{
					List<Variable> list = new List<Variable>();
					foreach (Variable variable in enumerable)
					{
						string text = DynamicCalc(variable.CusValFormula);
						if (!string.IsNullOrEmpty(text))
						{
							variable.Val = text;
							VariableCache.AddOrUpdate(variable.DisplayName, variable.Val, (string key, string val) => variable.Val);
							variable.OriVal = Encoding.UTF8.GetBytes(text).BytesToBytesStr();
							variable.Formula = ExtensionServicesMethod.AnalyzeExpression_String(variable.Formula, VariableCache);
							if (!variable.VarAnalyze())
							{
								return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Condition_VarAnalyzeFail, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Method({variable.AnalyzeMethod}) exception", variable.AnalyzeMethod);
							}
							VariableCache.AddOrUpdate(variable.DisplayName, variable.Val, (string key, string val) => variable.Val);
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {variable.DisplayName} original: {variable.OriVal}"
							});
							if (!string.IsNullOrWhiteSpace(variable.ComparisonInfo))
							{
								this.ExecuteInfo?.Invoke(this, new Result
								{
									Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + variable.ComparisonInfo
								});
							}
						}
						list.Add(variable);
					}
					if (!list.Any())
					{
						return Result.SetSuccess();
					}
					Result result = CheckInstructionLoopCondition(instruction, list.FirstOrDefault()?.DisplayName ?? instruction.InstructionName);
					if (result.Code == 2 && ((result.Data as LoopHelperModel)?.CanLoop).GetValueOrDefault(false))
					{
						return result;
					}
					foreach (Variable item in list)
					{
						if (item.IsDisplay)
						{
							Result result2 = CheckVariableCondition(item);
							Report_AddToStep(step, item, (result2.Code == -2) ? "FAIL" : "PASS");
							DisplayValTransmit(new KeyValPairBattery
							{
								StepIndex = step.StepIndex,
								StepName = step.StepName,
								Key = item.DisplayName,
								Value = item.Val,
								Condition = item.JudgmentConditions.FirstOrDefault()?.Condition,
								Uint = item.Unit,
								IsPass = (result2.Code != -2)
							});
							if (result2.Code == -2)
							{
								return result2;
							}
						}
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_AnalyzeCusVar_Exception_SystemError, ex.ToString());
					return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCusVar_Exception_SystemError, ex.Message);
				}
			}
			return Result.SetSuccess();
		}

		public virtual Result InstructionMethodInvoke(Step step, Instruction instruction, Result result)
		{
			if (string.IsNullOrWhiteSpace(instruction.Method) && string.IsNullOrWhiteSpace(step.Method))
			{
				return result;
			}
			string method = instruction.Method;
			string text = method;
			if (text == "RepTest" || text == "RepTest&GoOn")
			{
				if (result != null && result.Code == -2 && int.TryParse(instruction.Params, out var result2) && result2 > 0)
				{
					instruction.Params = (result2 - 1).ToString();
					this.ExecuteInfo?.Invoke(this, new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {result?.Msg}, do RepTest"
					});
					return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Condition_ReTest, "RepTest", null, -5);
				}
				return result;
			}
			string method2 = step.Method;
			string text2 = method2;
			if ((text2 == "RepTest" || text2 == "RepTest&GoOn") && result != null && result.Code == -2 && int.TryParse(step.Params, out var result3) && result3 > 0)
			{
				step.Params = (result3 - 1).ToString();
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {result?.Msg}, do RepTest"
				});
				return Result.SetErr(ErrCode.ProExecuteService_AnalyzeCommandVar_Condition_ReTest, "RepTest", null, -6);
			}
			return result;
		}

		public virtual void Report_Init()
		{
			try
			{
				EolDataReport = new EolDataReport
				{
					Barcode = VariableCache["Barcode"],
					Tester = AppSettings.OnlineUser,
					StationName = ctx.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == "StationName").SetValue,
					TestChannel = begin.Channel,
					Index_FK = Index_FK
				};
			}
			catch
			{
			}
		}

		public virtual void Report_SetStartTime()
		{
			EolDataReport.StartTime = DateTime.Now;
			VariableCache.AddOrUpdate("StartTime", EolDataReport.StartTime.ToString("yyyy-MM-dd HH:mm:ss"), (string key, string val) => EolDataReport.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
		}

		public virtual EolStepData Report_AddEmptyStep(Step step)
		{
			try
			{
				EolStepData eolStepData = new EolStepData
				{
					StepIndex = step.StepIndex,
					StepName = step.StepName,
					StepTime = new TimeSpan(DateTime.Now.Ticks),
					EolDatas = new ObservableCollection<EolData>()
				};
				EolDataReport.EolStepDatas.Add(eolStepData);
				return eolStepData;
			}
			catch (Exception ex)
			{
				File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + "Debug.log", ex.ToString() + "\r\n");
				return null;
			}
			finally
			{
			}
		}

		public virtual void Report_SetStepTime(Step step)
		{
			try
			{
				if (EolDataReport.EolStepDatas.Any())
				{
					EolDataReport.EolStepDatas.Last((EolStepData x) => x.StepName == step.StepName && x.StepIndex == step.StepIndex).StepTime = new TimeSpan(DateTime.Now.Ticks - EolDataReport.EolStepDatas.Last((EolStepData x) => x.StepName == step.StepName && x.StepIndex == step.StepIndex).StepTime.Ticks);
				}
			}
			catch (Exception ex)
			{
				File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + "Debug.log", ex.ToString() + "\r\n");
			}
		}

		public virtual void Report_AddToStep(Step step, Variable variable, string result)
		{
			if (string.IsNullOrWhiteSpace(variable.UploadName))
			{
				variable.UploadName = variable.DisplayName;
			}
			EolDataReport.EolStepDatas.Last((EolStepData m) => m.StepName == step.StepName && m.StepIndex == step.StepIndex).EolDatas.Add(new EolData
			{
				Condition = variable.JudgmentConditions.FirstOrDefault()?.Condition,
				Unit = variable.Unit,
				VarName = variable.DisplayName,
				UploadName = (string.IsNullOrWhiteSpace(variable.UploadName) ? variable.DisplayName : variable.UploadName),
				IsUpload = variable.IsUpload,
				VarValue = variable.Val,
				Result = result
			});
		}

		public virtual void Report_FinalCheck(bool hasErr)
		{
			try
			{
				for (int i = 0; i < EolDataReport.EolStepDatas.Count; i++)
				{
					EolDataReport.EolStepDatas[i].Result = (EolDataReport.EolStepDatas[i].EolDatas.ToList().Any((EolData m) => m.Result == "FAIL") ? "FAIL" : "PASS");
				}
				EolDataReport.Result = ((EolDataReport.EolStepDatas.ToList().Any((EolStepData m) => m.Result == "FAIL") || hasErr) ? "FAIL" : "PASS");
				EolDataReport.TotalTime = DateTime.Now - EolDataReport.StartTime;
				ctx.Insert_SingleAsync(EolDataReport);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Report_FinalCheck_Exception_SysteException, ex.ToString());
			}
		}

		public virtual void Report_RepTestClearDatas(Step step)
		{
			EolStepData eolStepData = EolDataReport.EolStepDatas.Last((EolStepData x) => x.StepIndex == step.StepIndex && x.StepName == step.StepName);
			eolStepData.EolDatas.Clear();
		}

		protected virtual void DisplayValTransmit(KeyValPairBattery mod)
		{
			this.DisplayVal?.Invoke(this, Result.SetSuccess(mod));
		}

		protected virtual int ExecutionCondition(Instruction instruction)
		{
			if (!instruction.HasExecutionCondition)
			{
				return 0;
			}
			return DynamicCondition(instruction.ExecutionConditions.FirstOrDefault()?.Condition) ? 1 : (-1);
		}

		protected virtual int LoopCondition(Instruction instruction)
		{
			try
			{
				if (!instruction.HasLoopCondition)
				{
					return 0;
				}
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: LoopCondition({instruction.LoopConditions.FirstOrDefault()?.Condition})"
				});
				return DynamicCondition(instruction.LoopConditions.First().Condition) ? 1 : (-1);
			}
			catch (Exception ex)
			{
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: LoopCondition({ex.Message})"
				});
				return 0;
			}
		}

		protected virtual int JumpCondition(Instruction instruction)
		{
			if (!instruction.HasJumpCondition)
			{
				return 0;
			}
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: JumpCondition({instruction.JumpConditions.FirstOrDefault()?.Condition})"
			});
			return DynamicCondition(instruction.JumpConditions.FirstOrDefault()?.Condition) ? 1 : (-1);
		}

		protected virtual int JudgmentCondition(Variable variable)
		{
			if (!variable.HasJudgmentCondition)
			{
				return 0;
			}
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: JudgmentCondition({variable.JudgmentConditions.FirstOrDefault()?.Condition})"
			});
			return DynamicCondition(variable.JudgmentConditions.FirstOrDefault()?.Condition) ? 1 : (-1);
		}

		protected virtual bool DynamicCondition(string expression)
		{
			expression = ExtensionServicesMethod.AnalyzeExpression_String(expression, VariableCache);
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: DynamicCondition({expression})"
			});
			if (expression.Contains('['))
			{
				return false;
			}
			try
			{
				using V8ScriptEngine v8ScriptEngine = new V8ScriptEngine();
				try
				{
					object value = v8ScriptEngine.Evaluate(expression.Replace("\r\n", string.Empty).Trim());
					this.ExecuteInfo?.Invoke(this, new Result
					{
						Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {expression}({(Convert.ToBoolean(value) ? "PASS" : "FAIL")})"
					});
					return Convert.ToBoolean(value);
				}
				catch (Exception ex)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "DynamicCondition",
						LogType = LogType.SystemError,
						Content = ex.ToString(),
						OperateType = OperateType.System
					});
					return false;
				}
			}
			catch
			{
				return false;
			}
		}

		protected virtual string DynamicCalc(string expression)
		{
			expression = ExtensionServicesMethod.AnalyzeExpression_String(expression, VariableCache);
			if (expression.Contains('['))
			{
				return string.Empty;
			}
			return expression;
		}

		protected virtual Result CheckSignal()
		{
			try
			{
				while (Status == ChanStatusType.Pause && !TokenSource.IsCancellationRequested && !AppSettings.EolEmergencyStop && !TestProcess_BgWork.CancellationPending)
				{
					Thread.Sleep(200);
				}
				if (Status <= ChanStatusType.TestOK)
				{
					return Result.SetErr(ErrCode.ProcessStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Process stop====");
				}
				if (TokenSource.IsCancellationRequested || TestProcess_BgWork.CancellationPending)
				{
					Status = ChanStatusType.ManualStop;
					return Result.SetErr(ErrCode.ManualStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Manual stop====", null, -3);
				}
				if (AppSettings.EolEmergencyStop)
				{
					Status = ChanStatusType.EmergencyStop;
					return Result.SetErr(ErrCode.EmergencyStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Emergency stop====", null, -4);
				}
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_CheckSignalError, ex.Message);
			}
		}

		protected Result Execute_StepEnd(Instruction instruction)
		{
			if (ExecutionCondition(instruction) != -1)
			{
				Result result = new Result();
				if (!instruction.IsSystemMethod())
				{
					foreach (Command item in ((from m in instruction.Commands
						group m by m.BindChannel into m
						select m.Key).ToList().Count > 1) ? instruction.Commands.Where((Command m) => m.BindChannel == begin.Channel) : instruction.Commands.Where((Command m) => m.BindChannel == 1))
					{
						try
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {TestScheme.Steps[TestScheme.Steps.Count - 1].StepName}-{instruction.InstructionName}-{item.CommandName}"
							});
							result = item.DoMethod_StdProcess(this);
							if (result.Code != 1)
							{
								if (result.Code < 0)
								{
									return result;
								}
								if (result.HasData)
								{
									string recByte = ((byte[])result.Data).BytesToBytesStr();
									AnalyzeCommandVar(TestScheme.Steps[TestScheme.Steps.Count - 1], instruction, item, recByte);
									AnalyzeCusVar(TestScheme.Steps[TestScheme.Steps.Count - 1], instruction);
								}
							}
						}
						catch (Exception ex)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Execute_StepEnd_Exception_SystemError, ex.ToString());
							LoggerAsync.Instances.InsertLogQueue(new LogInfo
							{
								Method = "Execute_StepEnd",
								LogType = LogType.SystemError,
								OperateType = OperateType.System,
								Content = ex.Message
							});
						}
					}
				}
				else
				{
					foreach (Command item2 in ((from m in instruction.Commands
						group m by m.BindChannel into m
						select m.Key).ToList().Count > 1) ? instruction.Commands.Where((Command m) => m.BindChannel == begin.Channel) : instruction.Commands.Where((Command m) => m.BindChannel == 1))
					{
						try
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {TestScheme.Steps[TestScheme.Steps.Count - 1].StepName}-{instruction.InstructionName}-{item2.CommandName}"
							});
							result = item2.DoMethod_Cus<Result>(this);
							if (!result.IsSuccess)
							{
								return Result.SetErr(result.ErrCode, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Command {item2.CommandName} error", item2.CommandName);
							}
						}
						catch (Exception ex2)
						{
							DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Execute_StepEnd_Exception_CusInstructionError, ex2.ToString());
							LoggerAsync.Instances.InsertLogQueue(new LogInfo
							{
								Method = "Execute_StepEnd",
								LogType = LogType.SystemError,
								OperateType = OperateType.System,
								Content = ex2.Message
							});
						}
					}
				}
				return CheckInstructionLoopCondition(instruction, instruction.InstructionName);
			}
			return Result.SetSuccess(null, ErrCode.Success, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {instruction.InstructionName} non-execution, pass");
		}

		public virtual Result CheckVariableCondition(Variable variable)
		{
			if (JudgmentCondition(variable) == -1)
			{
				return Result.SetErr(ErrCode.JudgmentFailed, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {variable.JudgmentConditions.FirstOrDefault()?.Condition} failed", null, -2);
			}
			return Result.SetSuccess();
		}

		protected virtual Result CheckInstructionJumpCondition(Instruction instruction)
		{
			switch (JumpCondition(instruction))
			{
			case 1:
				if (instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True != null)
				{
					this.ExecuteInfo?.Invoke(this, new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump to step " + instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True.StepName
					});
					return Result.SetSuccess(1, instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True, ErrCode.Success, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump to step " + instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True.StepName);
				}
				break;
			case -1:
				if (instruction.JumpConditions.FirstOrDefault()?.JumpToStep_False != null)
				{
					this.ExecuteInfo?.Invoke(this, new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump to step " + instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True.StepName
					});
					return Result.SetSuccess(1, instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True, ErrCode.Success, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Jump to step " + instruction.JumpConditions.FirstOrDefault()?.JumpToStep_True.StepName);
				}
				break;
			}
			return Result.SetSuccess(0);
		}

		protected virtual Result CheckInstructionLoopCondition(Instruction instruction, string loopKey)
		{
			switch (LoopCondition(instruction))
			{
			case 1:
				LoopHelperModels.GetOrAdd(loopKey, new LoopHelperModel
				{
					LoopKey = loopKey,
					LoopLimit = instruction.LoopConditions[0].LoopLimit,
					LoopTimeout = instruction.LoopConditions[0].Timeout,
					Frequency = instruction.LoopConditions[0].Frequency
				});
				return Result.SetSuccess(2, msg: "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Loop instruction " + instruction.InstructionName, data: LoopHelperModels.GetOrAdd(loopKey, new LoopHelperModel
				{
					LoopKey = loopKey
				}));
			case -1:
			{
				LoopHelperModels.TryRemove(loopKey, out var _);
				break;
			}
			}
			return Result.SetSuccess(null, ErrCode.Success, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {instruction.InstructionName} pass");
		}

		public virtual void ProPause()
		{
			if (Status != ChanStatusType.Testing)
			{
				return;
			}
			Status = ChanStatusType.Pause;
			foreach (LoopHelperModel value in LoopHelperModels.Values)
			{
				value?.PauseLoop();
			}
			WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
			{
				BindChannel = Channel,
				MessageType = MessageType.PAUSE
			});
		}

		public virtual void ProContinue()
		{
			if (Status != ChanStatusType.Pause)
			{
				return;
			}
			Status = ChanStatusType.Testing;
			foreach (LoopHelperModel value in LoopHelperModels.Values)
			{
				value?.ContinueLoop();
			}
			WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
			{
				BindChannel = Channel,
				MessageType = MessageType.CONTINUE
			});
		}

		public virtual Result ProStop()
		{
			try
			{
				Status = ChanStatusType.ManualStop;
				TokenSource.Cancel();
				TestProcess_BgWork?.CancelAsync();
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_ProStop_Exception_SystemError, ex.ToString());
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Manual stop failed, msg:\r\n" + ex.Message
				});
				return Result.SetErr(ErrCode.ProExecuteService_ProStop_Exception_SystemError, ex.Message);
			}
		}

		public virtual void ConfirmMessagebox()
		{
			try
			{
				IsMessageboxShow = false;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_ConfirmMessagebox_Exception_Confirm, ex.ToString());
			}
		}

		public virtual void UpsertVariableCache(SimpleModel variable)
		{
			VariableCache.AddOrUpdate(variable.Key, variable.Value, (string key, string val) => variable.Value);
		}

		private void OnChargeStatusChanged()
		{
			switch (ChargeStatus)
			{
			case ChargeStatusType.Completed:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Charging and discharging process completed"
				});
				break;
			case ChargeStatusType.Pause:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Charging and discharging process pause"
				});
				break;
			case ChargeStatusType.Running:
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Charging and discharging in process"
				});
				break;
			case ChargeStatusType.Fault:
			case ChargeStatusType.Protect:
			case ChargeStatusType.Warn:
				this.ProExceptionStop?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_Execute_Condition_ManualStopCharge, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Abnormal stop of charging and discharging"));
				break;
			case ChargeStatusType.ManualStop:
				this.ProExceptionStop?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_ChargeSystemError, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Manual stop of charging and discharging"));
				break;
			case ChargeStatusType.EmergencyStop:
				this.ProExceptionStop?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_Execute_Exception_ChargeSystemError, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Emergency stop of charging and discharging"));
				break;
			case ChargeStatusType.StayBy:
				break;
			}
		}

		public virtual Result ChargeComplete(int status)
		{
			ChargeStatus = (ChargeStatusType)status;
			return Result.SetSuccess();
		}

		public virtual Result ChargeDataReport(IEnumerable<ApiChargeData> datas)
		{
			if (!datas.Any())
			{
				return Result.SetErr(ErrCode.ProExecuteService_ChargeDataReport_Condition_DataIsNull, "Datas is null");
			}
			foreach (ApiChargeData data in datas)
			{
				VariableCache.AddOrUpdate(data.Key, data.Value, (string key, string val) => data.Value);
			}
			return Result.SetSuccess();
		}

		public void TaskWait(string taskName)
		{
			StepTasks.GetOrAdd(taskName, new Task(delegate
			{
			})).Wait();
		}

		public void TaskWaitAll()
		{
			Task.WaitAll(StepTasks.Values.ToArray(), TokenSource.Token);
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class OneEngineProtocolService : IExtProtocolService
	{
		private protected readonly IDbContext ctx;

		public OneEngineProtocolService(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		public Result DelProtocol(string id)
		{
			long num = (ctx.Delete_Single<Volvo_OneEngine_Protocol>(id) ? 1 : 0);
			if (num > 0)
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.OneEngineProtocolService_DelProtocol_Condition_DeleteFailed, "Deleting failed. 0 data is deleted this time.", num);
		}

		public Result DelProtocolRx(string id)
		{
			long num = (ctx.Delete_Single<Volvo_OneEngine_Rx_Item>(id) ? 1 : 0);
			if (num > 0)
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.OneEngineProtocolService_DelProtocolRx_Condition_DeleteFailed, "Deleting failed. 0 data is deleted this time.", num);
		}

		public Result DelProtocolTx(string id)
		{
			long num = (ctx.Delete_Single<Volvo_OneEngine_Tx_Item>(id) ? 1 : 0);
			if (num > 0)
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.OneEngineProtocolService_DelProtocolTx_Condition_DeleteFailed, "Deleting failed. 0 data is deleted this time.", num);
		}

		public Result GetProtocol()
		{
			IEnumerable<Volvo_OneEngine_Protocol> enumerable = ctx.Db<Volvo_OneEngine_Protocol>();
			if (enumerable.Any())
			{
				return Result.SetSuccess(JsonConvert.SerializeObject(enumerable));
			}
			return Result.SetErr(ErrCode.OneEngineProtocolService_GetProtocol_Condition_ProtocolIsNull, "Get One Engine protocol failed");
		}

		public Result QueryProtocolById(string id)
		{
			return Result.SetSuccess(ctx.Query_SingleExpression((Volvo_OneEngine_Protocol m) => ((object)m._id).ToString() == id));
		}

		public Result GetProtocolRx()
		{
			IEnumerable<Volvo_OneEngine_Rx_Item> enumerable = ctx.Db<Volvo_OneEngine_Rx_Item>();
			if (enumerable != null)
			{
				return Result.SetSuccess(JsonConvert.SerializeObject(enumerable));
			}
			return Result.SetErr(ErrCode.OneEngineProtocolService_GetProtocolRx_Condition_ProtocolRxIsNull, "Get One Engine protocol receive byte config failed");
		}

		public Result QueryProtocolRxById(string id)
		{
			return Result.SetSuccess(ctx.Query_SingleExpression((Volvo_OneEngine_Rx_Item m) => ((object)m._id).ToString() == id));
		}

		public Result GetProtocolTx()
		{
			IEnumerable<Volvo_OneEngine_Tx_Item> enumerable = ctx.Db<Volvo_OneEngine_Tx_Item>();
			if (enumerable != null)
			{
				return Result.SetSuccess(JsonConvert.SerializeObject(enumerable));
			}
			return Result.SetErr(ErrCode.OneEngineProtocolService_GetProtocolTx_Condition_ProtocolTxIsNull, "Get One Engine protocol send byte config failed");
		}

		public Result QueryProtocolTxById(string id)
		{
			return Result.SetSuccess(ctx.Query_SingleExpression((Volvo_OneEngine_Tx_Item m) => ((object)m._id).ToString() == id));
		}

		public Result SetProtocol(string jsonStr)
		{
			try
			{
				ObservableCollection<Volvo_OneEngine_Protocol> source = JsonConvert.DeserializeObject<ObservableCollection<Volvo_OneEngine_Protocol>>(jsonStr);
				if (ctx.Db<Volvo_OneEngine_Protocol>().Count() > 1)
				{
					List<string> list = source.Select((Volvo_OneEngine_Protocol m) => m.BlockId).Except(from m in ctx.Db<Volvo_OneEngine_Protocol>()
						select m.BlockId).ToList();
					if (list.Any())
					{
						ctx.Delete_Many<Volvo_OneEngine_Protocol>(list);
					}
				}
				return ctx.SetEntity_Many(source.ToList(), isUpsert: true) ? Result.SetSuccess() : Result.SetErr(ErrCode.OneEngineProtocolService_SetProtocol_Condition_UpdateProtocolFailed);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OneEngineProtocolService_SetProtocol_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.OneEngineProtocolService_SetProtocol_Exception_SystemError, ex.Message);
			}
		}

		public Result SetProtocolRx(string jsonStr)
		{
			try
			{
				ObservableCollection<Volvo_OneEngine_Rx_Item> source = JsonConvert.DeserializeObject<ObservableCollection<Volvo_OneEngine_Rx_Item>>(jsonStr);
				return ctx.SetEntity_Many(source.ToList(), isUpsert: true) ? Result.SetSuccess() : Result.SetErr(ErrCode.OneEngineProtocolService_SetProtocolRx_Condition_UpdateProtocolFailed);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OneEngineProtocolService_SetProtocolRx_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.OneEngineProtocolService_SetProtocolRx_Exception_SystemError, ex.Message);
			}
		}

		public Result SetProtocolTx(string jsonStr)
		{
			try
			{
				ObservableCollection<Volvo_OneEngine_Tx_Item> source = JsonConvert.DeserializeObject<ObservableCollection<Volvo_OneEngine_Tx_Item>>(jsonStr);
				return ctx.SetEntity_Many(source.ToList(), isUpsert: true) ? Result.SetSuccess() : Result.SetErr(ErrCode.OneEngineProtocolService_SetProtocolTx_Condition_UpdateProtocolFailed);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OneEngineProtocolService_SetProtocolTx_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.OneEngineProtocolService_SetProtocolRx_Exception_SystemError, ex.Message);
			}
		}

		public Result ClearProtocolRx()
		{
			if (ctx.Delete_Expression((Volvo_OneEngine_Rx_Item m) => true))
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.OneEngineProtocolService_ClearProtocolRx_Condition_DeleteFailed, "Deleting failed. 0 data is deleted this time.");
		}

		public Result ClearProtocolTx()
		{
			if (ctx.Delete_Expression((Volvo_OneEngine_Tx_Item m) => true))
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.OneEngineProtocolService_ClearProtocolTx_Condition_DeleteFailed, "Deleting failed. 0 data is deleted this time.");
		}

		public Result ClearProtocol()
		{
			if (ctx.Delete_Expression((Volvo_OneEngine_Protocol m) => true))
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.OneEngineProtocolService_ClearProtocol_Condition_DeleteFailed, "Deleting failed. 0 data is deleted this time.");
		}

		public Result CreateEolDataReport(string fk)
		{
			try
			{
				EolDataReport eolDataReport = new EolDataReport();
				eolDataReport.Tester = AppSettings.OnlineUser;
				eolDataReport.StationName = ctx.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == "StationName").SetValue;
				eolDataReport.Index_FK = fk;
				eolDataReport.ReportType = ReportType.ONEENGINE;
				EolDataReport eolDataReport2 = eolDataReport;
				EolTestInfoLog eolTestInfoLog = ctx.Query_SingleExpression((EolTestInfoLog m) => m.Index_FK == fk);
				eolDataReport2.StartTime = eolTestInfoLog.TestStartTime;
				eolDataReport2.Barcode = eolTestInfoLog.Barcode;
				string? text = eolTestInfoLog.Messages.FirstOrDefault((string m) => m.Contains("Total result"));
				eolDataReport2.Result = ((text != null) ? text.Split(":")[2].Replace("====", string.Empty) : null);
				eolTestInfoLog.Messages.RemoveAt(0);
				string empty = string.Empty;
				int num = 1;
				Regex regex = new Regex("\\[(\\d{4}-\\d{2}-\\d{2} \\d{2}:\\d{2}:\\d{2}:\\d{3})\\]:([a-zA-Z\\s]+):([a-zA-Z\\s]+)\\(([\\d\\w]+)\\)");
				Regex regex2 = new Regex("\\[(\\d{4}-\\d{2}-\\d{2} \\d{2}:\\d{2}:\\d{2}:\\d{3})\\]:([a-zA-Z\\s]+):([a-zA-Z\\s]+)\\=>([a-zA-Z\\s]+)\\(([\\d\\w]+)\\)");
				while (eolTestInfoLog.Messages.Count > 0)
				{
					empty = eolTestInfoLog.Messages.First();
					if (!empty.Contains("Receive"))
					{
						Match match = regex.Match(empty);
						if (match.Success)
						{
							if (match.Groups[2].Value == "Bind")
							{
								eolDataReport2.EolStepDatas.Add(new EolStepData
								{
									StepName = "Handshake",
									StepIndex = num,
									EolDatas = new ObservableCollection<EolData>
									{
										new EolData
										{
											Time = DateTime.ParseExact(match.Groups[1].Value, "yyyy-MM-dd HH:mm:ss:fff", CultureInfo.CurrentCulture),
											VarName = match.Groups[3].Value,
											VarValue = match.Groups[4].Value
										}
									}
								});
								num++;
							}
							else
							{
								eolDataReport2.EolStepDatas.Add(new EolStepData
								{
									StepName = match.Groups[2].Value,
									StepIndex = num,
									EolDatas = new ObservableCollection<EolData>
									{
										new EolData
										{
											Time = DateTime.ParseExact(match.Groups[1].Value, "yyyy-MM-dd HH:mm:ss:fff", CultureInfo.CurrentCulture),
											VarName = match.Groups[3].Value,
											VarValue = match.Groups[4].Value
										}
									}
								});
								num++;
							}
						}
						else
						{
							match = regex2.Match(empty);
							if (match.Success)
							{
								eolDataReport2.EolStepDatas.Add(new EolStepData
								{
									StepName = match.Groups[2].Value,
									StepIndex = num,
									EolDatas = new ObservableCollection<EolData>
									{
										new EolData
										{
											Time = DateTime.ParseExact(match.Groups[1].Value, "yyyy-MM-dd HH:mm:ss:fff", CultureInfo.CurrentCulture),
											VarName = match.Groups[4].Value,
											VarValue = match.Groups[5].Value
										}
									}
								});
								num++;
							}
						}
					}
					eolTestInfoLog.Messages.RemoveAt(0);
				}
				eolDataReport2.TotalTime = eolDataReport2.EolStepDatas.Last().EolDatas.Last().Time - eolDataReport2.EolStepDatas.First().EolDatas.First().Time;
				ctx.Insert_SingleAsync(eolDataReport2);
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OneEngineProtocolService_CreateEolDataReport_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.OneEngineProtocolService_CreateEolDataReport_Exception_SystemError, ex.Message);
			}
		}

		public Result QueryOneEngineLog(string fk)
		{
			return Result.SetSuccess(ctx.Query_SingleExpression((Volvo_OneEngine_UDP_Log m) => m.Index_FK == fk));
		}
	}
	public class ProExecuteService_Volvo_OneEngine : IProExecuteService, IExecuteService
	{
		private protected readonly IDbContext ctx;

		private BackgroundWorker Execute_BgWork;

		private BackgroundWorker MeasurementAlways_BgWork;

		private BeginTestModel begin;

		private string remoteIP;

		private string remotePort;

		private VolvoEngineClient client;

		private List<Instruction> measurementAlwaysList = new List<Instruction>();

		private Volvo_OneEngine_UDP_Log volvo_OneEngine_UDP_Log;

		private int StepCount = 1;

		private EolDataReport report;

		public List<string> RunTask = new List<string>();

		private object locker = new object();

		private object signalLocker = new object();

		public string Barcode { get; set; }

		public CancellationTokenSource TokenSource { get; set; }

		public int RunState { get; set; } = 0;


		public ChanStatusType Status { get; set; }

		public Instruction CurrentInstruction { get; set; }

		public Volvo_OneEngine_ProtocolCommunication Volvo_OneEngine_ProtocolCommunication { get; set; }

		public Step CurrentStep { get; set; }

		public ConcurrentDictionary<string, string> VariableCache { get; set; } = new ConcurrentDictionary<string, string>();


		public string CommandCache { get; set; }

		public bool IsMessageboxShow { get; set; }

		public int Channel { get; set; }

		public ChargeStatusType ChargeStatus { get; set; }

		public EolDataReport EolDataReport { get; set; }

		public string MappingId
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public string Index_FK { get; set; } = string.Empty;


		public Scheme TestScheme
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public List<string> CanCacheIds
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public Dictionary<uint, List<FrameDetail>> DBCMatch
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public event IProExecuteService.ExecuteInfoEventHandler ExecuteInfo;

		event IProExecuteService.ExecuteInfoEventHandler IProExecuteService.ExecuteInfo
		{
			add
			{
				lock (locker)
				{
					ExecuteInfo += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ExecuteInfo -= value;
				}
			}
		}

		public event IProExecuteService.ProWarnEventHandler ProWarn;

		event IProExecuteService.ProWarnEventHandler IProExecuteService.ProWarn
		{
			add
			{
				lock (locker)
				{
					ProWarn += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProWarn -= value;
				}
			}
		}

		public event IProExecuteService.ProFailEventHandler ProFail;

		event IProExecuteService.ProFailEventHandler IProExecuteService.ProFail
		{
			add
			{
				lock (locker)
				{
					ProFail += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProFail -= value;
				}
			}
		}

		public event IProExecuteService.ProCompletedEventHandler ProComplete;

		event IProExecuteService.ProCompletedEventHandler IProExecuteService.ProCompleted
		{
			add
			{
				lock (locker)
				{
					ProComplete += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProComplete -= value;
				}
			}
		}

		public event IProExecuteService.DisplayValEventHandler DisplayVal;

		event IProExecuteService.DisplayValEventHandler IProExecuteService.DisplayVal
		{
			add
			{
				lock (locker)
				{
					DisplayVal += value;
				}
			}
			remove
			{
				lock (locker)
				{
					DisplayVal -= value;
				}
			}
		}

		public event IProExecuteService.ProExceptionStopEventHandler ProExceptionStop;

		event IProExecuteService.ProExceptionStopEventHandler IProExecuteService.ProExceptionStop
		{
			add
			{
				lock (locker)
				{
					ProExceptionStop += value;
				}
			}
			remove
			{
				lock (locker)
				{
					ProExceptionStop -= value;
				}
			}
		}

		public ProExecuteService_Volvo_OneEngine(IDbContext ctx)
		{
			this.ctx = ctx;
		}

		private bool StructProtocol()
		{
			try
			{
				Volvo_OneEngine_ProtocolCommunication = new Volvo_OneEngine_ProtocolCommunication();
				IEnumerable<Volvo_OneEngine_Protocol> enumerable = ctx.Db<Volvo_OneEngine_Protocol>();
				IEnumerable<Volvo_OneEngine_Rx_Item> source = ctx.Db<Volvo_OneEngine_Rx_Item>();
				Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_TxDetails = new ObservableCollection<Volvo_OneEngine_Tx_Item>(ctx.Db<Volvo_OneEngine_Tx_Item>());
				if (!Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_TxDetails.Any())
				{
					return false;
				}
				foreach (Volvo_OneEngine_Tx_Item volvo_OneEngine_ProtocolCommunication_TxDetail in Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_TxDetails)
				{
					volvo_OneEngine_ProtocolCommunication_TxDetail.Value = "".PadLeft(volvo_OneEngine_ProtocolCommunication_TxDetail.Len * 2, '0');
				}
				foreach (Volvo_OneEngine_Protocol item in enumerable)
				{
					Volvo_OneEngine_Rx_Item volvo_OneEngine_Rx_Item = source.FirstOrDefault((Volvo_OneEngine_Rx_Item m) => m.BlockId == item.Volvo_Vcats_Rx_ItemID);
					if (volvo_OneEngine_Rx_Item == null)
					{
						return false;
					}
					Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_RxDetails.Add(new Volvo_OneEngine_ProtocolCommunication_RxDetail
					{
						Conditions = item.Conditions,
						Description = volvo_OneEngine_Rx_Item.Description,
						FormatType = volvo_OneEngine_Rx_Item.FormatType,
						Len = volvo_OneEngine_Rx_Item.Len,
						StartByte = volvo_OneEngine_Rx_Item.StartByte,
						Value = "".PadLeft(volvo_OneEngine_Rx_Item.Len * 2, '0')
					});
				}
				return true;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Volvo_OneEngine_StructProtocol_Exception_SystemError, ex.ToString());
				return false;
			}
		}

		public Result InitTest(BeginTestModel begin, CancellationTokenSource tokenSource)
		{
			if ((Execute_BgWork?.IsBusy).GetValueOrDefault(false))
			{
				try
				{
					Execute_BgWork.CancelAsync();
				}
				catch
				{
				}
			}
			Execute_BgWork = new BackgroundWorker
			{
				WorkerSupportsCancellation = true
			};
			if (StructProtocol())
			{
				this.begin = begin;
				Barcode = begin.Barcode;
				Channel = begin.Channel;
				CommandCache = string.Empty;
				TokenSource = tokenSource;
				remoteIP = ctx.Query_SingleExpression((SoftwareRunTime m) => m.Key == "OneEngineCommunication_RemoteIP")?.Value;
				remotePort = ctx.Query_SingleExpression((SoftwareRunTime m) => m.Key == "OneEngineCommunication_Port")?.Value;
				measurementAlwaysList.Clear();
				Index_FK = Guid.NewGuid().ToString();
				if (CusMethod.RemoteOE(this, new Command
				{
					Description = "RemoteOE",
					Content = begin.Barcode
				}).IsSuccess)
				{
					return Result.SetSuccess(Index_FK);
				}
				return Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_InitTest_Condition_RemoteStartOEFailed, "Remote boot OE failed");
			}
			return Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_InitTest_Condition_StructProtocolFailed, "Struct protocol err");
		}

		public Result BeginTest()
		{
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Begin test===="
			});
			volvo_OneEngine_UDP_Log = new Volvo_OneEngine_UDP_Log
			{
				Barcode = (string.IsNullOrWhiteSpace(begin.Barcode) ? string.Empty : begin.Barcode),
				Index_FK = Index_FK
			};
			AppSettings.EolIsTesting[begin.Channel] = true;
			AppSettings.EolTestResult[begin.Channel] = 1;
			client = new VolvoEngineClient(remoteIP, Convert.ToInt32(remotePort), TokenSource);
			client.OnDataReceive += delegate(string e)
			{
				Volvo_OneEngine_ProtocolCommunication.Rx = e;
				LogData(Volvo_OneEngine_ProtocolCommunication.Rx, transmit: false);
				client.ProtocolSend(Volvo_OneEngine_ProtocolCommunication.Tx);
				LogData(Volvo_OneEngine_ProtocolCommunication.Tx, transmit: true);
			};
			client.Timeout += delegate(string msg)
			{
				Volvo_OneEngine_ProtocolCommunication.ProcessStatus = msg;
				Volvo_OneEngine_ProtocolCommunication.Completed = true;
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:UDP Commnuication timeout"
				});
				this.ProWarn?.Invoke(this, Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_BeginTest_Condition_ReceiveTimeout, msg));
			};
			client.Monitor();
			Volvo_OneEngine_ProtocolCommunication.TestCompleted += delegate(bool e)
			{
				if (e)
				{
					Volvo_OneEngine_ProtocolCommunication.ServiceID_DTO.Value = Volvo_OneEngine_ProtocolCommunication.ServiceID;
					Task.Run(async delegate
					{
						await Task.Delay(3000);
						this.ProComplete?.Invoke(this, new Result
						{
							Msg = Volvo_OneEngine_ProtocolCommunication.ProcessStatus
						});
						ctx.Insert_SingleAsync(volvo_OneEngine_UDP_Log);
						AppSettings.EolIsTesting[begin.Channel] = false;
						AppSettings.EolTestResult[begin.Channel] = ConvertStrResultToIntResult(Volvo_OneEngine_ProtocolCommunication.ProcessStatus);
						TokenSource.Cancel();
						client.UnMonitorAndClose();
					});
					CusMethod.InitMutex(null, new Command());
				}
			};
			Execute_BgWork.DoWork += delegate
			{
				try
				{
					while (CheckSignal().IsSuccess)
					{
						try
						{
							if (Volvo_OneEngine_ProtocolCommunication.Semaphore_RxChanged.Wait(500))
							{
								if (Volvo_OneEngine_ProtocolCommunication.ExecuteList.TryDequeue(out var detail))
								{
									this.ExecuteInfo?.Invoke(this, new Result
									{
										Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:========== {detail.Description} ========== Start"
									});
									Task.Run(delegate
									{
										Execute_Task(detail);
									});
								}
							}
						}
						catch (Exception)
						{
						}
					}
				}
				catch
				{
				}
			};
			Execute_BgWork.RunWorkerCompleted += delegate
			{
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Test process closed"
				});
			};
			Execute_BgWork.RunWorkerAsync();
			return Result.SetSuccess();
		}

		private int ConvertStrResultToIntResult(string strResult)
		{
			switch (strResult)
			{
			case "Stay by":
				return 255;
			case "Testing":
				return 1;
			case "Test OK":
				return 0;
			case "Test NOK":
				return -2;
			case "System warn":
			case "Timeout":
				return -1;
			case "Safety Abort":
				return -4;
			case "Machine Fault / Abort Condition":
				return -3;
			default:
				return -2;
			}
		}

		private void LogData(string msg, bool transmit)
		{
			try
			{
				string text = string.Empty;
				for (int i = 0; i < msg.Length; i += 2)
				{
					text += $"{msg[i]}{msg[i + 1]} ";
				}
				LogFile((transmit ? "TX" : "RX") + " " + text.TrimEnd(' '));
				volvo_OneEngine_UDP_Log.Message.Add($"【{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ffff")}】 {(transmit ? "TX" : "RX")} {text.TrimEnd(' ')}");
			}
			catch (Exception ex)
			{
				LogFile(ex.ToString());
			}
		}

		private void LogFile(string msg)
		{
			File.AppendAllText(AppDomain.CurrentDomain.BaseDirectory + "\\OneEngineLog\\UDPLOG.txt", $"【{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ffff")}】 {msg}\r\n");
		}

		private void LogAction(string msg)
		{
			ctx.Insert_Single(new OneEngineExceptionLog
			{
				Content = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "] " + msg
			});
		}

		private Result Execute(Volvo_OneEngine_ProtocolCommunication_RxDetail rxDetail)
		{
			Result result = new Result();
			try
			{
				foreach (Volvo_OneEngine_Condition condition in rxDetail.Conditions)
				{
					result = CheckSignal();
					if (!result.IsSuccess)
					{
						return result;
					}
					if (!DynamicCondition("[" + rxDetail.Description + "]" + condition.Condition))
					{
						continue;
					}
					ConcurrentQueue<Volvo_OneEngine_Action> concurrentQueue = new ConcurrentQueue<Volvo_OneEngine_Action>(condition.Volvo_OneEngine_Actions.DeepClone<ObservableCollection<Volvo_OneEngine_Action>>());
					while (concurrentQueue.Count > 0)
					{
						result = CheckSignal();
						if (!result.IsSuccess)
						{
							return result;
						}
						if (!concurrentQueue.TryDequeue(out var result2))
						{
							continue;
						}
						switch (result2.ActionType)
						{
						case Volvo_ActionType.Instruction:
							result = Execute_Instruction(result2.Instruction);
							break;
						case Volvo_ActionType.MeasurementAlways:
							if (this.ExecuteInfo != null)
							{
								this.ExecuteInfo(this, new Result
								{
									Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:MeasurementAlways:" + result2.Instruction.InstructionName
								});
							}
							result = Execute_MeasurementAlways(result2.Instruction);
							break;
						case Volvo_ActionType.Bind:
							if (this.ExecuteInfo != null)
							{
								this.ExecuteInfo(this, new Result
								{
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Bind:{result2.Volvo_OneEngine_Tx_Item.Description}({rxDetail.Value})"
								});
							}
							result = Execute_Bind(result2.Volvo_OneEngine_Tx_Item, rxDetail);
							break;
						case Volvo_ActionType.Respond:
							result = Execute_Respond(result2.Volvo_OneEngine_Tx_Item, rxDetail);
							break;
						case Volvo_ActionType.MeasurementValue:
							result = Execute_MeasurementValue(result2.Volvo_OneEngine_Tx_Item, rxDetail);
							break;
						}
						if (!result.IsSuccess)
						{
							if (result2.ActionType == Volvo_ActionType.Instruction)
							{
								LogAction("[" + result2.Instruction.InstructionName + "]:" + result.Msg);
							}
							if (result.Code != -4)
							{
								Volvo_OneEngine_ProtocolCommunication.ServiceID_DTO.Value = "FE";
								Volvo_OneEngine_ProtocolCommunication.ProcessStatus = "Safety Abort";
								Thread.Sleep(200);
							}
							else
							{
								Volvo_OneEngine_ProtocolCommunication.ServiceID_DTO.Value = "FF";
								Volvo_OneEngine_ProtocolCommunication.ProcessStatus = "Machine Fault / Abort Condition";
								Thread.Sleep(200);
							}
							Volvo_OneEngine_ProtocolCommunication.Completed = true;
							return result;
						}
					}
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Volvo_OneEngine_Execute_Exception_SystemError, ex.ToString());
				LogAction(ex.Message);
			}
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:========== {rxDetail.Description} ========== Complete {result.Msg}"
			});
			return result;
		}

		private Result Execute_Task(Volvo_OneEngine_ProtocolCommunication_RxDetail rxDetail)
		{
			Result result = new Result();
			try
			{
				foreach (Volvo_OneEngine_Condition condition in rxDetail.Conditions)
				{
					if (!DynamicCondition("[" + rxDetail.Description + "]" + condition.Condition))
					{
						continue;
					}
					ConcurrentQueue<Volvo_OneEngine_Action> concurrentQueue = new ConcurrentQueue<Volvo_OneEngine_Action>(condition.Volvo_OneEngine_Actions.DeepClone<ObservableCollection<Volvo_OneEngine_Action>>());
					while (concurrentQueue.Count > 0)
					{
						result = CheckSignal();
						if (!result.IsSuccess)
						{
							return result;
						}
						if (!concurrentQueue.TryDequeue(out var result2))
						{
							continue;
						}
						switch (result2.ActionType)
						{
						case Volvo_ActionType.Instruction:
							result = Execute_Instruction(result2.Instruction);
							break;
						case Volvo_ActionType.MeasurementAlways:
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:MeasurementAlways:" + result2.Instruction.InstructionName
							});
							result = Execute_MeasurementAlways(result2.Instruction);
							break;
						case Volvo_ActionType.Bind:
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Bind:{result2.Volvo_OneEngine_Tx_Item.Description}({rxDetail.Value})"
							});
							result = Execute_Bind(result2.Volvo_OneEngine_Tx_Item, rxDetail);
							break;
						case Volvo_ActionType.Respond:
							result = Execute_Respond(result2.Volvo_OneEngine_Tx_Item, rxDetail);
							break;
						case Volvo_ActionType.MeasurementValue:
							result = Execute_MeasurementValue(result2.Volvo_OneEngine_Tx_Item, rxDetail);
							break;
						}
						if (!result.IsSuccess)
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:========== {rxDetail.Description} ========== Error {result.Msg}"
							});
							if (result2.ActionType == Volvo_ActionType.Instruction)
							{
								this.ExecuteInfo?.Invoke(this, new Result
								{
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Instruction failed:{result2.Instruction.InstructionName}({result.Msg})"
								});
								LogAction("[" + result2.Instruction.InstructionName + "]:" + result.Msg);
							}
							if (result.Code != -4)
							{
								this.ExecuteInfo?.Invoke(this, new Result
								{
									Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:Safety Abort"
								});
								Volvo_OneEngine_ProtocolCommunication.ServiceID_DTO.Value = "FE";
								Volvo_OneEngine_ProtocolCommunication.ProcessStatus = "Safety Abort";
								Thread.Sleep(200);
							}
							else
							{
								this.ExecuteInfo?.Invoke(this, new Result
								{
									Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:Machine Fault / Abort Condition"
								});
								Volvo_OneEngine_ProtocolCommunication.ServiceID_DTO.Value = "FF";
								Volvo_OneEngine_ProtocolCommunication.ProcessStatus = "Machine Fault / Abort Condition";
								Thread.Sleep(200);
							}
							Volvo_OneEngine_ProtocolCommunication.Completed = true;
							return result;
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:========== {rxDetail.Description} ========== Error {result.Msg}"
				});
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Volvo_OneEngine_Execute_Task_Exception_SystemError, ex.ToString());
				LogAction(ex.Message);
			}
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:========== {rxDetail.Description} ========== Complete {result.Msg}"
			});
			return result;
		}

		private Result Execute_Instruction(Instruction instruction, DisplayValType displayValType = DisplayValType.Default)
		{
			Result result = Result.SetErr(ErrCode.None, "Init Step");
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:Instruction:" + instruction.InstructionName
			});
			try
			{
				string empty = string.Empty;
				foreach (Command item in ((from m in instruction.Commands
					group m by m.BindChannel into m
					select m.Key).ToList().Count > 1) ? instruction.Commands.Where((Command m) => m.BindChannel == Channel - 998) : instruction.Commands.Where((Command m) => m.BindChannel == 1))
				{
					result = CheckSignal();
					if (!result.IsSuccess)
					{
						return result;
					}
					if (!item.IsSystemMethod())
					{
						Command command = item.DeepClone<Command>();
						if (item.Content.Contains("["))
						{
							Dictionary<string, string> first = Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_RxDetails.ToDictionary((Volvo_OneEngine_ProtocolCommunication_RxDetail m) => m.Description, (Volvo_OneEngine_ProtocolCommunication_RxDetail m) => Convert.ToInt32(m.Value, 16).ToString());
							Dictionary<string, string> dictionary = first.Concat(VariableCache).ToDictionary((KeyValuePair<string, string> m) => m.Key, (KeyValuePair<string, string> m) => m.Value);
							if (!AnalyzeCommand(item, VariableCache, out var cmd))
							{
								this.ExecuteInfo?.Invoke(this, new Result
								{
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Analyze command [{item.CommandName}] error, {item.Content}"
								});
								return Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_Execute_Instruction_Condition_AnalyzeCommandFailed, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Command [{item.CommandName}] error, {item.Content}", item.Content);
							}
							command.Content = cmd;
						}
						if (command.AppendQualifier == AppendQualifier.AND)
						{
							empty += command.Content;
							return new Result
							{
								Code = 1
							};
						}
						command.Content = empty + command.Content;
						empty = string.Empty;
						this.ExecuteInfo?.Invoke(this, new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Transmit({command.Content})"
						});
						result = DeviceManage.Instances.Send(command, TokenSource);
						if (!result.IsSuccess)
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + result.Msg
							});
							return result;
						}
						if (result.HasData)
						{
							this.ExecuteInfo?.Invoke(this, new Result
							{
								Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Receive bytes({((byte[])result.Data).BytesToBytesStr()})"
							});
						}
					}
					else
					{
						result = item.DoMethod_Cus<Result>(this);
					}
					if (!result.IsSuccess)
					{
						return result;
					}
					if (item.Variables.Any())
					{
						foreach (Variable cmdVal in item.Variables)
						{
							Variable disVal = instruction.Variables.FirstOrDefault((Variable m) => m.Key == cmdVal.Key);
							if (disVal != null)
							{
								disVal.OriVal = ((byte[])result.Data).BytesToBytesStr();
								if (!disVal.VarAnalyze())
								{
									return Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_Execute_Instruction_Condition_AnalyzeMethodError, "System warn: function [" + cmdVal.AnalyzeMethod + "] exception");
								}
								OnExecuteInfo(new Result
								{
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Variable: {disVal.Key}, original: {disVal.OriVal}"
								});
								OnExecuteInfo(new Result
								{
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Variables:{disVal.Key}-{disVal.Val}"
								});
								VariableCache.AddOrUpdate(disVal.Key, disVal.Val, (string key, string val) => disVal.Val);
							}
						}
					}
					IEnumerable<Variable> enumerable = instruction.Variables.Where((Variable m) => string.IsNullOrWhiteSpace(m.Key));
					if (!enumerable.Any())
					{
						continue;
					}
					foreach (Variable variable in enumerable)
					{
						string text = variable.DynamicCalc(VariableCache);
						if (!string.IsNullOrEmpty(text))
						{
							variable.Val = text;
							VariableCache.AddOrUpdate(variable.DisplayName, variable.Val, (string key, string val) => variable.Val);
						}
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Volvo_OneEngine_Execute_Instruction_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_Execute_Instruction_Exception_SystemError, ex.Message);
			}
		}

		private bool AnalyzeCommand(Command command, ConcurrentDictionary<string, string> variableCache, out string cmd)
		{
			cmd = string.Empty;
			if (string.IsNullOrWhiteSpace(command.Content))
			{
				return true;
			}
			cmd = ExtensionServicesMethod.AnalyzeExpression_String(command.Content, variableCache);
			if (cmd.Contains("not found") || cmd.Contains("["))
			{
				return false;
			}
			return true;
		}

		private Result Execute_MeasurementAlways(Instruction instruction)
		{
			lock (locker)
			{
				if (!measurementAlwaysList.Any((Instruction m) => m.InstructionName == instruction.InstructionName))
				{
					measurementAlwaysList.Add(instruction);
				}
			}
			MeasurementAlways_BgWork = MeasurementAlways_BgWork ?? new BackgroundWorker
			{
				WorkerSupportsCancellation = true
			};
			if (!MeasurementAlways_BgWork.IsBusy)
			{
				MeasurementAlways_BgWork.DoWork += delegate
				{
					try
					{
						while (CheckSignal().IsSuccess)
						{
							lock (locker)
							{
								foreach (Instruction measurementAlways in measurementAlwaysList)
								{
									if (!CheckSignal().IsSuccess)
									{
										return;
									}
									Execute_Instruction(measurementAlways, DisplayValType.Dynamic);
								}
							}
							Thread.Sleep(50);
						}
					}
					catch
					{
					}
				};
				MeasurementAlways_BgWork.RunWorkerCompleted += delegate
				{
					this.ExecuteInfo?.Invoke(this, new Result
					{
						Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:========== Dynamic data collection completed =========="
					});
				};
				MeasurementAlways_BgWork.RunWorkerAsync();
			}
			return new Result();
		}

		private Result Execute_Bind(Volvo_OneEngine_Tx_Item txItem, Volvo_OneEngine_ProtocolCommunication_RxDetail detail)
		{
			Result result = CheckSignal();
			if (!result.IsSuccess)
			{
				return result;
			}
			Volvo_OneEngine_Tx_Item volvo_OneEngine_Tx_Item = Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_TxDetails.FirstOrDefault((Volvo_OneEngine_Tx_Item m) => m.Description == txItem.Description);
			if (volvo_OneEngine_Tx_Item == null)
			{
				return Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_Execute_Bind_Condition_BindByteNotFound, txItem.Description + " not found.", txItem.Description);
			}
			if (volvo_OneEngine_Tx_Item.StartByte == 0 && Convert.ToUInt16(volvo_OneEngine_Tx_Item.Value, 16) > 9)
			{
				return Result.SetSuccess();
			}
			OnExecuteInfo(new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Bind byte[{volvo_OneEngine_Tx_Item.Description}:{detail.Value}]"
			});
			volvo_OneEngine_Tx_Item.Value = detail.Value;
			this.DisplayVal?.Invoke(this, Result.SetSuccess(new KeyValPairBattery
			{
				StepIndex = volvo_OneEngine_Tx_Item.StartByte,
				StepName = detail.Description,
				Key = volvo_OneEngine_Tx_Item.Description,
				Value = volvo_OneEngine_Tx_Item.Value,
				IsPass = true,
				DisplayValType = DisplayValType.BasicInfo
			}));
			return Result.SetSuccess();
		}

		private Result Execute_Respond(Volvo_OneEngine_Tx_Item txItem, Volvo_OneEngine_ProtocolCommunication_RxDetail rxDetail)
		{
			Result result = CheckSignal();
			if (!result.IsSuccess)
			{
				return result;
			}
			this.DisplayVal?.Invoke(this, Result.SetSuccess(new KeyValPairBattery
			{
				StepName = rxDetail.Description,
				Key = rxDetail.Description,
				Value = rxDetail.Value,
				IsPass = true,
				DisplayValType = DisplayValType.Request
			}));
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Resquest:{rxDetail.Description}:{rxDetail.Value}"
			});
			Volvo_OneEngine_Tx_Item volvo_OneEngine_Tx_Item = Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_TxDetails.FirstOrDefault((Volvo_OneEngine_Tx_Item m) => m.Description == txItem.Description);
			string text = txItem.Value.DynamicCalc(VariableCache);
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text2 = string.Empty;
				try
				{
					text2 = Convert.ToInt32(text).ToString("X2");
				}
				catch
				{
					text2 = text2.PadLeft(txItem.Len * 2, 'F');
				}
				text2 = text2.PadLeft(txItem.Len * 2, '0');
				if (volvo_OneEngine_Tx_Item.FormatType == Volvo_FormatType.Motorola)
				{
					text2 = float.Parse(text).FloatToIntString().PadLeft(volvo_OneEngine_Tx_Item.Len * 2, '0');
				}
				volvo_OneEngine_Tx_Item.Value = text2;
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Respond:{rxDetail.Description}=>{txItem.Description}({text2})"
				});
				if (this.DisplayVal != null)
				{
					this.DisplayVal(this, Result.SetSuccess(new KeyValPairBattery
					{
						StepIndex = volvo_OneEngine_Tx_Item.StartByte,
						StepName = rxDetail.Description,
						Key = volvo_OneEngine_Tx_Item.Description,
						Value = volvo_OneEngine_Tx_Item.Value,
						IsPass = true,
						DisplayValType = DisplayValType.Respond
					}));
				}
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_Execute_Respond_Condition_DynamicCalcFailed, "Analyze expression [" + txItem.Value + "] err", txItem.Value);
		}

		private Result Execute_MeasurementValue(Volvo_OneEngine_Tx_Item txItem, Volvo_OneEngine_ProtocolCommunication_RxDetail rxDetail)
		{
			Result result = CheckSignal();
			if (!result.IsSuccess)
			{
				return result;
			}
			this.DisplayVal?.Invoke(this, Result.SetSuccess(new KeyValPairBattery
			{
				StepName = rxDetail.Description,
				Key = rxDetail.Description,
				Value = rxDetail.Value,
				IsPass = true,
				DisplayValType = DisplayValType.Request
			}));
			this.ExecuteInfo?.Invoke(this, new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Resquest:{rxDetail.Description}:{rxDetail.Value}"
			});
			Volvo_OneEngine_Tx_Item volvo_OneEngine_Tx_Item = Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_TxDetails.FirstOrDefault((Volvo_OneEngine_Tx_Item m) => m.Description == txItem.Description);
			string text = txItem.Value.DynamicCalc(VariableCache);
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text2 = string.Empty;
				try
				{
					text2 = ((int)Math.Round(decimal.Parse(text))).ToString("X2");
				}
				catch
				{
					text2 = text2.PadLeft(txItem.Len * 2, 'F');
				}
				if (text2.Length > volvo_OneEngine_Tx_Item.Len * 2)
				{
					text2 = string.Empty;
					text2 = text2.PadLeft(txItem.Len * 2, 'F');
				}
				text2 = text2.PadLeft(txItem.Len * 2, '0');
				if (volvo_OneEngine_Tx_Item.FormatType == Volvo_FormatType.Motorola)
				{
					text2 = float.Parse(text).FloatToIntString().PadLeft(volvo_OneEngine_Tx_Item.Len * 2, '0');
				}
				volvo_OneEngine_Tx_Item.Value = text2;
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:MeasurementValue:{rxDetail.Description}=>{txItem.Description}({text2})"
				});
				this.DisplayVal?.Invoke(this, Result.SetSuccess(new KeyValPairBattery
				{
					StepIndex = volvo_OneEngine_Tx_Item.StartByte,
					StepName = rxDetail.Description,
					Key = volvo_OneEngine_Tx_Item.Description,
					Value = volvo_OneEngine_Tx_Item.Value,
					IsPass = true,
					DisplayValType = DisplayValType.Default
				}));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_Execute_MeasurementValue_Condition_DynamicCalcFailed, "Analyze expression [" + txItem.Value + "] err", txItem.Value);
		}

		private Result Execute_DisplayOnly(Instruction instruction)
		{
			try
			{
				Result result = Result.SetErr(ErrCode.None, "Init Step");
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:Instruction:" + instruction.InstructionName
				});
				string empty = string.Empty;
				foreach (Command item in ((from m in instruction.Commands
					group m by m.BindChannel into m
					select m.Key).ToList().Count > 1) ? instruction.Commands.Where((Command m) => m.BindChannel == Channel - 998) : instruction.Commands.Where((Command m) => m.BindChannel == 1))
				{
					result = CheckSignal();
					if (!result.IsSuccess)
					{
						return result;
					}
					if (!item.IsSystemMethod())
					{
						Command command = item.DeepClone<Command>();
						if (item.Content.Contains("["))
						{
							Dictionary<string, string> first = Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_RxDetails.ToDictionary((Volvo_OneEngine_ProtocolCommunication_RxDetail m) => m.Description, (Volvo_OneEngine_ProtocolCommunication_RxDetail m) => Convert.ToInt32(m.Value, 16).ToString());
							ConcurrentDictionary<string, string> variableCache = new ConcurrentDictionary<string, string>((from x in first.Concat(VariableCache)
								group x by x.Key).ToDictionary((IGrouping<string, KeyValuePair<string, string>> m) => m.Key, (IGrouping<string, KeyValuePair<string, string>> m) => m.Last().Value));
							if (!AnalyzeCommand(item, variableCache, out var cmd))
							{
								return Result.SetErr(ErrCode.None, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Command [{item.CommandName}] error, {item.Content}");
							}
							command.Content = cmd;
						}
						if (command.AppendQualifier == AppendQualifier.AND)
						{
							empty += command.Content;
							return new Result
							{
								Code = 1
							};
						}
						command.Content = empty + command.Content;
						empty = string.Empty;
						result = DeviceManage.Instances.Send(command, TokenSource);
						OnExecuteInfo(new Result
						{
							Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Command[{command.CommandName}] send: {command.Content}, send result: {result.IsSuccess}"
						});
					}
					else
					{
						result = item.DoMethod_Cus<Result>(this);
					}
					if (!result.IsSuccess)
					{
						return result;
					}
					if (item.Variables.Any())
					{
						foreach (Variable cmdVal in item.Variables)
						{
							Variable disVal = instruction.Variables.FirstOrDefault((Variable m) => m.Key == cmdVal.Key);
							if (disVal != null)
							{
								disVal.OriVal = ((byte[])result.Data).BytesToBytesStr();
								OnExecuteInfo(new Result
								{
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Variable: {disVal.Key}, receive: {disVal.OriVal}"
								});
								if (!disVal.VarAnalyze())
								{
									return Result.SetErr(ErrCode.None, "System warn: function [" + cmdVal.AnalyzeMethod + "] exception");
								}
								OnExecuteInfo(new Result
								{
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Variable: {disVal.Key}, original: {disVal.OriVal}"
								});
								OnExecuteInfo(new Result
								{
									Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:Variable: {disVal.Key}, value: {disVal.Val}"
								});
								VariableCache.AddOrUpdate(disVal.DisplayName, disVal.Val, (string key, string val) => disVal.Val);
								if (disVal.IsDisplay)
								{
									this.DisplayVal?.Invoke(this, Result.SetSuccess(new KeyValPairBattery
									{
										Key = disVal.DisplayName,
										Value = disVal.Val,
										IsPass = true,
										DisplayValType = DisplayValType.DisplayOnly
									}));
								}
							}
						}
					}
					IEnumerable<Variable> enumerable = instruction.Variables.Where((Variable m) => string.IsNullOrWhiteSpace(m.Key));
					if (!enumerable.Any())
					{
						continue;
					}
					foreach (Variable variable in enumerable)
					{
						string text = variable.DynamicCalc(VariableCache);
						if (!string.IsNullOrEmpty(text))
						{
							variable.Val = text;
							VariableCache.AddOrUpdate(variable.DisplayName, variable.Val, (string key, string val) => variable.Val);
							if (variable.IsDisplay)
							{
								this.DisplayVal?.Invoke(this, Result.SetSuccess(new KeyValPairBattery
								{
									Key = variable.DisplayName,
									Value = variable.Val,
									IsPass = true,
									DisplayValType = DisplayValType.DisplayOnly
								}));
							}
						}
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		private Result CheckSignal()
		{
			try
			{
				lock (signalLocker)
				{
					if (AppSettings.EolEmergencyStop)
					{
						Volvo_OneEngine_ProtocolCommunication.ServiceID_DTO.Value = "FF";
						Volvo_OneEngine_ProtocolCommunication.ProcessStatus = "Machine Fault / Abort Condition";
						Thread.Sleep(200);
						Volvo_OneEngine_ProtocolCommunication.Completed = true;
						this.ProExceptionStop?.Invoke(this, Result.SetErr(ErrCode.EmergencyStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Emergency stop", null, -4));
						return Result.SetErr(ErrCode.EmergencyStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Emergency stop", null, -4);
					}
					if (TokenSource.IsCancellationRequested)
					{
						Volvo_OneEngine_ProtocolCommunication.ServiceID_DTO.Value = "FE";
						Volvo_OneEngine_ProtocolCommunication.ProcessStatus = "Safety Abort";
						Thread.Sleep(200);
						Volvo_OneEngine_ProtocolCommunication.Completed = true;
						return Result.SetErr(ErrCode.ManualStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Manual stop", null, -3);
					}
					if (Volvo_OneEngine_ProtocolCommunication.Completed)
					{
						return Result.SetErr(ErrCode.None, "Test complete");
					}
					return Result.SetSuccess();
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Volvo_OneEngine_CheckSignal_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.ProExecuteService_Volvo_OneEngine_CheckSignal_Exception_SystemError, ex.Message);
			}
		}

		private bool DynamicCondition(string expression)
		{
			OnExecuteInfo(new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:DynamicCondition({expression})"
			});
			expression = DynamicCondition_AnalyzeExpression(expression);
			OnExecuteInfo(new Result
			{
				Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]:DynamicCondition({expression})"
			});
			try
			{
				using V8ScriptEngine v8ScriptEngine = new V8ScriptEngine();
				object value = v8ScriptEngine.Evaluate(expression);
				this.ExecuteInfo?.Invoke(this, new Result
				{
					Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: {expression}({(Convert.ToBoolean(value) ? "PASS" : "FAIL")})"
				});
				return Convert.ToBoolean(value);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Volvo_OneEngine_DynamicCondition_Exception_SystemError, ex.ToString());
				return false;
			}
		}

		private string DynamicCondition_AnalyzeExpression(string formula)
		{
			MatchCollection matchCollection = Regex.Matches(formula, "\\[(.*?)\\]");
			foreach (Match item in matchCollection)
			{
				Volvo_OneEngine_ProtocolCommunication_RxDetail volvo_OneEngine_ProtocolCommunication_RxDetail = Volvo_OneEngine_ProtocolCommunication.Volvo_OneEngine_ProtocolCommunication_RxDetails.Where((Volvo_OneEngine_ProtocolCommunication_RxDetail m) => m.Description == item.Groups[1].Value).FirstOrDefault();
				if (volvo_OneEngine_ProtocolCommunication_RxDetail != null)
				{
					formula = formula.Replace("[" + item.Groups[1].Value + "]", "\"" + volvo_OneEngine_ProtocolCommunication_RxDetail.Value + "\"");
				}
			}
			return ExtensionServicesMethod.ExpressionCompose(formula, string.Empty);
		}

		public void ProContinue()
		{
			throw new NotImplementedException();
		}

		public void ProPause()
		{
			throw new NotImplementedException();
		}

		public Result ProStop()
		{
			Volvo_OneEngine_ProtocolCommunication.ServiceID_DTO.Value = "FE";
			Volvo_OneEngine_ProtocolCommunication.ProcessStatus = "Safety Abort";
			Thread.Sleep(200);
			Volvo_OneEngine_ProtocolCommunication.Completed = true;
			TokenSource.Cancel();
			RunState = -1;
			Status = ChanStatusType.ManualStop;
			this.ProExceptionStop?.Invoke(this, Result.SetErr(ErrCode.ManualStop, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Manual stop", null, -3));
			return Result.SetSuccess();
		}

		public void OnExecuteInfo(Result result)
		{
			this.ExecuteInfo?.Invoke(this, result);
		}

		public void OnDisplayVal(Result result)
		{
			this.DisplayVal?.Invoke(this, result);
		}

		public void ConfirmMessagebox()
		{
			throw new NotImplementedException();
		}

		public Result ChargeComplete(int status, int channel)
		{
			throw new NotImplementedException();
		}

		public Result ChargeComplete(int status)
		{
			throw new NotImplementedException();
		}

		public Result ChargeDataReport(IEnumerable<ApiChargeData> datas)
		{
			throw new NotImplementedException();
		}

		public void UpsertVariableCache(SimpleModel variable)
		{
			throw new NotImplementedException();
		}

		public void TaskWait(string taskName)
		{
			throw new NotImplementedException();
		}

		public void TaskWaitAll()
		{
			throw new NotImplementedException();
		}

		public DBC DbcDetail(string id)
		{
			throw new NotImplementedException();
		}
	}
	public class VolvoEngineClient : INotifyPropertyChanged
	{
		public delegate void OnDataReceiveHandler(string msg);

		public delegate void TimeoutHandler(string msg);

		private UdpClient client;

		private IPAddress remoteIPAddress;

		private int remotePort;

		private IPEndPoint remoteEP;

		private int timeout = 30000;

		private Stopwatch timeStamp;

		private bool onMonitor = false;

		private CancellationTokenSource tokenSource;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Tx>k__BackingField;

		private string Tx
		{
			[CompilerGenerated]
			get
			{
				return <Tx>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Tx>k__BackingField, value, StringComparison.Ordinal))
				{
					<Tx>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Tx);
				}
			}
		}

		public event OnDataReceiveHandler OnDataReceive;

		public event TimeoutHandler Timeout;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public VolvoEngineClient(string host, int port, CancellationTokenSource tokenSource)
		{
			remoteIPAddress = IPAddress.Parse(host);
			remotePort = port;
			remoteEP = new IPEndPoint(remoteIPAddress, remotePort);
			this.tokenSource = tokenSource;
		}

		public void Monitor()
		{
			if (onMonitor)
			{
				return;
			}
			timeStamp = Stopwatch.StartNew();
			Thread thread = new Thread((ThreadStart)delegate
			{
				using (client = new UdpClient(9191))
				{
					client.Client.ReceiveTimeout = 1000;
					try
					{
						while (!tokenSource.IsCancellationRequested)
						{
							try
							{
								byte[] source = client.Receive(ref remoteEP);
								string text = string.Join(string.Empty, source.Select((byte x) => x.ToString("X2")));
								if (!string.IsNullOrWhiteSpace(text))
								{
									timeStamp.Restart();
									this.OnDataReceive?.Invoke(text.Trim());
								}
							}
							catch (Exception ex)
							{
								DataTools.SaveDebugModeToDisk(ErrCode.ProExecuteService_Volvo_OneEngine_VolvoEngineClient_Exception_MonitorException, ex.ToString());
							}
							if (timeStamp.ElapsedMilliseconds > timeout)
							{
								try
								{
									this.Timeout?.Invoke("Timeout");
									tokenSource.Cancel();
									client.Close();
								}
								catch
								{
								}
							}
						}
					}
					catch
					{
					}
				}
			});
			thread.Name = "Volvo One Engine Commnuication";
			thread.Start();
			onMonitor = true;
		}

		private void LogException(string msg)
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + "\\OneEngineLog\\" + DateTime.Now.ToString("yyyy-MM-dd");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(text + "\\Exception.txt", $"【{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ffff")}】 {msg}\r\n");
		}

		public void UnMonitorAndClose()
		{
			try
			{
				onMonitor = false;
				client.Close();
			}
			catch
			{
			}
		}

		public bool ProtocolSend(string msg)
		{
			byte[] array = new byte[msg.Length / 2];
			for (int i = 0; i < msg.Length / 2; i++)
			{
				array[i] = (byte)Convert.ToInt32(msg[2 * i].ToString() + msg[2 * i + 1], 16);
			}
			return client.Send(array, array.Length, remoteEP) > 0;
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace SystemServices.ExtProgram.EIS
{
	public class EIS01A_30TestService : INotifyPropertyChanged
	{
		private readonly IDbContext db;

		private CancellationTokenSource Token = new CancellationTokenSource();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ConcurrentQueue<(string, DeviceChannel_BasicInfo)> <StepDataRecordQueue>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private BackgroundWorker <BasicInfoMonitor>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private BackgroundWorker <StepInfoMonitor>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ThreadSafeList<EISCache> <EISCaches>k__BackingField;

		private ConcurrentQueue<(string, DeviceChannel_BasicInfo)> StepDataRecordQueue
		{
			[CompilerGenerated]
			get
			{
				return <StepDataRecordQueue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<StepDataRecordQueue>k__BackingField, value))
				{
					<StepDataRecordQueue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepDataRecordQueue);
				}
			}
		} = new ConcurrentQueue<(string, DeviceChannel_BasicInfo)>();


		private BackgroundWorker BasicInfoMonitor
		{
			[CompilerGenerated]
			get
			{
				return <BasicInfoMonitor>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<BasicInfoMonitor>k__BackingField, value))
				{
					<BasicInfoMonitor>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BasicInfoMonitor);
				}
			}
		} = new BackgroundWorker
		{
			WorkerSupportsCancellation = true
		};


		private BackgroundWorker StepInfoMonitor
		{
			[CompilerGenerated]
			get
			{
				return <StepInfoMonitor>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<StepInfoMonitor>k__BackingField, value))
				{
					<StepInfoMonitor>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepInfoMonitor);
				}
			}
		} = new BackgroundWorker
		{
			WorkerSupportsCancellation = true
		};


		private ThreadSafeList<EISCache> EISCaches
		{
			[CompilerGenerated]
			get
			{
				return <EISCaches>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<EISCaches>k__BackingField, value))
				{
					<EISCaches>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EISCaches);
				}
			}
		} = new ThreadSafeList<EISCache>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public EIS01A_30TestService(IDbContext dbContext)
		{
			db = dbContext;
			Initialization();
		}

		private void Initialization()
		{
			int num = 0;
			foreach (EISDevice item2 in EISDevices())
			{
				EISCache eISCache = new EISCache
				{
					DeviceId = item2.Id,
					Channel = num + 1
				};
				eISCache.TestCompleteReady += TestCompleteReady;
				eISCache.TestCompleted += TestCompleted;
				EISCaches.Add(eISCache);
				num++;
			}
			if (!EISCaches.Any())
			{
				return;
			}
			BasicInfoMonitor.DoWork += delegate
			{
				while (!Token.IsCancellationRequested && !BasicInfoMonitor.CancellationPending)
				{
					try
					{
						foreach (BasicInfo item in QueryBasicInfo())
						{
							if (Token.IsCancellationRequested || BasicInfoMonitor.CancellationPending)
							{
								break;
							}
							int i;
							for (i = 0; i < item.Channels.Count; i++)
							{
								if (Token.IsCancellationRequested)
								{
									break;
								}
								if (BasicInfoMonitor.CancellationPending)
								{
									break;
								}
								EISCache eISCache3 = EISCaches.FirstOrDefault((EISCache x) => x.DeviceId == item.Id && x.Channel == i + 1);
								if (eISCache3 != null)
								{
									eISCache3.BasicInfo = item.Channels[i];
									if (eISCache3.InTesting)
									{
										StepDataRecordQueue.Enqueue((eISCache3.DeviceId, eISCache3.BasicInfo));
									}
								}
							}
						}
						Thread.Sleep(1000);
					}
					catch (Exception)
					{
					}
				}
			};
			if (!BasicInfoMonitor.IsBusy)
			{
				BasicInfoMonitor.RunWorkerAsync();
			}
			StepInfoMonitor.DoWork += delegate
			{
				while (!Token.IsCancellationRequested && !StepInfoMonitor.CancellationPending)
				{
					try
					{
						if (!StepDataRecordQueue.TryDequeue(out var data))
						{
							goto IL_0084;
						}
						if (Token.IsCancellationRequested || StepInfoMonitor.CancellationPending)
						{
							break;
						}
						EISCache eISCache2 = EISCaches.FirstOrDefault((EISCache x) => x.DeviceId == data.Item1 && x.Channel == data.Item2.Channel);
						if (eISCache2 != null)
						{
							eISCache2.StepDatas = QueryStepDatas(data.Item2);
							goto IL_0084;
						}
						goto end_IL_0007;
						IL_0084:
						Thread.Sleep(500);
						end_IL_0007:;
					}
					catch (Exception)
					{
					}
				}
			};
			if (!StepInfoMonitor.IsBusy)
			{
				StepInfoMonitor.RunWorkerAsync();
			}
		}

		private List<EisStepData> TestCompleteReady(DeviceChannel_BasicInfo info)
		{
			return QueryStepDatas(info);
		}

		private void TestCompleted(EISCache cache)
		{
			try
			{
				EisTaskIndex eisTaskIndex = EIS01A_30Methods.Instance.QueryTaskIndex(cache.TaskId);
				db.Insert_SingleAsync(new EISHisData
				{
					ProjectName = eisTaskIndex.ProjectName,
					Index_FK = cache.TaskId,
					Barcode = eisTaskIndex.BatteryCode,
					TestChannel = cache.Channel,
					StartTime = eisTaskIndex.StartTime,
					StationName = AppSettings.StationName,
					TotalTime = eisTaskIndex.EndTime - eisTaskIndex.StartTime,
					Tester = AppSettings.OnlineUser,
					ReportType = ReportType.EIS,
					HistoryDatas = cache.StepDatas,
					Result = eisTaskIndex?.Result
				});
			}
			catch
			{
			}
		}

		private List<BasicInfo> QueryBasicInfo()
		{
			try
			{
				ApiResult<EisResponseBasic<List<BasicInfo>>> apiResult = EIS01A_30Methods.Instance.RunDetail(EISCaches.Select((EISCache x) => x.DeviceId).ToList());
				if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data == null || !apiResult.Data.Success || apiResult.Data.Data == null)
				{
					return new List<BasicInfo>();
				}
				return apiResult.Data.Data;
			}
			catch
			{
				return new List<BasicInfo>();
			}
		}

		private List<EisStepData> QueryStepDatas(DeviceChannel_BasicInfo basicInfo)
		{
			try
			{
				if (basicInfo.CurrentStepIndex == -1)
				{
					return null;
				}
				ApiResult<EisResponseBasic<StepRecordRespond>> apiResult = EIS01A_30Methods.Instance.StepRecord(new StepRecordRequest(basicInfo.TaskId)
				{
					StepSequenceNumber = basicInfo.CurrentStepIndex + 1
				});
				if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data?.Data == null || !apiResult.Data.Data.Records.Any())
				{
					return null;
				}
				StepRecord stepRecord = apiResult.Data.Data.Records[basicInfo.CurrentStepIndex];
				ApiResult<EisResponseBasic<StepDataRespond>> apiResult2 = EIS01A_30Methods.Instance.StepDataRecord(new StepDataRecordRequest(basicInfo.TaskId)
				{
					StepSequenceNumber = stepRecord.StepSequenceNumber
				});
				if (apiResult2.Data?.Data == null || apiResult2.Data.Data?.Data == null)
				{
					return null;
				}
				return apiResult2.Data.Data.Data;
			}
			catch
			{
				return null;
			}
		}

		public Result InitService()
		{
			try
			{
				BasicInfoMonitor?.CancelAsync();
				StepInfoMonitor?.CancelAsync();
				EISCaches?.Clear();
				StepDataRecordQueue?.Clear();
				Initialization();
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public Result InitTest(BeginTestModel begin)
		{
			if (string.IsNullOrWhiteSpace(begin.DeviceId))
			{
				return Result.SetErr(ErrCode.None, "DeviceId is null");
			}
			EISCache eISCache = EISCaches.FirstOrDefault((EISCache x) => x.DeviceId == begin.DeviceId && x.Channel == begin.Channel);
			if (eISCache == null)
			{
				DeviceChannel_BasicInfo deviceChannel_BasicInfo = QueryBasicInfo().FirstOrDefault((BasicInfo x) => x.Id == begin.DeviceId)?.Channels.FirstOrDefault((DeviceChannel_BasicInfo x) => x.Channel == begin.Channel);
				if (deviceChannel_BasicInfo == null)
				{
					return Result.SetErr(ErrCode.None, "Device is null");
				}
				EISCache eISCache2 = new EISCache
				{
					DeviceId = begin.DeviceId,
					Channel = begin.Channel,
					State = deviceChannel_BasicInfo.State,
					BasicInfo = deviceChannel_BasicInfo
				};
				eISCache2.TestCompleteReady += TestCompleteReady;
				eISCache2.TestCompleted += TestCompleted;
				EISCaches.Add(eISCache2);
			}
			if (EISCaches.First((EISCache x) => x.DeviceId == begin.DeviceId && x.Channel == begin.Channel).InTesting)
			{
				return Result.SetErr(ErrCode.None, "Devices is running and cannot be initialized.");
			}
			return BatchBindProject(begin);
		}

		private Result BatchBindProject(BeginTestModel begin)
		{
			ApiResult<EisResponseBasic<PageRespond<ProjectDetail>>> apiResult = EIS01A_30Methods.Instance.QueryProjects(new PageRequest
			{
				Name = begin.SchemeId
			});
			if (apiResult.Data?.Data == null || apiResult.Data.Data?.Content == null || !apiResult.Data.Data.Content.Any())
			{
				return Result.SetErr(ErrCode.None, "Projects not found");
			}
			ProjectDetail projectDetail = apiResult.Data.Data.Content.FirstOrDefault((ProjectDetail x) => x.Name == begin.SchemeId);
			if (projectDetail == null)
			{
				return Result.SetErr(ErrCode.None, "Project " + begin.SchemeId + " not found");
			}
			ApiResult<EisResponseBasic<BasicInfo>> apiResult2 = EIS01A_30Methods.Instance.BatchBindProject(new BindProjectRequest
			{
				Devices = new List<BindProjectDevice>
				{
					new BindProjectDevice
					{
						Id = begin.DeviceId,
						Pairs = new List<Pair>
						{
							new Pair
							{
								Channel = begin.Channel,
								ProjectId = projectDetail.Id
							}
						}
					}
				}
			});
			if (apiResult2.StatusCode != HttpStatusCode.OK || apiResult2.Data == null || !apiResult2.Data.Success)
			{
				return Result.SetErr(ErrCode.None, "Project " + begin.SchemeId + " bind err " + apiResult2.Data?.ErrorMsg);
			}
			return Result.SetSuccess();
		}

		public Result BeginTest(BeginTestModel begin)
		{
			if (string.IsNullOrWhiteSpace(begin.DeviceId))
			{
				return Result.SetErr(ErrCode.None, "DeviceId is null");
			}
			ApiResult<EisResponseBasic<StartTestRespond>> apiResult = EIS01A_30Methods.Instance.StartTest(new StartTestRequest
			{
				BatteryCodeAutoGeneration = string.IsNullOrWhiteSpace(begin.Barcode),
				Devices = new List<RequestStartTestDevice>
				{
					new RequestStartTestDevice
					{
						Id = begin.DeviceId,
						Channels = new List<int> { begin.Channel },
						BatteryCodes = (string.IsNullOrWhiteSpace(begin.Barcode) ? new List<string>() : new List<string> { begin.Barcode })
					}
				}
			});
			if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data == null || !apiResult.Data.Success || apiResult.Data.Data == null)
			{
				return Result.SetErr(ErrCode.None, "Failed to start the test. " + apiResult.Data?.ErrorMsg);
			}
			RespondStartTestChannel respondStartTestChannel = apiResult.Data.Data.Devices.FirstOrDefault((RespondStartTestDevice x) => x.Id == begin.DeviceId)?.Channels.FirstOrDefault((RespondStartTestChannel x) => x.Channel == begin.Channel);
			EISCache eISCache = EISCaches.FirstOrDefault((EISCache x) => x.DeviceId == begin.DeviceId && x.Channel == begin.Channel);
			if (eISCache != null)
			{
				eISCache.Barcode = respondStartTestChannel.BatteryCode;
				eISCache.TaskId = respondStartTestChannel.TaskId;
			}
			return Result.SetSuccess(respondStartTestChannel);
		}

		public Result ProStop(BeginTestModel begin)
		{
			ApiResult<EisResponseBasic<BasicInfo>> apiResult = EIS01A_30Methods.Instance.StopTest(new StartTestRequest
			{
				Devices = new List<RequestStartTestDevice>
				{
					new RequestStartTestDevice
					{
						Id = begin.DeviceId,
						Channels = new List<int> { begin.Channel }
					}
				}
			});
			if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data == null || !apiResult.Data.Success)
			{
				return Result.SetErr(ErrCode.None, apiResult.Data?.ErrorMsg);
			}
			return Result.SetSuccess();
		}

		public List<EISDevice> EISDevices()
		{
			ApiResult<EisResponseBasic<List<EisDeviceInfoRespond>>> apiResult = EIS01A_30Methods.Instance.EisDevices();
			List<EISDevice> list = new List<EISDevice>();
			if (apiResult.Data?.Data != null && apiResult.Data.Data.Any())
			{
				int num = 0;
				foreach (EisDeviceInfoRespond datum in apiResult.Data.Data)
				{
					list.Add(new EISDevice
					{
						Id = datum.Id,
						Name = datum.nickname,
						ChannelCount = datum.Channels.Count
					});
				}
			}
			return list;
		}

		public List<ProjectDetail> Projects()
		{
			ApiResult<EisResponseBasic<PageRespond<ProjectDetail>>> apiResult = EIS01A_30Methods.Instance.QueryProjects(new PageRequest());
			if (apiResult.Data?.Data == null || apiResult.Data.Data?.Content == null || !apiResult.Data.Data.Content.Any())
			{
				return new List<ProjectDetail>();
			}
			return apiResult.Data.Data.Content;
		}

		public DataQuery<EisHisIndex> EisHisSearch(DataQuery<EisHisIndex> condition)
		{
			if (condition.PageInfo.PageNo <= 0)
			{
				condition.PageInfo.PageNo = 1;
			}
			Expression<Func<EISHisData, bool>> expression = (EISHisData m) => true;
			if (!string.IsNullOrWhiteSpace(condition.Barcode))
			{
				expression = expression.And((EISHisData x) => x.Barcode == condition.Barcode);
			}
			if (condition.StartTime.HasValue)
			{
				expression = expression.And((EISHisData x) => x.CreateTime >= condition.StartTime.Value);
			}
			if (condition.EndTime.HasValue)
			{
				expression = expression.And((EISHisData x) => x.CreateTime <= condition.EndTime.Value);
			}
			condition.Data = db.Query_PagePartition(expression, condition.PageInfo, (EISHisData x) => new EisHisIndex
			{
				Id = ((object)x._id).ToString(),
				Barcode = x.Barcode,
				ProjectName = x.ProjectName,
				Result = x.Result,
				StartTime = x.StartTime,
				TotalTime = x.TotalTime
			}).Convert();
			return condition;
		}

		public EISHisData EISHisDataDetail(string id)
		{
			return db.Query_SingleExpression((EISHisData x) => ((object)x._id).ToString() == id);
		}

		public EISHisData EISDataDetail(string id)
		{
			return db.Query_SingleExpression((EISHisData x) => x.Index_FK == id);
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EISCache : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TaskId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Channel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <State>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <InTesting>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DeviceChannel_BasicInfo <BasicInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<EisStepData> <StepDatas>k__BackingField;

		public string Barcode
		{
			[CompilerGenerated]
			get
			{
				return <Barcode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Barcode>k__BackingField, value, StringComparison.Ordinal))
				{
					<Barcode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Barcode);
				}
			}
		}

		public string TaskId
		{
			[CompilerGenerated]
			get
			{
				return <TaskId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TaskId>k__BackingField, value, StringComparison.Ordinal))
				{
					<TaskId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TaskId);
				}
			}
		}

		public DateTime StartTime
		{
			[CompilerGenerated]
			get
			{
				return <StartTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<StartTime>k__BackingField, value))
				{
					<StartTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTime);
				}
			}
		}

		public string DeviceId
		{
			[CompilerGenerated]
			get
			{
				return <DeviceId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DeviceId>k__BackingField, value, StringComparison.Ordinal))
				{
					<DeviceId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceId);
				}
			}
		}

		public int Channel
		{
			[CompilerGenerated]
			get
			{
				return <Channel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Channel>k__BackingField != value)
				{
					<Channel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channel);
				}
			}
		}

		public string State
		{
			[CompilerGenerated]
			get
			{
				return <State>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<State>k__BackingField, value, StringComparison.Ordinal))
				{
					<State>k__BackingField = value;
					OnStateChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.State);
				}
			}
		}

		public bool InTesting
		{
			[CompilerGenerated]
			get
			{
				return <InTesting>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<InTesting>k__BackingField != value)
				{
					<InTesting>k__BackingField = value;
					OnInTestingChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.InTesting);
				}
			}
		}

		public DeviceChannel_BasicInfo BasicInfo
		{
			[CompilerGenerated]
			get
			{
				return <BasicInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<BasicInfo>k__BackingField, value))
				{
					<BasicInfo>k__BackingField = value;
					OnBasicInfoChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BasicInfo);
				}
			}
		}

		public List<EisStepData> StepDatas
		{
			[CompilerGenerated]
			get
			{
				return <StepDatas>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<StepDatas>k__BackingField, value))
				{
					<StepDatas>k__BackingField = value;
					OnStepDatasChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepDatas);
				}
			}
		} = new List<EisStepData>();


		public event Func<DeviceChannel_BasicInfo, List<EisStepData>> TestCompleteReady;

		public event Action<EISCache> TestCompleted;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnStateChanged()
		{
			if (!(State == "FAULT"))
			{
			}
		}

		private void OnInTestingChanged()
		{
			if (InTesting)
			{
				TaskId = BasicInfo.TaskId;
				StartTime = DateTime.Now;
				StepDatas.Clear();
			}
			else if (this.TestCompleteReady != null)
			{
				StepDatas = this.TestCompleteReady(BasicInfo);
				this.TestCompleted?.Invoke(this);
			}
			TransmitToView(new SocketMessage
			{
				MappingId = DeviceId,
				BindChannel = Channel,
				MessageType = (InTesting ? MessageType.EISTESTBEGIN : MessageType.EISTESTCOMPLETED),
				Msg = string.Empty
			});
		}

		private void OnBasicInfoChanged()
		{
			if (BasicInfo != null)
			{
				InTesting = BasicInfo.State == "WORKING";
				TransmitToView(new SocketMessage
				{
					MappingId = DeviceId,
					BindChannel = Channel,
					MessageType = MessageType.EISBASICINFO,
					Msg = JsonConvert.SerializeObject(DisplayBasicInfo.DataConvert(BasicInfo))
				});
			}
		}

		private void OnStepDatasChanged()
		{
			if (StepDatas != null)
			{
				TransmitToView(new SocketMessage
				{
					MappingId = DeviceId,
					BindChannel = Channel,
					MessageType = MessageType.EISDISPLAY,
					Msg = JsonConvert.SerializeObject(StepDatas)
				});
			}
		}

		private void TransmitToView(SocketMessage message)
		{
			WebSocketClientCollection.Client("EIS").MessageSend(message);
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace SystemServices
{
	[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
	[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
	[DebuggerNonUserCode]
	internal static class <>PropertyChangedEventArgs
	{
		internal static readonly PropertyChangedEventArgs Barcode = new PropertyChangedEventArgs("Barcode");

		internal static readonly PropertyChangedEventArgs BasicInfo = new PropertyChangedEventArgs("BasicInfo");

		internal static readonly PropertyChangedEventArgs BasicInfoMonitor = new PropertyChangedEventArgs("BasicInfoMonitor");

		internal static readonly PropertyChangedEventArgs CanCacheIds = new PropertyChangedEventArgs("CanCacheIds");

		internal static readonly PropertyChangedEventArgs Channel = new PropertyChangedEventArgs("Channel");

		internal static readonly PropertyChangedEventArgs ChargeStatus = new PropertyChangedEventArgs("ChargeStatus");

		internal static readonly PropertyChangedEventArgs CommandCache = new PropertyChangedEventArgs("CommandCache");

		internal static readonly PropertyChangedEventArgs ControlResult = new PropertyChangedEventArgs("ControlResult");

		internal static readonly PropertyChangedEventArgs CurrentInstruction = new PropertyChangedEventArgs("CurrentInstruction");

		internal static readonly PropertyChangedEventArgs CurrentStep = new PropertyChangedEventArgs("CurrentStep");

		internal static readonly PropertyChangedEventArgs CurrentStepIndex = new PropertyChangedEventArgs("CurrentStepIndex");

		internal static readonly PropertyChangedEventArgs CusCutConditions = new PropertyChangedEventArgs("CusCutConditions");

		internal static readonly PropertyChangedEventArgs DBCMatch = new PropertyChangedEventArgs("DBCMatch");

		internal static readonly PropertyChangedEventArgs DeviceId = new PropertyChangedEventArgs("DeviceId");

		internal static readonly PropertyChangedEventArgs DeviceInfo = new PropertyChangedEventArgs("DeviceInfo");

		internal static readonly PropertyChangedEventArgs EISCaches = new PropertyChangedEventArgs("EISCaches");

		internal static readonly PropertyChangedEventArgs EolDataReport = new PropertyChangedEventArgs("EolDataReport");

		internal static readonly PropertyChangedEventArgs GlobalCondition = new PropertyChangedEventArgs("GlobalCondition");

		internal static readonly PropertyChangedEventArgs Index_FK = new PropertyChangedEventArgs("Index_FK");

		internal static readonly PropertyChangedEventArgs InTesting = new PropertyChangedEventArgs("InTesting");

		internal static readonly PropertyChangedEventArgs IsMessageboxShow = new PropertyChangedEventArgs("IsMessageboxShow");

		internal static readonly PropertyChangedEventArgs IsOnline = new PropertyChangedEventArgs("IsOnline");

		internal static readonly PropertyChangedEventArgs MappingId = new PropertyChangedEventArgs("MappingId");

		internal static readonly PropertyChangedEventArgs MappingName = new PropertyChangedEventArgs("MappingName");

		internal static readonly PropertyChangedEventArgs StartTime = new PropertyChangedEventArgs("StartTime");

		internal static readonly PropertyChangedEventArgs State = new PropertyChangedEventArgs("State");

		internal static readonly PropertyChangedEventArgs Status = new PropertyChangedEventArgs("Status");

		internal static readonly PropertyChangedEventArgs StepDataRecordQueue = new PropertyChangedEventArgs("StepDataRecordQueue");

		internal static readonly PropertyChangedEventArgs StepDatas = new PropertyChangedEventArgs("StepDatas");

		internal static readonly PropertyChangedEventArgs StepInfo = new PropertyChangedEventArgs("StepInfo");

		internal static readonly PropertyChangedEventArgs StepInfoMonitor = new PropertyChangedEventArgs("StepInfoMonitor");

		internal static readonly PropertyChangedEventArgs StepTasks = new PropertyChangedEventArgs("StepTasks");

		internal static readonly PropertyChangedEventArgs SxScheme = new PropertyChangedEventArgs("SxScheme");

		internal static readonly PropertyChangedEventArgs TaskExecuteSteps = new PropertyChangedEventArgs("TaskExecuteSteps");

		internal static readonly PropertyChangedEventArgs TaskId = new PropertyChangedEventArgs("TaskId");

		internal static readonly PropertyChangedEventArgs TestScheme = new PropertyChangedEventArgs("TestScheme");

		internal static readonly PropertyChangedEventArgs tmpTaskName = new PropertyChangedEventArgs("tmpTaskName");

		internal static readonly PropertyChangedEventArgs TokenSource = new PropertyChangedEventArgs("TokenSource");

		internal static readonly PropertyChangedEventArgs TotalTime = new PropertyChangedEventArgs("TotalTime");

		internal static readonly PropertyChangedEventArgs Tx = new PropertyChangedEventArgs("Tx");

		internal static readonly PropertyChangedEventArgs VariableCache = new PropertyChangedEventArgs("VariableCache");
	}
}
internal class SystemServices_ProcessedByFody
{
	internal const string FodyVersion = "6.6.4.0";

	internal const string PropertyChanged = "4.1.0.0";
}
