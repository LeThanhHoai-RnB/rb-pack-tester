using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.WebSockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Serialization;
using Entity.ArrayExtensions;
using Entity.Charge.SX.SxChargeSchemeModel;
using Entity.Charge.SX.TypeEnum;
using Entity.ExtProgram.EIS;
using Entity.Models;
using Entity.Models.AttributeEntity;
using Entity.Models.Comparison;
using Entity.Models.RequestModels;
using Entity.Models.TempModels;
using Entity.Models.ToolClass;
using Entity.Models.WorkStation;
using Entity.Table;
using Entity.Table.CustomTable.Volvo;
using Entity.TableExt;
using Entity.TableExt.ComparisonTableExt;
using Entity.ViewModel;
using JsonDiffPatchDotNet;
using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis;
using Microsoft.VisualBasic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using ObjectsComparer;
using SqlSugar;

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
namespace Entity
{
	public static class ConstValue
	{
		public static Dictionary<int, string> SxMainCutParaType = new Dictionary<int, string>
		{
			{ 1, "时间" },
			{ 2, "电压" },
			{ 3, "电流" },
			{ 4, "容量" },
			{ 5, "能量" },
			{ 10, "电压负增量" },
			{ 49, "充电累计容量" },
			{ 50, "放电累计容量" },
			{ 51, "充电累计能量" },
			{ 52, "放电累计能量" },
			{ 54, "单次循环容量" },
			{ 55, "单次循环充电容量" },
			{ 56, "单次循环放电容量" },
			{ 57, "单次循环能量" },
			{ 58, "单次循环充电能量" },
			{ 59, "单次循环放电能量" },
			{ 60, "总容量" },
			{ 11, "总时间" },
			{ 65539, "单体电压最大值" },
			{ 65542, "单体电压最小值" },
			{ 65545, "单体电压差" },
			{ 65547, "单体温度最大值" },
			{ 65550, "单体温度最小值" },
			{ 65553, "单体温度差" },
			{ 65555, "单体总压" },
			{ 131072, "累计充电容量清零" },
			{ 131073, "累计放电容量清零" },
			{ 131074, "累计充电能量清零" },
			{ 131075, "累计放电能量清零" },
			{ 65, "充电容量" },
			{ 66, "放电容量" },
			{ 67, "充电能量" },
			{ 68, "放电能量" }
		};

		public static List<IPS_BTC1B_FrequencyItem> IPS_BTC1B_FrequencyTable = new List<IPS_BTC1B_FrequencyItem>
		{
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 0
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 1
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 2
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 3
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 4
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 5
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 6
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 7
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 8
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 9
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 10
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 11
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 12
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 13
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 14
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 15
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 16
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 17
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 18
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 19
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 20
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 21
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 22
			},
			new IPS_BTC1B_FrequencyItem
			{
				FrequencyIndex = 23
			}
		};

		public static List<string> AppendQualifier { get; } = new List<string> { "LF", "CR", "CR_LF", "CRC", "CRC16LH", "CRC16HL", "CHECKSUM", "CHECKSUM256", "SUMCRC" };


		public static string ChargeSeries { get; set; } = string.Empty;


		public static Dictionary<int, ObservableCollection<SxChargeStepParameter>> SxStepParameterComparison { get; } = new Dictionary<int, ObservableCollection<SxChargeStepParameter>>
		{
			{
				1,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Current",
						ParaType = 1,
						StepName = "恒流充电",
						StepValue = 1,
						Unit = "A"
					}
				}
			},
			{
				2,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Voltage",
						ParaType = 1,
						StepName = "恒压充电",
						StepValue = 2,
						Unit = "V"
					}
				}
			},
			{
				3,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Power",
						ParaType = 1,
						StepName = "恒功率充电",
						StepValue = 3,
						Unit = "W"
					}
				}
			},
			{
				4,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Voltage",
						ParaType = 1,
						StepName = "恒流恒压充电",
						StepValue = 4,
						Unit = "V"
					},
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Current",
						ParaType = 2,
						StepName = "恒流恒压充电",
						StepValue = 4,
						Unit = "A"
					}
				}
			},
			{
				5,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Current",
						ParaType = 1,
						StepName = "恒流放电",
						StepValue = 5,
						Unit = "A"
					}
				}
			},
			{
				6,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Voltage",
						ParaType = 1,
						StepName = "恒压放电",
						StepValue = 6,
						Unit = "V"
					}
				}
			},
			{
				7,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Power",
						ParaType = 1,
						StepName = "恒功率放电",
						StepValue = 7,
						Unit = "W"
					}
				}
			},
			{
				8,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Voltage",
						ParaType = 1,
						StepName = "恒压恒流放电",
						StepValue = 8,
						Unit = "V"
					},
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Current",
						ParaType = 2,
						StepName = "恒压恒流放电",
						StepValue = 8,
						Unit = "A"
					}
				}
			},
			{
				10,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_Pulse",
						ParaType = 1,
						StepName = "脉冲",
						StepValue = 10
					},
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_ParamValue",
						ParaType = 2,
						StepName = "脉冲",
						StepValue = 10
					},
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_TimeSeries",
						ParaType = 3,
						StepName = "脉冲",
						StepValue = 10
					}
				}
			},
			{
				12,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_StartingStep",
						ParaType = 1,
						StepName = "循环",
						StepValue = 12
					},
					new SxChargeStepParameter
					{
						ParaName = "Scheme_LoopConditions_LoopLimit",
						ParaType = 2,
						StepName = "循环",
						StepValue = 12
					}
				}
			},
			{
				14,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "ChargeParam_CurveSlope",
						ParaType = 1,
						StepName = "斜坡",
						StepValue = 14
					},
					new SxChargeStepParameter
					{
						ParaName = "起始值",
						ParaType = 2,
						StepName = "斜坡",
						StepValue = 14
					},
					new SxChargeStepParameter
					{
						ParaName = "结束值",
						ParaType = 3,
						StepName = "斜坡",
						StepValue = 14
					},
					new SxChargeStepParameter
					{
						ParaName = "时间值",
						ParaType = 4,
						StepName = "斜坡",
						StepValue = 14
					}
				}
			},
			{
				17,
				new ObservableCollection<SxChargeStepParameter>
				{
					new SxChargeStepParameter
					{
						ParaName = "SxCharge_CurrentValue1",
						ParaType = 1,
						StepName = "直流内阻测试",
						StepValue = 17
					},
					new SxChargeStepParameter
					{
						ParaName = "SxCharge_Duration1",
						ParaType = 2,
						StepName = "直流内阻测试",
						StepValue = 17
					},
					new SxChargeStepParameter
					{
						ParaName = "SxCharge_AcquisitionTime1",
						ParaType = 3,
						StepName = "直流内阻测试",
						StepValue = 17
					},
					new SxChargeStepParameter
					{
						ParaName = "SxCharge_CurrentValue2",
						ParaType = 4,
						StepName = "直流内阻测试",
						StepValue = 17
					},
					new SxChargeStepParameter
					{
						ParaName = "SxCharge_Duration2",
						ParaType = 5,
						StepName = "直流内阻测试",
						StepValue = 17
					},
					new SxChargeStepParameter
					{
						ParaName = "SxCharge_AcquisitionTime2",
						ParaType = 6,
						StepName = "直流内阻测试",
						StepValue = 17
					}
				}
			}
		};


		public static Dictionary<int, string> SxFault_AC { get; } = new Dictionary<int, string>
		{
			{ 0, "VinOver" },
			{ 1, "VinUnder" },
			{ 2, "FreqAbnorm" },
			{ 3, "IinAbnorm" },
			{ 4, "VinAntit" },
			{ 5, "VbusOver" },
			{ 6, "15VAuxPowerFault" },
			{ 7, "EPO" },
			{ 8, "FanFault" },
			{ 9, "24VAuxPowerFault" },
			{ 10, "BusRlyOpen" },
			{ 11, "BusRlyShort" },
			{ 12, "IBusOver" },
			{ 13, "IGBTOvTemp" },
			{ 14, "AcSoftFail" },
			{ 15, "InitSettingFail" },
			{ 16, "InCommFail" },
			{ 17, "EepromFail" },
			{ 18, "DcSoftFail" },
			{ 19, "GridGndFault" },
			{ 20, "AcOveLoad" },
			{ 21, "AcFuseFault" },
			{ 22, "VbusUnder" },
			{ 23, "FaultRrcordWrFail" },
			{ 24, "LockFail" },
			{ 25, "IDFail" },
			{ 26, "MasterFail" },
			{ 63, "CommFail" }
		};


		public static Dictionary<int, string> SxFault_DC { get; } = new Dictionary<int, string>
		{
			{ 0, "BusOvVoltAlarm" },
			{ 1, "BusLowVoltAlarm" },
			{ 2, "BatRelayOpenFault" },
			{ 3, "BattOvVoltAlarm" },
			{ 4, "BattLowVoltAlarm" },
			{ 5, "BattOvCurrAlarm" },
			{ 6, "BattLostAlarm" },
			{ 7, "IGBTTempOver" },
			{ 8, "BusSoftFail" },
			{ 9, "ModParaCommFail" },
			{ 10, "NeigdcdcFaultFlag" },
			{ 11, "PowerFault" },
			{ 12, "FanFault" },
			{ 13, "BusRelayShortFault" },
			{ 14, "BusRelayOpenFault" },
			{ 15, "BatRelayShortFault" },
			{ 16, "CommFail" },
			{ 17, "StartFail" },
			{ 18, "InitSettingFail" },
			{ 19, "EPO" },
			{ 20, "ModleConfigErr" },
			{ 21, "BusCurrentUpRange" },
			{ 22, "BattCurrentLineInv" },
			{ 23, "BattCurrentLineOpen" },
			{ 24, "PhaseCurrentUnbalance" },
			{ 25, "UserDefWorkModeFail" },
			{ 26, "BattVoltageLineInv" },
			{ 27, "InputOvVoltAlarm" },
			{ 28, "InputLowVoltAlarm" },
			{ 29, "ChError" },
			{ 30, "IDFault" },
			{ 32, "TranTempOver" },
			{ 33, "CellOvVoltAlarm" },
			{ 34, "CellLowVoltAlarm" },
			{ 35, "ProtectTempOver" },
			{ 36, "ProtectLowTemp" },
			{ 37, "VoltageCircuitLineBreak" },
			{ 38, "ProgramNotBurn" },
			{ 39, "TrendOfBatteryVoltageAlarm" },
			{ 40, "NegativeCurrentAlarm" },
			{ 51, "StepStartTimeout" },
			{ 52, "StringAlarm" },
			{ 53, "TotalCapacityAlarm" },
			{ 54, "EmergencyStopVoltageProtect" },
			{ 55, "DisconnectDryNode" },
			{ 56, "EPOAlarm" },
			{ 60, "SystemPowerFail" },
			{ 61, "MediumMachineCacheFull" },
			{ 62, "InspectionDisconnectionprotect" },
			{ 63, "CommFail" }
		};

	}
	public static class CusExtensions
	{
		public static Expression<T> LambdaCompose<T>(this Expression<T> first, Expression<T> second, Func<Expression, Expression, Expression> merge)
		{
			Dictionary<ParameterExpression, ParameterExpression> map = first.Parameters.Select((ParameterExpression f, int i) => new
			{
				f = f,
				s = second.Parameters[i]
			}).ToDictionary(p => p.s, p => p.f);
			Expression arg = ParameterRebinder.ReplaceParameters(map, second.Body);
			return Expression.Lambda<T>(merge(first.Body, arg), first.Parameters);
		}

		public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> first, Expression<Func<T, bool>> second)
		{
			return first.LambdaCompose(second, Expression.And);
		}

		public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> first, Expression<Func<T, bool>> second)
		{
			return first.LambdaCompose(second, Expression.Or);
		}

		public static List<string> ToStringList(this Enum @enum)
		{
			return Enum.GetValues(@enum.GetType()).Cast<Enum>().ToList()
				.ConvertAll((Enum m) => m.ToString());
		}

		public static IEnumerable<T> ToEnumList<T>(this Type @enum)
		{
			return Enum.GetValues(@enum).Cast<T>();
		}

		public static ObservableCollection<T> Convert<T>(this List<T> list)
		{
			return new ObservableCollection<T>(list);
		}

		public static List<T> Convert<T>(this ObservableCollection<T> collection)
		{
			return new List<T>(collection);
		}

		public static void AddRange<T>(this ObservableCollection<T> collection, IList<T> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (T item in list)
			{
				collection.Add(item);
			}
		}

		public static T[] MergeArray<T>(this T[] arrayA, T[] arrayB)
		{
			T[] array = new T[arrayA.Length + arrayA.Length];
			Array.Copy(arrayA, 0, array, 0, arrayA.Length);
			Array.Copy(arrayB, 0, array, arrayB.Length, arrayB.Length);
			return array;
		}

		public static List<List<T>> SplitListHighPerformance<T>(this List<T> source, int chunkSize = 8)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (chunkSize <= 0)
			{
				throw new ArgumentException("块大小必须大于0", "chunkSize");
			}
			List<List<T>> list = new List<List<T>>();
			int num = (int)Math.Ceiling((double)source.Count / (double)chunkSize);
			for (int i = 0; i < num; i++)
			{
				int num2 = i * chunkSize;
				int count = Math.Min(chunkSize, source.Count - num2);
				list.Add(new List<T>(source.GetRange(num2, count)));
			}
			return list;
		}

		public static string TimeConvert(this long time)
		{
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(time);
			long value = (long)timeSpan.TotalHours;
			return $"{value:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}

		public static string TimeConvert(this double time)
		{
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(time);
			long value = (long)timeSpan.TotalHours;
			return $"{value:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}

		public static string TimeConvertMilliseconds(this double time)
		{
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(time);
			long value = (long)timeSpan.TotalHours;
			return $"{value:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}:{timeSpan.Milliseconds:D3}";
		}

		public static string TimeConvertMilliseconds(this long time)
		{
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(time);
			long value = (long)timeSpan.TotalHours;
			return $"{value:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}:{timeSpan.Milliseconds:D3}";
		}

		public static double? TryCalculateMedian<T>(this List<T> numbers) where T : IComparable<T>
		{
			if (numbers == null || numbers.Count == 0)
			{
				return null;
			}
			try
			{
				List<T> list = numbers.OrderBy((T x) => x).ToList();
				int count = list.Count;
				if (count % 2 == 1)
				{
					return System.Convert.ToDouble(list[count / 2]);
				}
				double num = System.Convert.ToDouble(list[count / 2 - 1]);
				double num2 = System.Convert.ToDouble(list[count / 2]);
				return (num + num2) / 2.0;
			}
			catch
			{
				return null;
			}
		}

		public static List<ChargeCycleDataReport> CycleLayer(this List<ChargeStepDetailDataReport> list, string host = "", string chanName = "", string barcode = "")
		{
			try
			{
				return (from x in list
					where x.IsData
					group x by x.CycleNum into x
					select new ChargeCycleDataReport
					{
						CycleNum = x.Key,
						HostName = host,
						ChanName = chanName,
						Barcode = barcode,
						ChargeCapacity = (x.LastOrDefault()?.ChargeCapacity).GetValueOrDefault(0.0),
						DisChargeCapacity = (x.LastOrDefault()?.DischargeCapacity).GetValueOrDefault(0.0),
						ChargeEnergy = (x.LastOrDefault()?.ChargeEnergy).GetValueOrDefault(0.0),
						DisChargeEnergy = (x.LastOrDefault()?.DischargeEnergy).GetValueOrDefault(0.0),
						ChargeMeanVoltage = (from m in x
							where m.IsCharge
							select m into n
							select n.Voltage).ToList().TryCalculateMedian().GetValueOrDefault(0.0),
						DischargeMeanVoltage = (from m in x
							where m.IsDischarge
							select m into n
							select n.Voltage).ToList().TryCalculateMedian().GetValueOrDefault(0.0),
						ChargeTime = (from m in x
							where m.IsCharge
							select m into n
							group n by n.StepExecuteIndex into y
							select (y.LastOrDefault()?.StepTime).GetValueOrDefault(0.0)).Sum(),
						DischargeTime = (from m in x
							where m.IsDischarge
							select m into n
							group n by n.StepExecuteIndex into y
							select (y.LastOrDefault()?.StepTime).GetValueOrDefault(0.0)).Sum()
					}).ToList();
			}
			catch
			{
				return new List<ChargeCycleDataReport>();
			}
		}

		public static List<ChargeStepDataReport> StepLayer(this List<ChargeStepDetailDataReport> list, int? cycleNum = null, string host = "", string chanName = "", string barcode = "")
		{
			Expression<Func<ChargeStepDetailDataReport, bool>> expression = (ChargeStepDetailDataReport x) => x.IsData;
			if (cycleNum.HasValue)
			{
				expression = expression.And((ChargeStepDetailDataReport x) => x.CycleNum == ((int?)cycleNum).Value);
			}
			try
			{
				return (from x in list.Where(expression.Compile())
					group x by x.StepExecuteIndex into x
					select new ChargeStepDataReport
					{
						Index = (x.LastOrDefault()?.StepExecuteIndex).GetValueOrDefault(-1),
						HostName = host,
						ChanName = chanName,
						Barcode = barcode,
						CycleNum = cycleNum.GetValueOrDefault(-1),
						StepIndex = (x.LastOrDefault()?.StepIndex).GetValueOrDefault(-1),
						StepName = (x.LastOrDefault()?.StepName).GetValueOrDefault(ChargeStepType.Finish),
						StepTime = (long)(x.LastOrDefault()?.StepTime).GetValueOrDefault(0.0),
						BegingTime = (x.FirstOrDefault()?.DateTime).GetValueOrDefault(DateTime.MinValue),
						EndTime = (x.LastOrDefault()?.DateTime).GetValueOrDefault(DateTime.MinValue),
						AverageVoltage = x.Sum((ChargeStepDetailDataReport x) => x.Voltage) / (double)x.Count(),
						MeanVoltage = x.Select((ChargeStepDetailDataReport m) => m.Voltage).ToList().TryCalculateMedian()
							.GetValueOrDefault(0.0),
						BeginCurrent = (x.FirstOrDefault()?.Current).GetValueOrDefault(0.0),
						EndCurrent = (x.LastOrDefault()?.Current).GetValueOrDefault(0.0),
						BeginTemperature = 0.0,
						EndTemperature = 0.0,
						BeginVoltage = (x.FirstOrDefault()?.Voltage).GetValueOrDefault(0.0),
						EndVoltage = (x.LastOrDefault()?.Voltage).GetValueOrDefault(0.0),
						Capacity = (new List<ChargeStepType>
						{
							ChargeStepType.CC,
							ChargeStepType.CV,
							ChargeStepType.CP,
							ChargeStepType.CC_CV
						}.Contains((x.LastOrDefault()?.StepName).GetValueOrDefault(ChargeStepType.Finish)) ? (x.LastOrDefault()?.StepCapacity).GetValueOrDefault(0.0) : (new List<ChargeStepType>
						{
							ChargeStepType.CC_D,
							ChargeStepType.CV_D,
							ChargeStepType.CP_D,
							ChargeStepType.CC_CV_D
						}.Contains((x.LastOrDefault()?.StepName).GetValueOrDefault(ChargeStepType.Finish)) ? (x.LastOrDefault()?.StepCapacity).GetValueOrDefault(0.0) : 0.0)),
						Energy = (new List<ChargeStepType>
						{
							ChargeStepType.CC,
							ChargeStepType.CV,
							ChargeStepType.CP,
							ChargeStepType.CC_CV
						}.Contains((x.LastOrDefault()?.StepName).GetValueOrDefault(ChargeStepType.Finish)) ? (x.LastOrDefault()?.StepEnergy).GetValueOrDefault(0.0) : (new List<ChargeStepType>
						{
							ChargeStepType.CC_D,
							ChargeStepType.CV_D,
							ChargeStepType.CP_D,
							ChargeStepType.CC_CV_D
						}.Contains((x.LastOrDefault()?.StepName).GetValueOrDefault(ChargeStepType.Finish)) ? (x.LastOrDefault()?.StepEnergy).GetValueOrDefault(0.0) : 0.0))
					}).ToList();
			}
			catch
			{
				return new List<ChargeStepDataReport>();
			}
		}

		public static List<ChargeStepDetailDataReport> DataLayer(this List<ChargeStepDetailDataReport> list, int? cycleNum = null, int? stepExecuteIndex = null)
		{
			Expression<Func<ChargeStepDetailDataReport, bool>> expression = (ChargeStepDetailDataReport x) => x.IsData;
			if (cycleNum.HasValue)
			{
				expression = expression.And((ChargeStepDetailDataReport x) => x.CycleNum == ((int?)cycleNum).Value);
			}
			if (stepExecuteIndex.HasValue)
			{
				expression = expression.And((ChargeStepDetailDataReport x) => x.StepExecuteIndex == ((int?)stepExecuteIndex).Value);
			}
			try
			{
				return list.Where(expression.Compile()).ToList();
			}
			catch
			{
				return new List<ChargeStepDetailDataReport>();
			}
		}

		public static List<string> LogLayer(this List<ChargeStepDetailDataReport> list)
		{
			return (from x in list
				where !x.IsData
				select x.ExecuteLog).ToList();
		}

		public static string ByteToHexString(this byte buf)
		{
			return buf.ToString("X2");
		}

		public static string ByteToHexString(this byte[] buff)
		{
			if (buff == null || !buff.Any())
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < buff.Length; i++)
			{
				stringBuilder.Append($"{buff[i]:X2} ");
			}
			return stringBuilder.ToString().TrimEnd();
		}

		public static string ByteToHexStringWithoutSpace(this byte[] buff)
		{
			if (buff == null || !buff.Any())
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < buff.Length; i++)
			{
				stringBuilder.Append($"{buff[i]:X2}");
			}
			return stringBuilder.ToString();
		}

		public static string ByteToString_ASCII(this byte[] buff)
		{
			if (buff == null || !buff.Any())
			{
				return string.Empty;
			}
			return Encoding.ASCII.GetString(buff, 0, buff.Length);
		}

		public static dynamic HexStringToByte(this string hexString)
		{
			string[] array = hexString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 1 && array[0].Length > 2)
			{
				string[] array2 = new string[hexString.Length / 2];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = hexString.Substring(i * 2, 2);
				}
				array = array2;
			}
			byte[] array3 = new byte[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array3[j] = System.Convert.ToByte(array[j], 16);
			}
			if (array3.Length == 1)
			{
				return array3[0];
			}
			return array3;
		}

		public static string HexStringToUint(this string hexString)
		{
			return uint.Parse(hexString, NumberStyles.HexNumber).ToString();
		}

		public static string HexStringToShort(this string hexString)
		{
			try
			{
				uint num = uint.Parse(hexString, NumberStyles.HexNumber);
				return ((short)num).ToString();
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				return string.Empty;
			}
		}

		public static string HexStringToUint_Motorola(this string hexString)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int num = hexString.Length / 2 - 1; num == 0; num--)
			{
				stringBuilder.Append(hexString.Substring(num * 2, 2));
			}
			return stringBuilder.ToString().HexStringToUint();
		}

		public static byte[] StringToBytes_ASCII(this string str)
		{
			return Encoding.ASCII.GetBytes(str, 0, str.Length);
		}

		public static short ReversalHighLowByte(this short val)
		{
			byte[] bytes = BitConverter.GetBytes(val);
			byte[] array = new byte[bytes.Length];
			array[0] = bytes[1];
			array[1] = bytes[0];
			return BitConverter.ToInt16(array, 0);
		}

		private static string toHexString(int data, int length)
		{
			string text = "";
			if (data > 0)
			{
				text = System.Convert.ToString(data, 16).ToUpper();
			}
			if (text.Length < length)
			{
				StringBuilder stringBuilder = new StringBuilder(0);
				stringBuilder.Length = 0;
				stringBuilder.Append(text);
				while (stringBuilder.Length < length)
				{
					stringBuilder.Insert(0, "0");
				}
				text = stringBuilder.ToString();
			}
			return text;
		}

		public static string FloatToIntString(this float data)
		{
			byte[] bytes = BitConverter.GetBytes(data);
			StringBuilder stringBuilder = new StringBuilder(0);
			for (int i = 0; i < bytes.Length; i++)
			{
				stringBuilder.Insert(0, toHexString(bytes[i] & 0xFF, 2));
			}
			return stringBuilder.ToString();
		}

		public static decimal StringToFloat(this string data)
		{
			if (data.Length < 8 || data.Length > 8)
			{
				return 0m;
			}
			byte[] array = new byte[4];
			for (int i = 0; i < 4; i++)
			{
				array[i] = System.Convert.ToByte(data.Substring((3 - i) * 2, 2), 16);
			}
			return (decimal)BitConverter.ToSingle(array, 0);
		}

		public static float ByteToFloat(this byte[] bResponse)
		{
			if (bResponse.Length < 4 || bResponse.Length > 4)
			{
				return 0f;
			}
			return BitConverter.ToSingle(new byte[4]
			{
				bResponse[1],
				bResponse[0],
				bResponse[3],
				bResponse[2]
			}, 0);
		}

		public static string InsertFormat(this string input, int interval, string value = " ")
		{
			for (int i = interval; i < input.Length; i += interval + 1)
			{
				input = input.Insert(i, value);
			}
			return input;
		}

		public static string BytesToBytesStr(this byte[] bytes)
		{
			try
			{
				string text = string.Empty;
				foreach (byte b in bytes)
				{
					text = text + b + " ";
				}
				return text.TrimEnd();
			}
			catch
			{
				return null;
			}
		}

		public static byte[] BytesStrToBytes(this string str)
		{
			try
			{
				string[] array = str.Split(' ');
				byte[] array2 = new byte[array.Length];
				for (int i = 0; i < array.LongLength; i++)
				{
					array2[i] = System.Convert.ToByte(array[i]);
				}
				return array2;
			}
			catch
			{
				return null;
			}
		}

		public static string SplicingAttributeValues(this object obj)
		{
			PropertyInfo[] properties = obj.GetType().GetProperties();
			string text = string.Empty;
			PropertyInfo[] array = properties;
			foreach (PropertyInfo propertyInfo in array)
			{
				text = text + System.Convert.ToString(propertyInfo.GetValue(obj, null)) + ",";
			}
			return text.TrimEnd(',');
		}

		public static void SaveCanLogAsc(this IEnumerable<FrameView> frames, string path)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format(new CultureInfo("en-us"), "date {0:dddd} {0:M} {0:HH:mm:ss} {0:tt} {0:yyyy}", DateTime.Now));
			stringBuilder.AppendLine("base hex timestamps absolute");
			stringBuilder.AppendLine("// version 7.0.0");
			Dictionary<int, int> dictionary = new Dictionary<int, int>
			{
				{ 8, 8 },
				{ 9, 12 },
				{ 10, 16 },
				{ 11, 20 },
				{ 12, 24 },
				{ 13, 32 },
				{ 14, 48 },
				{ 15, 64 }
			};
			FrameView frameView = new FrameView();
			List<FrameView> list = (from m in frames
				orderby m.TimeStampCals.Length, m.TimeStampCals
				select m).ToList();
			while (list.Count > 0)
			{
				frameView = list[0];
				if (frameView.IsCanFD)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(19, 6, stringBuilder2);
					handler.AppendFormatted(frameView.TimeStampCals);
					handler.AppendLiteral(" CANFD 1 ");
					handler.AppendFormatted(frameView.FrameId.ToString("X"));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(frameView.Dir);
					handler.AppendLiteral(" 1 0 d ");
					handler.AppendFormatted(dictionary[frameView.Dlc]);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(frameView.Dlc);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(string.Join(' ', frameView.FrameData.Select((byte m) => m.ToString("X2"))));
					stringBuilder3.AppendLine(ref handler);
				}
				else
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 5, stringBuilder2);
					handler.AppendFormatted(frameView.TimeStampCals);
					handler.AppendLiteral(" 1 ");
					handler.AppendFormatted(frameView.FrameId.ToString("X"));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(frameView.Dir);
					handler.AppendLiteral(" d ");
					handler.AppendFormatted(frameView.Dlc);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(string.Join(' ', frameView.FrameData.Select((byte m) => m.ToString("X2"))));
					stringBuilder4.AppendLine(ref handler);
				}
				list.RemoveAt(0);
			}
			stringBuilder.AppendLine("End Triggerblock");
			File.WriteAllText(path, stringBuilder.ToString());
		}

		public static void SaveCanLogCache(this IEnumerable<FrameCache> frames, string path)
		{
			string directoryName = Path.GetDirectoryName(path);
			if (Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(path, JsonConvert.SerializeObject(frames));
		}

		public static void SaveCanLogAsc(this IEnumerable<FrameCache> frames, string path)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format(new CultureInfo("en-us"), "date {0:dddd} {0:M} {0:HH:mm:ss} {0:tt} {0:yyyy}", DateTime.Now));
			stringBuilder.AppendLine("base hex timestamps absolute");
			stringBuilder.AppendLine("// version 7.0.0");
			Dictionary<int, int> dictionary = new Dictionary<int, int>
			{
				{ 8, 8 },
				{ 9, 12 },
				{ 10, 16 },
				{ 11, 20 },
				{ 12, 24 },
				{ 13, 32 },
				{ 14, 48 },
				{ 15, 64 }
			};
			FrameView frameView = new FrameView();
			List<FrameCache> list = (from m in frames
				orderby m.TimeStampCals.Length, m.TimeStampCals
				select m).ToList();
			while (list.Count > 0)
			{
				frameView = list[0].FrameView;
				if (frameView.IsCanFD)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(19, 6, stringBuilder2);
					handler.AppendFormatted(frameView.TimeStampCals);
					handler.AppendLiteral(" CANFD 1 ");
					handler.AppendFormatted(frameView.FrameId.ToString("X"));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(frameView.Dir);
					handler.AppendLiteral(" 1 0 d ");
					handler.AppendFormatted(dictionary[frameView.Dlc]);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(frameView.Dlc);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(string.Join(' ', frameView.FrameData.Select((byte m) => m.ToString("X2"))));
					stringBuilder3.AppendLine(ref handler);
				}
				else
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 5, stringBuilder2);
					handler.AppendFormatted(frameView.TimeStampCals);
					handler.AppendLiteral(" 1 ");
					handler.AppendFormatted(frameView.FrameId.ToString("X"));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(frameView.Dir);
					handler.AppendLiteral(" d ");
					handler.AppendFormatted(frameView.Dlc);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(string.Join(' ', frameView.FrameData.Select((byte m) => m.ToString("X2"))));
					stringBuilder4.AppendLine(ref handler);
				}
				list.RemoveAt(0);
			}
			stringBuilder.AppendLine("End Triggerblock");
			string directoryName = Path.GetDirectoryName(path);
			if (Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(path, stringBuilder.ToString());
		}

		public static Result Convert<T>(this ErrInfo<T> errInfo, string msg = "", object data = null, int code = -1)
		{
			int code2 = (errInfo.HasErr ? (-1) : 0);
			if (code != -1)
			{
				code2 = code;
			}
			return new Result
			{
				Code = code2,
				Data = ((data == null) ? ((object)errInfo.Value) : data),
				ErrCode = errInfo.ErrCode,
				Msg = (string.IsNullOrWhiteSpace(msg) ? errInfo.Msg : msg)
			};
		}
	}
	public class ParameterRebinder : ExpressionVisitor
	{
		private readonly Dictionary<ParameterExpression, ParameterExpression> map;

		public ParameterRebinder(Dictionary<ParameterExpression, ParameterExpression> map)
		{
			this.map = map ?? new Dictionary<ParameterExpression, ParameterExpression>();
		}

		public static Expression ReplaceParameters(Dictionary<ParameterExpression, ParameterExpression> map, Expression exp)
		{
			return new ParameterRebinder(map).Visit(exp);
		}

		protected override Expression VisitParameter(ParameterExpression p)
		{
			if (map.TryGetValue(p, out var value))
			{
				p = value;
			}
			return base.VisitParameter(p);
		}
	}
	public static class ObjectExtensions
	{
		private static readonly MethodInfo CloneMethod = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);

		public static bool IsPrimitive(this Type type)
		{
			if (type == typeof(string))
			{
				return true;
			}
			return type.IsValueType & type.IsPrimitive;
		}

		public static object DeepClone(this object originalObject)
		{
			return InternalCopy(originalObject, new Dictionary<object, object>(new ReferenceEqualityComparer()));
		}

		public static T DeepClone<T>(this object originalObject)
		{
			return (T)InternalCopy(originalObject, new Dictionary<object, object>(new ReferenceEqualityComparer()));
		}

		private static object InternalCopy(object originalObject, IDictionary<object, object> visited)
		{
			if (originalObject == null)
			{
				return null;
			}
			Type type = originalObject.GetType();
			if (type.IsPrimitive())
			{
				return originalObject;
			}
			if (visited.ContainsKey(originalObject))
			{
				return visited[originalObject];
			}
			if (typeof(Delegate).IsAssignableFrom(type))
			{
				return null;
			}
			object obj = CloneMethod.Invoke(originalObject, null);
			if (type.IsArray)
			{
				Type elementType = type.GetElementType();
				if (!elementType.IsPrimitive())
				{
					Array clonedArray = (Array)obj;
					clonedArray.ForEach(delegate(Array array, int[] indices)
					{
						array.SetValue(InternalCopy(clonedArray.GetValue(indices), visited), indices);
					});
				}
			}
			visited.Add(originalObject, obj);
			CopyFields(originalObject, visited, obj, type);
			RecursiveCopyBaseTypePrivateFields(originalObject, visited, obj, type);
			return obj;
		}

		private static void RecursiveCopyBaseTypePrivateFields(object originalObject, IDictionary<object, object> visited, object cloneObject, Type typeToReflect)
		{
			if (typeToReflect.BaseType != null)
			{
				RecursiveCopyBaseTypePrivateFields(originalObject, visited, cloneObject, typeToReflect.BaseType);
				CopyFields(originalObject, visited, cloneObject, typeToReflect.BaseType, BindingFlags.Instance | BindingFlags.NonPublic, (FieldInfo info) => info.IsPrivate);
			}
		}

		private static void CopyFields(object originalObject, IDictionary<object, object> visited, object cloneObject, Type typeToReflect, BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy, Func<FieldInfo, bool> filter = null)
		{
			FieldInfo[] fields = typeToReflect.GetFields(bindingFlags);
			foreach (FieldInfo fieldInfo in fields)
			{
				if ((filter == null || filter(fieldInfo)) && !fieldInfo.FieldType.IsPrimitive())
				{
					object value = fieldInfo.GetValue(originalObject);
					object value2 = InternalCopy(value, visited);
					fieldInfo.SetValue(cloneObject, value2);
				}
			}
		}

		public static T DeepCopy<T>(this T model)
		{
			return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(model, new JsonSerializerSettings
			{
				ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
				TypeNameHandling = TypeNameHandling.Auto
			}));
		}

		public static ObservableCollection<Instruction> ConvertInstructionToQuickSelection(this ObservableCollection<Instruction> instructions)
		{
			ObservableCollection<Instruction> observableCollection = new ObservableCollection<Instruction>();
			foreach (Instruction instruction in instructions)
			{
				instruction.Variables = new ObservableCollection<Variable>(instruction.Commands.Where((Command m) => m.BindChannel == 1).SelectMany((Command m) => m.Variables)).DeepClone<ObservableCollection<Variable>>();
				observableCollection.Add(instruction);
			}
			return observableCollection;
		}

		public static Hashtable GetModelDescription(this object model)
		{
			Hashtable hashtable = new Hashtable();
			if (model != null)
			{
				PropertyInfo[] properties = model.GetType().GetProperties();
				foreach (PropertyInfo propertyInfo in properties)
				{
					string value = "";
					object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(Entity.Models.DescriptionAttribute), inherit: true);
					if (customAttributes.Length != 0)
					{
						if (customAttributes[0] is Entity.Models.DescriptionAttribute descriptionAttribute)
						{
							value = descriptionAttribute.Description;
						}
					}
					else
					{
						value = propertyInfo.Name;
					}
					hashtable.Add(propertyInfo.Name, value);
				}
			}
			return hashtable;
		}

		public static Hashtable ModelProToHashtable(this object info)
		{
			Hashtable hashtable = new Hashtable();
			if (info != null)
			{
				PropertyInfo[] properties = info.GetType().GetProperties();
				foreach (PropertyInfo propertyInfo in properties)
				{
					if (propertyInfo.GetIndexParameters().Length == 0)
					{
						string value = "";
						object value2 = propertyInfo.GetValue(info, null);
						if (value2 != null)
						{
							value = Text.ToStr(value2);
						}
						hashtable.Add(propertyInfo.Name, value);
					}
				}
			}
			return hashtable;
		}
	}
	public static class LoggerAsyncExtensions
	{
		public static Dictionary<string, string> CreateParamsLogData(this object model)
		{
			Hashtable modelDescription = model.GetModelDescription();
			Hashtable hashtable = model.ModelProToHashtable();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (object key in modelDescription.Keys)
			{
				dictionary.Add(Text.ToStr(modelDescription[key]), Text.ToStr(hashtable[key]));
			}
			return dictionary;
		}

		public static ArrayList CreateOperationLogData(string modelName, object oriModel, object curModel)
		{
			ArrayList arrayList = new ArrayList();
			Hashtable hashtable = oriModel.ModelProToHashtable();
			Hashtable hashtable2 = curModel.ModelProToHashtable();
			string text = "";
			string text2 = "";
			if (hashtable.Keys.Count > 0 && hashtable2.Keys.Count > 0)
			{
				Hashtable modelDescription = curModel.GetModelDescription();
				foreach (object key in hashtable.Keys)
				{
					string text3 = Text.ToStr(hashtable2[key]);
					if (!Text.CheckStrEqual(hashtable[key].ToString(), text3))
					{
						bool flag = true;
						if (!string.IsNullOrEmpty(text) && Text.CheckInChar(text, "," + key?.ToString() + ","))
						{
							flag = false;
						}
						if (flag && !string.IsNullOrEmpty(text2) && !Text.CheckInChar(text2, "," + key?.ToString() + ","))
						{
							flag = false;
						}
						if (flag)
						{
							Hashtable hashtable3 = new Hashtable();
							hashtable3["ModelName"] = modelName;
							hashtable3["FieldName"] = key.ToString();
							hashtable3["Description"] = modelDescription[key].ToString();
							hashtable3["OriginalValue"] = hashtable[key].ToString();
							hashtable3["CurrentValue"] = text3;
							arrayList.Add(hashtable3);
						}
					}
				}
			}
			else if (hashtable.Keys.Count > 0)
			{
				Hashtable modelDescription2 = oriModel.GetModelDescription();
				foreach (object key2 in hashtable.Keys)
				{
					bool flag2 = true;
					if (!string.IsNullOrEmpty(text) && Text.CheckInChar(text, "," + key2?.ToString() + ","))
					{
						flag2 = false;
					}
					if (flag2 && !string.IsNullOrEmpty(text2) && !Text.CheckInChar(text2, "," + key2?.ToString() + ","))
					{
						flag2 = false;
					}
					if (flag2)
					{
						Hashtable hashtable4 = new Hashtable();
						hashtable4["ModelName"] = modelName;
						hashtable4["FieldName"] = key2.ToString();
						hashtable4["FieldDescription"] = modelDescription2[key2].ToString();
						hashtable4["OriginalValue"] = hashtable[key2].ToString();
						hashtable4["CurrentValue"] = "";
						arrayList.Add(hashtable4);
					}
				}
			}
			else if (hashtable2.Keys.Count > 0)
			{
				Hashtable modelDescription3 = curModel.GetModelDescription();
				foreach (object key3 in hashtable2.Keys)
				{
					bool flag3 = true;
					if (!string.IsNullOrEmpty(text) && Text.CheckInChar(text, "," + key3?.ToString() + ","))
					{
						flag3 = false;
					}
					if (flag3 && !string.IsNullOrEmpty(text2) && !Text.CheckInChar(text2, "," + key3?.ToString() + ","))
					{
						flag3 = false;
					}
					if (flag3)
					{
						Hashtable hashtable5 = new Hashtable();
						hashtable5["ModelName"] = modelName;
						hashtable5["FieldName"] = key3.ToString();
						hashtable5["FieldDescription"] = modelDescription3[key3].ToString();
						hashtable5["OriginalValue"] = "";
						hashtable5["CurrentValue"] = hashtable2[key3].ToString();
						arrayList.Add(hashtable5);
					}
				}
			}
			return arrayList;
		}

		public static string ParamsLogData(this object model)
		{
			return JsonConvert.SerializeObject(model);
		}
	}
	public class ReferenceEqualityComparer : EqualityComparer<object>
	{
		public override bool Equals(object x, object y)
		{
			return x == y;
		}

		public override int GetHashCode(object obj)
		{
			return obj?.GetHashCode() ?? 0;
		}
	}
	public static class ApiExt
	{
	}
	public class DataTools
	{
		private static object logLocker = new object();

		public static string MD5Parce(string password)
		{
			string text = string.Empty;
			MD5 mD = MD5.Create();
			byte[] array = mD.ComputeHash(Encoding.ASCII.GetBytes(password));
			for (int i = 0; i < array.Length; i++)
			{
				text += array[i].ToString("x2");
			}
			return text;
		}

		public static void ModelProCopy(object objFrom, object objTo, string excludeNames = null)
		{
			if (objFrom == null || objTo == null)
			{
				return;
			}
			if (string.IsNullOrWhiteSpace(excludeNames))
			{
				PropertyInfo[] properties = objTo.GetType().GetProperties();
				foreach (PropertyInfo info2 in properties)
				{
					if (info2.CanWrite && objFrom.GetType().GetProperties().Count((PropertyInfo p) => p.Name == info2.Name) > 0)
					{
						PropertyInfo propertyInfo = objFrom.GetType().GetProperties().First((PropertyInfo p) => p.Name == info2.Name);
						if (info2.PropertyType.ToString() == propertyInfo.PropertyType.ToString())
						{
							object value = propertyInfo.GetValue(objFrom, null);
							info2.SetValue(objTo, value, null);
						}
					}
				}
				return;
			}
			string searchString = "," + excludeNames + ",";
			PropertyInfo[] properties2 = objTo.GetType().GetProperties();
			foreach (PropertyInfo info in properties2)
			{
				if (info.CanWrite && objFrom.GetType().GetProperties().Count((PropertyInfo p) => p.Name == info.Name) > 0 && !Text.CheckInChar(searchString, "," + info.Name + ","))
				{
					PropertyInfo propertyInfo2 = objFrom.GetType().GetProperties().First((PropertyInfo p) => p.Name == info.Name);
					if (info.PropertyType.ToString() == propertyInfo2.PropertyType.ToString())
					{
						object value2 = propertyInfo2.GetValue(objFrom, null);
						info.SetValue(objTo, value2, null);
					}
				}
			}
		}

		public static T DeepCopy<T>(T model)
		{
			object obj;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				xmlSerializer.Serialize(memoryStream, model);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				obj = xmlSerializer.Deserialize(memoryStream);
				memoryStream.Close();
			}
			return (T)obj;
		}

		public static void SaveDebugLog(string content)
		{
			lock (logLocker)
			{
				if (!content.Contains("启动信号") && !content.Contains("心跳"))
				{
					File.AppendAllText(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\Debug.log", $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}] {content}\r\n");
				}
			}
		}

		public static void SetDefaultCulture(CultureInfo culture)
		{
			Type typeFromHandle = typeof(CultureInfo);
			try
			{
				typeFromHandle.InvokeMember("s_userDefaultCulture", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField, null, culture, new object[1] { culture });
				typeFromHandle.InvokeMember("s_userDefaultUICulture", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField, null, culture, new object[1] { culture });
			}
			catch
			{
			}
			try
			{
				typeFromHandle.InvokeMember("m_userDefaultCulture", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField, null, culture, new object[1] { culture });
				typeFromHandle.InvokeMember("m_userDefaultUICulture", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField, null, culture, new object[1] { culture });
			}
			catch
			{
			}
		}

		public static string CalcAnalyze(Variable variable, List<Variable> variables)
		{
			try
			{
				List<char> list = new List<char>
				{
					'+', '-', '*', '/', '%', '(', ')', '[', ']', '{',
					'}', ','
				};
				string text = variable.Formula;
				string[] array = text.Split(list.ToArray());
				string[] array2 = array;
				foreach (string input in array2)
				{
					string tmpKey = Regex.Match(input, "\\'(.*)\\'", RegexOptions.Singleline).Groups[1].Value;
					string text2 = variables.Where((Variable m) => m.Key == tmpKey).FirstOrDefault()?.Val;
					if (!string.IsNullOrWhiteSpace(text2))
					{
						text = text.Replace("'" + tmpKey + "'", text2);
					}
				}
				try
				{
					Convert.ToString(new DataTable().Compute(text, ""));
				}
				catch
				{
					return text;
				}
			}
			catch
			{
			}
			return null;
		}

		public static byte[] HexStringToByteArray(string hexStr)
		{
			hexStr = hexStr.Replace(" ", "");
			if (hexStr.Length % 2 == 1)
			{
				hexStr = hexStr.Insert(hexStr.Length - 1, "0");
			}
			byte[] array = new byte[hexStr.Length / 2];
			for (int i = 0; i < hexStr.Length; i += 2)
			{
				array[i / 2] = Convert.ToByte(hexStr.Substring(i, 2), 16);
			}
			return array;
		}

		public static string ShortToHexStrFormat(short num, int leng)
		{
			string text = Convert.ToString(num, 16);
			if (text.Length < leng)
			{
				text = text.PadLeft(leng, '0');
			}
			return text;
		}

		public static ComparerResult ComPare<T>(T t, T s)
		{
			ComparerResult comparerResult = new ComparerResult();
			ObjectsComparer.Comparer<T> comparer = new ObjectsComparer.Comparer<T>();
			if (!(comparerResult.IsEqual = comparer.Compare(t, s, out var differences)))
			{
				string msg = string.Join(Environment.NewLine, differences);
				comparerResult.Msg = msg;
			}
			return comparerResult;
		}

		public static void SaveDebugModeToDisk(ErrCode errCode, string ctx, bool service = true)
		{
			if (!GlobalParameter.InDebug)
			{
				return;
			}
			try
			{
				service = !AppDomain.CurrentDomain.FriendlyName.Contains("SystemPlatform");
				string text = $"C:\\Users\\{Environment.UserName}\\Documents\\SystemPlatform\\SoftwareDebug\\{(service ? "Service" : "Client")}\\{DateTime.Now.ToString("yyyy")}\\{DateTime.Now.ToString("MM")}";
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				text = text + "\\" + DateTime.Now.ToString("dd") + ".log";
				File.AppendAllText(text, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}] {errCode.OutputErrCode()}\r\n{ctx}\r\n");
			}
			catch
			{
			}
		}

		public static void SaveDebugModeToDiskUnconditional(ErrCode errCode, string ctx, bool service = true)
		{
			try
			{
				string text = $"C:\\Users\\{Environment.UserName}\\Documents\\SystemPlatform\\SoftwareDebug\\{(service ? "Service" : "UI")}\\{DateTime.Now.ToString("yyyy")}\\{DateTime.Now.ToString("MM")}";
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				text = text + "\\" + DateTime.Now.ToString("dd") + ".log";
				File.AppendAllText(text, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}] {errCode.OutputErrCode()}\r\n{ctx}\r\n");
			}
			catch
			{
			}
		}
	}
	public class Text
	{
		public static string ToStr(object str)
		{
			if (str == null)
			{
				return "";
			}
			if (str is DateTime)
			{
				if (Date.FormatDatetime(str, "HH:mm:ss") == "00:00:00")
				{
					return Date.FormatDatetime(str, "yyyy-MM-dd");
				}
				return Date.FormatDatetime(str, "yyyy-MM-dd HH:mm:ss");
			}
			if (str is byte[])
			{
				return Convert.ToBase64String((byte[])str);
			}
			if (str is decimal)
			{
				string text = str.ToString();
				return text.Contains(".") ? text.TrimEnd(new char[1] { '0' }).TrimEnd(new char[1] { '.' }) : text;
			}
			return str.ToString();
		}

		public static bool CheckInChar(string searchString, string searchChar)
		{
			if (string.IsNullOrEmpty(searchString))
			{
				return false;
			}
			return !string.IsNullOrEmpty(searchChar) && searchString.ToLower().Contains(searchChar.ToLower());
		}

		public static bool CheckStrEqual(string str1, string str2)
		{
			if (string.IsNullOrEmpty(str1) && string.IsNullOrEmpty(str2))
			{
				return true;
			}
			if (string.IsNullOrEmpty(str1) || string.IsNullOrEmpty(str2))
			{
				return false;
			}
			return str1.ToLower() == str2.ToLower();
		}

		public static string TryParseJson(string str)
		{
			if (string.IsNullOrWhiteSpace(str))
			{
				return string.Empty;
			}
			if (str.StartsWith('['))
			{
				return JArray.Parse(str).ToString(Formatting.Indented);
			}
			if (str.StartsWith("{"))
			{
				return JObject.Parse(str).ToString(Formatting.Indented);
			}
			return str;
		}
	}
	public class Date
	{
		public static DateTime? ToDatetime(string dt)
		{
			DateTime result;
			return (!DateTime.TryParse(dt, out result)) ? null : new DateTime?(result);
		}

		public static string ToDate(string dt)
		{
			if (DateTime.TryParse(dt, out var result))
			{
				return result.ToString("yyyy-MM-dd");
			}
			return "";
		}

		public static string ToDate(DateTime? dt)
		{
			if (dt.HasValue)
			{
				return dt.Value.ToString("yyyy-MM-dd");
			}
			return "";
		}

		public static string ToDate(object dt)
		{
			if (dt == null)
			{
				return "";
			}
			string s = dt.ToString();
			if (DateTime.TryParse(s, out var result))
			{
				return result.ToString("yyyy-MM-dd");
			}
			return "";
		}

		public static string FormatDatetime(DateTime? ndt, string template)
		{
			if (!ndt.HasValue)
			{
				return "";
			}
			return ndt.Value.ToString(template);
		}

		public static string FormatDatetime(object dt, string template)
		{
			if (dt == null)
			{
				return "";
			}
			string s = dt.ToString();
			if (DateTime.TryParse(s, out var result))
			{
				return result.ToString(template);
			}
			return "";
		}

		public static bool CheckTimeIsInUpdate(DateTime? dt, string beginTime, int minute)
		{
			if (!dt.HasValue || minute <= 0)
			{
				return false;
			}
			DateTime? dateTime = ToDatetime(FormatDatetime(dt, "yyyy-MM-dd") + " " + beginTime);
			if (!dateTime.HasValue)
			{
				return false;
			}
			if (dt < dateTime)
			{
				dateTime = DateTime.Parse(FormatDatetime(dateTime, "yyyy-MM-dd HH:mm:ss")).AddDays(-1.0);
			}
			DateTime value = DateTime.Parse(FormatDatetime(dateTime, "yyyy-MM-dd HH:mm:ss")).AddMinutes(minute);
			return dateTime <= dt && dt <= value;
		}

		public static int CountAge(DateTime birthday)
		{
			DateTime value = ToDatetime(FormatDatetime(birthday, "yyyy-MM-dd")).Value;
			DateTime date = DateTime.Now.Date;
			int num = date.Year - value.Year;
			if (date.AddYears(-num) < value)
			{
				num--;
			}
			return num;
		}

		public static int? DaysBetween(DateTime? fromDate, DateTime? toDate)
		{
			int? result = ((fromDate.HasValue && toDate.HasValue) ? new int?((toDate.Value.Date - fromDate.Value.Date).Days) : null);
			return result;
		}

		public static string DateDiff(DateTime? startTime, DateTime? endTime)
		{
			if (!startTime.HasValue || !endTime.HasValue)
			{
				return "";
			}
			TimeSpan timeSpan = new TimeSpan(startTime.Value.Ticks);
			TimeSpan ts = new TimeSpan(endTime.Value.Ticks);
			TimeSpan timeSpan2 = timeSpan.Subtract(ts).Duration();
			return $"{timeSpan2.Days}天{timeSpan2.Hours}小时{timeSpan2.Minutes}分钟{timeSpan2.Seconds}秒";
		}

		public static long DateDiff(DateInterval Interval, DateTime startTime, DateTime endTime)
		{
			long result = 0L;
			TimeSpan timeSpan = new TimeSpan(endTime.Ticks - startTime.Ticks);
			switch (Interval)
			{
			case DateInterval.Second:
				result = (long)timeSpan.TotalSeconds;
				break;
			case DateInterval.Minute:
				result = (long)timeSpan.TotalMinutes;
				break;
			case DateInterval.Hour:
				result = (long)timeSpan.TotalHours;
				break;
			case DateInterval.Day:
				result = timeSpan.Days;
				break;
			case DateInterval.Weekday:
				result = timeSpan.Days / 7;
				break;
			case DateInterval.Month:
				result = timeSpan.Days / 30;
				break;
			case DateInterval.Quarter:
				result = timeSpan.Days / 30 / 3;
				break;
			case DateInterval.Year:
				result = timeSpan.Days / 365;
				break;
			}
			return result;
		}

		public static bool IsLeap(int yN)
		{
			return (yN % 400 == 0 && yN % 3200 != 0) || (yN % 4 == 0 && yN % 100 != 0) || (yN % 3200 == 0 && yN % 172800 == 0);
		}

		public static string BuildDateStr(string dt, string format = "yyyy年MM月dd日")
		{
			if (string.IsNullOrEmpty(dt))
			{
				return "";
			}
			if (dt.Length < 8)
			{
				return dt;
			}
			DateTime? ndt = ToDatetime(dt);
			if (!ndt.HasValue)
			{
				return dt;
			}
			return FormatDatetime(ndt, format);
		}

		public static string GetTimestamp()
		{
			return Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalSeconds).ToString();
		}
	}
	public static class DateTimeExtensions
	{
		public static int TimeStamp(this DateTime dt)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 8, 0, 0);
			return Convert.ToInt32((dt - dateTime).TotalSeconds);
		}

		[Obsolete]
		public static DateTime ConvertTimeStamp(this int timeStamp)
		{
			DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
			long ticks = timeStamp * 10000000;
			TimeSpan value = new TimeSpan(ticks);
			return dateTime.Add(value);
		}

		[Obsolete]
		public static DateTime ConvertTimeStamp(this string timeStamp)
		{
			DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
			long ticks = long.Parse(timeStamp + "0000000");
			TimeSpan value = new TimeSpan(ticks);
			return dateTime.Add(value);
		}
	}
	public class ComparerResult
	{
		public bool IsEqual { get; set; }

		public string Msg { get; set; }
	}
	public static class ByteBufferCheck
	{
		private static byte[] ArrayCRCHigh = new byte[256]
		{
			0, 193, 129, 64, 1, 192, 128, 65, 1, 192,
			128, 65, 0, 193, 129, 64, 1, 192, 128, 65,
			0, 193, 129, 64, 0, 193, 129, 64, 1, 192,
			128, 65, 1, 192, 128, 65, 0, 193, 129, 64,
			0, 193, 129, 64, 1, 192, 128, 65, 0, 193,
			129, 64, 1, 192, 128, 65, 1, 192, 128, 65,
			0, 193, 129, 64, 1, 192, 128, 65, 0, 193,
			129, 64, 0, 193, 129, 64, 1, 192, 128, 65,
			0, 193, 129, 64, 1, 192, 128, 65, 1, 192,
			128, 65, 0, 193, 129, 64, 0, 193, 129, 64,
			1, 192, 128, 65, 1, 192, 128, 65, 0, 193,
			129, 64, 1, 192, 128, 65, 0, 193, 129, 64,
			0, 193, 129, 64, 1, 192, 128, 65, 1, 192,
			128, 65, 0, 193, 129, 64, 0, 193, 129, 64,
			1, 192, 128, 65, 0, 193, 129, 64, 1, 192,
			128, 65, 1, 192, 128, 65, 0, 193, 129, 64,
			0, 193, 129, 64, 1, 192, 128, 65, 1, 192,
			128, 65, 0, 193, 129, 64, 1, 192, 128, 65,
			0, 193, 129, 64, 0, 193, 129, 64, 1, 192,
			128, 65, 0, 193, 129, 64, 1, 192, 128, 65,
			1, 192, 128, 65, 0, 193, 129, 64, 1, 192,
			128, 65, 0, 193, 129, 64, 0, 193, 129, 64,
			1, 192, 128, 65, 1, 192, 128, 65, 0, 193,
			129, 64, 0, 193, 129, 64, 1, 192, 128, 65,
			0, 193, 129, 64, 1, 192, 128, 65, 1, 192,
			128, 65, 0, 193, 129, 64
		};

		private static byte[] checkCRCLow = new byte[256]
		{
			0, 192, 193, 1, 195, 3, 2, 194, 198, 6,
			7, 199, 5, 197, 196, 4, 204, 12, 13, 205,
			15, 207, 206, 14, 10, 202, 203, 11, 201, 9,
			8, 200, 216, 24, 25, 217, 27, 219, 218, 26,
			30, 222, 223, 31, 221, 29, 28, 220, 20, 212,
			213, 21, 215, 23, 22, 214, 210, 18, 19, 211,
			17, 209, 208, 16, 240, 48, 49, 241, 51, 243,
			242, 50, 54, 246, 247, 55, 245, 53, 52, 244,
			60, 252, 253, 61, 255, 63, 62, 254, 250, 58,
			59, 251, 57, 249, 248, 56, 40, 232, 233, 41,
			235, 43, 42, 234, 238, 46, 47, 239, 45, 237,
			236, 44, 228, 36, 37, 229, 39, 231, 230, 38,
			34, 226, 227, 35, 225, 33, 32, 224, 160, 96,
			97, 161, 99, 163, 162, 98, 102, 166, 167, 103,
			165, 101, 100, 164, 108, 172, 173, 109, 175, 111,
			110, 174, 170, 106, 107, 171, 105, 169, 168, 104,
			120, 184, 185, 121, 187, 123, 122, 186, 190, 126,
			127, 191, 125, 189, 188, 124, 180, 116, 117, 181,
			119, 183, 182, 118, 114, 178, 179, 115, 177, 113,
			112, 176, 80, 144, 145, 81, 147, 83, 82, 146,
			150, 86, 87, 151, 85, 149, 148, 84, 156, 92,
			93, 157, 95, 159, 158, 94, 90, 154, 155, 91,
			153, 89, 88, 152, 136, 72, 73, 137, 75, 139,
			138, 74, 78, 142, 143, 79, 141, 77, 76, 140,
			68, 132, 133, 69, 135, 71, 70, 134, 130, 66,
			67, 131, 65, 129, 128, 64
		};

		private static readonly uint[] CrcTable = new uint[256]
		{
			0u, 1996959894u, 3993919788u, 2567524794u, 124634137u, 1886057615u, 3915621685u, 2657392035u, 249268274u, 2044508324u,
			3772115230u, 2547177864u, 162941995u, 2125561021u, 3887607047u, 2428444049u, 498536548u, 1789927666u, 4089016648u, 2227061214u,
			450548861u, 1843258603u, 4107580753u, 2211677639u, 325883990u, 1684777152u, 4251122042u, 2321926636u, 335633487u, 1661365465u,
			4195302755u, 2366115317u, 997073096u, 1281953886u, 3579855332u, 2724688242u, 1006888145u, 1258607687u, 3524101629u, 2768942443u,
			901097722u, 1119000684u, 3686517206u, 2898065728u, 853044451u, 1172266101u, 3705015759u, 2882616665u, 651767980u, 1373503546u,
			3369554304u, 3218104598u, 565507253u, 1454621731u, 3485111705u, 3099436303u, 671266974u, 1594198024u, 3322730930u, 2970347812u,
			795835527u, 1483230225u, 3244367275u, 3060149565u, 1994146192u, 31158534u, 2563907772u, 4023717930u, 1907459465u, 112637215u,
			2680153253u, 3904427059u, 2013776290u, 251722036u, 2517215374u, 3775830040u, 2137656763u, 141376813u, 2439277719u, 3865271297u,
			1802195444u, 476864866u, 2238001368u, 4066508878u, 1812370925u, 453092731u, 2181625025u, 4111451223u, 1706088902u, 314042704u,
			2344532202u, 4240017532u, 1658658271u, 366619977u, 2362670323u, 4224994405u, 1303535960u, 984961486u, 2747007092u, 3569037538u,
			1256170817u, 1037604311u, 2765210733u, 3554079995u, 1131014506u, 879679996u, 2909243462u, 3663771856u, 1141124467u, 855842277u,
			2852801631u, 3708648649u, 1342533948u, 654459306u, 3188396048u, 3373015174u, 1466479909u, 544179635u, 3110523913u, 3462522015u,
			1591671054u, 702138776u, 2966460450u, 3352799412u, 1504918807u, 783551873u, 3082640443u, 3233442989u, 3988292384u, 2596254646u,
			62317068u, 1957810842u, 3939845945u, 2647816111u, 81470997u, 1943803523u, 3814918930u, 2489596804u, 225274430u, 2053790376u,
			3826175755u, 2466906013u, 167816743u, 2097651377u, 4027552580u, 2265490386u, 503444072u, 1762050814u, 4150417245u, 2154129355u,
			426522225u, 1852507879u, 4275313526u, 2312317920u, 282753626u, 1742555852u, 4189708143u, 2394877945u, 397917763u, 1622183637u,
			3604390888u, 2714866558u, 953729732u, 1340076626u, 3518719985u, 2797360999u, 1068828381u, 1219638859u, 3624741850u, 2936675148u,
			906185462u, 1090812512u, 3747672003u, 2825379669u, 829329135u, 1181335161u, 3412177804u, 3160834842u, 628085408u, 1382605366u,
			3423369109u, 3138078467u, 570562233u, 1426400815u, 3317316542u, 2998733608u, 733239954u, 1555261956u, 3268935591u, 3050360625u,
			752459403u, 1541320221u, 2607071920u, 3965973030u, 1969922972u, 40735498u, 2617837225u, 3943577151u, 1913087877u, 83908371u,
			2512341634u, 3803740692u, 2075208622u, 213261112u, 2463272603u, 3855990285u, 2094854071u, 198958881u, 2262029012u, 4057260610u,
			1759359992u, 534414190u, 2176718541u, 4139329115u, 1873836001u, 414664567u, 2282248934u, 4279200368u, 1711684554u, 285281116u,
			2405801727u, 4167216745u, 1634467795u, 376229701u, 2685067896u, 3608007406u, 1308918612u, 956543938u, 2808555105u, 3495958263u,
			1231636301u, 1047427035u, 2932959818u, 3654703836u, 1088359270u, 936918000u, 2847714899u, 3736837829u, 1202900863u, 817233897u,
			3183342108u, 3401237130u, 1404277552u, 615818150u, 3134207493u, 3453421203u, 1423857449u, 601450431u, 3009837614u, 3294710456u,
			1567103746u, 711928724u, 3020668471u, 3272380065u, 1510334235u, 755167117u
		};

		public static short CRC16(byte[] data)
		{
			byte b = byte.MaxValue;
			byte b2 = byte.MaxValue;
			int num = 0;
			int num2 = data.Length;
			while (num2-- > 0)
			{
				byte b3 = (byte)(b ^ data[num++]);
				b = (byte)(b2 ^ ArrayCRCHigh[b3]);
				b2 = checkCRCLow[b3];
			}
			return (short)((b << 8) | b2);
		}

		public static int CRC16Calc(byte[] dataBuff, byte dataLen)
		{
			int num = 65535;
			for (int i = 0; i < dataLen; i++)
			{
				num ^= dataBuff[i];
				for (int j = 0; j < 8; j++)
				{
					num = (((num & 1) != 1) ? (num >> 1) : ((num >> 1) ^ 0xA001));
				}
			}
			byte b = Convert.ToByte(num & 0xFF);
			byte b2 = Convert.ToByte(num >> 8);
			return (num >> 8) + ((num & 0xFF) << 8);
		}

		public static byte checkSum(byte[] buffer)
		{
			byte b = 0;
			for (int i = 0; i < buffer.Length; i++)
			{
				b += buffer[i];
			}
			return b;
		}

		public static uint CRC32(byte[] buf)
		{
			uint num = 0u;
			uint num2 = uint.MaxValue;
			int num3 = 0;
			int num4 = buf.Length;
			if (buf == null)
			{
				throw new ArgumentNullException("buf");
			}
			if (num3 < 0 || num4 < 0 || num3 + num4 > buf.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num ^= num2;
			while (--num4 >= 0)
			{
				num = CrcTable[(num ^ buf[num3++]) & 0xFF] ^ (num >> 8);
			}
			return num ^ num2;
		}

		public static byte[] CRC16(byte[] data, bool IsHighLow = true)
		{
			byte[] array = new byte[data.Length + 2];
			data.CopyTo(array, 0);
			int num = data.Length;
			if (num > 0)
			{
				ushort num2 = ushort.MaxValue;
				for (int i = 0; i < num; i++)
				{
					num2 ^= data[i];
					for (int j = 0; j < 8; j++)
					{
						num2 = ((((uint)num2 & (true ? 1u : 0u)) != 0) ? ((ushort)((uint)(num2 >> 1) ^ 0xA001u)) : ((ushort)(num2 >> 1)));
					}
				}
				byte b = (byte)((num2 & 0xFF00) >> 8);
				byte b2 = (byte)(num2 & 0xFFu);
				if (IsHighLow)
				{
					array[data.Length] = b;
					array[data.Length + 1] = b2;
				}
				else
				{
					array[data.Length] = b2;
					array[data.Length + 1] = b;
				}
				return array;
			}
			return new byte[2];
		}

		public static byte[] FCS(string shex)
		{
			byte[] array = new byte[1];
			byte[] array2 = null;
			array2 = Encoding.ASCII.GetBytes(shex);
			int num = 0;
			foreach (char c in shex)
			{
				num ^= c;
			}
			string s = DataTools.ShortToHexStrFormat((short)num, 2);
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			array = new byte[array2.Length + 2];
			for (int j = 0; j < array2.Length; j++)
			{
				array[j] = array2[j];
			}
			array[array2.Length] = bytes[0];
			array[array2.Length + 1] = bytes[1];
			return array;
		}

		public static byte[] GetByteArrayAscii(string shex, string CheckType)
		{
			byte[] array = new byte[1];
			byte[] bytes = null;
			if (CheckType == "CRLF")
			{
				bytes = new byte[2] { 13, 10 };
			}
			if (CheckType == "LF" || CheckType == "LFJoin")
			{
				bytes = new byte[1] { 10 };
			}
			shex += Encoding.ASCII.GetString(bytes);
			return Encoding.ASCII.GetBytes(shex);
		}
	}
	public class Crc : HashAlgorithm
	{
		public class CheckResult
		{
			public Parameters Parameter { get; set; }

			public ulong[] Table { get; set; }
		}

		private readonly ulong _mask;

		private readonly ulong[] _table = new ulong[256];

		private ulong _currentValue;

		public static readonly Dictionary<CrcAlgorithms, Parameters> StandartParameters = new Dictionary<CrcAlgorithms, Parameters>
		{
			{
				CrcAlgorithms.Crc8,
				new Parameters("CRC-8", 8, 7uL, 0uL, refIn: false, refOut: false, 0uL, 244uL)
			},
			{
				CrcAlgorithms.Crc8Cdma2000,
				new Parameters("CRC-8/CDMA2000", 8, 155uL, 255uL, refIn: false, refOut: false, 0uL, 218uL)
			},
			{
				CrcAlgorithms.Crc8Darc,
				new Parameters("CRC-8/DARC", 8, 57uL, 0uL, refIn: true, refOut: true, 0uL, 21uL)
			},
			{
				CrcAlgorithms.Crc8DvbS2,
				new Parameters("CRC-8/DVB-S2", 8, 213uL, 0uL, refIn: false, refOut: false, 0uL, 188uL)
			},
			{
				CrcAlgorithms.Crc8Ebu,
				new Parameters("CRC-8/EBU", 8, 29uL, 255uL, refIn: true, refOut: true, 0uL, 151uL)
			},
			{
				CrcAlgorithms.Crc8ICode,
				new Parameters("CRC-8/I-CODE", 8, 29uL, 253uL, refIn: false, refOut: false, 0uL, 126uL)
			},
			{
				CrcAlgorithms.Crc8Itu,
				new Parameters("CRC-8/ITU", 8, 7uL, 0uL, refIn: false, refOut: false, 85uL, 161uL)
			},
			{
				CrcAlgorithms.Crc8Maxim,
				new Parameters("CRC-8/MAXIM", 8, 49uL, 0uL, refIn: true, refOut: true, 0uL, 161uL)
			},
			{
				CrcAlgorithms.Crc8Rohc,
				new Parameters("CRC-8/ROHC", 8, 7uL, 255uL, refIn: true, refOut: true, 0uL, 208uL)
			},
			{
				CrcAlgorithms.Crc8Wcdma,
				new Parameters("CRC-8/WCDMA", 8, 155uL, 0uL, refIn: true, refOut: true, 0uL, 37uL)
			},
			{
				CrcAlgorithms.Crc10,
				new Parameters("CRC-10", 10, 563uL, 0uL, refIn: false, refOut: false, 0uL, 409uL)
			},
			{
				CrcAlgorithms.Crc10Cdma2000,
				new Parameters("CRC-10/CDMA2000", 10, 985uL, 1023uL, refIn: false, refOut: false, 0uL, 563uL)
			},
			{
				CrcAlgorithms.Crc11,
				new Parameters("CRC-11", 11, 901uL, 26uL, refIn: false, refOut: false, 0uL, 1443uL)
			},
			{
				CrcAlgorithms.Crc123Gpp,
				new Parameters("CRC-12/3GPP", 12, 2063uL, 0uL, refIn: false, refOut: true, 0uL, 3503uL)
			},
			{
				CrcAlgorithms.Crc12Cdma2000,
				new Parameters("CRC-12/CDMA2000", 12, 3859uL, 4095uL, refIn: false, refOut: false, 0uL, 3405uL)
			},
			{
				CrcAlgorithms.Crc12Dect,
				new Parameters("CRC-12/DECT", 12, 2063uL, 0uL, refIn: false, refOut: false, 0uL, 3931uL)
			},
			{
				CrcAlgorithms.Crc13Bbc,
				new Parameters("CRC-13/BBC", 13, 7413uL, 0uL, refIn: false, refOut: false, 0uL, 1274uL)
			},
			{
				CrcAlgorithms.Crc14Darc,
				new Parameters("CRC-14/DARC", 14, 2053uL, 0uL, refIn: true, refOut: true, 0uL, 2093uL)
			},
			{
				CrcAlgorithms.Crc15,
				new Parameters("CRC-15", 15, 17817uL, 0uL, refIn: false, refOut: false, 0uL, 1438uL)
			},
			{
				CrcAlgorithms.Crc15Mpt1327,
				new Parameters("CRC-15/MPT1327", 15, 26645uL, 0uL, refIn: false, refOut: false, 1uL, 9574uL)
			},
			{
				CrcAlgorithms.Crc16CcittFalse,
				new Parameters("CRC-16/CCITT-FALSE", 16, 4129uL, 65535uL, refIn: false, refOut: false, 0uL, 10673uL)
			},
			{
				CrcAlgorithms.Crc16Arc,
				new Parameters("CRC-16/ARC", 16, 32773uL, 0uL, refIn: true, refOut: true, 0uL, 47933uL)
			},
			{
				CrcAlgorithms.Crc16AugCcitt,
				new Parameters("CRC-16/AUG-CCITT", 16, 4129uL, 7439uL, refIn: false, refOut: false, 0uL, 58828uL)
			},
			{
				CrcAlgorithms.Crc16Buypass,
				new Parameters("CRC-16/BUYPASS", 16, 32773uL, 0uL, refIn: false, refOut: false, 0uL, 65256uL)
			},
			{
				CrcAlgorithms.Crc16Cdma2000,
				new Parameters("CRC-16/CDMA2000", 16, 51303uL, 65535uL, refIn: false, refOut: false, 0uL, 19462uL)
			},
			{
				CrcAlgorithms.Crc16Dds110,
				new Parameters("CRC-16/DDS-110", 16, 32773uL, 32781uL, refIn: false, refOut: false, 0uL, 40655uL)
			},
			{
				CrcAlgorithms.Crc16DectR,
				new Parameters("CRC-16/DECT-R", 16, 1417uL, 0uL, refIn: false, refOut: false, 1uL, 126uL)
			},
			{
				CrcAlgorithms.Crc16DectX,
				new Parameters("CRC-16/DECT-X", 16, 1417uL, 0uL, refIn: false, refOut: false, 0uL, 127uL)
			},
			{
				CrcAlgorithms.Crc16Dnp,
				new Parameters("CRC-16/DNP", 16, 15717uL, 0uL, refIn: true, refOut: true, 65535uL, 60034uL)
			},
			{
				CrcAlgorithms.Crc16En13757,
				new Parameters("CRC-16/EN-13757", 16, 15717uL, 0uL, refIn: false, refOut: false, 65535uL, 49847uL)
			},
			{
				CrcAlgorithms.Crc16Genibus,
				new Parameters("CRC-16/GENIBUS", 16, 4129uL, 65535uL, refIn: false, refOut: false, 65535uL, 54862uL)
			},
			{
				CrcAlgorithms.Crc16Maxim,
				new Parameters("CRC-16/MAXIM", 16, 32773uL, 0uL, refIn: true, refOut: true, 65535uL, 17602uL)
			},
			{
				CrcAlgorithms.Crc16Mcrf4Xx,
				new Parameters("CRC-16/MCRF4XX", 16, 4129uL, 65535uL, refIn: true, refOut: true, 0uL, 28561uL)
			},
			{
				CrcAlgorithms.Crc16Riello,
				new Parameters("CRC-16/RIELLO", 16, 4129uL, 45738uL, refIn: true, refOut: true, 0uL, 25552uL)
			},
			{
				CrcAlgorithms.Crc16T10Dif,
				new Parameters("CRC-16/T10-DIF", 16, 35767uL, 0uL, refIn: false, refOut: false, 0uL, 53467uL)
			},
			{
				CrcAlgorithms.Crc16Teledisk,
				new Parameters("CRC-16/TELEDISK", 16, 41111uL, 0uL, refIn: false, refOut: false, 0uL, 4019uL)
			},
			{
				CrcAlgorithms.Crc16Tms37157,
				new Parameters("CRC-16/TMS37157", 16, 4129uL, 35308uL, refIn: true, refOut: true, 0uL, 9905uL)
			},
			{
				CrcAlgorithms.Crc16Usb,
				new Parameters("CRC-16/USB", 16, 32773uL, 65535uL, refIn: true, refOut: true, 65535uL, 46280uL)
			},
			{
				CrcAlgorithms.CrcA,
				new Parameters("CRC-A", 16, 4129uL, 50886uL, refIn: true, refOut: true, 0uL, 48901uL)
			},
			{
				CrcAlgorithms.Crc16Kermit,
				new Parameters("CRC-16/KERMIT", 16, 4129uL, 0uL, refIn: true, refOut: true, 0uL, 8585uL)
			},
			{
				CrcAlgorithms.Crc16Modbus,
				new Parameters("CRC-16/MODBUS", 16, 32773uL, 65535uL, refIn: true, refOut: true, 0uL, 19255uL)
			},
			{
				CrcAlgorithms.Crc16X25,
				new Parameters("CRC-16/X-25", 16, 4129uL, 65535uL, refIn: true, refOut: true, 65535uL, 36974uL)
			},
			{
				CrcAlgorithms.Crc16Xmodem,
				new Parameters("CRC-16/XMODEM", 16, 4129uL, 0uL, refIn: false, refOut: false, 0uL, 12739uL)
			},
			{
				CrcAlgorithms.Crc24,
				new Parameters("CRC-24", 24, 8801531uL, 11994318uL, refIn: false, refOut: false, 0uL, 2215682uL)
			},
			{
				CrcAlgorithms.Crc24FlexrayA,
				new Parameters("CRC-24/FLEXRAY-A", 24, 6122955uL, 16702650uL, refIn: false, refOut: false, 0uL, 7961021uL)
			},
			{
				CrcAlgorithms.Crc24FlexrayB,
				new Parameters("CRC-24/FLEXRAY-B", 24, 6122955uL, 11259375uL, refIn: false, refOut: false, 0uL, 2040760uL)
			},
			{
				CrcAlgorithms.Crc31Philips,
				new Parameters("CRC-31/PHILIPS", 31, 79764919uL, 2147483647uL, refIn: false, refOut: false, 2147483647uL, 216654956uL)
			},
			{
				CrcAlgorithms.Crc32,
				new Parameters("CRC-32", 32, 79764919uL, 4294967295uL, refIn: true, refOut: true, 4294967295uL, 3421780262uL)
			},
			{
				CrcAlgorithms.Crc32Bzip2,
				new Parameters("CRC-32/BZIP2", 32, 79764919uL, 4294967295uL, refIn: false, refOut: false, 4294967295uL, 4236843288uL)
			},
			{
				CrcAlgorithms.Crc32C,
				new Parameters("CRC-32C", 32, 517762881uL, 4294967295uL, refIn: true, refOut: true, 4294967295uL, 3808858755uL)
			},
			{
				CrcAlgorithms.Crc32D,
				new Parameters("CRC-32D", 32, 2821953579uL, 4294967295uL, refIn: true, refOut: true, 4294967295uL, 2268157302uL)
			},
			{
				CrcAlgorithms.Crc32Jamcrc,
				new Parameters("CRC-32/JAMCRC", 32, 79764919uL, 4294967295uL, refIn: true, refOut: true, 0uL, 873187033uL)
			},
			{
				CrcAlgorithms.Crc32Mpeg2,
				new Parameters("CRC-32/MPEG-2", 32, 79764919uL, 4294967295uL, refIn: false, refOut: false, 0uL, 58124007uL)
			},
			{
				CrcAlgorithms.Crc32Posix,
				new Parameters("CRC-32/POSIX", 32, 79764919uL, 0uL, refIn: false, refOut: false, 4294967295uL, 1985902208uL)
			},
			{
				CrcAlgorithms.Crc32Q,
				new Parameters("CRC-32Q", 32, 2168537515uL, 0uL, refIn: false, refOut: false, 0uL, 806403967uL)
			},
			{
				CrcAlgorithms.Crc32Xfer,
				new Parameters("CRC-32/XFER", 32, 175uL, 0uL, refIn: false, refOut: false, 0uL, 3171672888uL)
			},
			{
				CrcAlgorithms.Crc40Gsm,
				new Parameters("CRC-40/GSM", 40, 75628553uL, 0uL, refIn: false, refOut: false, 1099511627775uL, 910907393606uL)
			},
			{
				CrcAlgorithms.Crc64,
				new Parameters("CRC-64", 64, 4823603603198064275uL, 0uL, refIn: false, refOut: false, 0uL, 7800480153909949255uL)
			},
			{
				CrcAlgorithms.Crc64We,
				new Parameters("CRC-64/WE", 64, 4823603603198064275uL, ulong.MaxValue, refIn: false, refOut: false, ulong.MaxValue, 7128171145767219210uL)
			},
			{
				CrcAlgorithms.Crc64Xz,
				new Parameters("CRC-64/XZ", 64, 4823603603198064275uL, ulong.MaxValue, refIn: true, refOut: true, ulong.MaxValue, 11051210869376104954uL)
			}
		};

		public override bool CanTransformMultipleBlocks => base.CanTransformMultipleBlocks;

		public override int HashSize => Parameters.HashSize;

		public Parameters Parameters { get; private set; }

		public Crc(Parameters parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			Parameters = parameters;
			_mask = ulong.MaxValue >> 64 - HashSize;
			Init();
		}

		public Crc(CrcAlgorithms algorithms)
		{
			if (StandartParameters.ContainsKey(algorithms))
			{
				Parameters = StandartParameters[algorithms];
				_mask = ulong.MaxValue >> 64 - HashSize;
				Init();
				return;
			}
			throw new ArgumentNullException("algorithms");
		}

		public ulong[] GetTable()
		{
			ulong[] array = new ulong[_table.Length];
			Array.Copy(_table, array, _table.Length);
			return array;
		}

		public byte[] ComputeCrc(byte[] buffer, bool reverse = false)
		{
			ComputeHash(buffer);
			int num = HashSize / 8 + ((HashSize % 8 != 0) ? 1 : 0);
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = Hash[i];
			}
			if (reverse)
			{
				array = array.Reverse().ToArray();
			}
			return array;
		}

		public override void Initialize()
		{
			_currentValue = (Parameters.RefOut ? ReverseBits(Parameters.Init, HashSize) : Parameters.Init);
		}

		protected override void HashCore(byte[] array, int ibStart, int cbSize)
		{
			_currentValue = ComputeCrc(_currentValue, array, ibStart, cbSize);
		}

		protected override byte[] HashFinal()
		{
			return BitConverter.GetBytes(_currentValue ^ Parameters.XorOut);
		}

		private void Init()
		{
			CreateTable();
			Initialize();
		}

		internal static ulong ReverseBits(ulong ul, int valueLength)
		{
			ulong num = 0uL;
			for (int num2 = valueLength - 1; num2 >= 0; num2--)
			{
				num |= (ul & 1) << num2;
				ul >>= 1;
			}
			return num;
		}

		private ulong ComputeCrc(ulong init, byte[] data, int offset, int length)
		{
			ulong num = init;
			if (Parameters.RefOut)
			{
				for (int i = offset; i < offset + length; i++)
				{
					num = _table[(num ^ data[i]) & 0xFF] ^ (num >> 8);
					num &= _mask;
				}
			}
			else
			{
				int num2 = HashSize - 8;
				num2 = ((num2 >= 0) ? num2 : 0);
				for (int j = offset; j < offset + length; j++)
				{
					num = _table[((num >> num2) ^ data[j]) & 0xFF] ^ (num << 8);
					num &= _mask;
				}
			}
			return num;
		}

		private void CreateTable()
		{
			for (int i = 0; i < _table.Length; i++)
			{
				_table[i] = CreateTableEntry(i);
			}
		}

		private ulong CreateTableEntry(int index)
		{
			ulong num = (ulong)index;
			if (Parameters.RefIn)
			{
				num = ReverseBits(num, HashSize);
			}
			else if (HashSize > 8)
			{
				num <<= HashSize - 8;
			}
			ulong num2 = (ulong)(1L << HashSize - 1);
			for (int i = 0; i < 8; i++)
			{
				num = (((num & num2) == 0) ? (num << 1) : ((num << 1) ^ Parameters.Poly));
			}
			if (Parameters.RefIn)
			{
				num = ReverseBits(num, HashSize);
			}
			return num & _mask;
		}

		public static CheckResult[] CheckAll()
		{
			Dictionary<CrcAlgorithms, Parameters> standartParameters = StandartParameters;
			List<CheckResult> list = new List<CheckResult>();
			foreach (KeyValuePair<CrcAlgorithms, Parameters> item in standartParameters)
			{
				Crc crc = new Crc(item.Value);
				list.Add(new CheckResult
				{
					Parameter = item.Value,
					Table = crc.GetTable()
				});
			}
			return list.ToArray();
		}

		public bool IsRight()
		{
			byte[] bytes = Encoding.ASCII.GetBytes("123456789");
			byte[] value = ComputeHash(bytes, 0, bytes.Length);
			ulong num = BitConverter.ToUInt64(value, 0);
			return num == Parameters.Check;
		}
	}
	public enum CrcAlgorithms
	{
		Undefined,
		Crc8,
		Crc8Cdma2000,
		Crc8Darc,
		Crc8DvbS2,
		Crc8Ebu,
		Crc8ICode,
		Crc8Itu,
		Crc8Maxim,
		Crc8Rohc,
		Crc8Wcdma,
		Crc16CcittFalse,
		Crc16Arc,
		Crc16AugCcitt,
		Crc16Buypass,
		Crc16Cdma2000,
		Crc16Dds110,
		Crc16DectR,
		Crc16DectX,
		Crc16Dnp,
		Crc16En13757,
		Crc16Genibus,
		Crc16Maxim,
		Crc16Mcrf4Xx,
		Crc16Riello,
		Crc16T10Dif,
		Crc16Teledisk,
		Crc16Tms37157,
		Crc16Usb,
		CrcA,
		Crc16Kermit,
		Crc16Modbus,
		Crc16X25,
		Crc16Xmodem,
		Crc32,
		Crc32Bzip2,
		Crc32C,
		Crc32D,
		Crc32Jamcrc,
		Crc32Mpeg2,
		Crc32Posix,
		Crc32Q,
		Crc32Xfer,
		Crc40Gsm,
		Crc64,
		Crc64We,
		Crc64Xz,
		Crc24,
		Crc24FlexrayA,
		Crc24FlexrayB,
		Crc31Philips,
		Crc10,
		Crc10Cdma2000,
		Crc11,
		Crc123Gpp,
		Crc12Cdma2000,
		Crc12Dect,
		Crc13Bbc,
		Crc14Darc,
		Crc15,
		Crc15Mpt1327
	}
	public class Parameters
	{
		public ulong Check { get; private set; }

		public int HashSize { get; private set; }

		public ulong Init { get; private set; }

		public string Name { get; private set; }

		public ulong Poly { get; private set; }

		public bool RefIn { get; private set; }

		public bool RefOut { get; private set; }

		public ulong XorOut { get; private set; }

		public Parameters(string name, int hashSize, ulong poly, ulong init, bool refIn, bool refOut, ulong xorOut, ulong check)
		{
			Name = name;
			Check = check;
			Init = init;
			Poly = poly;
			RefIn = refIn;
			RefOut = refOut;
			XorOut = xorOut;
			HashSize = hashSize;
		}
	}
	public class GlobalParameter
	{
		public static bool InDebug { get; set; }
	}
	public class PageInfo : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <PageNo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <PageSize>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <TotalCount>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <RecordCount>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <OrderbyDescending>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsNotFirst>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsNotLast>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <PageInfoDisplay>k__BackingField;

		[JsonProperty("pageNo")]
		public int PageNo
		{
			[CompilerGenerated]
			get
			{
				return <PageNo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<PageNo>k__BackingField != value)
				{
					<PageNo>k__BackingField = value;
					OnPageNoChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageNo);
				}
			}
		} = 1;


		[JsonProperty("pageSize")]
		public int PageSize
		{
			[CompilerGenerated]
			get
			{
				return <PageSize>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<PageSize>k__BackingField != value)
				{
					<PageSize>k__BackingField = value;
					OnPageSizeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageSize);
				}
			}
		} = 20;


		[JsonProperty("totalCount")]
		public int TotalCount
		{
			[CompilerGenerated]
			get
			{
				return <TotalCount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<TotalCount>k__BackingField != value)
				{
					<TotalCount>k__BackingField = value;
					OnTotalCountChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalCount);
				}
			}
		} = 0;


		[JsonProperty("recordcount")]
		public int RecordCount
		{
			[CompilerGenerated]
			get
			{
				return <RecordCount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<RecordCount>k__BackingField != value)
				{
					<RecordCount>k__BackingField = value;
					OnRecordCountChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RecordCount);
				}
			}
		} = 1;


		public bool OrderbyDescending
		{
			[CompilerGenerated]
			get
			{
				return <OrderbyDescending>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<OrderbyDescending>k__BackingField != value)
				{
					<OrderbyDescending>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OrderbyDescending);
				}
			}
		} = true;


		[Newtonsoft.Json.JsonIgnore]
		public bool IsNotFirst
		{
			[CompilerGenerated]
			get
			{
				return <IsNotFirst>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsNotFirst>k__BackingField != value)
				{
					<IsNotFirst>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsNotFirst);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public bool IsNotLast
		{
			[CompilerGenerated]
			get
			{
				return <IsNotLast>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsNotLast>k__BackingField != value)
				{
					<IsNotLast>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsNotLast);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public string PageInfoDisplay
		{
			[CompilerGenerated]
			get
			{
				return <PageInfoDisplay>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<PageInfoDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<PageInfoDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageInfoDisplay);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnPageNoChanged()
		{
			PageInfoDisplay = $"{PageNo} / {RecordCount}";
			if (PageNo <= 1)
			{
				IsNotFirst = false;
			}
			else
			{
				IsNotFirst = true;
			}
		}

		private void OnRecordCountChanged()
		{
			PageInfoDisplay = $"{PageNo} / {RecordCount}";
			if (PageNo >= RecordCount)
			{
				IsNotLast = false;
			}
			else
			{
				IsNotLast = true;
			}
		}

		private void OnPageSizeChanged()
		{
			if (PageSize <= 0)
			{
				PageSize = 20;
			}
		}

		private void OnTotalCountChanged()
		{
			PageInfoDisplay = $"{PageNo} / {RecordCount}";
			RecordCount = ((TotalCount % PageSize == 0) ? (TotalCount / PageSize) : (TotalCount / PageSize + 1));
		}

		public bool ToFirstPage()
		{
			if (IsNotFirst)
			{
				PageNo = 1;
				return true;
			}
			return false;
		}

		public bool ToPreviewPage()
		{
			if (IsNotFirst)
			{
				PageNo--;
				return true;
			}
			return false;
		}

		public bool ToNextPage()
		{
			if (IsNotLast)
			{
				PageNo++;
				return true;
			}
			return false;
		}

		public bool ToLastPage()
		{
			if (IsNotLast)
			{
				PageNo = RecordCount;
				return true;
			}
			return false;
		}

		public bool JumpToPage(int page)
		{
			if (page < 1 || page > RecordCount)
			{
				return false;
			}
			PageNo = page;
			return true;
		}

		public bool JumpToPage(string pagestring)
		{
			if (int.TryParse(pagestring, out var result))
			{
				if (result < 1 || result > RecordCount)
				{
					return false;
				}
				PageNo = result;
				return true;
			}
			return false;
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.ViewModel
{
	public class BaseView
	{
		public ChannelQuery ChannelInfo { get; set; }
	}
	[Entity.Models.Description("通道状态&数据")]
	public class ChannelRunTimeView
	{
		[JsonProperty("action")]
		public string Action { get; set; }

		[JsonProperty("stationState")]
		public ChannelStateInfo StationState { get; set; }

		[JsonProperty("steps")]
		public ObservableCollection<StepView> Steps { get; set; } = new ObservableCollection<StepView>();


		[JsonProperty("allResult")]
		public string AllResult { get; set; }
	}
	public class StepView
	{
		[JsonProperty("stepName")]
		public string StepName { get; set; }

		[JsonProperty("stepResult")]
		public string StepResult { get; set; }

		[JsonProperty("datas")]
		public List<DataView> Datas { get; set; }
	}
	public class DataView
	{
		[JsonProperty("testType")]
		[Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
		[BsonRepresentation(BsonType.String)]
		public TestType TestType { get; set; }

		[JsonProperty("key")]
		public string Key { get; set; }

		[JsonProperty("val")]
		public string Val { get; set; }

		[JsonProperty("condition")]
		public string Condition { get; set; }

		[JsonProperty("status")]
		public string Status { get; set; }

		[JsonProperty("err")]
		public string Err { get; set; }

		[JsonProperty("chargeInfo")]
		public string ChargeInfo { get; set; }
	}
	public class ChargeInfo : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<KeyValPair> <Datas>k__BackingField;

		public ObservableCollection<KeyValPair> Datas
		{
			[CompilerGenerated]
			get
			{
				return <Datas>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Datas>k__BackingField, value))
				{
					<Datas>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Datas);
				}
			}
		} = new ObservableCollection<KeyValPair>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class DeviceViewModel : IEquatable<DeviceViewModel>, INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObjectId <DeviceId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommnuicationType <CommnuicationType>k__BackingField;

		[BsonId]
		[JsonProperty("none")]
		public ObjectId DeviceId
		{
			[CompilerGenerated]
			get
			{
				return <DeviceId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DeviceId>k__BackingField == value))
				{
					<DeviceId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs._DeviceId);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceId);
				}
			}
		} = ObjectId.GenerateNewId();


		[BsonIgnore]
		public string _DeviceId
		{
			get
			{
				return DeviceId.ToString();
			}
			set
			{
				if (!string.Equals(_DeviceId, value, StringComparison.Ordinal))
				{
					DeviceId = new ObjectId(value);
					<>OnPropertyChanged(<>PropertyChangedEventArgs._DeviceId);
				}
			}
		}

		public string DeviceName
		{
			[CompilerGenerated]
			get
			{
				return <DeviceName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DeviceName>k__BackingField, value, StringComparison.Ordinal))
				{
					<DeviceName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceName);
				}
			}
		}

		public CommnuicationType CommnuicationType
		{
			[CompilerGenerated]
			get
			{
				return <CommnuicationType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CommnuicationType>k__BackingField != value)
				{
					<CommnuicationType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommnuicationType);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public override bool Equals(object obj)
		{
			if (!(obj is DeviceViewModel deviceViewModel))
			{
				return false;
			}
			return deviceViewModel._DeviceId == _DeviceId && deviceViewModel.CommnuicationType == CommnuicationType;
		}

		public bool Equals([AllowNull] DeviceViewModel other)
		{
			return other?._DeviceId == _DeviceId;
		}

		public override int GetHashCode()
		{
			return _DeviceId.GetHashCode();
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class FrameView : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsExtendedFrame>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsRemoteFrame>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private uint <FrameId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ushort <Dlc>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private byte[] <FrameData>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ulong <TimeStamp>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TimeStampCals>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsReceive>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Dir>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CanDeviceIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsCanFD>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <OrderNum>k__BackingField;

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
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

		public bool IsExtendedFrame
		{
			[CompilerGenerated]
			get
			{
				return <IsExtendedFrame>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsExtendedFrame>k__BackingField != value)
				{
					<IsExtendedFrame>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsExtendedFrame);
				}
			}
		}

		public bool IsRemoteFrame
		{
			[CompilerGenerated]
			get
			{
				return <IsRemoteFrame>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsRemoteFrame>k__BackingField != value)
				{
					<IsRemoteFrame>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsRemoteFrame);
				}
			}
		}

		public uint FrameId
		{
			[CompilerGenerated]
			get
			{
				return <FrameId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<FrameId>k__BackingField != value)
				{
					<FrameId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrameId);
				}
			}
		}

		public ushort Dlc
		{
			[CompilerGenerated]
			get
			{
				return <Dlc>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Dlc>k__BackingField != value)
				{
					<Dlc>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Dlc);
				}
			}
		}

		public byte[] FrameData
		{
			[CompilerGenerated]
			get
			{
				return <FrameData>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<FrameData>k__BackingField, value))
				{
					<FrameData>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrameData);
				}
			}
		}

		public ulong TimeStamp
		{
			[CompilerGenerated]
			get
			{
				return <TimeStamp>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<TimeStamp>k__BackingField != value)
				{
					<TimeStamp>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TimeStamp);
				}
			}
		}

		public string TimeStampCals
		{
			[CompilerGenerated]
			get
			{
				return <TimeStampCals>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TimeStampCals>k__BackingField, value, StringComparison.Ordinal))
				{
					<TimeStampCals>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TimeStampCals);
				}
			}
		}

		public bool IsReceive
		{
			[CompilerGenerated]
			get
			{
				return <IsReceive>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsReceive>k__BackingField != value)
				{
					<IsReceive>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsReceive);
				}
			}
		}

		public string Dir
		{
			[CompilerGenerated]
			get
			{
				return <Dir>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Dir>k__BackingField, value, StringComparison.Ordinal))
				{
					<Dir>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Dir);
				}
			}
		}

		public string CanDeviceIndex
		{
			[CompilerGenerated]
			get
			{
				return <CanDeviceIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CanDeviceIndex>k__BackingField, value, StringComparison.Ordinal))
				{
					<CanDeviceIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CanDeviceIndex);
				}
			}
		}

		public bool IsCanFD
		{
			[CompilerGenerated]
			get
			{
				return <IsCanFD>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsCanFD>k__BackingField != value)
				{
					<IsCanFD>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsCanFD);
				}
			}
		}

		public int OrderNum
		{
			[CompilerGenerated]
			get
			{
				return <OrderNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<OrderNum>k__BackingField != value)
				{
					<OrderNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OrderNum);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnDLCChanged()
		{
			FrameData = new byte[Dlc];
			for (int i = 0; i < FrameData.Length; i++)
			{
				FrameData[i] = 0;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class KeyValPair : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <StepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Key>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		public int? StepIndex
		{
			[CompilerGenerated]
			get
			{
				return <StepIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StepIndex>k__BackingField, value))
				{
					<StepIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepIndex);
				}
			}
		}

		public string StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return <Key>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Key>k__BackingField, value, StringComparison.Ordinal))
				{
					<Key>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Key);
				}
			}
		}

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class KeyValPairBattery : KeyValPair
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Condition>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Uint>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsPass>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DisplayValType <DisplayValType>k__BackingField;

		public string Condition
		{
			[CompilerGenerated]
			get
			{
				return <Condition>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Condition>k__BackingField, value, StringComparison.Ordinal))
				{
					<Condition>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Condition);
				}
			}
		}

		public string Uint
		{
			[CompilerGenerated]
			get
			{
				return <Uint>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Uint>k__BackingField, value, StringComparison.Ordinal))
				{
					<Uint>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Uint);
				}
			}
		}

		public bool IsPass
		{
			[CompilerGenerated]
			get
			{
				return <IsPass>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsPass>k__BackingField != value)
				{
					<IsPass>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsPass);
				}
			}
		}

		public DisplayValType DisplayValType
		{
			[CompilerGenerated]
			get
			{
				return <DisplayValType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<DisplayValType>k__BackingField != value)
				{
					<DisplayValType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisplayValType);
				}
			}
		} = DisplayValType.Default;

	}
	public class PageListView<T>
	{
		[JsonProperty("pageNo")]
		public int PageNo { get; set; }

		[JsonProperty("totalCount")]
		public int TotalCount { get; set; }

		[JsonProperty("data")]
		public IList<T> Data { get; set; } = new List<T>();

	}
	public class ProcessControlInstruction : BaseView
	{
		public DisplayView CurrentInstruction { get; set; }

		public DisplayView NextInstruction { get; set; }
	}
	public class DisplayView
	{
		public int Index { get; set; }

		public string StepName { get; set; }

		public List<DisplayVariable> DisplayVariables { get; set; } = new List<DisplayVariable>();

	}
	public class DisplayVariable
	{
		public string VariableName { get; set; }

		public string VariableValue { get; set; }

		public string Condition { get; set; }

		public string Result { get; set; }
	}
	public class SystemLogView
	{
		[Entity.Models.Description("Method")]
		public string Method { get; set; }

		[Entity.Models.Description("CreateTime")]
		public DateTime CreateTime { get; set; }

		public LogType LogType { get; set; }

		[Entity.Models.Description("OperateType")]
		public OperateType OperateType { get; set; } = OperateType.System;


		[Entity.Models.Description("OperateUser")]
		public string OperateUser { get; set; }

		public string BlockId { get; set; }
	}
	public class TestViewModel : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <StepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Stopwatch <stopwatch>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<KeyValPairBattery> <BatteryTestDatas>k__BackingField;

		public int? StepIndex
		{
			[CompilerGenerated]
			get
			{
				return <StepIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StepIndex>k__BackingField, value))
				{
					<StepIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepIndex);
				}
			}
		}

		public string StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		private Stopwatch stopwatch
		{
			[CompilerGenerated]
			get
			{
				return <stopwatch>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<stopwatch>k__BackingField, value))
				{
					<stopwatch>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.stopwatch);
				}
			}
		} = Stopwatch.StartNew();


		public ObservableCollection<KeyValPairBattery> BatteryTestDatas
		{
			[CompilerGenerated]
			get
			{
				return <BatteryTestDatas>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<BatteryTestDatas>k__BackingField, value))
				{
					<BatteryTestDatas>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryTestDatas);
				}
			}
		} = new ObservableCollection<KeyValPairBattery>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.TableExt
{
	public class ChargeSchemeAbstract : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SchemeId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SchemeName>k__BackingField;

		public string SchemeId
		{
			[CompilerGenerated]
			get
			{
				return <SchemeId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SchemeId>k__BackingField, value, StringComparison.Ordinal))
				{
					<SchemeId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SchemeId);
				}
			}
		}

		public string SchemeName
		{
			[CompilerGenerated]
			get
			{
				return <SchemeName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SchemeName>k__BackingField, value, StringComparison.Ordinal))
				{
					<SchemeName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SchemeName);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class PLCParamsDetail
	{
		public string Category { get; set; }

		public string Description { get; set; }

		public PLCParamsType ParamsType { get; set; }
	}
}
namespace Entity.TableExt.ComparisonTableExt
{
	public class ComparisonTableBasic : INotifyPropertyChanged
	{
		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ResTemperatureFactor : ComparisonTableBasic
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Temperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <Factor>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <Compensation>k__BackingField;

		public double Temperature
		{
			[CompilerGenerated]
			get
			{
				return <Temperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Temperature>k__BackingField == value))
				{
					<Temperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Temperature);
				}
			}
		}

		public double? Factor
		{
			[CompilerGenerated]
			get
			{
				return <Factor>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Factor>k__BackingField, value))
				{
					<Factor>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Factor);
				}
			}
		}

		public double? Compensation
		{
			[CompilerGenerated]
			get
			{
				return <Compensation>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Compensation>k__BackingField, value))
				{
					<Compensation>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Compensation);
				}
			}
		}
	}
}
namespace Entity.Table
{
	public class BaseCondition : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Condition>k__BackingField;

		public string Condition
		{
			[CompilerGenerated]
			get
			{
				return <Condition>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Condition>k__BackingField, value, StringComparison.Ordinal))
				{
					<Condition>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Condition);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class CanAdvancedConfig : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Clock>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BaudRatePrescaler>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Phase_Seg1>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Phase_Seg2>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <SynchronizationJumpWidth>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SamplingPointDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CanBaudRateDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TqDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BitTimeDisplay>k__BackingField;

		public double Clock
		{
			[CompilerGenerated]
			get
			{
				return <Clock>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Clock>k__BackingField == value))
				{
					<Clock>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Clock);
				}
			}
		} = 80.0;


		public int BaudRatePrescaler
		{
			[CompilerGenerated]
			get
			{
				return <BaudRatePrescaler>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BaudRatePrescaler>k__BackingField != value)
				{
					<BaudRatePrescaler>k__BackingField = value;
					ValidateCanConfig();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BaudRatePrescaler);
				}
			}
		}

		public int Phase_Seg1
		{
			[CompilerGenerated]
			get
			{
				return <Phase_Seg1>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Phase_Seg1>k__BackingField != value)
				{
					<Phase_Seg1>k__BackingField = value;
					ValidateCanConfig();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Phase_Seg1);
				}
			}
		}

		public int Phase_Seg2
		{
			[CompilerGenerated]
			get
			{
				return <Phase_Seg2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Phase_Seg2>k__BackingField != value)
				{
					<Phase_Seg2>k__BackingField = value;
					ValidateCanConfig();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Phase_Seg2);
				}
			}
		}

		public int SynchronizationJumpWidth
		{
			[CompilerGenerated]
			get
			{
				return <SynchronizationJumpWidth>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<SynchronizationJumpWidth>k__BackingField != value)
				{
					<SynchronizationJumpWidth>k__BackingField = value;
					ValidateCanConfig();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SynchronizationJumpWidth);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string SamplingPointDisplay
		{
			[CompilerGenerated]
			get
			{
				return <SamplingPointDisplay>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!string.Equals(<SamplingPointDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<SamplingPointDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SamplingPointDisplay);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string CanBaudRateDisplay
		{
			[CompilerGenerated]
			get
			{
				return <CanBaudRateDisplay>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!string.Equals(<CanBaudRateDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<CanBaudRateDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CanBaudRateDisplay);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string TqDisplay
		{
			[CompilerGenerated]
			get
			{
				return <TqDisplay>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!string.Equals(<TqDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<TqDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TqDisplay);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string BitTimeDisplay
		{
			[CompilerGenerated]
			get
			{
				return <BitTimeDisplay>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!string.Equals(<BitTimeDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<BitTimeDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BitTimeDisplay);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public double CalculateSamplingPoint(int SEG1, int SEG2)
		{
			if (SEG1 < 1 || SEG2 < 1)
			{
				throw new ArgumentException("SEG1 and SEG2 must be positive integers");
			}
			double num = 1 + SEG1 + SEG2;
			double num2 = (double)(1 + SEG1) / num;
			return Math.Round(num2 * 100.0, 2);
		}

		public double CalculateBaudRate(double clock, int BPR, int SEG1, int SEG2)
		{
			if (clock <= 0.0)
			{
				throw new ArgumentException("时钟频率必须大于0");
			}
			if (BPR < 1 || SEG1 < 1 || SEG2 < 1)
			{
				throw new ArgumentException("BPR、SEG1和SEG2必须是正整数");
			}
			double num = BPR * (1 + SEG1 + SEG2);
			return clock / num;
		}

		private void ValidateCanConfig()
		{
			if (ValidateCanConfiguration(BaudRatePrescaler, Phase_Seg1, Phase_Seg2, SynchronizationJumpWidth))
			{
				SamplingPointDisplay = $"{CalculateSamplingPoint(Phase_Seg1, Phase_Seg2)}%";
				double num = CalculateBaudRate(Clock * 1000.0, BaudRatePrescaler, Phase_Seg1, Phase_Seg2);
				CanBaudRateDisplay = ((num < 1000000000.0) ? $"{num / 1000000.0}kbit/s" : $"{num / 1000000000.0:F2}Mbit/s");
				TqDisplay = $"{(double)BaudRatePrescaler / Clock * 1000000.0:F4} μs";
				BitTimeDisplay = $"{1.0 / (double)BaudRatePrescaler * 1000000.0:F4} μs";
			}
		}

		public bool ValidateCanConfiguration(int BPR, int SEG1, int SEG2, int SJW)
		{
			if (BPR < 1 || SEG1 < 1 || SEG2 < 1 || SJW < 1)
			{
				return false;
			}
			if (SEG2 < SJW)
			{
				return false;
			}
			double num = CalculateSamplingPoint(SEG1, SEG2);
			if (num < 60.0 || num > 90.0)
			{
				return false;
			}
			return true;
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ChargeInstruction : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeInstructionType <ExecuteType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Instruction <Instruction>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Cycle>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <NextTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsExecuted>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BindChannel>k__BackingField;

		public ChargeInstructionType ExecuteType
		{
			[CompilerGenerated]
			get
			{
				return <ExecuteType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ExecuteType>k__BackingField != value)
				{
					<ExecuteType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ExecuteType);
				}
			}
		}

		public Instruction Instruction
		{
			[CompilerGenerated]
			get
			{
				return <Instruction>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Instruction>k__BackingField, value))
				{
					<Instruction>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Instruction);
				}
			}
		}

		public double Cycle
		{
			[CompilerGenerated]
			get
			{
				return <Cycle>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Cycle>k__BackingField == value))
				{
					<Cycle>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Cycle);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public DateTime NextTime
		{
			[CompilerGenerated]
			get
			{
				return <NextTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<NextTime>k__BackingField, value))
				{
					<NextTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.NextTime);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsExecuted
		{
			[CompilerGenerated]
			get
			{
				return <IsExecuted>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsExecuted>k__BackingField != value)
				{
					<IsExecuted>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsExecuted);
				}
			}
		}

		public int BindChannel
		{
			[CompilerGenerated]
			get
			{
				return <BindChannel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BindChannel>k__BackingField != value)
				{
					<BindChannel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BindChannel);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ChargePeripheral : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private PeripheralType <PeripheralType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DeviceViewModel <Device>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsCan>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Instruction> <Instructions>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DBCId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DBCName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Period>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Stopwatch <Stopwatch>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<FrameContent> <DBCFrameContents>k__BackingField;

		public PeripheralType PeripheralType
		{
			[CompilerGenerated]
			get
			{
				return <PeripheralType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<PeripheralType>k__BackingField != value)
				{
					<PeripheralType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PeripheralType);
				}
			}
		}

		public DeviceViewModel Device
		{
			[CompilerGenerated]
			get
			{
				return <Device>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Device>k__BackingField, value))
				{
					<Device>k__BackingField = value;
					OnDeviceChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Device);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsCan
		{
			[CompilerGenerated]
			get
			{
				return <IsCan>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsCan>k__BackingField != value)
				{
					<IsCan>k__BackingField = value;
					OnIsCanChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsCan);
				}
			}
		}

		public ObservableCollection<Instruction> Instructions
		{
			[CompilerGenerated]
			get
			{
				return <Instructions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Instructions>k__BackingField, value))
				{
					<Instructions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Instructions);
				}
			}
		} = new ObservableCollection<Instruction>();


		public string DBCId
		{
			[CompilerGenerated]
			get
			{
				return <DBCId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DBCId>k__BackingField, value, StringComparison.Ordinal))
				{
					<DBCId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DBCId);
				}
			}
		}

		public string DBCName
		{
			[CompilerGenerated]
			get
			{
				return <DBCName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DBCName>k__BackingField, value, StringComparison.Ordinal))
				{
					<DBCName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DBCName);
				}
			}
		}

		public double Period
		{
			[CompilerGenerated]
			get
			{
				return <Period>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Period>k__BackingField == value))
				{
					<Period>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Flag);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Period);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public Stopwatch Stopwatch
		{
			[CompilerGenerated]
			get
			{
				return <Stopwatch>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Stopwatch>k__BackingField, value))
				{
					<Stopwatch>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Flag);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Stopwatch);
				}
			}
		} = Stopwatch.StartNew();


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool Flag => (double)Stopwatch.ElapsedMilliseconds >= Period;

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public List<FrameContent> DBCFrameContents
		{
			[CompilerGenerated]
			get
			{
				return <DBCFrameContents>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<DBCFrameContents>k__BackingField, value))
				{
					<DBCFrameContents>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DBCFrameContents);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnDeviceChanged()
		{
			IsCan = new List<CommnuicationType>
			{
				CommnuicationType.ZCAN,
				CommnuicationType.PCAN,
				CommnuicationType.VECTOR
			}.Contains((Device?.CommnuicationType).GetValueOrDefault(CommnuicationType.TCP));
		}

		private void OnIsCanChanged()
		{
			if (IsCan)
			{
				PeripheralType = PeripheralType.CAN;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ChargeStepAbstract : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeStepName <ChargeStepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Enable>k__BackingField;

		public ChargeStepName ChargeStepName
		{
			[CompilerGenerated]
			get
			{
				return <ChargeStepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChargeStepName>k__BackingField != value)
				{
					<ChargeStepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeStepName);
				}
			}
		}

		public int StepIndex
		{
			[CompilerGenerated]
			get
			{
				return <StepIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepIndex>k__BackingField != value)
				{
					<StepIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepIndex);
				}
			}
		}

		public bool Enable
		{
			[CompilerGenerated]
			get
			{
				return <Enable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Enable>k__BackingField != value)
				{
					<Enable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Enable);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Command : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BindChannel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CommandName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommnuicationType <CommnuicationType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SendFormat>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<string> <SendFormats>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Content>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Variable> <Variables>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Result>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ErrInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Timeout>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <DelayTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private AppendQualifier <AppendQualifier>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsCan>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <PortNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <PointNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool? <IsPointOpen>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <DataLength>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Area>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Db_Number>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Db_Address>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <Db_Length>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsPlcRead>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <RequestID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ResponseID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Conver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private UDS <UDSServer>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private WriteDataType <WriteDataType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <DataMaxLength>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsUDS>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeMethod <ChargeMethod>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeSchemeAbstract <ChargeSchemeAbstract>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeStepAbstract <ChargeStepAbstract>k__BackingField;

		public int BindChannel
		{
			[CompilerGenerated]
			get
			{
				return <BindChannel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BindChannel>k__BackingField != value)
				{
					<BindChannel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BindChannel);
				}
			}
		}

		public string CommandName
		{
			[CompilerGenerated]
			get
			{
				return <CommandName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CommandName>k__BackingField, value, StringComparison.Ordinal))
				{
					<CommandName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommandName);
				}
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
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

		public CommnuicationType CommnuicationType
		{
			[CompilerGenerated]
			get
			{
				return <CommnuicationType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CommnuicationType>k__BackingField != value)
				{
					<CommnuicationType>k__BackingField = value;
					OnCommnuicationTypeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommnuicationType);
				}
			}
		}

		public string SendFormat
		{
			[CompilerGenerated]
			get
			{
				return <SendFormat>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SendFormat>k__BackingField, value, StringComparison.Ordinal))
				{
					<SendFormat>k__BackingField = value;
					OnSendFormatChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SendFormat);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public ObservableCollection<string> SendFormats
		{
			[CompilerGenerated]
			get
			{
				return <SendFormats>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<SendFormats>k__BackingField, value))
				{
					<SendFormats>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SendFormats);
				}
			}
		} = new ObservableCollection<string> { "String", "Byte" };


		public string Content
		{
			[CompilerGenerated]
			get
			{
				return <Content>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Content>k__BackingField, value, StringComparison.Ordinal))
				{
					<Content>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Content);
				}
			}
		}

		public ObservableCollection<Variable> Variables
		{
			[CompilerGenerated]
			get
			{
				return <Variables>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Variables>k__BackingField, value))
				{
					<Variables>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Variables);
				}
			}
		} = new ObservableCollection<Variable>();


		public bool Result
		{
			[CompilerGenerated]
			get
			{
				return <Result>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Result>k__BackingField != value)
				{
					<Result>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result);
				}
			}
		}

		public string ErrInfo
		{
			[CompilerGenerated]
			get
			{
				return <ErrInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ErrInfo>k__BackingField, value, StringComparison.Ordinal))
				{
					<ErrInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ErrInfo);
				}
			}
		}

		public int Timeout
		{
			[CompilerGenerated]
			get
			{
				return <Timeout>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Timeout>k__BackingField != value)
				{
					<Timeout>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Timeout);
				}
			}
		} = 200;


		public int DelayTime
		{
			[CompilerGenerated]
			get
			{
				return <DelayTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<DelayTime>k__BackingField != value)
				{
					<DelayTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DelayTime);
				}
			}
		} = 0;


		public AppendQualifier AppendQualifier
		{
			[CompilerGenerated]
			get
			{
				return <AppendQualifier>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<AppendQualifier>k__BackingField != value)
				{
					<AppendQualifier>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AppendQualifier);
				}
			}
		}

		public bool IsCan
		{
			[CompilerGenerated]
			get
			{
				return <IsCan>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsCan>k__BackingField != value)
				{
					<IsCan>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsCan);
				}
			}
		}

		public int? PortNumber
		{
			[CompilerGenerated]
			get
			{
				return <PortNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<PortNumber>k__BackingField, value))
				{
					<PortNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PortNumber);
				}
			}
		}

		public int? PointNumber
		{
			[CompilerGenerated]
			get
			{
				return <PointNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<PointNumber>k__BackingField, value))
				{
					<PointNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PointNumber);
				}
			}
		}

		public bool? IsPointOpen
		{
			[CompilerGenerated]
			get
			{
				return <IsPointOpen>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<IsPointOpen>k__BackingField, value))
				{
					<IsPointOpen>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsPointOpen);
				}
			}
		}

		public int? DataLength
		{
			[CompilerGenerated]
			get
			{
				return <DataLength>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<DataLength>k__BackingField, value))
				{
					<DataLength>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataLength);
				}
			}
		}

		public int Area
		{
			[CompilerGenerated]
			get
			{
				return <Area>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Area>k__BackingField != value)
				{
					<Area>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Area);
				}
			}
		} = 132;


		public int Db_Number
		{
			[CompilerGenerated]
			get
			{
				return <Db_Number>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Db_Number>k__BackingField != value)
				{
					<Db_Number>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Db_Number);
				}
			}
		}

		public string Db_Address
		{
			[CompilerGenerated]
			get
			{
				return <Db_Address>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Db_Address>k__BackingField, value, StringComparison.Ordinal))
				{
					<Db_Address>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Db_Address);
				}
			}
		}

		public int? Db_Length
		{
			[CompilerGenerated]
			get
			{
				return <Db_Length>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Db_Length>k__BackingField, value))
				{
					<Db_Length>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Db_Length);
				}
			}
		}

		[BsonIgnore]
		public bool IsPlcRead
		{
			[CompilerGenerated]
			get
			{
				return <IsPlcRead>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsPlcRead>k__BackingField != value)
				{
					<IsPlcRead>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsPlcRead);
				}
			}
		}

		public string RequestID
		{
			[CompilerGenerated]
			get
			{
				return <RequestID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<RequestID>k__BackingField, value, StringComparison.Ordinal))
				{
					<RequestID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RequestID);
				}
			}
		}

		public string ResponseID
		{
			[CompilerGenerated]
			get
			{
				return <ResponseID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ResponseID>k__BackingField, value, StringComparison.Ordinal))
				{
					<ResponseID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ResponseID);
				}
			}
		}

		public string Conver
		{
			[CompilerGenerated]
			get
			{
				return <Conver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Conver>k__BackingField, value, StringComparison.Ordinal))
				{
					<Conver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Conver);
				}
			}
		} = "0x00";


		public UDS UDSServer
		{
			[CompilerGenerated]
			get
			{
				return <UDSServer>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<UDSServer>k__BackingField != value)
				{
					<UDSServer>k__BackingField = value;
					OnUDSServerChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UDSServer);
				}
			}
		}

		public WriteDataType WriteDataType
		{
			[CompilerGenerated]
			get
			{
				return <WriteDataType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<WriteDataType>k__BackingField != value)
				{
					<WriteDataType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WriteDataType);
				}
			}
		}

		public int DataMaxLength
		{
			[CompilerGenerated]
			get
			{
				return <DataMaxLength>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<DataMaxLength>k__BackingField != value)
				{
					<DataMaxLength>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataMaxLength);
				}
			}
		} = 8;


		[BsonIgnore]
		public bool IsUDS
		{
			[CompilerGenerated]
			get
			{
				return <IsUDS>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsUDS>k__BackingField != value)
				{
					<IsUDS>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsUDS);
				}
			}
		}

		public ChargeMethod ChargeMethod
		{
			[CompilerGenerated]
			get
			{
				return <ChargeMethod>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChargeMethod>k__BackingField != value)
				{
					<ChargeMethod>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeMethod);
				}
			}
		}

		public ChargeSchemeAbstract ChargeSchemeAbstract
		{
			[CompilerGenerated]
			get
			{
				return <ChargeSchemeAbstract>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChargeSchemeAbstract>k__BackingField, value))
				{
					<ChargeSchemeAbstract>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeSchemeAbstract);
				}
			}
		}

		public ChargeStepAbstract ChargeStepAbstract
		{
			[CompilerGenerated]
			get
			{
				return <ChargeStepAbstract>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChargeStepAbstract>k__BackingField, value))
				{
					<ChargeStepAbstract>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeStepAbstract);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnUDSServerChanged()
		{
			if (UDSServer > UDS.NONE)
			{
				IsUDS = true;
			}
			else
			{
				IsUDS = false;
			}
		}

		private void OnCommnuicationTypeChanged()
		{
			switch (CommnuicationType)
			{
			case CommnuicationType.SMSPLC:
			case CommnuicationType.OMRPLC:
			case CommnuicationType.ABPLC:
				SendFormats = new ObservableCollection<string>
				{
					"Rbool", "Wbool", "Rbyte", "Wbyte", "Rshort", "Wshort", "Rint", "Wint", "Rfloat", "Wfloat",
					"Rchar", "Wchar", "Rstring", "Wstring"
				};
				break;
			case CommnuicationType.PCI:
				SendFormats = new ObservableCollection<string> { "Write", "Read" };
				break;
			case CommnuicationType.HTTP:
				SendFormats = new ObservableCollection<string> { "HttpGet" };
				break;
			case CommnuicationType.MODBUSTCP:
				SendFormats = new ObservableCollection<string> { "0x01-Read Coils", "0x02-Read Discrete Inputs", "0x03-Read Holding Registers", "0x04-Read Input Registers", "0x05-Write Single Coil", "0x06-Write Single Register", "0x15-Write Multiple Coils", "0x16-Write Multiple Registers" };
				break;
			default:
				SendFormats = new ObservableCollection<string> { "String", "Byte" };
				break;
			}
		}

		private void OnSendFormatChanged()
		{
			CommnuicationType commnuicationType = CommnuicationType;
			CommnuicationType commnuicationType2 = commnuicationType;
			if ((uint)(commnuicationType2 - 4) <= 1u || commnuicationType2 == CommnuicationType.ABPLC)
			{
				if ((SendFormat?.StartsWith("R")).GetValueOrDefault(false))
				{
					IsPlcRead = true;
				}
				else
				{
					IsPlcRead = false;
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class FrameContent : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <FrameId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <FrameType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Period>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<FrameDetail> <FrameDetails>k__BackingField;

		public string FrameId
		{
			[CompilerGenerated]
			get
			{
				return <FrameId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<FrameId>k__BackingField, value, StringComparison.Ordinal))
				{
					<FrameId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrameId);
				}
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		public string FrameType
		{
			[CompilerGenerated]
			get
			{
				return <FrameType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<FrameType>k__BackingField, value, StringComparison.Ordinal))
				{
					<FrameType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrameType);
				}
			}
		}

		public double Period
		{
			[CompilerGenerated]
			get
			{
				return <Period>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Period>k__BackingField == value))
				{
					<Period>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Period);
				}
			}
		} = 0.0;


		public ObservableCollection<FrameDetail> FrameDetails
		{
			[CompilerGenerated]
			get
			{
				return <FrameDetails>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<FrameDetails>k__BackingField, value))
				{
					<FrameDetails>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrameDetails);
				}
			}
		} = new ObservableCollection<FrameDetail>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class FrameDetail : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Checked>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StartBit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BitLen>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Factor>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Offset>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Multiplex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private OrderBy_Can <OrderBy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Unit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Signed>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Content>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		public bool Checked
		{
			[CompilerGenerated]
			get
			{
				return <Checked>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Checked>k__BackingField != value)
				{
					<Checked>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Checked);
				}
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		public int StartBit
		{
			[CompilerGenerated]
			get
			{
				return <StartBit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StartBit>k__BackingField != value)
				{
					<StartBit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartBit);
				}
			}
		}

		public int BitLen
		{
			[CompilerGenerated]
			get
			{
				return <BitLen>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BitLen>k__BackingField != value)
				{
					<BitLen>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BitLen);
				}
			}
		}

		public double Factor
		{
			[CompilerGenerated]
			get
			{
				return <Factor>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Factor>k__BackingField == value))
				{
					<Factor>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Factor);
				}
			}
		} = 0.0;


		public double Offset
		{
			[CompilerGenerated]
			get
			{
				return <Offset>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Offset>k__BackingField == value))
				{
					<Offset>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Offset);
				}
			}
		} = 0.0;


		public string Multiplex
		{
			[CompilerGenerated]
			get
			{
				return <Multiplex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Multiplex>k__BackingField, value, StringComparison.Ordinal))
				{
					<Multiplex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Multiplex);
				}
			}
		}

		public OrderBy_Can OrderBy
		{
			[CompilerGenerated]
			get
			{
				return <OrderBy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<OrderBy>k__BackingField != value)
				{
					<OrderBy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OrderBy);
				}
			}
		}

		public string Unit
		{
			[CompilerGenerated]
			get
			{
				return <Unit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Unit>k__BackingField, value, StringComparison.Ordinal))
				{
					<Unit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Unit);
				}
			}
		}

		public bool Signed
		{
			[CompilerGenerated]
			get
			{
				return <Signed>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Signed>k__BackingField != value)
				{
					<Signed>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Signed);
				}
			}
		}

		public string Content
		{
			[CompilerGenerated]
			get
			{
				return <Content>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Content>k__BackingField, value, StringComparison.Ordinal))
				{
					<Content>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Content);
				}
			}
		}

		[BsonIgnore]
		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class GuidingProcessDetail : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Key>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		private bool _IsChanged;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<GuidingAction> <Actions>k__BackingField;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return <Key>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Key>k__BackingField, value, StringComparison.Ordinal))
				{
					<Key>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Key);
				}
			}
		}

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					OnValueChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsChanged
		{
			get
			{
				try
				{
					return _IsChanged;
				}
				finally
				{
					_IsChanged = false;
				}
			}
		}

		public ObservableCollection<GuidingAction> Actions
		{
			[CompilerGenerated]
			get
			{
				return <Actions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Actions>k__BackingField, value))
				{
					<Actions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Actions);
				}
			}
		} = new ObservableCollection<GuidingAction>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnValueChanged()
		{
			_IsChanged = !string.IsNullOrWhiteSpace(Value);
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class GuidingAction : BaseCondition
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Instruction> <Instructions>k__BackingField;

		public ObservableCollection<Instruction> Instructions
		{
			[CompilerGenerated]
			get
			{
				return <Instructions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Instructions>k__BackingField, value))
				{
					<Instructions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Instructions);
				}
			}
		} = new ObservableCollection<Instruction>();

	}
	public class JumpCondition : BaseCondition
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Step <JumpToStep_True>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Step <JumpToStep_False>k__BackingField;

		public Step JumpToStep_True
		{
			[CompilerGenerated]
			get
			{
				return <JumpToStep_True>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<JumpToStep_True>k__BackingField, value))
				{
					<JumpToStep_True>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.JumpToStep_True);
				}
			}
		}

		public Step JumpToStep_False
		{
			[CompilerGenerated]
			get
			{
				return <JumpToStep_False>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<JumpToStep_False>k__BackingField, value))
				{
					<JumpToStep_False>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.JumpToStep_False);
				}
			}
		}
	}
	public class LoopCondition : BaseCondition
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <LoopLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <Timeout>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Frequency>k__BackingField;

		public int? LoopLimit
		{
			[CompilerGenerated]
			get
			{
				return <LoopLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<LoopLimit>k__BackingField, value))
				{
					<LoopLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LoopLimit);
				}
			}
		}

		public int? Timeout
		{
			[CompilerGenerated]
			get
			{
				return <Timeout>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Timeout>k__BackingField, value))
				{
					<Timeout>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Timeout);
				}
			}
		}

		public int Frequency
		{
			[CompilerGenerated]
			get
			{
				return <Frequency>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Frequency>k__BackingField != value)
				{
					<Frequency>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Frequency);
				}
			}
		}
	}
	public class MountCanDevice
	{
		public string DeviceId { get; set; }

		public int BindChan { get; set; } = 1;


		public string DBCId { get; set; }

		public string MapName { get; set; }
	}
	public class Step : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Enable>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Method>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Params>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Instruction> <Instructions>k__BackingField;

		public string StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		public int StepIndex
		{
			[CompilerGenerated]
			get
			{
				return <StepIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepIndex>k__BackingField != value)
				{
					<StepIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepIndex);
				}
			}
		}

		public bool Enable
		{
			[CompilerGenerated]
			get
			{
				return <Enable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Enable>k__BackingField != value)
				{
					<Enable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Enable);
				}
			}
		}

		public string Method
		{
			[CompilerGenerated]
			get
			{
				return <Method>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Method>k__BackingField, value, StringComparison.Ordinal))
				{
					<Method>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Method);
				}
			}
		}

		public string Params
		{
			[CompilerGenerated]
			get
			{
				return <Params>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Params>k__BackingField, value, StringComparison.Ordinal))
				{
					<Params>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Params);
				}
			}
		}

		public ObservableCollection<Instruction> Instructions
		{
			[CompilerGenerated]
			get
			{
				return <Instructions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Instructions>k__BackingField, value))
				{
					<Instructions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Instructions);
				}
			}
		} = new ObservableCollection<Instruction>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	[Entity.Models.Description("变量")]
	public class Variable : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Key>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DisplayName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UploadName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CusValFormula>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <OriVal>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Val>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Unit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AnalyzeMethod>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Formula>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Reserved>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsUpload>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ErrInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ComparisonInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<BaseCondition> <JudgmentConditions>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsExpanded>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsChecked>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <HasKey>k__BackingField;

		[Entity.Models.Description("变量ID")]
		public string Key
		{
			[CompilerGenerated]
			get
			{
				return <Key>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Key>k__BackingField, value, StringComparison.Ordinal))
				{
					<Key>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsStandVariable);
					OnKeyChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Key);
				}
			}
		}

		[Entity.Models.Description("显示名称")]
		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return <DisplayName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DisplayName>k__BackingField, value, StringComparison.Ordinal))
				{
					<DisplayName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisplayName);
				}
			}
		}

		[Entity.Models.Description("数据上传名称")]
		public string UploadName
		{
			[CompilerGenerated]
			get
			{
				return <UploadName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UploadName>k__BackingField, value, StringComparison.Ordinal))
				{
					<UploadName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UploadName);
				}
			}
		}

		[Entity.Models.Description("自定义变量组合公式")]
		public string CusValFormula
		{
			[CompilerGenerated]
			get
			{
				return <CusValFormula>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CusValFormula>k__BackingField, value, StringComparison.Ordinal))
				{
					<CusValFormula>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CusValFormula);
				}
			}
		}

		[Entity.Models.Description("原始值")]
		public string OriVal
		{
			[CompilerGenerated]
			get
			{
				return <OriVal>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<OriVal>k__BackingField, value, StringComparison.Ordinal))
				{
					<OriVal>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OriVal);
				}
			}
		}

		[Entity.Models.Description("值")]
		public string Val
		{
			[CompilerGenerated]
			get
			{
				return <Val>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Val>k__BackingField, value, StringComparison.Ordinal))
				{
					<Val>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Val);
				}
			}
		}

		[Entity.Models.Description("单位")]
		public string Unit
		{
			[CompilerGenerated]
			get
			{
				return <Unit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Unit>k__BackingField, value, StringComparison.Ordinal))
				{
					<Unit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Unit);
				}
			}
		}

		[Entity.Models.Description("解析方式")]
		public string AnalyzeMethod
		{
			[CompilerGenerated]
			get
			{
				return <AnalyzeMethod>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AnalyzeMethod>k__BackingField, value, StringComparison.Ordinal))
				{
					<AnalyzeMethod>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AnalyzeMethod);
				}
			}
		}

		[Entity.Models.Description("变量公式")]
		public string Formula
		{
			[CompilerGenerated]
			get
			{
				return <Formula>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Formula>k__BackingField, value, StringComparison.Ordinal))
				{
					<Formula>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Formula);
				}
			}
		}

		[Entity.Models.Description("保留小数")]
		public string Reserved
		{
			[CompilerGenerated]
			get
			{
				return <Reserved>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Reserved>k__BackingField, value, StringComparison.Ordinal))
				{
					<Reserved>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserved);
				}
			}
		} = "f2";


		[Entity.Models.Description("是否显示")]
		public bool IsDisplay
		{
			[CompilerGenerated]
			get
			{
				return <IsDisplay>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsDisplay>k__BackingField != value)
				{
					<IsDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsDisplay);
				}
			}
		} = true;


		public bool IsUpload
		{
			[CompilerGenerated]
			get
			{
				return <IsUpload>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsUpload>k__BackingField != value)
				{
					<IsUpload>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsUpload);
				}
			}
		} = true;


		[BsonIgnore]
		public string ErrInfo
		{
			[CompilerGenerated]
			get
			{
				return <ErrInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ErrInfo>k__BackingField, value, StringComparison.Ordinal))
				{
					<ErrInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ErrInfo);
				}
			}
		}

		[BsonIgnore]
		public string ComparisonInfo
		{
			[CompilerGenerated]
			get
			{
				return <ComparisonInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ComparisonInfo>k__BackingField, value, StringComparison.Ordinal))
				{
					<ComparisonInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ComparisonInfo);
				}
			}
		}

		public ObservableCollection<BaseCondition> JudgmentConditions
		{
			[CompilerGenerated]
			get
			{
				return <JudgmentConditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<JudgmentConditions>k__BackingField, value))
				{
					<JudgmentConditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasJudgmentCondition);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.JudgmentConditions);
				}
			}
		} = new ObservableCollection<BaseCondition>();


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsExpanded
		{
			[CompilerGenerated]
			get
			{
				return <IsExpanded>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsExpanded>k__BackingField != value)
				{
					<IsExpanded>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsExpanded);
				}
			}
		} = false;


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsChecked
		{
			[CompilerGenerated]
			get
			{
				return <IsChecked>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsChecked>k__BackingField != value)
				{
					<IsChecked>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsChecked);
				}
			}
		} = false;


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool HasKey
		{
			[CompilerGenerated]
			get
			{
				return <HasKey>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<HasKey>k__BackingField != value)
				{
					<HasKey>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasKey);
				}
			}
		} = false;


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsStandVariable => !string.IsNullOrWhiteSpace(Key);

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool HasJudgmentCondition => JudgmentConditions.Any() && !string.IsNullOrWhiteSpace(JudgmentConditions.First().Condition);

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnKeyChanged()
		{
			DisplayName = Key;
			HasKey = !string.IsNullOrWhiteSpace(Key);
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	[System.ComponentModel.Description("动作权限")]
	public class ActionEntity : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Action>k__BackingField;

		[JsonProperty("action")]
		public string Action
		{
			[CompilerGenerated]
			get
			{
				return <Action>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Action>k__BackingField, value, StringComparison.Ordinal))
				{
					<Action>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Action);
				}
			}
		}
	}
	public class AlarmSignal : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<AlarmSignalDetail> <AlarmSignals>k__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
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

		public ObservableCollection<AlarmSignalDetail> AlarmSignals
		{
			[CompilerGenerated]
			get
			{
				return <AlarmSignals>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<AlarmSignals>k__BackingField, value))
				{
					<AlarmSignals>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AlarmSignals);
				}
			}
		} = new ObservableCollection<AlarmSignalDetail>();

	}
	public class AlarmSignalDetail : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ReadAddress>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DataType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DefaultValue>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Dictionary<string, string> <SignalInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <HistoryKey>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DisplayValue>k__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		public string ReadAddress
		{
			[CompilerGenerated]
			get
			{
				return <ReadAddress>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ReadAddress>k__BackingField, value, StringComparison.Ordinal))
				{
					<ReadAddress>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ReadAddress);
				}
			}
		}

		public string DataType
		{
			[CompilerGenerated]
			get
			{
				return <DataType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DataType>k__BackingField, value, StringComparison.Ordinal))
				{
					<DataType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataType);
				}
			}
		}

		public string DefaultValue
		{
			[CompilerGenerated]
			get
			{
				return <DefaultValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DefaultValue>k__BackingField, value, StringComparison.Ordinal))
				{
					<DefaultValue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DefaultValue);
				}
			}
		}

		public Dictionary<string, string> SignalInfo
		{
			[CompilerGenerated]
			get
			{
				return <SignalInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<SignalInfo>k__BackingField, value))
				{
					<SignalInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SignalInfo);
				}
			}
		} = new Dictionary<string, string>();


		[BsonIgnore]
		public string HistoryKey
		{
			[CompilerGenerated]
			get
			{
				return <HistoryKey>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<HistoryKey>k__BackingField, value, StringComparison.Ordinal))
				{
					<HistoryKey>k__BackingField = value;
					OnHistoryKeyChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HistoryKey);
				}
			}
		}

		[BsonIgnore]
		public bool IsDisplay
		{
			[CompilerGenerated]
			get
			{
				return <IsDisplay>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsDisplay>k__BackingField != value)
				{
					<IsDisplay>k__BackingField = value;
					OnIsDisplayChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsDisplay);
				}
			}
		}

		[BsonIgnore]
		public string DisplayValue
		{
			[CompilerGenerated]
			get
			{
				return <DisplayValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DisplayValue>k__BackingField, value, StringComparison.Ordinal))
				{
					<DisplayValue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisplayValue);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnHistoryKeyChanged()
		{
			IsDisplay = !string.IsNullOrWhiteSpace(HistoryKey) && !(HistoryKey == DefaultValue);
		}

		private void OnIsDisplayChanged()
		{
			if (SignalInfo.TryGetValue(HistoryKey, out var value))
			{
				DisplayValue = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + value;
				return;
			}
			DisplayValue = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}] {Name} Read error. Value:{HistoryKey}";
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class BaseEntity : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObjectId <_id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <CreateTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsChecked>k__BackingField;

		[Entity.Models.Description("Id")]
		[BsonId]
		[JsonProperty("ID")]
		[Newtonsoft.Json.JsonIgnore]
		public ObjectId _id
		{
			[CompilerGenerated]
			get
			{
				return <_id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<_id>k__BackingField == value))
				{
					<_id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BlockId);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Time);
					<>OnPropertyChanged(<>PropertyChangedEventArgs._id);
				}
			}
		} = ObjectId.GenerateNewId();


		[BsonIgnore]
		public string BlockId
		{
			get
			{
				return _id.ToString();
			}
			set
			{
				if (!string.Equals(BlockId, value, StringComparison.Ordinal))
				{
					_id = new ObjectId(value);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BlockId);
				}
			}
		}

		[Entity.Models.Description("创建时间")]
		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
		public DateTime CreateTime
		{
			[CompilerGenerated]
			get
			{
				return <CreateTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<CreateTime>k__BackingField, value))
				{
					<CreateTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CreateTime);
				}
			}
		} = DateTime.Now;


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public DateTime Time => _id.CreationTime;

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsChecked
		{
			[CompilerGenerated]
			get
			{
				return <IsChecked>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsChecked>k__BackingField != value)
				{
					<IsChecked>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsChecked);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public override bool Equals(object obj)
		{
			if (!(obj is BaseEntity baseEntity))
			{
				return false;
			}
			return baseEntity._id == _id;
		}

		public override int GetHashCode()
		{
			return _id.GetHashCode();
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class BurnRobot : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DriverFilePath>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<FilePath> <CalibrationsFliePath>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<FilePath> <AppsFilePath>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CarType <CurrCarType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StartId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <EndId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AllSendId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Visibility>k__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		public string DriverFilePath
		{
			[CompilerGenerated]
			get
			{
				return <DriverFilePath>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DriverFilePath>k__BackingField, value, StringComparison.Ordinal))
				{
					<DriverFilePath>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DriverFilePath);
				}
			}
		}

		public ObservableCollection<FilePath> CalibrationsFliePath
		{
			[CompilerGenerated]
			get
			{
				return <CalibrationsFliePath>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CalibrationsFliePath>k__BackingField, value))
				{
					<CalibrationsFliePath>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CalibrationsFliePath);
				}
			}
		} = new ObservableCollection<FilePath>();


		public ObservableCollection<FilePath> AppsFilePath
		{
			[CompilerGenerated]
			get
			{
				return <AppsFilePath>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<AppsFilePath>k__BackingField, value))
				{
					<AppsFilePath>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AppsFilePath);
				}
			}
		} = new ObservableCollection<FilePath>();


		public CarType CurrCarType
		{
			[CompilerGenerated]
			get
			{
				return <CurrCarType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CurrCarType>k__BackingField != value)
				{
					<CurrCarType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrCarType);
				}
			}
		} = CarType.FAW_pp23;


		public string StartId
		{
			[CompilerGenerated]
			get
			{
				return <StartId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StartId>k__BackingField, value, StringComparison.Ordinal))
				{
					<StartId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartId);
				}
			}
		}

		public string EndId
		{
			[CompilerGenerated]
			get
			{
				return <EndId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<EndId>k__BackingField, value, StringComparison.Ordinal))
				{
					<EndId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndId);
				}
			}
		}

		public string AllSendId
		{
			[CompilerGenerated]
			get
			{
				return <AllSendId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AllSendId>k__BackingField, value, StringComparison.Ordinal))
				{
					<AllSendId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AllSendId);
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

		[BsonIgnore]
		public bool Visibility
		{
			[CompilerGenerated]
			get
			{
				return <Visibility>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Visibility>k__BackingField != value)
				{
					<Visibility>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Visibility);
				}
			}
		}
	}
	public class FilePath : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Path>k__BackingField;

		public string Path
		{
			[CompilerGenerated]
			get
			{
				return <Path>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Path>k__BackingField, value, StringComparison.Ordinal))
				{
					<Path>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Path);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ChannelStateInfo : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StationName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ChannelIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SchemeName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private StationState <StationRunState>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private StationState <StationAbnormalState>k__BackingField;

		public string StationName
		{
			[CompilerGenerated]
			get
			{
				return <StationName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StationName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StationName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StationName);
				}
			}
		}

		public int ChannelIndex
		{
			[CompilerGenerated]
			get
			{
				return <ChannelIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChannelIndex>k__BackingField != value)
				{
					<ChannelIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannelIndex);
				}
			}
		}

		public string SchemeName
		{
			[CompilerGenerated]
			get
			{
				return <SchemeName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SchemeName>k__BackingField, value, StringComparison.Ordinal))
				{
					<SchemeName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SchemeName);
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

		[Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
		[BsonRepresentation(BsonType.String)]
		public StationState StationRunState
		{
			[CompilerGenerated]
			get
			{
				return <StationRunState>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StationRunState>k__BackingField != value)
				{
					<StationRunState>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StationRunState);
				}
			}
		}

		public StationState StationAbnormalState
		{
			[CompilerGenerated]
			get
			{
				return <StationAbnormalState>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StationAbnormalState>k__BackingField != value)
				{
					<StationAbnormalState>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StationAbnormalState);
				}
			}
		}
	}
	public class ChargeCycleDataReport : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <HostName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChanName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CycleNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <SetpNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DisChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DisChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Resistance>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ConstantCurrentThan>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ConstantVolatgeThan>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeMeanVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeMeanVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <AttenuationRation>k__BackingField;

		public string HostName
		{
			[CompilerGenerated]
			get
			{
				return <HostName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<HostName>k__BackingField, value, StringComparison.Ordinal))
				{
					<HostName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HostName);
				}
			}
		}

		public string ChanName
		{
			[CompilerGenerated]
			get
			{
				return <ChanName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChanName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChanName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanName);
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

		public int CycleNum
		{
			[CompilerGenerated]
			get
			{
				return <CycleNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CycleNum>k__BackingField != value)
				{
					<CycleNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycleNum);
				}
			}
		}

		public int SetpNum
		{
			[CompilerGenerated]
			get
			{
				return <SetpNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<SetpNum>k__BackingField != value)
				{
					<SetpNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SetpNum);
				}
			}
		}

		public double ChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <ChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeCapacity>k__BackingField == value))
				{
					<ChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCapacityRatio);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCapacity);
				}
			}
		}

		public double DisChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <DisChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DisChargeCapacity>k__BackingField == value))
				{
					<DisChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCapacityRatio);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisChargeCapacity);
				}
			}
		}

		public double ChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <ChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeEnergy>k__BackingField == value))
				{
					<ChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeEnergyRatio);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeEnergy);
				}
			}
		}

		public double DisChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <DisChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DisChargeEnergy>k__BackingField == value))
				{
					<DisChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeEnergyRatio);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisChargeEnergy);
				}
			}
		}

		public double Resistance
		{
			[CompilerGenerated]
			get
			{
				return <Resistance>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Resistance>k__BackingField == value))
				{
					<Resistance>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Resistance);
				}
			}
		}

		public double ConstantCurrentThan
		{
			[CompilerGenerated]
			get
			{
				return <ConstantCurrentThan>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ConstantCurrentThan>k__BackingField == value))
				{
					<ConstantCurrentThan>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ConstantCurrentThan);
				}
			}
		}

		public double ConstantVolatgeThan
		{
			[CompilerGenerated]
			get
			{
				return <ConstantVolatgeThan>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ConstantVolatgeThan>k__BackingField == value))
				{
					<ConstantVolatgeThan>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ConstantVolatgeThan);
				}
			}
		}

		public double DischargeTime
		{
			[CompilerGenerated]
			get
			{
				return <DischargeTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeTime>k__BackingField == value))
				{
					<DischargeTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeTimeDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeTime);
				}
			}
		}

		public string DischargeTimeDisplay => DischargeTime.TimeConvert();

		public double ChargeTime
		{
			[CompilerGenerated]
			get
			{
				return <ChargeTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeTime>k__BackingField == value))
				{
					<ChargeTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeTimeDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeTime);
				}
			}
		}

		public string ChargeTimeDisplay => ChargeTime.TimeConvert();

		public double ChargeCapacityRatio => Math.Round(DisChargeCapacity / ChargeCapacity * 100.0, 2);

		public double ChargeEnergyRatio => Math.Round(DisChargeEnergy / ChargeEnergy * 100.0, 2);

		public double DischargeMeanVoltage
		{
			[CompilerGenerated]
			get
			{
				return <DischargeMeanVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeMeanVoltage>k__BackingField == value))
				{
					<DischargeMeanVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeMeanVoltage);
				}
			}
		}

		public double ChargeMeanVoltage
		{
			[CompilerGenerated]
			get
			{
				return <ChargeMeanVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeMeanVoltage>k__BackingField == value))
				{
					<ChargeMeanVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeMeanVoltage);
				}
			}
		}

		public double AttenuationRation
		{
			[CompilerGenerated]
			get
			{
				return <AttenuationRation>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<AttenuationRation>k__BackingField == value))
				{
					<AttenuationRation>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AttenuationRation);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ChargeDataReport : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <HostName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChanName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SchemeName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <EndTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Status>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Key>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_CAN>k__BackingField;

		public string HostName
		{
			[CompilerGenerated]
			get
			{
				return <HostName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<HostName>k__BackingField, value, StringComparison.Ordinal))
				{
					<HostName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HostName);
				}
			}
		}

		public string ChanName
		{
			[CompilerGenerated]
			get
			{
				return <ChanName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChanName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChanName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanName);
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

		public string SchemeName
		{
			[CompilerGenerated]
			get
			{
				return <SchemeName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SchemeName>k__BackingField, value, StringComparison.Ordinal))
				{
					<SchemeName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SchemeName);
				}
			}
		}

		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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

		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
		public DateTime EndTime
		{
			[CompilerGenerated]
			get
			{
				return <EndTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<EndTime>k__BackingField, value))
				{
					<EndTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
				}
			}
		}

		public int Status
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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Status);
				}
			}
		}

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return <Key>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Key>k__BackingField, value, StringComparison.Ordinal))
				{
					<Key>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Key);
				}
			}
		}

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		public string Index_CAN
		{
			[CompilerGenerated]
			get
			{
				return <Index_CAN>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Index_CAN>k__BackingField, value, StringComparison.Ordinal))
				{
					<Index_CAN>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index_CAN);
				}
			}
		}
	}
	public class ChargeDeviceMapping : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DeviceViewModel <ChargeDevice>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MappingMaster>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MappingName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <EnablePeripheral>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<ChargePeripheral> <PeripheralDevices>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Category>k__BackingField;

		public DeviceViewModel ChargeDevice
		{
			[CompilerGenerated]
			get
			{
				return <ChargeDevice>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChargeDevice>k__BackingField, value))
				{
					<ChargeDevice>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeDevice);
				}
			}
		}

		public string MappingMaster
		{
			[CompilerGenerated]
			get
			{
				return <MappingMaster>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MappingMaster>k__BackingField, value, StringComparison.Ordinal))
				{
					<MappingMaster>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MappingMaster);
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

		public bool EnablePeripheral
		{
			[CompilerGenerated]
			get
			{
				return <EnablePeripheral>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<EnablePeripheral>k__BackingField != value)
				{
					<EnablePeripheral>k__BackingField = value;
					OnEnablePeripheralChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EnablePeripheral);
				}
			}
		}

		public ObservableCollection<ChargePeripheral> PeripheralDevices
		{
			[CompilerGenerated]
			get
			{
				return <PeripheralDevices>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<PeripheralDevices>k__BackingField, value))
				{
					<PeripheralDevices>k__BackingField = value;
					OnPeripheralDevicesChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PeripheralDevices);
				}
			}
		} = new ObservableCollection<ChargePeripheral>();


		public string Category
		{
			[CompilerGenerated]
			get
			{
				return <Category>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Category>k__BackingField, value, StringComparison.Ordinal))
				{
					<Category>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Category);
				}
			}
		}

		private void OnEnablePeripheralChanged()
		{
			if (!EnablePeripheral)
			{
				PeripheralDevices.Clear();
			}
		}

		private void OnPeripheralDevicesChanged()
		{
			EnablePeripheral = PeripheralDevices.Any();
		}
	}
	public class ChargeInfoLog : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Message>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

		public string Message
		{
			[CompilerGenerated]
			get
			{
				return <Message>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Message>k__BackingField, value, StringComparison.Ordinal))
				{
					<Message>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Message);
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
		}
	}
	public class ChargeInstructionCondition : BaseCondition
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Instruction <Instruction>k__BackingField;

		public Instruction Instruction
		{
			[CompilerGenerated]
			get
			{
				return <Instruction>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Instruction>k__BackingField, value))
				{
					<Instruction>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Instruction);
				}
			}
		}
	}
	public class ChargeLoopLayerReport : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UnitNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChanNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CycleNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepIndex_FK>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChargeTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DischargeTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <BegingTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <EndTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DisChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <InternalResistance>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargingMedianVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargingMedianVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<SimpleModel> <ChargeExtDataReport>k__BackingField;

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
		}

		public string UnitNum
		{
			[CompilerGenerated]
			get
			{
				return <UnitNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UnitNum>k__BackingField, value, StringComparison.Ordinal))
				{
					<UnitNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UnitNum);
				}
			}
		}

		public string ChanNum
		{
			[CompilerGenerated]
			get
			{
				return <ChanNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChanNum>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChanNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanNum);
				}
			}
		}

		public int CycleNum
		{
			[CompilerGenerated]
			get
			{
				return <CycleNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CycleNum>k__BackingField != value)
				{
					<CycleNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycleNum);
				}
			}
		}

		public string StepIndex_FK
		{
			[CompilerGenerated]
			get
			{
				return <StepIndex_FK>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepIndex_FK>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepIndex_FK>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepIndex_FK);
				}
			}
		}

		public string ChargeTime
		{
			[CompilerGenerated]
			get
			{
				return <ChargeTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChargeTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChargeTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeTime);
				}
			}
		}

		public string DischargeTime
		{
			[CompilerGenerated]
			get
			{
				return <DischargeTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DischargeTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<DischargeTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeTime);
				}
			}
		}

		public DateTime BegingTime
		{
			[CompilerGenerated]
			get
			{
				return <BegingTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<BegingTime>k__BackingField, value))
				{
					<BegingTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BegingTime);
				}
			}
		}

		public DateTime EndTime
		{
			[CompilerGenerated]
			get
			{
				return <EndTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<EndTime>k__BackingField, value))
				{
					<EndTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
				}
			}
		}

		public double ChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <ChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeCapacity>k__BackingField == value))
				{
					<ChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeDischargeEfficiency);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCapacity);
				}
			}
		}

		public double DischargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <DischargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeCapacity>k__BackingField == value))
				{
					<DischargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeDischargeEfficiency);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeCapacity);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double ChargeDischargeEfficiency => DischargeCapacity / ChargeCapacity;

		public double ChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <ChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeEnergy>k__BackingField == value))
				{
					<ChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeDischargeEnergyEfficiency);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeEnergy);
				}
			}
		}

		public double DisChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <DisChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DisChargeEnergy>k__BackingField == value))
				{
					<DisChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeDischargeEnergyEfficiency);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisChargeEnergy);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double ChargeDischargeEnergyEfficiency => DisChargeEnergy / ChargeEnergy;

		public double InternalResistance
		{
			[CompilerGenerated]
			get
			{
				return <InternalResistance>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<InternalResistance>k__BackingField == value))
				{
					<InternalResistance>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.InternalResistance);
				}
			}
		}

		public double ChargingMedianVoltage
		{
			[CompilerGenerated]
			get
			{
				return <ChargingMedianVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargingMedianVoltage>k__BackingField == value))
				{
					<ChargingMedianVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargingMedianVoltage);
				}
			}
		}

		public double DischargingMedianVoltage
		{
			[CompilerGenerated]
			get
			{
				return <DischargingMedianVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargingMedianVoltage>k__BackingField == value))
				{
					<DischargingMedianVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargingMedianVoltage);
				}
			}
		}

		public List<SimpleModel> ChargeExtDataReport
		{
			[CompilerGenerated]
			get
			{
				return <ChargeExtDataReport>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChargeExtDataReport>k__BackingField, value))
				{
					<ChargeExtDataReport>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeExtDataReport);
				}
			}
		} = new List<SimpleModel>();

	}
	public class ChargeScheme : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SchemeName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <PN>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BarcodeRule>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Category>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChargeSteps>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<MountCanDevice> <MountCanDevices>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<VariableDBC> <VariableDBCs>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<ChargeInstructionCondition> <ChargeInstructionConditions>k__BackingField;

		public string SchemeName
		{
			[CompilerGenerated]
			get
			{
				return <SchemeName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SchemeName>k__BackingField, value, StringComparison.Ordinal))
				{
					<SchemeName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SchemeName);
				}
			}
		}

		public string PN
		{
			[CompilerGenerated]
			get
			{
				return <PN>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<PN>k__BackingField, value, StringComparison.Ordinal))
				{
					<PN>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PN);
				}
			}
		}

		public string BarcodeRule
		{
			[CompilerGenerated]
			get
			{
				return <BarcodeRule>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BarcodeRule>k__BackingField, value, StringComparison.Ordinal))
				{
					<BarcodeRule>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BarcodeRule);
				}
			}
		}

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return <Category>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Category>k__BackingField, value, StringComparison.Ordinal))
				{
					<Category>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Category);
				}
			}
		}

		public string ChargeSteps
		{
			[CompilerGenerated]
			get
			{
				return <ChargeSteps>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChargeSteps>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChargeSteps>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeSteps);
				}
			}
		}

		public ObservableCollection<MountCanDevice> MountCanDevices
		{
			[CompilerGenerated]
			get
			{
				return <MountCanDevices>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<MountCanDevices>k__BackingField, value))
				{
					<MountCanDevices>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MountCanDevices);
				}
			}
		} = new ObservableCollection<MountCanDevice>();


		public List<VariableDBC> VariableDBCs
		{
			[CompilerGenerated]
			get
			{
				return <VariableDBCs>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<VariableDBCs>k__BackingField, value))
				{
					<VariableDBCs>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VariableDBCs);
				}
			}
		} = new List<VariableDBC>();


		public ObservableCollection<ChargeInstructionCondition> ChargeInstructionConditions
		{
			[CompilerGenerated]
			get
			{
				return <ChargeInstructionConditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChargeInstructionConditions>k__BackingField, value))
				{
					<ChargeInstructionConditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeInstructionConditions);
				}
			}
		} = new ObservableCollection<ChargeInstructionCondition>();

	}
	public class VariableDBC
	{
		public string OriginalName { get; set; }

		public string DisplayName { get; set; }
	}
	public class ChargeStepDataReport : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <HostName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChanName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_PK>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Index>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CycleNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeStepType <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private long <StepTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <BegingTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <EndTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Capacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Energy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <InternalResistance>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BeginVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EndVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BeginCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EndCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BeginTemperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EndTemperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <MeanVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <AverageVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<SimpleModel> <ChargeExtDataReport>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <TotalCapacity>k__BackingField;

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

		public string HostName
		{
			[CompilerGenerated]
			get
			{
				return <HostName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<HostName>k__BackingField, value, StringComparison.Ordinal))
				{
					<HostName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HostName);
				}
			}
		}

		public string ChanName
		{
			[CompilerGenerated]
			get
			{
				return <ChanName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChanName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChanName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanName);
				}
			}
		}

		public string Index_PK
		{
			[CompilerGenerated]
			get
			{
				return <Index_PK>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Index_PK>k__BackingField, value, StringComparison.Ordinal))
				{
					<Index_PK>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index_PK);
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
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return <Index>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Index>k__BackingField != value)
				{
					<Index>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index);
				}
			}
		}

		public int CycleNum
		{
			[CompilerGenerated]
			get
			{
				return <CycleNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CycleNum>k__BackingField != value)
				{
					<CycleNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycleNum);
				}
			}
		}

		public int StepIndex
		{
			[CompilerGenerated]
			get
			{
				return <StepIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepIndex>k__BackingField != value)
				{
					<StepIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepIndex);
				}
			}
		}

		public ChargeStepType StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepName>k__BackingField != value)
				{
					<StepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		public long StepTime
		{
			[CompilerGenerated]
			get
			{
				return <StepTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepTime>k__BackingField != value)
				{
					<StepTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepTimeDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepTime);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string StepTimeDisplay => StepTime.TimeConvert();

		public DateTime BegingTime
		{
			[CompilerGenerated]
			get
			{
				return <BegingTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<BegingTime>k__BackingField, value))
				{
					<BegingTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BegingTime);
				}
			}
		}

		public DateTime EndTime
		{
			[CompilerGenerated]
			get
			{
				return <EndTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<EndTime>k__BackingField, value))
				{
					<EndTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
				}
			}
		}

		public double Capacity
		{
			[CompilerGenerated]
			get
			{
				return <Capacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Capacity>k__BackingField == value))
				{
					<Capacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Capacity);
				}
			}
		}

		public double Energy
		{
			[CompilerGenerated]
			get
			{
				return <Energy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Energy>k__BackingField == value))
				{
					<Energy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Energy);
				}
			}
		}

		public double InternalResistance
		{
			[CompilerGenerated]
			get
			{
				return <InternalResistance>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<InternalResistance>k__BackingField == value))
				{
					<InternalResistance>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.InternalResistance);
				}
			}
		}

		public double BeginVoltage
		{
			[CompilerGenerated]
			get
			{
				return <BeginVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BeginVoltage>k__BackingField == value))
				{
					<BeginVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OCV);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BeginVoltage);
				}
			}
		}

		public double EndVoltage
		{
			[CompilerGenerated]
			get
			{
				return <EndVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EndVoltage>k__BackingField == value))
				{
					<EndVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndVoltage);
				}
			}
		}

		public double BeginCurrent
		{
			[CompilerGenerated]
			get
			{
				return <BeginCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BeginCurrent>k__BackingField == value))
				{
					<BeginCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BeginCurrent);
				}
			}
		}

		public double EndCurrent
		{
			[CompilerGenerated]
			get
			{
				return <EndCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EndCurrent>k__BackingField == value))
				{
					<EndCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndCurrent);
				}
			}
		}

		public double BeginTemperature
		{
			[CompilerGenerated]
			get
			{
				return <BeginTemperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BeginTemperature>k__BackingField == value))
				{
					<BeginTemperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BeginTemperature);
				}
			}
		}

		public double EndTemperature
		{
			[CompilerGenerated]
			get
			{
				return <EndTemperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EndTemperature>k__BackingField == value))
				{
					<EndTemperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTemperature);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double OCV => BeginVoltage;

		public double MeanVoltage
		{
			[CompilerGenerated]
			get
			{
				return <MeanVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<MeanVoltage>k__BackingField == value))
				{
					<MeanVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MeanVoltage);
				}
			}
		}

		public double AverageVoltage
		{
			[CompilerGenerated]
			get
			{
				return <AverageVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<AverageVoltage>k__BackingField == value))
				{
					<AverageVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AverageVoltage);
				}
			}
		}

		public List<SimpleModel> ChargeExtDataReport
		{
			[CompilerGenerated]
			get
			{
				return <ChargeExtDataReport>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChargeExtDataReport>k__BackingField, value))
				{
					<ChargeExtDataReport>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeExtDataReport);
				}
			}
		} = new List<SimpleModel>();


		public double TotalCapacity
		{
			[CompilerGenerated]
			get
			{
				return <TotalCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<TotalCapacity>k__BackingField == value))
				{
					<TotalCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalCapacity);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ChargeStepDetailDataReport : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <HostName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChanName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepExecuteIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CycleNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeStepType <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Index>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <DateTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StepTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Interval>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StepCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StepEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DCIR>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <InternalResistance>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ExecuteLog>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<SimpleModel> <ChargeExtDataReport>k__BackingField;

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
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

		public string HostName
		{
			[CompilerGenerated]
			get
			{
				return <HostName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<HostName>k__BackingField, value, StringComparison.Ordinal))
				{
					<HostName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HostName);
				}
			}
		}

		public string ChanName
		{
			[CompilerGenerated]
			get
			{
				return <ChanName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChanName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChanName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanName);
				}
			}
		}

		public int StepExecuteIndex
		{
			[CompilerGenerated]
			get
			{
				return <StepExecuteIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepExecuteIndex>k__BackingField != value)
				{
					<StepExecuteIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepExecuteIndex);
				}
			}
		}

		public int StepIndex
		{
			[CompilerGenerated]
			get
			{
				return <StepIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepIndex>k__BackingField != value)
				{
					<StepIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepIndex);
				}
			}
		}

		public int CycleNum
		{
			[CompilerGenerated]
			get
			{
				return <CycleNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CycleNum>k__BackingField != value)
				{
					<CycleNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycleNum);
				}
			}
		}

		public ChargeStepType StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepName>k__BackingField != value)
				{
					<StepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsCharge);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepChargeCapacity);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Capacity);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepChargeEnergy);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Energy);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsDischarge);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepDischargeCapacity);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepDischargeEnergy);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return <Index>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Index>k__BackingField != value)
				{
					<Index>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index);
				}
			}
		}

		public DateTime DateTime
		{
			[CompilerGenerated]
			get
			{
				return <DateTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<DateTime>k__BackingField, value))
				{
					<DateTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DateTime);
				}
			}
		}

		public double StepTime
		{
			[CompilerGenerated]
			get
			{
				return <StepTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StepTime>k__BackingField == value))
				{
					<StepTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepTimeDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepTime);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string StepTimeDisplay => StepTime.TimeConvert();

		public string Interval
		{
			[CompilerGenerated]
			get
			{
				return <Interval>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Interval>k__BackingField, value, StringComparison.Ordinal))
				{
					<Interval>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Interval);
				}
			}
		}

		public double Voltage
		{
			[CompilerGenerated]
			get
			{
				return <Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Voltage>k__BackingField == value))
				{
					<Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Power);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Voltage);
				}
			}
		}

		public double Current
		{
			[CompilerGenerated]
			get
			{
				return <Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Current>k__BackingField == value))
				{
					<Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Power);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Current);
				}
			}
		}

		public double StepCapacity
		{
			[CompilerGenerated]
			get
			{
				return <StepCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StepCapacity>k__BackingField == value))
				{
					<StepCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepChargeCapacity);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Capacity);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepDischargeCapacity);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepCapacity);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double StepChargeCapacity => IsCharge ? StepCapacity : 0.0;

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double StepDischargeCapacity => IsDischarge ? StepCapacity : 0.0;

		public double ChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <ChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeCapacity>k__BackingField == value))
				{
					<ChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCapacity);
				}
			}
		}

		public double DischargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <DischargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeCapacity>k__BackingField == value))
				{
					<DischargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeCapacity);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double Capacity => IsCharge ? StepChargeCapacity : StepDischargeCapacity;

		public double StepEnergy
		{
			[CompilerGenerated]
			get
			{
				return <StepEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StepEnergy>k__BackingField == value))
				{
					<StepEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepChargeEnergy);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Energy);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepDischargeEnergy);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepEnergy);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double StepChargeEnergy => IsCharge ? StepEnergy : 0.0;

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double StepDischargeEnergy => IsDischarge ? StepEnergy : 0.0;

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double Energy => IsCharge ? StepChargeEnergy : StepDischargeEnergy;

		public double ChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <ChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeEnergy>k__BackingField == value))
				{
					<ChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeEnergy);
				}
			}
		}

		public double DischargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <DischargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeEnergy>k__BackingField == value))
				{
					<DischargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeEnergy);
				}
			}
		}

		public double DCIR
		{
			[CompilerGenerated]
			get
			{
				return <DCIR>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DCIR>k__BackingField == value))
				{
					<DCIR>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DCIR);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double Power => Math.Round(Voltage * Current / 1000.0, 6);

		public double InternalResistance
		{
			[CompilerGenerated]
			get
			{
				return <InternalResistance>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<InternalResistance>k__BackingField == value))
				{
					<InternalResistance>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.InternalResistance);
				}
			}
		}

		public string ExecuteLog
		{
			[CompilerGenerated]
			get
			{
				return <ExecuteLog>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ExecuteLog>k__BackingField, value, StringComparison.Ordinal))
				{
					<ExecuteLog>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsData);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ExecuteLog);
				}
			}
		}

		public List<SimpleModel> ChargeExtDataReport
		{
			[CompilerGenerated]
			get
			{
				return <ChargeExtDataReport>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChargeExtDataReport>k__BackingField, value))
				{
					<ChargeExtDataReport>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeExtDataReport);
				}
			}
		} = new List<SimpleModel>();


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsData => string.IsNullOrEmpty(ExecuteLog);

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsCharge => new List<ChargeStepType>
		{
			ChargeStepType.CC,
			ChargeStepType.CV,
			ChargeStepType.CP,
			ChargeStepType.CC_CV
		}.Contains(StepName);

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsDischarge => new List<ChargeStepType>
		{
			ChargeStepType.CC_D,
			ChargeStepType.CV_D,
			ChargeStepType.CP_D,
			ChargeStepType.CC_CV_D
		}.Contains(StepName);
	}
	public class ComparisonTable : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<ComparisonTableBasic> <Entities>k__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		public List<ComparisonTableBasic> Entities
		{
			[CompilerGenerated]
			get
			{
				return <Entities>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Entities>k__BackingField, value))
				{
					<Entities>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Entities);
				}
			}
		}
	}
	public class CoordinateModel : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <X>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <Y>k__BackingField;

		public string X
		{
			[CompilerGenerated]
			get
			{
				return <X>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<X>k__BackingField, value, StringComparison.Ordinal))
				{
					<X>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisplayName);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.X);
				}
			}
		}

		public List<string> Y
		{
			[CompilerGenerated]
			get
			{
				return <Y>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Y>k__BackingField, value))
				{
					<Y>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisplayName);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Y);
				}
			}
		} = new List<string>();


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string DisplayName => X + "-" + Y.FirstOrDefault();
	}
	public class Volvo_OneEngine_UDP_Log : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <Message>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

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
		} = DateTime.Now;


		public List<string> Message
		{
			[CompilerGenerated]
			get
			{
				return <Message>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Message>k__BackingField, value))
				{
					<Message>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Message);
				}
			}
		} = new List<string>();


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
		}
	}
	public class DataReport : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Tester>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StationName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <TestChannel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private TimeSpan <TotalTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Deleted>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <Index_CAN>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <HasCanLog>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ReportType <ReportType>k__BackingField;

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

		public string Tester
		{
			[CompilerGenerated]
			get
			{
				return <Tester>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Tester>k__BackingField, value, StringComparison.Ordinal))
				{
					<Tester>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Tester);
				}
			}
		}

		public string Result
		{
			[CompilerGenerated]
			get
			{
				return <Result>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result);
				}
			}
		}

		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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

		public string StationName
		{
			[CompilerGenerated]
			get
			{
				return <StationName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StationName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StationName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StationName);
				}
			}
		}

		public int TestChannel
		{
			[CompilerGenerated]
			get
			{
				return <TestChannel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<TestChannel>k__BackingField != value)
				{
					<TestChannel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestChannel);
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

		public bool Deleted
		{
			[CompilerGenerated]
			get
			{
				return <Deleted>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Deleted>k__BackingField != value)
				{
					<Deleted>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Deleted);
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
		}

		public List<string> Index_CAN
		{
			[CompilerGenerated]
			get
			{
				return <Index_CAN>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Index_CAN>k__BackingField, value))
				{
					<Index_CAN>k__BackingField = value;
					OnIndex_CANChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index_CAN);
				}
			}
		} = new List<string>();


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool HasCanLog
		{
			[CompilerGenerated]
			get
			{
				return <HasCanLog>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<HasCanLog>k__BackingField != value)
				{
					<HasCanLog>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasCanLog);
				}
			}
		}

		public ReportType ReportType
		{
			[CompilerGenerated]
			get
			{
				return <ReportType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ReportType>k__BackingField != value)
				{
					<ReportType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ReportType);
				}
			}
		} = ReportType.DEFAULT;


		private void OnIndex_CANChanged()
		{
			HasCanLog = Index_CAN.Any();
		}
	}
	[System.ComponentModel.Description("数据库备份记录")]
	public class DBBackupInfo : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime? <LastBackupTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <LastBackupUser>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <LastBackupPath>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime? <LastRestoreTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <LastRestoreUser>k__BackingField;

		[JsonProperty("lastbackuptime")]
		public DateTime? LastBackupTime
		{
			[CompilerGenerated]
			get
			{
				return <LastBackupTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<LastBackupTime>k__BackingField, value))
				{
					<LastBackupTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LastBackupTime);
				}
			}
		}

		[JsonProperty("lastbackupuser")]
		public string LastBackupUser
		{
			[CompilerGenerated]
			get
			{
				return <LastBackupUser>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<LastBackupUser>k__BackingField, value, StringComparison.Ordinal))
				{
					<LastBackupUser>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LastBackupUser);
				}
			}
		}

		[JsonProperty("lastbackuppath")]
		public string LastBackupPath
		{
			[CompilerGenerated]
			get
			{
				return <LastBackupPath>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<LastBackupPath>k__BackingField, value, StringComparison.Ordinal))
				{
					<LastBackupPath>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LastBackupPath);
				}
			}
		}

		[JsonProperty("lastrestoretime")]
		public DateTime? LastRestoreTime
		{
			[CompilerGenerated]
			get
			{
				return <LastRestoreTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<LastRestoreTime>k__BackingField, value))
				{
					<LastRestoreTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LastRestoreTime);
				}
			}
		}

		[JsonProperty("lastrestoreuser")]
		public string LastRestoreUser
		{
			[CompilerGenerated]
			get
			{
				return <LastRestoreUser>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<LastRestoreUser>k__BackingField, value, StringComparison.Ordinal))
				{
					<LastRestoreUser>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LastRestoreUser);
				}
			}
		}
	}
	public class DBC : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<FrameContent> <FrameContents>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Checked>k__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		public ObservableCollection<FrameContent> FrameContents
		{
			[CompilerGenerated]
			get
			{
				return <FrameContents>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<FrameContents>k__BackingField, value))
				{
					<FrameContents>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrameContents);
				}
			}
		} = new ObservableCollection<FrameContent>();


		[BsonIgnore]
		public bool Checked
		{
			[CompilerGenerated]
			get
			{
				return <Checked>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Checked>k__BackingField != value)
				{
					<Checked>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Checked);
				}
			}
		}
	}
	[Entity.Models.Description("设备列表")]
	public class Device : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevDescription>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommnuicationClass <CommnuicationClass>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommnuicationType <CommnuicationType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsEnable>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Checked>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <IP>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <Port>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <RemoteIP>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <SA1>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <DA2>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DataFormat>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <PortName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <BaudRate>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <DataBits>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Parity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StopBits>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <PortNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private uint? <DvIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private uint? <ChIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SerialNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ZCAN_DEVICE? <ZCAN_DEVICE>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <RemoteAddress>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <RemotePort>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <LocalPort>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AdBaudrate>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DdBaudrate>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private STANDARD? <Standard>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private FILTERING? <Filter>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StartID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <EndID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private RESISTANCE? <Resistance>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool? <CanFD_Exp>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <NetCan>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <PcieCanFD>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <UsbCanFD>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <DevCanFD>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <UsbCan>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <AccFilter>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <UdpNetCan>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private NETMODE? <NETMODE>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AccCode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AccMask>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private MODEL <MODEL>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Hardware>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CanAdvancedConfig <AdBaud>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CanAdvancedConfig <DbBaud>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <RealDeviceId>k__BackingField;

		[Entity.Models.Description("通讯设备名称")]
		public string DevName
		{
			[CompilerGenerated]
			get
			{
				return <DevName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DevName>k__BackingField, value, StringComparison.Ordinal))
				{
					<DevName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DevName);
				}
			}
		}

		[Entity.Models.Description("设备描述")]
		public string DevDescription
		{
			[CompilerGenerated]
			get
			{
				return <DevDescription>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DevDescription>k__BackingField, value, StringComparison.Ordinal))
				{
					<DevDescription>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DevDescription);
				}
			}
		}

		[Entity.Models.Description("通讯实例")]
		public CommnuicationClass CommnuicationClass
		{
			[CompilerGenerated]
			get
			{
				return <CommnuicationClass>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CommnuicationClass>k__BackingField != value)
				{
					<CommnuicationClass>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommnuicationClass);
				}
			}
		}

		[Entity.Models.Description("通讯类型")]
		public CommnuicationType CommnuicationType
		{
			[CompilerGenerated]
			get
			{
				return <CommnuicationType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CommnuicationType>k__BackingField != value)
				{
					<CommnuicationType>k__BackingField = value;
					OnCommnuicationTypeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommnuicationType);
				}
			}
		}

		public bool IsEnable
		{
			[CompilerGenerated]
			get
			{
				return <IsEnable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsEnable>k__BackingField != value)
				{
					<IsEnable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsEnable);
				}
			}
		}

		[BsonIgnore]
		public bool Checked
		{
			[CompilerGenerated]
			get
			{
				return <Checked>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Checked>k__BackingField != value)
				{
					<Checked>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Checked);
				}
			}
		}

		public string IP
		{
			[CompilerGenerated]
			get
			{
				return <IP>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<IP>k__BackingField, value, StringComparison.Ordinal))
				{
					<IP>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IP);
				}
			}
		}

		public int? Port
		{
			[CompilerGenerated]
			get
			{
				return <Port>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Port>k__BackingField, value))
				{
					<Port>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Port);
				}
			}
		}

		public string RemoteIP
		{
			[CompilerGenerated]
			get
			{
				return <RemoteIP>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<RemoteIP>k__BackingField, value, StringComparison.Ordinal))
				{
					<RemoteIP>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RemoteIP);
				}
			}
		}

		public int? SA1
		{
			[CompilerGenerated]
			get
			{
				return <SA1>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<SA1>k__BackingField, value))
				{
					<SA1>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SA1);
				}
			}
		}

		public int? DA2
		{
			[CompilerGenerated]
			get
			{
				return <DA2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<DA2>k__BackingField, value))
				{
					<DA2>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DA2);
				}
			}
		}

		public string DataFormat
		{
			[CompilerGenerated]
			get
			{
				return <DataFormat>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DataFormat>k__BackingField, value, StringComparison.Ordinal))
				{
					<DataFormat>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataFormat);
				}
			}
		}

		[Entity.Models.Description("串口号")]
		public string PortName
		{
			[CompilerGenerated]
			get
			{
				return <PortName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<PortName>k__BackingField, value, StringComparison.Ordinal))
				{
					<PortName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PortName);
				}
			}
		}

		[Entity.Models.Description("波特率")]
		public int? BaudRate
		{
			[CompilerGenerated]
			get
			{
				return <BaudRate>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<BaudRate>k__BackingField, value))
				{
					<BaudRate>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BaudRate);
				}
			}
		}

		[Entity.Models.Description("数据位")]
		public int? DataBits
		{
			[CompilerGenerated]
			get
			{
				return <DataBits>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<DataBits>k__BackingField, value))
				{
					<DataBits>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataBits);
				}
			}
		}

		[Entity.Models.Description("校验位")]
		public string Parity
		{
			[CompilerGenerated]
			get
			{
				return <Parity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Parity>k__BackingField, value, StringComparison.Ordinal))
				{
					<Parity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Parity);
				}
			}
		}

		[Entity.Models.Description("停止位")]
		public string StopBits
		{
			[CompilerGenerated]
			get
			{
				return <StopBits>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StopBits>k__BackingField, value, StringComparison.Ordinal))
				{
					<StopBits>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StopBits);
				}
			}
		}

		public int? PortNum
		{
			[CompilerGenerated]
			get
			{
				return <PortNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<PortNum>k__BackingField, value))
				{
					<PortNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PortNum);
				}
			}
		}

		public uint? DvIndex
		{
			[CompilerGenerated]
			get
			{
				return <DvIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<DvIndex>k__BackingField, value))
				{
					<DvIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DvIndex);
				}
			}
		}

		public uint? ChIndex
		{
			[CompilerGenerated]
			get
			{
				return <ChIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<ChIndex>k__BackingField, value))
				{
					<ChIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChIndex);
				}
			}
		}

		public string SerialNumber
		{
			[CompilerGenerated]
			get
			{
				return <SerialNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SerialNumber>k__BackingField, value, StringComparison.Ordinal))
				{
					<SerialNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SerialNumber);
				}
			}
		}

		public ZCAN_DEVICE? ZCAN_DEVICE
		{
			[CompilerGenerated]
			get
			{
				return <ZCAN_DEVICE>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<ZCAN_DEVICE>k__BackingField, value))
				{
					<ZCAN_DEVICE>k__BackingField = value;
					OnZCAN_DEVICEChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ZCAN_DEVICE);
				}
			}
		}

		public string RemoteAddress
		{
			[CompilerGenerated]
			get
			{
				return <RemoteAddress>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<RemoteAddress>k__BackingField, value, StringComparison.Ordinal))
				{
					<RemoteAddress>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RemoteAddress);
				}
			}
		}

		public string RemotePort
		{
			[CompilerGenerated]
			get
			{
				return <RemotePort>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<RemotePort>k__BackingField, value, StringComparison.Ordinal))
				{
					<RemotePort>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RemotePort);
				}
			}
		}

		public string LocalPort
		{
			[CompilerGenerated]
			get
			{
				return <LocalPort>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<LocalPort>k__BackingField, value, StringComparison.Ordinal))
				{
					<LocalPort>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LocalPort);
				}
			}
		}

		public string AdBaudrate
		{
			[CompilerGenerated]
			get
			{
				return <AdBaudrate>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AdBaudrate>k__BackingField, value, StringComparison.Ordinal))
				{
					<AdBaudrate>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AdBaudrate);
				}
			}
		}

		public string DdBaudrate
		{
			[CompilerGenerated]
			get
			{
				return <DdBaudrate>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DdBaudrate>k__BackingField, value, StringComparison.Ordinal))
				{
					<DdBaudrate>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DdBaudrate);
				}
			}
		}

		public STANDARD? Standard
		{
			[CompilerGenerated]
			get
			{
				return <Standard>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Standard>k__BackingField, value))
				{
					<Standard>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Standard);
				}
			}
		}

		public FILTERING? Filter
		{
			[CompilerGenerated]
			get
			{
				return <Filter>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Filter>k__BackingField, value))
				{
					<Filter>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Filter);
				}
			}
		}

		public string StartID
		{
			[CompilerGenerated]
			get
			{
				return <StartID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StartID>k__BackingField, value, StringComparison.Ordinal))
				{
					<StartID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartID);
				}
			}
		}

		public string EndID
		{
			[CompilerGenerated]
			get
			{
				return <EndID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<EndID>k__BackingField, value, StringComparison.Ordinal))
				{
					<EndID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndID);
				}
			}
		}

		public RESISTANCE? Resistance
		{
			[CompilerGenerated]
			get
			{
				return <Resistance>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Resistance>k__BackingField, value))
				{
					<Resistance>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Resistance);
				}
			}
		}

		public bool? CanFD_Exp
		{
			[CompilerGenerated]
			get
			{
				return <CanFD_Exp>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<CanFD_Exp>k__BackingField, value))
				{
					<CanFD_Exp>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CanFD_Exp);
				}
			}
		}

		public bool NetCan
		{
			[CompilerGenerated]
			get
			{
				return <NetCan>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<NetCan>k__BackingField != value)
				{
					<NetCan>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.NetCan);
				}
			}
		}

		public bool PcieCanFD
		{
			[CompilerGenerated]
			get
			{
				return <PcieCanFD>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<PcieCanFD>k__BackingField != value)
				{
					<PcieCanFD>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PcieCanFD);
				}
			}
		}

		public bool UsbCanFD
		{
			[CompilerGenerated]
			get
			{
				return <UsbCanFD>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<UsbCanFD>k__BackingField != value)
				{
					<UsbCanFD>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UsbCanFD);
				}
			}
		}

		public bool DevCanFD
		{
			[CompilerGenerated]
			get
			{
				return <DevCanFD>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<DevCanFD>k__BackingField != value)
				{
					<DevCanFD>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DevCanFD);
				}
			}
		}

		public bool UsbCan
		{
			[CompilerGenerated]
			get
			{
				return <UsbCan>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<UsbCan>k__BackingField != value)
				{
					<UsbCan>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UsbCan);
				}
			}
		}

		public bool AccFilter
		{
			[CompilerGenerated]
			get
			{
				return <AccFilter>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<AccFilter>k__BackingField != value)
				{
					<AccFilter>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AccFilter);
				}
			}
		}

		public bool UdpNetCan
		{
			[CompilerGenerated]
			get
			{
				return <UdpNetCan>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<UdpNetCan>k__BackingField != value)
				{
					<UdpNetCan>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UdpNetCan);
				}
			}
		}

		public NETMODE? NETMODE
		{
			[CompilerGenerated]
			get
			{
				return <NETMODE>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<NETMODE>k__BackingField, value))
				{
					<NETMODE>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.NETMODE);
				}
			}
		}

		public string AccCode
		{
			[CompilerGenerated]
			get
			{
				return <AccCode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AccCode>k__BackingField, value, StringComparison.Ordinal))
				{
					<AccCode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AccCode);
				}
			}
		} = "0x00000000";


		public string AccMask
		{
			[CompilerGenerated]
			get
			{
				return <AccMask>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AccMask>k__BackingField, value, StringComparison.Ordinal))
				{
					<AccMask>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AccMask);
				}
			}
		} = "0xFFFFFFFF";


		public MODEL MODEL
		{
			[CompilerGenerated]
			get
			{
				return <MODEL>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<MODEL>k__BackingField != value)
				{
					<MODEL>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MODEL);
				}
			}
		}

		public string Hardware
		{
			[CompilerGenerated]
			get
			{
				return <Hardware>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Hardware>k__BackingField, value, StringComparison.Ordinal))
				{
					<Hardware>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Hardware);
				}
			}
		}

		public CanAdvancedConfig AdBaud
		{
			[CompilerGenerated]
			get
			{
				return <AdBaud>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<AdBaud>k__BackingField, value))
				{
					<AdBaud>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AdBaud);
				}
			}
		} = new CanAdvancedConfig();


		public CanAdvancedConfig DbBaud
		{
			[CompilerGenerated]
			get
			{
				return <DbBaud>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<DbBaud>k__BackingField, value))
				{
					<DbBaud>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DbBaud);
				}
			}
		} = new CanAdvancedConfig();


		public string RealDeviceId
		{
			[CompilerGenerated]
			get
			{
				return <RealDeviceId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<RealDeviceId>k__BackingField, value, StringComparison.Ordinal))
				{
					<RealDeviceId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RealDeviceId);
				}
			}
		}

		private void OnCommnuicationTypeChanged()
		{
			switch (CommnuicationType)
			{
			case CommnuicationType.COM:
				CommnuicationClass = CommnuicationClass.SerialPortComm;
				break;
			case CommnuicationType.TCP:
				CommnuicationClass = CommnuicationClass.TcpClientComm;
				break;
			case CommnuicationType.SMSPLC:
				CommnuicationClass = CommnuicationClass.SiemensPLCComm;
				break;
			case CommnuicationType.OMRPLC:
				CommnuicationClass = CommnuicationClass.OmromPLCComm;
				break;
			case CommnuicationType.ABPLC:
				CommnuicationClass = CommnuicationClass.AllenBradleyPLCComm;
				break;
			case CommnuicationType.ZCAN:
				CommnuicationClass = CommnuicationClass.ZLGCanComm;
				break;
			case CommnuicationType.PCI:
				CommnuicationClass = CommnuicationClass.PciComm;
				break;
			case CommnuicationType.VECTOR:
				CommnuicationClass = CommnuicationClass.VectorCanComm;
				break;
			case CommnuicationType.isoSPI:
				CommnuicationClass = CommnuicationClass.IsoSPIComm;
				break;
			case CommnuicationType.IPS_BTC1B:
				CommnuicationClass = CommnuicationClass.IPS_BTC1BComm;
				break;
			case CommnuicationType.PCAN:
				CommnuicationClass = CommnuicationClass.PCanComm;
				break;
			case CommnuicationType.Charge:
			{
				string chargeSeries = ConstValue.ChargeSeries;
				string text = chargeSeries;
				if (text == "Sx")
				{
					CommnuicationClass = CommnuicationClass.SXChargeComm;
				}
				break;
			}
			case CommnuicationType.EIS:
				CommnuicationClass = CommnuicationClass.EISComm;
				break;
			case CommnuicationType.HTTP:
				CommnuicationClass = CommnuicationClass.HttpComm;
				break;
			case CommnuicationType.MODBUSTCP:
				CommnuicationClass = CommnuicationClass.ModbusTcpComm;
				break;
			}
			if (CommnuicationType != CommnuicationType.ZCAN)
			{
				NetCan = false;
				PcieCanFD = false;
				UsbCanFD = false;
				DevCanFD = false;
				UsbCan = false;
				AccFilter = false;
				UdpNetCan = false;
			}
		}

		private void OnZCAN_DEVICEChanged()
		{
			string type = ZCAN_DEVICE.ToString();
			List<string> source = ZCAN_DEVICE.ToStringList();
			NetCan = source.Where((string m) => m.Contains("NET")).Any((string m) => m == type);
			PcieCanFD = source.Where((string m) => m.Contains("PCIE_CANFD")).Any((string m) => m == type);
			UsbCanFD = source.Where((string m) => m.Contains("USBCANFD")).Any((string m) => m == type);
			DevCanFD = UsbCanFD || PcieCanFD;
			UsbCan = source.Where((string m) => m.Contains("USB") && !m.Contains("FD")).Any((string m) => m == type);
			AccFilter = UsbCan || PcieCanFD;
			UdpNetCan = source.Where((string m) => m.Contains("UDP")).Any((string m) => m == type);
		}
	}
	public class EISHisData : DataReport
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ProjectName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<EisStepData> <HistoryDatas>k__BackingField;

		public string ProjectName
		{
			[CompilerGenerated]
			get
			{
				return <ProjectName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ProjectName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ProjectName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProjectName);
				}
			}
		}

		public List<EisStepData> HistoryDatas
		{
			[CompilerGenerated]
			get
			{
				return <HistoryDatas>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<HistoryDatas>k__BackingField, value))
				{
					<HistoryDatas>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HistoryDatas);
				}
			}
		} = new List<EisStepData>();

	}
	public class EolChannelConfig : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChannelName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ChannelIndex>k__BackingField;

		public string ChannelName
		{
			[CompilerGenerated]
			get
			{
				return <ChannelName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChannelName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChannelName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannelName);
				}
			}
		}

		public int ChannelIndex
		{
			[CompilerGenerated]
			get
			{
				return <ChannelIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChannelIndex>k__BackingField != value)
				{
					<ChannelIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannelIndex);
				}
			}
		}
	}
	public class EolDataReport : DataReport
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<EolStepData> <EolStepDatas>k__BackingField;

		public ObservableCollection<EolStepData> EolStepDatas
		{
			[CompilerGenerated]
			get
			{
				return <EolStepDatas>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<EolStepDatas>k__BackingField, value))
				{
					<EolStepDatas>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EolStepDatas);
				}
			}
		} = new ObservableCollection<EolStepData>();

	}
	public class EolStepData : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <StepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<EolData> <EolDatas>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChargeId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private TimeSpan <StepTime>k__BackingField;

		public int? StepIndex
		{
			[CompilerGenerated]
			get
			{
				return <StepIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StepIndex>k__BackingField, value))
				{
					<StepIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepIndex);
				}
			}
		}

		public string StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		public ObservableCollection<EolData> EolDatas
		{
			[CompilerGenerated]
			get
			{
				return <EolDatas>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<EolDatas>k__BackingField, value))
				{
					<EolDatas>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EolDatas);
				}
			}
		}

		public string Result
		{
			[CompilerGenerated]
			get
			{
				return <Result>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result);
				}
			}
		}

		public string ChargeId
		{
			[CompilerGenerated]
			get
			{
				return <ChargeId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChargeId>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChargeId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeId);
				}
			}
		}

		public TimeSpan StepTime
		{
			[CompilerGenerated]
			get
			{
				return <StepTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!TimeSpan.Equals(<StepTime>k__BackingField, value))
				{
					<StepTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepTime);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EolData : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <VarName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <VarValue>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Condition>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Min>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Max>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Unit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsUpload>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <Time>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UploadName>k__BackingField;

		public string VarName
		{
			[CompilerGenerated]
			get
			{
				return <VarName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<VarName>k__BackingField, value, StringComparison.Ordinal))
				{
					<VarName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VarName);
				}
			}
		}

		public string VarValue
		{
			[CompilerGenerated]
			get
			{
				return <VarValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<VarValue>k__BackingField, value, StringComparison.Ordinal))
				{
					<VarValue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VarValue);
				}
			}
		}

		public string Condition
		{
			[CompilerGenerated]
			get
			{
				return <Condition>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Condition>k__BackingField, value, StringComparison.Ordinal))
				{
					<Condition>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Condition);
				}
			}
		}

		public string Min
		{
			[CompilerGenerated]
			get
			{
				return <Min>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Min>k__BackingField, value, StringComparison.Ordinal))
				{
					<Min>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Min);
				}
			}
		}

		public string Max
		{
			[CompilerGenerated]
			get
			{
				return <Max>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Max>k__BackingField, value, StringComparison.Ordinal))
				{
					<Max>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Max);
				}
			}
		}

		public string Unit
		{
			[CompilerGenerated]
			get
			{
				return <Unit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Unit>k__BackingField, value, StringComparison.Ordinal))
				{
					<Unit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Unit);
				}
			}
		}

		public string Result
		{
			[CompilerGenerated]
			get
			{
				return <Result>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result);
				}
			}
		}

		public bool IsUpload
		{
			[CompilerGenerated]
			get
			{
				return <IsUpload>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsUpload>k__BackingField != value)
				{
					<IsUpload>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsUpload);
				}
			}
		}

		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
		public DateTime Time
		{
			[CompilerGenerated]
			get
			{
				return <Time>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<Time>k__BackingField, value))
				{
					<Time>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Time);
				}
			}
		}

		public string UploadName
		{
			[CompilerGenerated]
			get
			{
				return <UploadName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UploadName>k__BackingField, value, StringComparison.Ordinal))
				{
					<UploadName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UploadName);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EolTestInfoLog : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <TestStartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TestTotalTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <Messages>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Index_FK>k__BackingField;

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

		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
		public DateTime TestStartTime
		{
			[CompilerGenerated]
			get
			{
				return <TestStartTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<TestStartTime>k__BackingField, value))
				{
					<TestStartTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestStartTime);
				}
			}
		}

		public string TestTotalTime
		{
			[CompilerGenerated]
			get
			{
				return <TestTotalTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TestTotalTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<TestTotalTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestTotalTime);
				}
			}
		}

		public List<string> Messages
		{
			[CompilerGenerated]
			get
			{
				return <Messages>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Messages>k__BackingField, value))
				{
					<Messages>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Messages);
				}
			}
		} = new List<string>();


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
		}
	}
	public class FaultRecord : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <FaultCode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Content>k__BackingField;

		public string FaultCode
		{
			[CompilerGenerated]
			get
			{
				return <FaultCode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<FaultCode>k__BackingField, value, StringComparison.Ordinal))
				{
					<FaultCode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FaultCode);
				}
			}
		}

		public string Content
		{
			[CompilerGenerated]
			get
			{
				return <Content>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Content>k__BackingField, value, StringComparison.Ordinal))
				{
					<Content>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Content);
				}
			}
		}
	}
	public class FrameCache : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CacheId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TimeStampCals>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DataStr>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsUds>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private FrameView <FrameView>k__BackingField;

		public string CacheId
		{
			[CompilerGenerated]
			get
			{
				return <CacheId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CacheId>k__BackingField, value, StringComparison.Ordinal))
				{
					<CacheId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CacheId);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string TimeStampCals
		{
			[CompilerGenerated]
			get
			{
				return <TimeStampCals>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TimeStampCals>k__BackingField, value, StringComparison.Ordinal))
				{
					<TimeStampCals>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TimeStampCals);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string DataStr
		{
			[CompilerGenerated]
			get
			{
				return <DataStr>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DataStr>k__BackingField, value, StringComparison.Ordinal))
				{
					<DataStr>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataStr);
				}
			}
		}

		public string DeviceName
		{
			[CompilerGenerated]
			get
			{
				return <DeviceName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DeviceName>k__BackingField, value, StringComparison.Ordinal))
				{
					<DeviceName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceName);
				}
			}
		}

		public bool IsUds
		{
			[CompilerGenerated]
			get
			{
				return <IsUds>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsUds>k__BackingField != value)
				{
					<IsUds>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsUds);
				}
			}
		} = false;


		public FrameView FrameView
		{
			[CompilerGenerated]
			get
			{
				return <FrameView>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<FrameView>k__BackingField, value))
				{
					<FrameView>k__BackingField = value;
					OnFrameViewChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrameView);
				}
			}
		}

		private void OnFrameViewChanged()
		{
			TimeStampCals = FrameView?.TimeStampCals;
			DataStr = string.Join(' ', FrameView?.FrameData.Select((byte m) => m.ToString("X2")));
		}
	}
	public class GuidingProcess : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ProcessName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Instruction> <instructions>k__BackingField;

		private object instructionLock = new object();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<GuidingProcessDetail> <processDetails>k__BackingField;

		private object detailLock = new object();

		public string ProcessName
		{
			[CompilerGenerated]
			get
			{
				return <ProcessName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ProcessName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ProcessName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProcessName);
				}
			}
		}

		private ObservableCollection<Instruction> instructions
		{
			[CompilerGenerated]
			get
			{
				return <instructions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<instructions>k__BackingField, value))
				{
					<instructions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Instructions);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.instructions);
				}
			}
		} = new ObservableCollection<Instruction>();


		public ObservableCollection<Instruction> Instructions
		{
			get
			{
				lock (instructionLock)
				{
					return instructions;
				}
			}
			set
			{
				if (!object.Equals(Instructions, value))
				{
					lock (instructionLock)
					{
						instructions = value;
					}
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Instructions);
				}
			}
		}

		private ObservableCollection<GuidingProcessDetail> processDetails
		{
			[CompilerGenerated]
			get
			{
				return <processDetails>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<processDetails>k__BackingField, value))
				{
					<processDetails>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProcessDetails);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.processDetails);
				}
			}
		} = new ObservableCollection<GuidingProcessDetail>();


		public ObservableCollection<GuidingProcessDetail> ProcessDetails
		{
			get
			{
				lock (detailLock)
				{
					return processDetails;
				}
			}
			set
			{
				if (!object.Equals(ProcessDetails, value))
				{
					lock (detailLock)
					{
						processDetails = value;
					}
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProcessDetails);
				}
			}
		}
	}
	public class HMI : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <PageName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Title>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DefaultWidth>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DefaultHeight>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <Targets>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<Switch> <Switchs>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<Resistance> <Resistances>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<MyDevice> <Devices>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<Module> <Modules>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<MonitorValue> <MonitorValues>k__BackingField;

		public string PageName
		{
			[CompilerGenerated]
			get
			{
				return <PageName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<PageName>k__BackingField, value, StringComparison.Ordinal))
				{
					<PageName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageName);
				}
			}
		}

		public string Title
		{
			[CompilerGenerated]
			get
			{
				return <Title>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Title>k__BackingField, value, StringComparison.Ordinal))
				{
					<Title>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Title);
				}
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		public double DefaultWidth
		{
			[CompilerGenerated]
			get
			{
				return <DefaultWidth>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DefaultWidth>k__BackingField == value))
				{
					<DefaultWidth>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DefaultWidth);
				}
			}
		} = 300.0;


		public double DefaultHeight
		{
			[CompilerGenerated]
			get
			{
				return <DefaultHeight>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DefaultHeight>k__BackingField == value))
				{
					<DefaultHeight>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DefaultHeight);
				}
			}
		} = 400.0;


		public List<string> Targets
		{
			[CompilerGenerated]
			get
			{
				return <Targets>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Targets>k__BackingField, value))
				{
					<Targets>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Targets);
				}
			}
		} = new List<string>();


		public List<Switch> Switchs
		{
			[CompilerGenerated]
			get
			{
				return <Switchs>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Switchs>k__BackingField, value))
				{
					<Switchs>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Switchs);
				}
			}
		} = new List<Switch>();


		public List<Resistance> Resistances
		{
			[CompilerGenerated]
			get
			{
				return <Resistances>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Resistances>k__BackingField, value))
				{
					<Resistances>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Resistances);
				}
			}
		}

		public List<MyDevice> Devices
		{
			[CompilerGenerated]
			get
			{
				return <Devices>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Devices>k__BackingField, value))
				{
					<Devices>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Devices);
				}
			}
		}

		public List<Module> Modules
		{
			[CompilerGenerated]
			get
			{
				return <Modules>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Modules>k__BackingField, value))
				{
					<Modules>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Modules);
				}
			}
		}

		public ObservableCollection<MonitorValue> MonitorValues
		{
			[CompilerGenerated]
			get
			{
				return <MonitorValues>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<MonitorValues>k__BackingField, value))
				{
					<MonitorValues>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MonitorValues);
				}
			}
		} = new ObservableCollection<MonitorValue>();

	}
	public class Title
	{
		public string Name { get; set; }

		public string DeviceName { get; set; }

		public string DeviceDescription { get; set; }

		public string DeviceModel { get; set; }
	}
	public class Switch : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Introduce>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsSwitch>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SwitchContent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Instruction <On>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Instruction <Off>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Instruction <Status>k__BackingField;

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return <Id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Id>k__BackingField, value, StringComparison.Ordinal))
				{
					<Id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Id);
				}
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		public string Introduce
		{
			[CompilerGenerated]
			get
			{
				return <Introduce>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Introduce>k__BackingField, value, StringComparison.Ordinal))
				{
					<Introduce>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Introduce);
				}
			}
		}

		[BsonIgnore]
		public bool IsSwitch
		{
			[CompilerGenerated]
			get
			{
				return <IsSwitch>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsSwitch>k__BackingField != value)
				{
					<IsSwitch>k__BackingField = value;
					OnIsSwitchChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsSwitch);
				}
			}
		} = false;


		public string SwitchContent
		{
			[CompilerGenerated]
			get
			{
				return <SwitchContent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SwitchContent>k__BackingField, value, StringComparison.Ordinal))
				{
					<SwitchContent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SwitchContent);
				}
			}
		} = "ON";


		public Instruction On
		{
			[CompilerGenerated]
			get
			{
				return <On>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<On>k__BackingField, value))
				{
					<On>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.On);
				}
			}
		}

		public Instruction Off
		{
			[CompilerGenerated]
			get
			{
				return <Off>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Off>k__BackingField, value))
				{
					<Off>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Off);
				}
			}
		}

		public Instruction Status
		{
			[CompilerGenerated]
			get
			{
				return <Status>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Status>k__BackingField, value))
				{
					<Status>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Status);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnIsSwitchChanged()
		{
			if (!IsSwitch)
			{
				SwitchContent = "OFF";
			}
			else
			{
				SwitchContent = "ON";
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class MonitorValue : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Value>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Uint>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Reserved>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ValueStr>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Instruction <MonitorInstruction>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <RealTime>k__BackingField;

		public double Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Value>k__BackingField == value))
				{
					<Value>k__BackingField = value;
					OnValueChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		} = -1.0;


		public string Uint
		{
			[CompilerGenerated]
			get
			{
				return <Uint>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Uint>k__BackingField, value, StringComparison.Ordinal))
				{
					<Uint>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Uint);
				}
			}
		}

		public string Reserved
		{
			[CompilerGenerated]
			get
			{
				return <Reserved>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Reserved>k__BackingField, value, StringComparison.Ordinal))
				{
					<Reserved>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserved);
				}
			}
		} = "f2";


		public string ValueStr
		{
			[CompilerGenerated]
			get
			{
				return <ValueStr>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ValueStr>k__BackingField, value, StringComparison.Ordinal))
				{
					<ValueStr>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ValueStr);
				}
			}
		}

		public Instruction MonitorInstruction
		{
			[CompilerGenerated]
			get
			{
				return <MonitorInstruction>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<MonitorInstruction>k__BackingField, value))
				{
					<MonitorInstruction>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MonitorInstruction);
				}
			}
		}

		public bool RealTime
		{
			[CompilerGenerated]
			get
			{
				return <RealTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<RealTime>k__BackingField != value)
				{
					<RealTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RealTime);
				}
			}
		} = false;


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnValueChanged()
		{
			ValueStr = Value.ToString(Reserved) + " " + Uint;
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Module : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Resistance : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Current>k__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		public string Current
		{
			[CompilerGenerated]
			get
			{
				return <Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Current>k__BackingField, value, StringComparison.Ordinal))
				{
					<Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Current);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class MyDevice
	{
		public string Name { get; set; }

		public Instruction Instruction { get; set; }
	}
	public class Instruction : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <InstructionName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Method>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Params>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Command> <Commands>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Result>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ErrInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Category>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<BaseCondition> <ExecutionConditions>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Variable> <Variables>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<LoopCondition> <LoopConditions>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<JumpCondition> <JumpConditions>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <InEdit>k__BackingField;

		public string InstructionName
		{
			[CompilerGenerated]
			get
			{
				return <InstructionName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<InstructionName>k__BackingField, value, StringComparison.Ordinal))
				{
					<InstructionName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.InstructionName);
				}
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		public string Method
		{
			[CompilerGenerated]
			get
			{
				return <Method>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Method>k__BackingField, value, StringComparison.Ordinal))
				{
					<Method>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Method);
				}
			}
		}

		public string Params
		{
			[CompilerGenerated]
			get
			{
				return <Params>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Params>k__BackingField, value, StringComparison.Ordinal))
				{
					<Params>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Params);
				}
			}
		}

		public ObservableCollection<Command> Commands
		{
			[CompilerGenerated]
			get
			{
				return <Commands>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Commands>k__BackingField, value))
				{
					<Commands>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Commands);
				}
			}
		} = new ObservableCollection<Command>();


		public bool Result
		{
			[CompilerGenerated]
			get
			{
				return <Result>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Result>k__BackingField != value)
				{
					<Result>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result);
				}
			}
		}

		public string ErrInfo
		{
			[CompilerGenerated]
			get
			{
				return <ErrInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ErrInfo>k__BackingField, value, StringComparison.Ordinal))
				{
					<ErrInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ErrInfo);
				}
			}
		}

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return <Category>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Category>k__BackingField, value, StringComparison.Ordinal))
				{
					<Category>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Category);
				}
			}
		} = "Default";


		public ObservableCollection<BaseCondition> ExecutionConditions
		{
			[CompilerGenerated]
			get
			{
				return <ExecutionConditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ExecutionConditions>k__BackingField, value))
				{
					<ExecutionConditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasExecutionCondition);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ExecutionConditions);
				}
			}
		} = new ObservableCollection<BaseCondition>();


		public ObservableCollection<Variable> Variables
		{
			[CompilerGenerated]
			get
			{
				return <Variables>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Variables>k__BackingField, value))
				{
					<Variables>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Variables);
				}
			}
		} = new ObservableCollection<Variable>();


		public ObservableCollection<LoopCondition> LoopConditions
		{
			[CompilerGenerated]
			get
			{
				return <LoopConditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<LoopConditions>k__BackingField, value))
				{
					<LoopConditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasLoopCondition);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LoopConditions);
				}
			}
		} = new ObservableCollection<LoopCondition>();


		public ObservableCollection<JumpCondition> JumpConditions
		{
			[CompilerGenerated]
			get
			{
				return <JumpConditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<JumpConditions>k__BackingField, value))
				{
					<JumpConditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasJumpCondition);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.JumpConditions);
				}
			}
		} = new ObservableCollection<JumpCondition>();


		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool HasExecutionCondition => ExecutionConditions.Any() && !string.IsNullOrWhiteSpace(ExecutionConditions.First().Condition);

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool HasJumpCondition => JumpConditions.Any() && !string.IsNullOrWhiteSpace(JumpConditions.First().Condition);

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool HasLoopCondition => LoopConditions.Any() && !string.IsNullOrWhiteSpace(LoopConditions.First().Condition);

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool InEdit
		{
			[CompilerGenerated]
			get
			{
				return <InEdit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<InEdit>k__BackingField != value)
				{
					<InEdit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.InEdit);
				}
			}
		}
	}
	public class Instruction_Index : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <InstructionId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Index>k__BackingField;

		public string InstructionId
		{
			[CompilerGenerated]
			get
			{
				return <InstructionId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<InstructionId>k__BackingField, value, StringComparison.Ordinal))
				{
					<InstructionId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.InstructionId);
				}
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return <Index>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Index>k__BackingField != value)
				{
					<Index>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index);
				}
			}
		}
	}
	public class JwtBlackList : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Token>k__BackingField;

		public string Token
		{
			[CompilerGenerated]
			get
			{
				return <Token>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Token>k__BackingField, value, StringComparison.Ordinal))
				{
					<Token>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Token);
				}
			}
		}
	}
	public class LanguageKey : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Key>k__BackingField;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return <Key>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Key>k__BackingField, value, StringComparison.Ordinal))
				{
					<Key>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Key);
				}
			}
		}
	}
	public class LanguageSource : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Unicode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Key>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		public string Unicode
		{
			[CompilerGenerated]
			get
			{
				return <Unicode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Unicode>k__BackingField, value, StringComparison.Ordinal))
				{
					<Unicode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Unicode);
				}
			}
		}

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return <Key>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Key>k__BackingField, value, StringComparison.Ordinal))
				{
					<Key>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Key);
				}
			}
		}

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}
	}
	[Entity.Models.Description("日志信息")]
	public class LogInfo : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Method>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private long <ElapsedTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private LogType <LogType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private OperateType <OperateType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <OperateUser>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Content>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Parameter>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <OriData>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CurData>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Discrepancy>k__BackingField;

		[Entity.Models.Description("Method")]
		public string Method
		{
			[CompilerGenerated]
			get
			{
				return <Method>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Method>k__BackingField, value, StringComparison.Ordinal))
				{
					<Method>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Method);
				}
			}
		}

		[Entity.Models.Description("ElapsedTime")]
		public long ElapsedTime
		{
			[CompilerGenerated]
			get
			{
				return <ElapsedTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ElapsedTime>k__BackingField != value)
				{
					<ElapsedTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ElapsedTime);
				}
			}
		}

		public LogType LogType
		{
			[CompilerGenerated]
			get
			{
				return <LogType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<LogType>k__BackingField != value)
				{
					<LogType>k__BackingField = value;
					OnLogTypeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LogType);
				}
			}
		}

		[Entity.Models.Description("OperateType")]
		public OperateType OperateType
		{
			[CompilerGenerated]
			get
			{
				return <OperateType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<OperateType>k__BackingField != value)
				{
					<OperateType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OperateType);
				}
			}
		} = OperateType.System;


		[Entity.Models.Description("OperateUser")]
		public string OperateUser
		{
			[CompilerGenerated]
			get
			{
				return <OperateUser>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<OperateUser>k__BackingField, value, StringComparison.Ordinal))
				{
					<OperateUser>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OperateUser);
				}
			}
		}

		[Entity.Models.Description("Content")]
		public string Content
		{
			[CompilerGenerated]
			get
			{
				return <Content>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Content>k__BackingField, value, StringComparison.Ordinal))
				{
					<Content>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Content);
				}
			}
		}

		[Entity.Models.Description("Parameters")]
		public string Parameter
		{
			[CompilerGenerated]
			get
			{
				return <Parameter>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Parameter>k__BackingField, value, StringComparison.Ordinal))
				{
					<Parameter>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Parameter);
				}
			}
		}

		[Entity.Models.Description("OriData")]
		public string OriData
		{
			[CompilerGenerated]
			get
			{
				return <OriData>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<OriData>k__BackingField, value, StringComparison.Ordinal))
				{
					<OriData>k__BackingField = value;
					CreateDiscrepancy();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OriData);
				}
			}
		}

		[Entity.Models.Description("CurData")]
		public string CurData
		{
			[CompilerGenerated]
			get
			{
				return <CurData>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CurData>k__BackingField, value, StringComparison.Ordinal))
				{
					<CurData>k__BackingField = value;
					CreateDiscrepancy();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurData);
				}
			}
		}

		[Entity.Models.Description("Discrepancy")]
		public string Discrepancy
		{
			[CompilerGenerated]
			get
			{
				return <Discrepancy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Discrepancy>k__BackingField, value, StringComparison.Ordinal))
				{
					<Discrepancy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Discrepancy);
				}
			}
		}

		private void CreateDiscrepancy()
		{
			if (!string.IsNullOrWhiteSpace(OriData) && !string.IsNullOrWhiteSpace(CurData))
			{
				JsonDiffPatch jsonDiffPatch = new JsonDiffPatch();
				JToken left = JToken.Parse(OriData);
				JToken right = JToken.Parse(CurData);
				Discrepancy = jsonDiffPatch.Diff(left, right)?.ToString();
			}
		}

		private void OnLogTypeChanged()
		{
			if (LogType != LogType.OperateInfo)
			{
				OperateUser = "System";
			}
		}
	}
	public class MasterLimit : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Enable>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ushort <Hour>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ushort <Minute>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ushort <Second>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <LastTime>k__BackingField;

		public bool Enable
		{
			[CompilerGenerated]
			get
			{
				return <Enable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Enable>k__BackingField != value)
				{
					<Enable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Enable);
				}
			}
		}

		public ushort Hour
		{
			[CompilerGenerated]
			get
			{
				return <Hour>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Hour>k__BackingField != value)
				{
					<Hour>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Hour);
				}
			}
		} = 0;


		public ushort Minute
		{
			[CompilerGenerated]
			get
			{
				return <Minute>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Minute>k__BackingField != value)
				{
					<Minute>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Minute);
				}
			}
		} = 0;


		public ushort Second
		{
			[CompilerGenerated]
			get
			{
				return <Second>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Second>k__BackingField != value)
				{
					<Second>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Second);
				}
			}
		} = 0;


		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
		public DateTime LastTime
		{
			[CompilerGenerated]
			get
			{
				return <LastTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<LastTime>k__BackingField, value))
				{
					<LastTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LastTime);
				}
			}
		}

		public bool ExCompleted()
		{
			if (!Enable)
			{
				return true;
			}
			if ((DateTime.Now - LastTime).Days >= 1)
			{
				return false;
			}
			if (DateTime.Now.Day == LastTime.Day && TimeSpan.Parse(LastTime.ToString("T")) > TimeSpan.Parse($"{Hour:D2}:{Minute:D2}:{Second:D2}"))
			{
				return true;
			}
			return false;
		}
	}
	public class OcvTestSequence : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SequenceName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <SampleTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ProcessTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <SamplingPeriod>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <VlotageUpperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <VlotageLowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <VlotageUnit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ResistanceUpperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ResistanceLowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ResistanceUnit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <FrequencyConversion>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <FrequencyStart>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <FrequencyEnd>k__BackingField;

		public string SequenceName
		{
			[CompilerGenerated]
			get
			{
				return <SequenceName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SequenceName>k__BackingField, value, StringComparison.Ordinal))
				{
					<SequenceName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SequenceName);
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

		public double SampleTime
		{
			[CompilerGenerated]
			get
			{
				return <SampleTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<SampleTime>k__BackingField == value))
				{
					<SampleTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SampleTimeMillisecond);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SampleTime);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double SampleTimeMillisecond => SampleTime * 1000.0;

		public double ProcessTime
		{
			[CompilerGenerated]
			get
			{
				return <ProcessTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ProcessTime>k__BackingField == value))
				{
					<ProcessTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProcessTimeMillisecond);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProcessTime);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public double ProcessTimeMillisecond => ProcessTime * 1000.0;

		public double SamplingPeriod
		{
			[CompilerGenerated]
			get
			{
				return <SamplingPeriod>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<SamplingPeriod>k__BackingField == value))
				{
					<SamplingPeriod>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SamplingPeriod);
				}
			}
		}

		public double VlotageUpperLimit
		{
			[CompilerGenerated]
			get
			{
				return <VlotageUpperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<VlotageUpperLimit>k__BackingField == value))
				{
					<VlotageUpperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VlotageUpperLimit);
				}
			}
		}

		public double VlotageLowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <VlotageLowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<VlotageLowerLimit>k__BackingField == value))
				{
					<VlotageLowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VlotageLowerLimit);
				}
			}
		}

		public string VlotageUnit
		{
			[CompilerGenerated]
			get
			{
				return <VlotageUnit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<VlotageUnit>k__BackingField, value, StringComparison.Ordinal))
				{
					<VlotageUnit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VlotageUnit);
				}
			}
		}

		public double ResistanceUpperLimit
		{
			[CompilerGenerated]
			get
			{
				return <ResistanceUpperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ResistanceUpperLimit>k__BackingField == value))
				{
					<ResistanceUpperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ResistanceUpperLimit);
				}
			}
		}

		public double ResistanceLowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <ResistanceLowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ResistanceLowerLimit>k__BackingField == value))
				{
					<ResistanceLowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ResistanceLowerLimit);
				}
			}
		}

		public string ResistanceUnit
		{
			[CompilerGenerated]
			get
			{
				return <ResistanceUnit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ResistanceUnit>k__BackingField, value, StringComparison.Ordinal))
				{
					<ResistanceUnit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ResistanceUnit);
				}
			}
		}

		public bool FrequencyConversion
		{
			[CompilerGenerated]
			get
			{
				return <FrequencyConversion>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<FrequencyConversion>k__BackingField != value)
				{
					<FrequencyConversion>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrequencyConversion);
				}
			}
		}

		public int FrequencyStart
		{
			[CompilerGenerated]
			get
			{
				return <FrequencyStart>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<FrequencyStart>k__BackingField != value)
				{
					<FrequencyStart>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrequencyStart);
				}
			}
		}

		public int FrequencyEnd
		{
			[CompilerGenerated]
			get
			{
				return <FrequencyEnd>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<FrequencyEnd>k__BackingField != value)
				{
					<FrequencyEnd>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrequencyEnd);
				}
			}
		}
	}
	public class OneEngineExceptionLog : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Content>k__BackingField;

		public string Content
		{
			[CompilerGenerated]
			get
			{
				return <Content>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Content>k__BackingField, value, StringComparison.Ordinal))
				{
					<Content>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Content);
				}
			}
		}
	}
	[System.ComponentModel.Description("页面配置")]
	public class PageConfig : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <PageID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <PageName>k__BackingField;

		[JsonProperty("pageid")]
		public string PageID
		{
			[CompilerGenerated]
			get
			{
				return <PageID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<PageID>k__BackingField, value, StringComparison.Ordinal))
				{
					<PageID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageID);
				}
			}
		}

		[JsonProperty("pagename")]
		public string PageName
		{
			[CompilerGenerated]
			get
			{
				return <PageName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<PageName>k__BackingField, value, StringComparison.Ordinal))
				{
					<PageName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageName);
				}
			}
		}
	}
	public class PLCAlarm : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Info>k__BackingField;

		public string Info
		{
			[CompilerGenerated]
			get
			{
				return <Info>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Info>k__BackingField, value, StringComparison.Ordinal))
				{
					<Info>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Info);
				}
			}
		}
	}
	public class PN_CodeFilter : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsEnable>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <PN>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Scheme>k__BackingField;

		public bool IsEnable
		{
			[CompilerGenerated]
			get
			{
				return <IsEnable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsEnable>k__BackingField != value)
				{
					<IsEnable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsEnable);
				}
			}
		}

		public string PN
		{
			[CompilerGenerated]
			get
			{
				return <PN>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<PN>k__BackingField, value, StringComparison.Ordinal))
				{
					<PN>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PN);
				}
			}
		}

		public string Scheme
		{
			[CompilerGenerated]
			get
			{
				return <Scheme>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Scheme>k__BackingField, value, StringComparison.Ordinal))
				{
					<Scheme>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Scheme);
				}
			}
		}
	}
	public class ProbeLimit : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ProbeName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Limit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Tips>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ICount>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BindChannel>k__BackingField;

		public string ProbeName
		{
			[CompilerGenerated]
			get
			{
				return <ProbeName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ProbeName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ProbeName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProbeName);
				}
			}
		}

		public int Limit
		{
			[CompilerGenerated]
			get
			{
				return <Limit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Limit>k__BackingField != value)
				{
					<Limit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsLimited);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Limit);
				}
			}
		}

		public int Tips
		{
			[CompilerGenerated]
			get
			{
				return <Tips>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Tips>k__BackingField != value)
				{
					<Tips>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsTips);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Tips);
				}
			}
		}

		public int ICount
		{
			[CompilerGenerated]
			get
			{
				return <ICount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ICount>k__BackingField != value)
				{
					<ICount>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsLimited);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsTips);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ICount);
				}
			}
		}

		public int BindChannel
		{
			[CompilerGenerated]
			get
			{
				return <BindChannel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BindChannel>k__BackingField != value)
				{
					<BindChannel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BindChannel);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsLimited => ICount > Limit;

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool IsTips => ICount > Tips;
	}
	[Entity.Models.Description("角色")]
	public class Role : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Describe>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Status>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CreatorId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Deleted>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Permission> <Permissions>k__BackingField;

		[JsonProperty("name")]
		[Entity.Models.Description("角色名称")]
		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		} = "New Role";


		[JsonProperty("describe")]
		[Entity.Models.Description("描述")]
		public string Describe
		{
			[CompilerGenerated]
			get
			{
				return <Describe>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Describe>k__BackingField, value, StringComparison.Ordinal))
				{
					<Describe>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Describe);
				}
			}
		} = "No descirbe";


		[JsonProperty("status")]
		[Entity.Models.Description("状态")]
		public int Status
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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Status);
				}
			}
		} = 1;


		[JsonProperty("creatorId")]
		[Entity.Models.Description("创建者")]
		public string CreatorId
		{
			[CompilerGenerated]
			get
			{
				return <CreatorId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CreatorId>k__BackingField, value, StringComparison.Ordinal))
				{
					<CreatorId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CreatorId);
				}
			}
		}

		[JsonProperty("deleted")]
		[Entity.Models.Description("删除状态")]
		public int Deleted
		{
			[CompilerGenerated]
			get
			{
				return <Deleted>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Deleted>k__BackingField != value)
				{
					<Deleted>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Deleted);
				}
			}
		} = 0;


		[JsonProperty("permissions")]
		public ObservableCollection<Permission> Permissions
		{
			[CompilerGenerated]
			get
			{
				return <Permissions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Permissions>k__BackingField, value))
				{
					<Permissions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Permissions);
				}
			}
		} = new ObservableCollection<Permission>();

	}
	public class Permission
	{
		[JsonProperty("permissionId")]
		public string PermissionId { get; set; }

		[JsonProperty("permissionName")]
		public string PermissionName { get; set; }

		[JsonProperty("actionentityset")]
		public List<string> ActionEntitySet { get; set; } = new List<string>();

	}
	public class Scheme : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SchemeName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <PN>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BarcodeRule>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Category>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Step> <Steps>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<MountCanDevice> <MountCanDevices>k__BackingField;

		public string SchemeName
		{
			[CompilerGenerated]
			get
			{
				return <SchemeName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SchemeName>k__BackingField, value, StringComparison.Ordinal))
				{
					<SchemeName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SchemeName);
				}
			}
		}

		public string PN
		{
			[CompilerGenerated]
			get
			{
				return <PN>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<PN>k__BackingField, value, StringComparison.Ordinal))
				{
					<PN>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PN);
				}
			}
		}

		public string BarcodeRule
		{
			[CompilerGenerated]
			get
			{
				return <BarcodeRule>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BarcodeRule>k__BackingField, value, StringComparison.Ordinal))
				{
					<BarcodeRule>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BarcodeRule);
				}
			}
		}

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return <Category>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Category>k__BackingField, value, StringComparison.Ordinal))
				{
					<Category>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Category);
				}
			}
		}

		public ObservableCollection<Step> Steps
		{
			[CompilerGenerated]
			get
			{
				return <Steps>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Steps>k__BackingField, value))
				{
					<Steps>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Steps);
				}
			}
		} = new ObservableCollection<Step>();


		public ObservableCollection<MountCanDevice> MountCanDevices
		{
			[CompilerGenerated]
			get
			{
				return <MountCanDevices>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<MountCanDevices>k__BackingField, value))
				{
					<MountCanDevices>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MountCanDevices);
				}
			}
		} = new ObservableCollection<MountCanDevice>();

	}
	public class Signal_PLC : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<Signal_Detail> <Signals>k__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisPlayName);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		public List<Signal_Detail> Signals
		{
			[CompilerGenerated]
			get
			{
				return <Signals>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Signals>k__BackingField, value))
				{
					<Signals>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Signals);
				}
			}
		} = new List<Signal_Detail>();


		[System.Text.Json.Serialization.JsonIgnore]
		[BsonIgnore]
		public string DisPlayName => Name.Split('.')[0];
	}
	public class Signal_Detail : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Group>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SignalName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DataType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ReadAddress>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <WriteAddress>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<SignalWriteValue> <WriteValues>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CurrentValue>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsOutput>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TempValue>k__BackingField;

		public string Group
		{
			[CompilerGenerated]
			get
			{
				return <Group>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Group>k__BackingField, value, StringComparison.Ordinal))
				{
					<Group>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Group);
				}
			}
		}

		public string SignalName
		{
			[CompilerGenerated]
			get
			{
				return <SignalName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SignalName>k__BackingField, value, StringComparison.Ordinal))
				{
					<SignalName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SignalName);
				}
			}
		}

		public string DataType
		{
			[CompilerGenerated]
			get
			{
				return <DataType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DataType>k__BackingField, value, StringComparison.Ordinal))
				{
					<DataType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataType);
				}
			}
		}

		public string ReadAddress
		{
			[CompilerGenerated]
			get
			{
				return <ReadAddress>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ReadAddress>k__BackingField, value, StringComparison.Ordinal))
				{
					<ReadAddress>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ReadAddress);
				}
			}
		}

		public string WriteAddress
		{
			[CompilerGenerated]
			get
			{
				return <WriteAddress>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<WriteAddress>k__BackingField, value, StringComparison.Ordinal))
				{
					<WriteAddress>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WriteAddress);
				}
			}
		}

		public ObservableCollection<SignalWriteValue> WriteValues
		{
			[CompilerGenerated]
			get
			{
				return <WriteValues>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<WriteValues>k__BackingField, value))
				{
					<WriteValues>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WriteValues);
				}
			}
		} = new ObservableCollection<SignalWriteValue>();


		[BsonIgnore]
		public string CurrentValue
		{
			[CompilerGenerated]
			get
			{
				return <CurrentValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CurrentValue>k__BackingField, value, StringComparison.Ordinal))
				{
					<CurrentValue>k__BackingField = value;
					OnCurrentValueChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentValue);
				}
			}
		}

		[BsonIgnore]
		[System.Text.Json.Serialization.JsonIgnore]
		public bool IsOutput
		{
			[CompilerGenerated]
			get
			{
				return <IsOutput>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsOutput>k__BackingField != value)
				{
					<IsOutput>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsOutput);
				}
			}
		}

		[BsonIgnore]
		[System.Text.Json.Serialization.JsonIgnore]
		public string TempValue
		{
			[CompilerGenerated]
			get
			{
				return <TempValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TempValue>k__BackingField, value, StringComparison.Ordinal))
				{
					<TempValue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TempValue);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public void OnCurrentValueChanged()
		{
			IsOutput = CurrentValue == "1";
			if (!WriteValues.Any())
			{
				return;
			}
			foreach (SignalWriteValue writeValue in WriteValues)
			{
				writeValue.CurrentValue = CurrentValue;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SignalWriteValue : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Enable>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CurrentValue>k__BackingField;

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		[BsonIgnore]
		public bool Enable
		{
			[CompilerGenerated]
			get
			{
				return <Enable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Enable>k__BackingField != value)
				{
					<Enable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Enable);
				}
			}
		} = false;


		[BsonIgnore]
		public string CurrentValue
		{
			[CompilerGenerated]
			get
			{
				return <CurrentValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CurrentValue>k__BackingField, value, StringComparison.Ordinal))
				{
					<CurrentValue>k__BackingField = value;
					OnCurrentValueChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentValue);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnCurrentValueChanged()
		{
			Enable = CurrentValue != Value;
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SoftwareRunTime : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Key>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <KeyDescription>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ValueDescription>k__BackingField;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return <Key>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Key>k__BackingField, value, StringComparison.Ordinal))
				{
					<Key>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Key);
				}
			}
		}

		public string KeyDescription
		{
			[CompilerGenerated]
			get
			{
				return <KeyDescription>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<KeyDescription>k__BackingField, value, StringComparison.Ordinal))
				{
					<KeyDescription>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.KeyDescription);
				}
			}
		}

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		public string ValueDescription
		{
			[CompilerGenerated]
			get
			{
				return <ValueDescription>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ValueDescription>k__BackingField, value, StringComparison.Ordinal))
				{
					<ValueDescription>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ValueDescription);
				}
			}
		}
	}
	public class SystemConfig : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ConfigurationItem>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SetValue>k__BackingField;

		[JsonProperty("configurationItem")]
		public string ConfigurationItem
		{
			[CompilerGenerated]
			get
			{
				return <ConfigurationItem>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ConfigurationItem>k__BackingField, value, StringComparison.Ordinal))
				{
					<ConfigurationItem>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ConfigurationItem);
				}
			}
		}

		[JsonProperty("setValue")]
		public string SetValue
		{
			[CompilerGenerated]
			get
			{
				return <SetValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SetValue>k__BackingField, value, StringComparison.Ordinal))
				{
					<SetValue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SetValue);
				}
			}
		}
	}
	public class Temporary_ChageMapping : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Enable>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Host>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <HostName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Address>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MedianMachineName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Chan>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChanName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DataPath>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <HasSensor>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Instruction> <SensorInstructions>k__BackingField;

		public bool Enable
		{
			[CompilerGenerated]
			get
			{
				return <Enable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Enable>k__BackingField != value)
				{
					<Enable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Enable);
				}
			}
		} = true;


		public string Host
		{
			[CompilerGenerated]
			get
			{
				return <Host>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Host>k__BackingField, value, StringComparison.Ordinal))
				{
					<Host>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Host);
				}
			}
		}

		public string HostName
		{
			[CompilerGenerated]
			get
			{
				return <HostName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<HostName>k__BackingField, value, StringComparison.Ordinal))
				{
					<HostName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HostName);
				}
			}
		}

		public string Address
		{
			[CompilerGenerated]
			get
			{
				return <Address>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Address>k__BackingField, value, StringComparison.Ordinal))
				{
					<Address>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MedianMachineDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Address);
				}
			}
		}

		public string MedianMachineName
		{
			[CompilerGenerated]
			get
			{
				return <MedianMachineName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MedianMachineName>k__BackingField, value, StringComparison.Ordinal))
				{
					<MedianMachineName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MedianMachineDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MedianMachineName);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string MedianMachineDisplay
		{
			get
			{
				if (string.IsNullOrWhiteSpace(MedianMachineName))
				{
					return Address;
				}
				return MedianMachineName;
			}
			set
			{
				if (!string.Equals(MedianMachineDisplay, value, StringComparison.Ordinal))
				{
					MedianMachineName = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MedianMachineDisplay);
				}
			}
		}

		public string Chan
		{
			[CompilerGenerated]
			get
			{
				return <Chan>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Chan>k__BackingField, value, StringComparison.Ordinal))
				{
					<Chan>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Chan);
				}
			}
		}

		public string ChanName
		{
			[CompilerGenerated]
			get
			{
				return <ChanName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChanName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChanName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanName);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string ChanDisplay
		{
			get
			{
				if (string.IsNullOrWhiteSpace(ChanName))
				{
					return Chan;
				}
				return ChanName;
			}
			set
			{
				if (!string.Equals(ChanDisplay, value, StringComparison.Ordinal))
				{
					ChanName = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanDisplay);
				}
			}
		}

		public string DataPath
		{
			[CompilerGenerated]
			get
			{
				return <DataPath>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DataPath>k__BackingField, value, StringComparison.Ordinal))
				{
					<DataPath>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataPath);
				}
			}
		}

		public bool HasSensor
		{
			[CompilerGenerated]
			get
			{
				return <HasSensor>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<HasSensor>k__BackingField != value)
				{
					<HasSensor>k__BackingField = value;
					OnHasSensorChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasSensor);
				}
			}
		}

		public ObservableCollection<Instruction> SensorInstructions
		{
			[CompilerGenerated]
			get
			{
				return <SensorInstructions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<SensorInstructions>k__BackingField, value))
				{
					<SensorInstructions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SensorInstructions);
				}
			}
		}

		private void OnHasSensorChanged()
		{
			SensorInstructions = (HasSensor ? new ObservableCollection<Instruction>() : null);
		}
	}
	[Entity.Models.Description("测试过程缓存")]
	public class TestCache : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CacheId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TestName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Channel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Cache> <Cache>k__BackingField;

		public string CacheId
		{
			[CompilerGenerated]
			get
			{
				return <CacheId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CacheId>k__BackingField, value, StringComparison.Ordinal))
				{
					<CacheId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CacheId);
				}
			}
		} = Guid.NewGuid().ToString();


		[Entity.Models.Description("测试名称")]
		public string TestName
		{
			[CompilerGenerated]
			get
			{
				return <TestName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TestName>k__BackingField, value, StringComparison.Ordinal))
				{
					<TestName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestName);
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

		[Entity.Models.Description("条码")]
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

		[Entity.Models.Description("缓存数据")]
		public ObservableCollection<Cache> Cache
		{
			[CompilerGenerated]
			get
			{
				return <Cache>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Cache>k__BackingField, value))
				{
					<Cache>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Cache);
				}
			}
		} = new ObservableCollection<Cache>();

	}
	public class Cache
	{
		[Entity.Models.Description("工步索引")]
		public int StepIndex { get; set; }

		[Entity.Models.Description("工步名称")]
		public string StepName { get; set; }

		[Entity.Models.Description("变量")]
		public ObservableCollection<Variable> Variables { get; set; } = new ObservableCollection<Variable>();

	}
	public class UpdateLog : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Version>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Content>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UpdateTime>k__BackingField;

		public string Version
		{
			[CompilerGenerated]
			get
			{
				return <Version>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Version>k__BackingField, value, StringComparison.Ordinal))
				{
					<Version>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Version);
				}
			}
		}

		public string Content
		{
			[CompilerGenerated]
			get
			{
				return <Content>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Content>k__BackingField, value, StringComparison.Ordinal))
				{
					<Content>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Content);
				}
			}
		}

		public string UpdateTime
		{
			[CompilerGenerated]
			get
			{
				return <UpdateTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UpdateTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<UpdateTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UpdateTime);
				}
			}
		}
	}
	[Entity.Models.Description("用户信息")]
	public class User : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UserId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Password>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UserName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Avatar>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Status>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<string> <RoleIds>k__BackingField;

		[JsonProperty("userid")]
		public string UserId
		{
			[CompilerGenerated]
			get
			{
				return <UserId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UserId>k__BackingField, value, StringComparison.Ordinal))
				{
					<UserId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UserId);
				}
			}
		}

		[JsonProperty("password")]
		public string Password
		{
			[CompilerGenerated]
			get
			{
				return <Password>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Password>k__BackingField, value, StringComparison.Ordinal))
				{
					<Password>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Password);
				}
			}
		}

		[JsonProperty("username")]
		public string UserName
		{
			[CompilerGenerated]
			get
			{
				return <UserName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UserName>k__BackingField, value, StringComparison.Ordinal))
				{
					<UserName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.NameFirst);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UserName);
				}
			}
		} = "NewUser";


		[BsonIgnore]
		public string NameFirst
		{
			get
			{
				char c = UserName[0];
				if (char.IsLetter(c))
				{
					return char.ToUpper(c).ToString();
				}
				if (char.IsDigit(c) || char.IsPunctuation(c))
				{
					return "#";
				}
				return c.ToString();
			}
		}

		[JsonProperty("avatar")]
		public string Avatar
		{
			[CompilerGenerated]
			get
			{
				return <Avatar>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Avatar>k__BackingField, value, StringComparison.Ordinal))
				{
					<Avatar>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Avatar);
				}
			}
		}

		[JsonProperty("status")]
		public int Status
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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Status);
				}
			}
		}

		[JsonProperty("roleids")]
		public ObservableCollection<string> RoleIds
		{
			[CompilerGenerated]
			get
			{
				return <RoleIds>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<RoleIds>k__BackingField, value))
				{
					<RoleIds>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RoleIds);
				}
			}
		} = new ObservableCollection<string>();

	}
	public class WorkStationHisOCV : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private IEnumerable<OcvTransferData> <TestDataHis>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private IEnumerable<string> <OriDataHis>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <RunTime>k__BackingField;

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

		public IEnumerable<OcvTransferData> TestDataHis
		{
			[CompilerGenerated]
			get
			{
				return <TestDataHis>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TestDataHis>k__BackingField, value))
				{
					<TestDataHis>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestDataHis);
				}
			}
		}

		public IEnumerable<string> OriDataHis
		{
			[CompilerGenerated]
			get
			{
				return <OriDataHis>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<OriDataHis>k__BackingField, value))
				{
					<OriDataHis>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OriDataHis);
				}
			}
		}

		public string RunTime
		{
			[CompilerGenerated]
			get
			{
				return <RunTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<RunTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<RunTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RunTime);
				}
			}
		}
	}
}
namespace Entity.Table.CustomTable.Volvo
{
	public class Volov_Communication_UDP_Log
	{
		public string BatteryCode { get; set; }

		public string Timestamp { get; set; }

		public TransmissionDirection TransmissionDirection { get; set; }

		public string Frame { get; set; }
	}
	public enum Volvo_FormatType
	{
		Unsigned_Byte,
		Signed_Byte,
		Motorola
	}
	public enum Volvo_ActionType
	{
		Instruction,
		MeasurementAlways,
		Bind,
		Respond,
		MeasurementValue
	}
	public class Volvo_OneEngine_Condition : BaseCondition
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Volvo_OneEngine_Action> <Volvo_OneEngine_Actions>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsEdit>k__BackingField;

		public ObservableCollection<Volvo_OneEngine_Action> Volvo_OneEngine_Actions
		{
			[CompilerGenerated]
			get
			{
				return <Volvo_OneEngine_Actions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Volvo_OneEngine_Actions>k__BackingField, value))
				{
					<Volvo_OneEngine_Actions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Volvo_OneEngine_Actions);
				}
			}
		} = new ObservableCollection<Volvo_OneEngine_Action>();


		[BsonIgnore]
		public bool IsEdit
		{
			[CompilerGenerated]
			get
			{
				return <IsEdit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsEdit>k__BackingField != value)
				{
					<IsEdit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsEdit);
				}
			}
		} = false;

	}
	public class Volvo_OneEngine_Action : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Volvo_ActionType <ActionType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Instruction <Instruction>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Volvo_OneEngine_Tx_Item <Volvo_OneEngine_Tx_Item>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<BaseCondition> <ExecutionConditions>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsExecutionConditionEdit>k__BackingField;

		public Volvo_ActionType ActionType
		{
			[CompilerGenerated]
			get
			{
				return <ActionType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ActionType>k__BackingField != value)
				{
					<ActionType>k__BackingField = value;
					OnActionTypeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ActionType);
				}
			}
		}

		public Instruction Instruction
		{
			[CompilerGenerated]
			get
			{
				return <Instruction>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Instruction>k__BackingField, value))
				{
					<Instruction>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Instruction);
				}
			}
		}

		public Volvo_OneEngine_Tx_Item Volvo_OneEngine_Tx_Item
		{
			[CompilerGenerated]
			get
			{
				return <Volvo_OneEngine_Tx_Item>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Volvo_OneEngine_Tx_Item>k__BackingField, value))
				{
					<Volvo_OneEngine_Tx_Item>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Volvo_OneEngine_Tx_Item);
				}
			}
		}

		public ObservableCollection<BaseCondition> ExecutionConditions
		{
			[CompilerGenerated]
			get
			{
				return <ExecutionConditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ExecutionConditions>k__BackingField, value))
				{
					<ExecutionConditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ExecutionConditions);
				}
			}
		} = new ObservableCollection<BaseCondition>();


		[BsonIgnore]
		public bool IsExecutionConditionEdit
		{
			[CompilerGenerated]
			get
			{
				return <IsExecutionConditionEdit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsExecutionConditionEdit>k__BackingField != value)
				{
					<IsExecutionConditionEdit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsExecutionConditionEdit);
				}
			}
		} = false;


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnActionTypeChanged()
		{
			if (ActionType > Volvo_ActionType.MeasurementAlways)
			{
				Instruction = null;
			}
			else
			{
				Volvo_OneEngine_Tx_Item = null;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Volvo_OneEngine_Protocol : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Volvo_Vcats_Rx_ItemID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Volvo_Vcats_Rx_Item_Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Volvo_OneEngine_Condition> <Conditions>k__BackingField;

		public string Volvo_Vcats_Rx_ItemID
		{
			[CompilerGenerated]
			get
			{
				return <Volvo_Vcats_Rx_ItemID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Volvo_Vcats_Rx_ItemID>k__BackingField, value, StringComparison.Ordinal))
				{
					<Volvo_Vcats_Rx_ItemID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Volvo_Vcats_Rx_ItemID);
				}
			}
		}

		[BsonIgnore]
		public string Volvo_Vcats_Rx_Item_Description
		{
			[CompilerGenerated]
			get
			{
				return <Volvo_Vcats_Rx_Item_Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Volvo_Vcats_Rx_Item_Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Volvo_Vcats_Rx_Item_Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Volvo_Vcats_Rx_Item_Description);
				}
			}
		}

		public ObservableCollection<Volvo_OneEngine_Condition> Conditions
		{
			[CompilerGenerated]
			get
			{
				return <Conditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Conditions>k__BackingField, value))
				{
					<Conditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Conditions);
				}
			}
		} = new ObservableCollection<Volvo_OneEngine_Condition>();

	}
	public class Volvo_OneEngine_Rx_Item : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StartByte>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Len>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Volvo_FormatType <FormatType>k__BackingField;

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		public int StartByte
		{
			[CompilerGenerated]
			get
			{
				return <StartByte>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StartByte>k__BackingField != value)
				{
					<StartByte>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartByte);
				}
			}
		}

		public int Len
		{
			[CompilerGenerated]
			get
			{
				return <Len>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Len>k__BackingField != value)
				{
					<Len>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Len);
				}
			}
		} = 1;


		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		public Volvo_FormatType FormatType
		{
			[CompilerGenerated]
			get
			{
				return <FormatType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<FormatType>k__BackingField != value)
				{
					<FormatType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FormatType);
				}
			}
		}
	}
	public class Volvo_OneEngine_Tx_Bak : INotifyPropertyChanged
	{
		private object locker = new object();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private byte[] <Tx>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result_Bus_Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result_Bus_Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result_ChargeCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result_DischargeCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result_WeldCheck_Point1To2>k__BackingField;

		public byte[] Tx
		{
			[CompilerGenerated]
			get
			{
				return <Tx>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Tx>k__BackingField, value))
				{
					<Tx>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ServiceID);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToggleByte);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryIdentificationNumber);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_MainPole_A);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_Point_B);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_Point_C);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_Point_D);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_MainPole_E);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_HV_CircuitOutsideContactor_Neg);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_HV_CircuitOutsideContactor_Pos);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Start_Conditions);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryType);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HV_Plug);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Battery_Market);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Battery_WheelDrive);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.None);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WeldCheck_Point1To2);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_MSD_02_U_Main_Relay_HV_Neg);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_MSD_17_U_Main_Relay_HV_Pos);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_02_U_Main_Relay_HV_Neg);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_CIDD_POS_1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_IEM_Neg);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_DC_Charge_P1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_DC_Charge_N1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_17_U_Main_Relay_HV_Pos);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LocationFactory);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BITStatus);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RequestDischarge);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RequestCharge);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCurrent);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeCurrent);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChaOrDChTimeout);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_MainPole_A);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_Point_B);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_Point_C);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_Point_D);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_MainPole_E);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_HV_CircuitOutsideContactor_Neg);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_HV_CircuitOutsideContactor_Pos);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_MSD_02_U_Main_Relay_HV_Neg);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_MSD_17_U_Main_Relay_HV_Pos);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_02_U_Main_Relay_HV_Neg);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_17_U_Main_Relay_HV_Pos);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_CIDD_POS_1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_IEM_Neg);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_DC_Charge_P1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_DC_Charge_N1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MSD_Relay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Battery_Contactors_Are_Closed);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_0);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_2);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_3);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_4);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_5);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_6);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_7);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_8);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_9);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_10);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_11);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_12);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_13);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_14);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_15);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_0);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_2);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_3);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_4);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_5);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_6);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_7);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LV_PSU);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LV_PSU_Over_Voltage_Protection);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LV_PSU_Max_Voltage);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LV_PSU_Max_Current);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Low_Voltage_Measurement_Request);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Low_Voltage_Measurement_Point_1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Low_Voltage_Measurement_Point_2);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Low_Voltage_Measurement_Point_3);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Tx);
				}
			}
		} = new byte[112];


		public string ServiceID
		{
			get
			{
				return GetElement(0).ByteToHexString();
			}
			set
			{
				if (!string.Equals(ServiceID, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 0);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ServiceID);
				}
			}
		}

		public short ToggleByte
		{
			get
			{
				return GetElement(1);
			}
			set
			{
				if (ToggleByte != value)
				{
					SetTxElement((byte)value, 1);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToggleByte);
				}
			}
		}

		public string BatteryIdentificationNumber
		{
			get
			{
				return GetElements(2, 5).ByteToHexString();
			}
			set
			{
				if (!string.Equals(BatteryIdentificationNumber, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 2);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryIdentificationNumber);
				}
			}
		}

		public string IsolationMeasurement_MainPole_A
		{
			get
			{
				return GetElement(7).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IsolationMeasurement_MainPole_A, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 7);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_MainPole_A);
				}
			}
		}

		public string IsolationMeasurement_Point_B
		{
			get
			{
				return GetElement(8).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IsolationMeasurement_Point_B, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 8);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_Point_B);
				}
			}
		}

		public string IsolationMeasurement_Point_C
		{
			get
			{
				return GetElement(9).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IsolationMeasurement_Point_C, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 9);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_Point_C);
				}
			}
		}

		public string IsolationMeasurement_Point_D
		{
			get
			{
				return GetElement(10).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IsolationMeasurement_Point_D, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 10);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_Point_D);
				}
			}
		}

		public string IsolationMeasurement_MainPole_E
		{
			get
			{
				return GetElement(11).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IsolationMeasurement_MainPole_E, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 11);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_MainPole_E);
				}
			}
		}

		public string IsolationMeasurement_HV_CircuitOutsideContactor_Neg
		{
			get
			{
				return GetElement(12).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IsolationMeasurement_HV_CircuitOutsideContactor_Neg, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 12);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_HV_CircuitOutsideContactor_Neg);
				}
			}
		}

		public string IsolationMeasurement_HV_CircuitOutsideContactor_Pos
		{
			get
			{
				return GetElement(13).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IsolationMeasurement_HV_CircuitOutsideContactor_Pos, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 13);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsolationMeasurement_HV_CircuitOutsideContactor_Pos);
				}
			}
		}

		public string Start_Conditions
		{
			get
			{
				return GetElement(14).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Start_Conditions, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 14);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Start_Conditions);
				}
			}
		}

		public string BatteryType
		{
			get
			{
				return GetElement(15).ByteToHexString();
			}
			set
			{
				if (!string.Equals(BatteryType, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 15);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryType);
				}
			}
		}

		public string HV_Plug
		{
			get
			{
				return GetElement(16).ByteToHexString();
			}
			set
			{
				if (!string.Equals(HV_Plug, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 16);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HV_Plug);
				}
			}
		}

		public string Battery_Market
		{
			get
			{
				return GetElement(17).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Battery_Market, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 17);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Battery_Market);
				}
			}
		}

		public string Battery_WheelDrive
		{
			get
			{
				return GetElement(18).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Battery_WheelDrive, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 18);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Battery_WheelDrive);
				}
			}
		}

		public string None
		{
			get
			{
				return GetElement(19).ByteToHexString();
			}
			set
			{
				if (!string.Equals(None, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 19);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.None);
				}
			}
		}

		public string WeldCheck_Point1To2
		{
			get
			{
				return GetElement(20).ByteToHexString();
			}
			set
			{
				if (!string.Equals(WeldCheck_Point1To2, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 20);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WeldCheck_Point1To2);
				}
			}
		}

		public string PackVoltage_MSD_02_U_Main_Relay_HV_Neg
		{
			get
			{
				return GetElement(21).ByteToHexString();
			}
			set
			{
				if (!string.Equals(PackVoltage_MSD_02_U_Main_Relay_HV_Neg, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 21);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_MSD_02_U_Main_Relay_HV_Neg);
				}
			}
		}

		public string PackVoltage_MSD_17_U_Main_Relay_HV_Pos
		{
			get
			{
				return GetElement(22).ByteToHexString();
			}
			set
			{
				if (!string.Equals(PackVoltage_MSD_17_U_Main_Relay_HV_Pos, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 22);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_MSD_17_U_Main_Relay_HV_Pos);
				}
			}
		}

		public string PackVoltage_02_U_Main_Relay_HV_Neg
		{
			get
			{
				return GetElement(23).ByteToHexString();
			}
			set
			{
				if (!string.Equals(PackVoltage_02_U_Main_Relay_HV_Neg, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 23);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_02_U_Main_Relay_HV_Neg);
				}
			}
		}

		public string PackVoltage_CIDD_POS_1
		{
			get
			{
				return GetElement(24).ByteToHexString();
			}
			set
			{
				if (!string.Equals(PackVoltage_CIDD_POS_1, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 24);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_CIDD_POS_1);
				}
			}
		}

		public string PackVoltage_IEM_Neg
		{
			get
			{
				return GetElement(25).ByteToHexString();
			}
			set
			{
				if (!string.Equals(PackVoltage_IEM_Neg, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 25);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_IEM_Neg);
				}
			}
		}

		public string PackVoltage_DC_Charge_P1
		{
			get
			{
				return GetElement(26).ByteToHexString();
			}
			set
			{
				if (!string.Equals(PackVoltage_DC_Charge_P1, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 26);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_DC_Charge_P1);
				}
			}
		}

		public string PackVoltage_DC_Charge_N1
		{
			get
			{
				return GetElement(27).ByteToHexString();
			}
			set
			{
				if (!string.Equals(PackVoltage_DC_Charge_N1, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 27);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_DC_Charge_N1);
				}
			}
		}

		public string PackVoltage_17_U_Main_Relay_HV_Pos
		{
			get
			{
				return GetElement(28).ByteToHexString();
			}
			set
			{
				if (!string.Equals(PackVoltage_17_U_Main_Relay_HV_Pos, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 28);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackVoltage_17_U_Main_Relay_HV_Pos);
				}
			}
		}

		public string LocationFactory
		{
			get
			{
				return GetElement(29).ByteToHexString();
			}
			set
			{
				if (!string.Equals(LocationFactory, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 29);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LocationFactory);
				}
			}
		}

		public string BITStatus
		{
			get
			{
				return GetElement(30).ByteToHexString();
			}
			set
			{
				if (!string.Equals(BITStatus, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 30);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BITStatus);
				}
			}
		}

		public string RequestDischarge
		{
			get
			{
				return GetElement(31).ByteToHexString();
			}
			set
			{
				if (!string.Equals(RequestDischarge, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 31);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RequestDischarge);
				}
			}
		}

		public string RequestCharge
		{
			get
			{
				return GetElement(32).ByteToHexString();
			}
			set
			{
				if (!string.Equals(RequestCharge, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 32);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RequestCharge);
				}
			}
		}

		public string ChargeCurrent
		{
			get
			{
				return GetElement(33).ByteToHexString();
			}
			set
			{
				if (!string.Equals(ChargeCurrent, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 33);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCurrent);
				}
			}
		}

		public string DischargeCurrent
		{
			get
			{
				return GetElement(34).ByteToHexString();
			}
			set
			{
				if (!string.Equals(DischargeCurrent, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 34);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeCurrent);
				}
			}
		}

		public string ChaOrDChTimeout
		{
			get
			{
				return GetElement(35).ByteToHexString();
			}
			set
			{
				if (!string.Equals(ChaOrDChTimeout, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 35);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChaOrDChTimeout);
				}
			}
		}

		public string Result_IsolationMeasurement_MainPole_A
		{
			get
			{
				return GetElements(36, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_IsolationMeasurement_MainPole_A, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 36);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_MainPole_A);
				}
			}
		}

		public string Result_IsolationMeasurement_Point_B
		{
			get
			{
				return GetElements(38, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_IsolationMeasurement_Point_B, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 38);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_Point_B);
				}
			}
		}

		public string Result_IsolationMeasurement_Point_C
		{
			get
			{
				return GetElements(40, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_IsolationMeasurement_Point_C, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 40);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_Point_C);
				}
			}
		}

		public string Result_IsolationMeasurement_Point_D
		{
			get
			{
				return GetElements(42, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_IsolationMeasurement_Point_D, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 42);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_Point_D);
				}
			}
		}

		public string Result_IsolationMeasurement_MainPole_E
		{
			get
			{
				return GetElements(44, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_IsolationMeasurement_MainPole_E, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 44);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_MainPole_E);
				}
			}
		}

		public string Result_IsolationMeasurement_HV_CircuitOutsideContactor_Neg
		{
			get
			{
				return GetElements(46, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_IsolationMeasurement_HV_CircuitOutsideContactor_Neg, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 46);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_HV_CircuitOutsideContactor_Neg);
				}
			}
		}

		public string Result_IsolationMeasurement_HV_CircuitOutsideContactor_Pos
		{
			get
			{
				return GetElements(48, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_IsolationMeasurement_HV_CircuitOutsideContactor_Pos, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 48);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_IsolationMeasurement_HV_CircuitOutsideContactor_Pos);
				}
			}
		}

		public string Result_PackVoltage_MSD_02_U_Main_Relay_HV_Neg
		{
			get
			{
				return GetElements(50, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_PackVoltage_MSD_02_U_Main_Relay_HV_Neg, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 50);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_MSD_02_U_Main_Relay_HV_Neg);
				}
			}
		}

		public string Result_PackVoltage_MSD_17_U_Main_Relay_HV_Pos
		{
			get
			{
				return GetElements(52, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_PackVoltage_MSD_17_U_Main_Relay_HV_Pos, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 52);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_MSD_17_U_Main_Relay_HV_Pos);
				}
			}
		}

		public string Result_PackVoltage_02_U_Main_Relay_HV_Neg
		{
			get
			{
				return GetElements(54, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_PackVoltage_02_U_Main_Relay_HV_Neg, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 54);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_02_U_Main_Relay_HV_Neg);
				}
			}
		}

		public string Result_PackVoltage_17_U_Main_Relay_HV_Pos
		{
			get
			{
				return GetElements(56, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_PackVoltage_17_U_Main_Relay_HV_Pos, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 56);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_17_U_Main_Relay_HV_Pos);
				}
			}
		}

		public string Result_PackVoltage_CIDD_POS_1
		{
			get
			{
				return GetElements(58, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_PackVoltage_CIDD_POS_1, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 58);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_CIDD_POS_1);
				}
			}
		}

		public string Result_PackVoltage_IEM_Neg
		{
			get
			{
				return GetElements(60, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_PackVoltage_IEM_Neg, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 60);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_IEM_Neg);
				}
			}
		}

		public string Result_PackVoltage_DC_Charge_P1
		{
			get
			{
				return GetElements(62, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_PackVoltage_DC_Charge_P1, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 62);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_DC_Charge_P1);
				}
			}
		}

		public string Result_PackVoltage_DC_Charge_N1
		{
			get
			{
				return GetElements(64, 2).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Result_PackVoltage_DC_Charge_N1, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 64);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_PackVoltage_DC_Charge_N1);
				}
			}
		}

		public string Result_Bus_Voltage
		{
			[CompilerGenerated]
			get
			{
				return <Result_Bus_Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result_Bus_Voltage>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result_Bus_Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_Bus_Voltage);
				}
			}
		}

		public string Result_Bus_Current
		{
			[CompilerGenerated]
			get
			{
				return <Result_Bus_Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result_Bus_Current>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result_Bus_Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_Bus_Current);
				}
			}
		}

		public string Result_ChargeCurrent
		{
			[CompilerGenerated]
			get
			{
				return <Result_ChargeCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result_ChargeCurrent>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result_ChargeCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_ChargeCurrent);
				}
			}
		}

		public string Result_DischargeCurrent
		{
			[CompilerGenerated]
			get
			{
				return <Result_DischargeCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result_DischargeCurrent>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result_DischargeCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_DischargeCurrent);
				}
			}
		}

		public string Result_WeldCheck_Point1To2
		{
			[CompilerGenerated]
			get
			{
				return <Result_WeldCheck_Point1To2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result_WeldCheck_Point1To2>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result_WeldCheck_Point1To2>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result_WeldCheck_Point1To2);
				}
			}
		}

		public string MSD_Relay
		{
			get
			{
				return GetElement(74).ByteToHexString();
			}
			set
			{
				if (!string.Equals(MSD_Relay, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 74);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MSD_Relay);
				}
			}
		}

		public string Battery_Contactors_Are_Closed
		{
			get
			{
				return GetElement(75).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Battery_Contactors_Are_Closed, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 75);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Battery_Contactors_Are_Closed);
				}
			}
		}

		public string IO_Output_Port_0
		{
			get
			{
				return GetElement(82).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_0, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 82);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_0);
				}
			}
		}

		public string IO_Output_Port_1
		{
			get
			{
				return GetElement(83).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_1, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 83);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_1);
				}
			}
		}

		public string IO_Output_Port_2
		{
			get
			{
				return GetElement(84).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_2, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 84);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_2);
				}
			}
		}

		public string IO_Output_Port_3
		{
			get
			{
				return GetElement(85).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_3, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 85);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_3);
				}
			}
		}

		public string IO_Output_Port_4
		{
			get
			{
				return GetElement(86).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_4, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 86);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_4);
				}
			}
		}

		public string IO_Output_Port_5
		{
			get
			{
				return GetElement(87).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_5, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 87);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_5);
				}
			}
		}

		public string IO_Output_Port_6
		{
			get
			{
				return GetElement(88).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_6, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 88);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_6);
				}
			}
		}

		public string IO_Output_Port_7
		{
			get
			{
				return GetElement(89).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_7, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 89);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_7);
				}
			}
		}

		public string IO_Output_Port_8
		{
			get
			{
				return GetElement(90).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_8, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 90);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_8);
				}
			}
		}

		public string IO_Output_Port_9
		{
			get
			{
				return GetElement(91).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_9, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 91);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_9);
				}
			}
		}

		public string IO_Output_Port_10
		{
			get
			{
				return GetElement(92).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_10, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 92);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_10);
				}
			}
		}

		public string IO_Output_Port_11
		{
			get
			{
				return GetElement(93).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_11, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 93);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_11);
				}
			}
		}

		public string IO_Output_Port_12
		{
			get
			{
				return GetElement(94).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_12, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 94);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_12);
				}
			}
		}

		public string IO_Output_Port_13
		{
			get
			{
				return GetElement(95).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_13, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 95);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_13);
				}
			}
		}

		public string IO_Output_Port_14
		{
			get
			{
				return GetElement(96).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_14, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 96);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_14);
				}
			}
		}

		public string IO_Output_Port_15
		{
			get
			{
				return GetElement(97).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Output_Port_15, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 97);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Output_Port_15);
				}
			}
		}

		public string IO_Input_Port_0
		{
			get
			{
				return GetElement(98).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Input_Port_0, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 98);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_0);
				}
			}
		}

		public string IO_Input_Port_1
		{
			get
			{
				return GetElement(99).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Input_Port_1, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 99);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_1);
				}
			}
		}

		public string IO_Input_Port_2
		{
			get
			{
				return GetElement(100).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Input_Port_2, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 100);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_2);
				}
			}
		}

		public string IO_Input_Port_3
		{
			get
			{
				return GetElement(101).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Input_Port_3, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 101);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_3);
				}
			}
		}

		public string IO_Input_Port_4
		{
			get
			{
				return GetElement(102).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Input_Port_4, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 102);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_4);
				}
			}
		}

		public string IO_Input_Port_5
		{
			get
			{
				return GetElement(103).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Input_Port_5, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 103);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_5);
				}
			}
		}

		public string IO_Input_Port_6
		{
			get
			{
				return GetElement(104).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Input_Port_6, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 104);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_6);
				}
			}
		}

		public string IO_Input_Port_7
		{
			get
			{
				return GetElement(105).ByteToHexString();
			}
			set
			{
				if (!string.Equals(IO_Input_Port_7, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 105);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IO_Input_Port_7);
				}
			}
		}

		public string LV_PSU
		{
			get
			{
				return GetElement(106).ByteToHexString();
			}
			set
			{
				if (!string.Equals(LV_PSU, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 106);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LV_PSU);
				}
			}
		}

		public string LV_PSU_Over_Voltage_Protection
		{
			get
			{
				return GetElement(107).ByteToHexString();
			}
			set
			{
				if (!string.Equals(LV_PSU_Over_Voltage_Protection, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 107);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LV_PSU_Over_Voltage_Protection);
				}
			}
		}

		public string LV_PSU_Max_Voltage
		{
			get
			{
				return GetElement(108).ByteToHexString();
			}
			set
			{
				if (!string.Equals(LV_PSU_Max_Voltage, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 108);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LV_PSU_Max_Voltage);
				}
			}
		}

		public string LV_PSU_Max_Current
		{
			get
			{
				return GetElement(109).ByteToHexString();
			}
			set
			{
				if (!string.Equals(LV_PSU_Max_Current, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 109);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LV_PSU_Max_Current);
				}
			}
		}

		public string Low_Voltage_Measurement_Request
		{
			get
			{
				return GetElement(109).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Low_Voltage_Measurement_Request, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 109);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Low_Voltage_Measurement_Request);
				}
			}
		}

		public string Low_Voltage_Measurement_Point_1
		{
			get
			{
				return GetElement(110).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Low_Voltage_Measurement_Point_1, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 110);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Low_Voltage_Measurement_Point_1);
				}
			}
		}

		public string Low_Voltage_Measurement_Point_2
		{
			get
			{
				return GetElement(111).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Low_Voltage_Measurement_Point_2, value, StringComparison.Ordinal))
				{
					SetTxElement(value.HexStringToByte(), 111);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Low_Voltage_Measurement_Point_2);
				}
			}
		}

		public string Low_Voltage_Measurement_Point_3
		{
			get
			{
				return GetElements(112, 4).ByteToHexString();
			}
			set
			{
				if (!string.Equals(Low_Voltage_Measurement_Point_3, value, StringComparison.Ordinal))
				{
					SetTxElements(value.HexStringToByte(), 112);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Low_Voltage_Measurement_Point_3);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void SetTxElement(byte buf, int index)
		{
			lock (locker)
			{
				Tx[index] = buf;
			}
		}

		private void SetTxElements(byte[] buf, int index)
		{
			lock (locker)
			{
				for (int i = 0; i < buf.Length; i++)
				{
					Tx[index + i] = buf[i];
				}
			}
		}

		private byte GetElement(int index)
		{
			lock (locker)
			{
				return Tx[index];
			}
		}

		private byte[] GetElements(int index, int len)
		{
			lock (locker)
			{
				return Tx.Skip(index).Take(len).ToArray();
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Volvo_OneEngine_Tx_Item : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StartByte>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Len>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Volvo_FormatType <FormatType>k__BackingField;

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		public int StartByte
		{
			[CompilerGenerated]
			get
			{
				return <StartByte>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StartByte>k__BackingField != value)
				{
					<StartByte>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartByte);
				}
			}
		}

		public int Len
		{
			[CompilerGenerated]
			get
			{
				return <Len>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Len>k__BackingField != value)
				{
					<Len>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Len);
				}
			}
		} = 1;


		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		public Volvo_FormatType FormatType
		{
			[CompilerGenerated]
			get
			{
				return <FormatType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<FormatType>k__BackingField != value)
				{
					<FormatType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FormatType);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public string ToolTip => $"Description: {Description}\r\nFormatType: {FormatType}\r\nStartByte: {StartByte}\r\nLen: {Len}";
	}
}
namespace Entity.MySqlTable
{
	public class BaseEntity
	{
	}
	public class ChargeHisDetail : BaseEntity, INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <CreateTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <RecordId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BarCode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <LastPos>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <UnitNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ChannelId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CycleId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepNameDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AbsoluteTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <RecordTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DisChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DisChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Resistance>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Temperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Capacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Energy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ActivePower>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CycChagerCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CycDischagerCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <TotalCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CycChagerEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CycDischagerEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AuxVoltageList>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AuxTemList>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AuxPresureList>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <TotalCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private uint <IncubatorTemp>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private uint <IncubatorHum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Frequency>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Amplitude>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <AuxVoltageSum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Calibration>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargePower>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <iChillerState>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillSetFlow>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillSetTemperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillSetSuperHeat>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillSetSuperCool>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillSetPower>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillCurrentFlow>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillCurrentTemperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillOutletPressure>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChilReturnPressure>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillReturnTemperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ChillCycModel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <SocCalculate>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChillSetPressure>k__BackingField;

		public DateTime CreateTime
		{
			[CompilerGenerated]
			get
			{
				return <CreateTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<CreateTime>k__BackingField, value))
				{
					<CreateTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CreateTime);
				}
			}
		}

		[SugarColumn(IsIdentity = true)]
		public int id
		{
			[CompilerGenerated]
			get
			{
				return <id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<id>k__BackingField != value)
				{
					<id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.id);
				}
			}
		}

		[SugarColumn(IsPrimaryKey = true)]
		public int RecordId
		{
			[CompilerGenerated]
			get
			{
				return <RecordId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<RecordId>k__BackingField != value)
				{
					<RecordId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RecordId);
				}
			}
		}

		public string BarCode
		{
			[CompilerGenerated]
			get
			{
				return <BarCode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BarCode>k__BackingField, value, StringComparison.Ordinal))
				{
					<BarCode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BarCode);
				}
			}
		}

		public double LastPos
		{
			[CompilerGenerated]
			get
			{
				return <LastPos>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<LastPos>k__BackingField == value))
				{
					<LastPos>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LastPos);
				}
			}
		}

		public int UnitNum
		{
			[CompilerGenerated]
			get
			{
				return <UnitNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<UnitNum>k__BackingField != value)
				{
					<UnitNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UnitNum);
				}
			}
		}

		public int ChannelId
		{
			[CompilerGenerated]
			get
			{
				return <ChannelId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChannelId>k__BackingField != value)
				{
					<ChannelId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannelId);
				}
			}
		}

		public int CycleId
		{
			[CompilerGenerated]
			get
			{
				return <CycleId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CycleId>k__BackingField != value)
				{
					<CycleId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycleId);
				}
			}
		}

		public int StepNum
		{
			[CompilerGenerated]
			get
			{
				return <StepNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepNum>k__BackingField != value)
				{
					<StepNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepNum);
				}
			}
		}

		public int StepId
		{
			[CompilerGenerated]
			get
			{
				return <StepId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepId>k__BackingField != value)
				{
					<StepId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepId);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(64)")]
		public string StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepName>k__BackingField = value;
					OnStepNameChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		[SugarColumn(IsIgnore = true)]
		public string StepNameDisplay
		{
			[CompilerGenerated]
			get
			{
				return <StepNameDisplay>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepNameDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepNameDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepNameDisplay);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string AbsoluteTime
		{
			[CompilerGenerated]
			get
			{
				return <AbsoluteTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AbsoluteTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<AbsoluteTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AbsoluteTime);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(256)")]
		public string RecordTime
		{
			[CompilerGenerated]
			get
			{
				return <RecordTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<RecordTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<RecordTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RecordTime);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(256)")]
		public string StepTime
		{
			[CompilerGenerated]
			get
			{
				return <StepTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepTime);
				}
			}
		}

		public double Voltage
		{
			[CompilerGenerated]
			get
			{
				return <Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Voltage>k__BackingField == value))
				{
					<Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Voltage);
				}
			}
		}

		public double Current
		{
			[CompilerGenerated]
			get
			{
				return <Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Current>k__BackingField == value))
				{
					<Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Current);
				}
			}
		}

		public double ChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <ChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeCapacity>k__BackingField == value))
				{
					<ChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCapacity);
				}
			}
		}

		public double DisChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <DisChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DisChargeCapacity>k__BackingField == value))
				{
					<DisChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisChargeCapacity);
				}
			}
		}

		public double ChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <ChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeEnergy>k__BackingField == value))
				{
					<ChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeEnergy);
				}
			}
		}

		public double DisChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <DisChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DisChargeEnergy>k__BackingField == value))
				{
					<DisChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisChargeEnergy);
				}
			}
		}

		public double Resistance
		{
			[CompilerGenerated]
			get
			{
				return <Resistance>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Resistance>k__BackingField == value))
				{
					<Resistance>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Resistance);
				}
			}
		}

		public double Temperature
		{
			[CompilerGenerated]
			get
			{
				return <Temperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Temperature>k__BackingField == value))
				{
					<Temperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Temperature);
				}
			}
		}

		public double Capacity
		{
			[CompilerGenerated]
			get
			{
				return <Capacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Capacity>k__BackingField == value))
				{
					<Capacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Capacity);
				}
			}
		}

		public double Energy
		{
			[CompilerGenerated]
			get
			{
				return <Energy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Energy>k__BackingField == value))
				{
					<Energy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Energy);
				}
			}
		}

		public double ActivePower
		{
			[CompilerGenerated]
			get
			{
				return <ActivePower>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ActivePower>k__BackingField == value))
				{
					<ActivePower>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ActivePower);
				}
			}
		}

		public double CycChagerCapacity
		{
			[CompilerGenerated]
			get
			{
				return <CycChagerCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CycChagerCapacity>k__BackingField == value))
				{
					<CycChagerCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycChagerCapacity);
				}
			}
		}

		public double CycDischagerCapacity
		{
			[CompilerGenerated]
			get
			{
				return <CycDischagerCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CycDischagerCapacity>k__BackingField == value))
				{
					<CycDischagerCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycDischagerCapacity);
				}
			}
		}

		public double TotalCapacity
		{
			[CompilerGenerated]
			get
			{
				return <TotalCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<TotalCapacity>k__BackingField == value))
				{
					<TotalCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalCapacity);
				}
			}
		}

		public double CycChagerEnergy
		{
			[CompilerGenerated]
			get
			{
				return <CycChagerEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CycChagerEnergy>k__BackingField == value))
				{
					<CycChagerEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycChagerEnergy);
				}
			}
		}

		public double CycDischagerEnergy
		{
			[CompilerGenerated]
			get
			{
				return <CycDischagerEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CycDischagerEnergy>k__BackingField == value))
				{
					<CycDischagerEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycDischagerEnergy);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(256)")]
		public string AuxVoltageList
		{
			[CompilerGenerated]
			get
			{
				return <AuxVoltageList>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AuxVoltageList>k__BackingField, value, StringComparison.Ordinal))
				{
					<AuxVoltageList>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AuxVoltageList);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(256)")]
		public string AuxTemList
		{
			[CompilerGenerated]
			get
			{
				return <AuxTemList>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AuxTemList>k__BackingField, value, StringComparison.Ordinal))
				{
					<AuxTemList>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AuxTemList);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(256)")]
		public string AuxPresureList
		{
			[CompilerGenerated]
			get
			{
				return <AuxPresureList>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AuxPresureList>k__BackingField, value, StringComparison.Ordinal))
				{
					<AuxPresureList>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AuxPresureList);
				}
			}
		}

		public double TotalCurrent
		{
			[CompilerGenerated]
			get
			{
				return <TotalCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<TotalCurrent>k__BackingField == value))
				{
					<TotalCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalCurrent);
				}
			}
		}

		public uint IncubatorTemp
		{
			[CompilerGenerated]
			get
			{
				return <IncubatorTemp>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IncubatorTemp>k__BackingField != value)
				{
					<IncubatorTemp>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IncubatorTemp);
				}
			}
		}

		public uint IncubatorHum
		{
			[CompilerGenerated]
			get
			{
				return <IncubatorHum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IncubatorHum>k__BackingField != value)
				{
					<IncubatorHum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IncubatorHum);
				}
			}
		}

		public int Frequency
		{
			[CompilerGenerated]
			get
			{
				return <Frequency>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Frequency>k__BackingField != value)
				{
					<Frequency>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Frequency);
				}
			}
		}

		public int Amplitude
		{
			[CompilerGenerated]
			get
			{
				return <Amplitude>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Amplitude>k__BackingField != value)
				{
					<Amplitude>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Amplitude);
				}
			}
		}

		public int AuxVoltageSum
		{
			[CompilerGenerated]
			get
			{
				return <AuxVoltageSum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<AuxVoltageSum>k__BackingField != value)
				{
					<AuxVoltageSum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AuxVoltageSum);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(10000)")]
		public string Calibration
		{
			[CompilerGenerated]
			get
			{
				return <Calibration>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Calibration>k__BackingField, value, StringComparison.Ordinal))
				{
					<Calibration>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Calibration);
				}
			}
		}

		public double DischargeVoltage
		{
			[CompilerGenerated]
			get
			{
				return <DischargeVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeVoltage>k__BackingField == value))
				{
					<DischargeVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeVoltage);
				}
			}
		}

		public double DischargeCurrent
		{
			[CompilerGenerated]
			get
			{
				return <DischargeCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeCurrent>k__BackingField == value))
				{
					<DischargeCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeCurrent);
				}
			}
		}

		public double DischargePower
		{
			[CompilerGenerated]
			get
			{
				return <DischargePower>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargePower>k__BackingField == value))
				{
					<DischargePower>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargePower);
				}
			}
		}

		public int iChillerState
		{
			[CompilerGenerated]
			get
			{
				return <iChillerState>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<iChillerState>k__BackingField != value)
				{
					<iChillerState>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.iChillerState);
				}
			}
		}

		public double ChillSetFlow
		{
			[CompilerGenerated]
			get
			{
				return <ChillSetFlow>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillSetFlow>k__BackingField == value))
				{
					<ChillSetFlow>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillSetFlow);
				}
			}
		}

		public double ChillSetTemperature
		{
			[CompilerGenerated]
			get
			{
				return <ChillSetTemperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillSetTemperature>k__BackingField == value))
				{
					<ChillSetTemperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillSetTemperature);
				}
			}
		}

		public double ChillSetSuperHeat
		{
			[CompilerGenerated]
			get
			{
				return <ChillSetSuperHeat>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillSetSuperHeat>k__BackingField == value))
				{
					<ChillSetSuperHeat>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillSetSuperHeat);
				}
			}
		}

		public double ChillSetSuperCool
		{
			[CompilerGenerated]
			get
			{
				return <ChillSetSuperCool>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillSetSuperCool>k__BackingField == value))
				{
					<ChillSetSuperCool>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillSetSuperCool);
				}
			}
		}

		public double ChillSetPower
		{
			[CompilerGenerated]
			get
			{
				return <ChillSetPower>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillSetPower>k__BackingField == value))
				{
					<ChillSetPower>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillSetPower);
				}
			}
		}

		public double ChillCurrentFlow
		{
			[CompilerGenerated]
			get
			{
				return <ChillCurrentFlow>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillCurrentFlow>k__BackingField == value))
				{
					<ChillCurrentFlow>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillCurrentFlow);
				}
			}
		}

		public double ChillCurrentTemperature
		{
			[CompilerGenerated]
			get
			{
				return <ChillCurrentTemperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillCurrentTemperature>k__BackingField == value))
				{
					<ChillCurrentTemperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillCurrentTemperature);
				}
			}
		}

		public double ChillOutletPressure
		{
			[CompilerGenerated]
			get
			{
				return <ChillOutletPressure>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillOutletPressure>k__BackingField == value))
				{
					<ChillOutletPressure>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillOutletPressure);
				}
			}
		}

		public double ChilReturnPressure
		{
			[CompilerGenerated]
			get
			{
				return <ChilReturnPressure>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChilReturnPressure>k__BackingField == value))
				{
					<ChilReturnPressure>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChilReturnPressure);
				}
			}
		}

		public double ChillReturnTemperature
		{
			[CompilerGenerated]
			get
			{
				return <ChillReturnTemperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillReturnTemperature>k__BackingField == value))
				{
					<ChillReturnTemperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillReturnTemperature);
				}
			}
		}

		public int ChillCycModel
		{
			[CompilerGenerated]
			get
			{
				return <ChillCycModel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChillCycModel>k__BackingField != value)
				{
					<ChillCycModel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillCycModel);
				}
			}
		}

		public int SocCalculate
		{
			[CompilerGenerated]
			get
			{
				return <SocCalculate>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<SocCalculate>k__BackingField != value)
				{
					<SocCalculate>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SocCalculate);
				}
			}
		}

		public double ChillSetPressure
		{
			[CompilerGenerated]
			get
			{
				return <ChillSetPressure>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChillSetPressure>k__BackingField == value))
				{
					<ChillSetPressure>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChillSetPressure);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnStepNameChanged()
		{
			switch (StepName)
			{
			case "0":
				StepNameDisplay = "待机";
				break;
			case "1":
				StepNameDisplay = "恒流充电";
				break;
			case "2":
				StepNameDisplay = "恒压充电";
				break;
			case "3":
				StepNameDisplay = "恒功率充电";
				break;
			case "4":
				StepNameDisplay = "恒流恒压充电";
				break;
			case "5":
				StepNameDisplay = "恒流放电";
				break;
			case "6":
				StepNameDisplay = "恒压放电";
				break;
			case "7":
				StepNameDisplay = "恒功率放电";
				break;
			case "8":
				StepNameDisplay = "恒流恒压放电";
				break;
			case "9":
				StepNameDisplay = "恒阻放电";
				break;
			case "10":
				StepNameDisplay = "脉冲";
				break;
			case "11":
				StepNameDisplay = "搁置";
				break;
			case "12":
				StepNameDisplay = "循环";
				break;
			case "13":
				StepNameDisplay = "自定义";
				break;
			case "14":
				StepNameDisplay = "斜坡";
				break;
			case "15":
				StepNameDisplay = "电池组恒流恒压";
				break;
			case "16":
				StepNameDisplay = "工况";
				break;
			case "17":
				StepNameDisplay = "DC内阻测试";
				break;
			case "18":
				StepNameDisplay = "恒阻充电";
				break;
			case "19":
				StepNameDisplay = "如果";
				break;
			case "20":
				StepNameDisplay = "否则";
				break;
			case "21":
				StepNameDisplay = "暂停";
				break;
			case "22":
				StepNameDisplay = "指令配置";
				break;
			case "23":
				StepNameDisplay = "温箱配置";
				break;
			case "24":
				StepNameDisplay = "恒功率恒压充电";
				break;
			case "25":
				StepNameDisplay = "恒功率恒压放电";
				break;
			case "255":
				StepNameDisplay = "结束";
				break;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	[SugarTable("flowinfo")]
	public class FlowInfo : BaseEntity
	{
		[SugarColumn(IsIdentity = true, IsPrimaryKey = true)]
		public int ID { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string FlowId { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string BarCode { get; set; }

		public short UnitNum { get; set; }

		public short ChannelId { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(32)")]
		public string IpAddr { get; set; }

		public short State { get; set; }

		public short WriteStepInfoTag { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string UserName { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string Creator { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string Remark { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string StartTime { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string EndTime { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(512)")]
		public string StepDataPath { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(512)")]
		public string DataPath { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(8192)")]
		public string StepInfo { get; set; }

		public short DbcType { get; set; }

		public short DetailTabNum { get; set; }

		public short BmsTabNum { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string LN { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string DataFileDirName { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(512)")]
		public string DataFilePath { get; set; }

		public short ExportFlag { get; set; }

		public int OrderID { get; set; }

		public int TestID { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(8192)")]
		public string DcztID { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(50)")]
		public string DevSn { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(64)")]
		public string UpperVersion { get; set; }

		[SugarColumn(ColumnDataType = "VARCHAR(64)")]
		public string MidVersion { get; set; }
	}
	[SugarTable("hiscycldata")]
	public class HisCycleData : BaseEntity
	{
		public DateTime CreateTime { get; set; }

		[SugarColumn(IsIdentity = true, IsPrimaryKey = true)]
		public int id { get; set; }

		public string FlowId { get; set; }

		public string BarCode { get; set; }

		public double LastPos { get; set; }

		public int UnitNum { get; set; }

		public int ChannelId { get; set; }

		public int CycleId { get; set; }

		public int StepId { get; set; }

		public double ChargeCapacity { get; set; }

		public double DisChargeCapacity { get; set; }

		public double ChargeEnergy { get; set; }

		public double DisChargeEnergy { get; set; }

		public double Resistance { get; set; }

		public double ConstantCurrentThan { get; set; }

		public double ConstantVolatgeThan { get; set; }

		public long DischargeTime { get; set; }

		public long ChargeTime { get; set; }

		public double ChargeCapacityRatio { get; set; }

		public double DischargeMeanVoltage { get; set; }

		public double AttenuationRation { get; set; }

		public string AbsoluteTime { get; set; }
	}
	[SugarTable("hisstepdata")]
	public class HisStepData : BaseEntity, INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <CreateTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <FlowId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BarCode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <LastPos>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <UnitNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ChannelId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CycleId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepNameDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StepTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BeginVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EndVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DisChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DisChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Resistance>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Capacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <OpenVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <PlatFormVoltage1>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <PlatFormVoltage2>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <PlatFormVoltage3>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <PlatFormCapacity1>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <PlatFormCapacity2>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <PlatFormCapacity3>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <PlatFormTime1>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <PlatFormTime2>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <PlatFormTime3>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BeginTemperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EndTemperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StartTemps>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <EndTemps>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AbsoluteTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StartVoltages>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <EndVoltages>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StopStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CumulativeChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CumulativeDischargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CumulativeChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CumulativeDischargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <MeanVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <AverageVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StartCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EndCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CCCapacityRate>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Energy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StartExForce>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <EndExForce>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MaxExForce>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MinExForce>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Remark>k__BackingField;

		public DateTime CreateTime
		{
			[CompilerGenerated]
			get
			{
				return <CreateTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<CreateTime>k__BackingField, value))
				{
					<CreateTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CreateTime);
				}
			}
		}

		[SugarColumn(IsIdentity = true, IsPrimaryKey = true)]
		public int id
		{
			[CompilerGenerated]
			get
			{
				return <id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<id>k__BackingField != value)
				{
					<id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.id);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(64)")]
		public string FlowId
		{
			[CompilerGenerated]
			get
			{
				return <FlowId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<FlowId>k__BackingField, value, StringComparison.Ordinal))
				{
					<FlowId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FlowId);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string BarCode
		{
			[CompilerGenerated]
			get
			{
				return <BarCode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BarCode>k__BackingField, value, StringComparison.Ordinal))
				{
					<BarCode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BarCode);
				}
			}
		}

		public double LastPos
		{
			[CompilerGenerated]
			get
			{
				return <LastPos>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<LastPos>k__BackingField == value))
				{
					<LastPos>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LastPos);
				}
			}
		}

		public int UnitNum
		{
			[CompilerGenerated]
			get
			{
				return <UnitNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<UnitNum>k__BackingField != value)
				{
					<UnitNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UnitNum);
				}
			}
		}

		public int ChannelId
		{
			[CompilerGenerated]
			get
			{
				return <ChannelId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChannelId>k__BackingField != value)
				{
					<ChannelId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannelId);
				}
			}
		}

		public int CycleId
		{
			[CompilerGenerated]
			get
			{
				return <CycleId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CycleId>k__BackingField != value)
				{
					<CycleId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycleId);
				}
			}
		}

		public int StepNum
		{
			[CompilerGenerated]
			get
			{
				return <StepNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepNum>k__BackingField != value)
				{
					<StepNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepNum);
				}
			}
		}

		public int StepId
		{
			[CompilerGenerated]
			get
			{
				return <StepId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepId>k__BackingField != value)
				{
					<StepId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepId);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(64)")]
		public string StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepName>k__BackingField = value;
					OnStepNameChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		[SugarColumn(IsIgnore = true)]
		public string StepNameDisplay
		{
			[CompilerGenerated]
			get
			{
				return <StepNameDisplay>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepNameDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepNameDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepNameDisplay);
				}
			}
		}

		public double StepTime
		{
			[CompilerGenerated]
			get
			{
				return <StepTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StepTime>k__BackingField == value))
				{
					<StepTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepTime);
				}
			}
		}

		public double BeginVoltage
		{
			[CompilerGenerated]
			get
			{
				return <BeginVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BeginVoltage>k__BackingField == value))
				{
					<BeginVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BeginVoltage);
				}
			}
		}

		public double EndVoltage
		{
			[CompilerGenerated]
			get
			{
				return <EndVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EndVoltage>k__BackingField == value))
				{
					<EndVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndVoltage);
				}
			}
		}

		public double ChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <ChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeCapacity>k__BackingField == value))
				{
					<ChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCapacity);
				}
			}
		}

		public double DisChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <DisChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DisChargeCapacity>k__BackingField == value))
				{
					<DisChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisChargeCapacity);
				}
			}
		}

		public double ChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <ChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeEnergy>k__BackingField == value))
				{
					<ChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeEnergy);
				}
			}
		}

		public double DisChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <DisChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DisChargeEnergy>k__BackingField == value))
				{
					<DisChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisChargeEnergy);
				}
			}
		}

		public double Resistance
		{
			[CompilerGenerated]
			get
			{
				return <Resistance>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Resistance>k__BackingField == value))
				{
					<Resistance>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Resistance);
				}
			}
		}

		public double Capacity
		{
			[CompilerGenerated]
			get
			{
				return <Capacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Capacity>k__BackingField == value))
				{
					<Capacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Capacity);
				}
			}
		}

		public double OpenVoltage
		{
			[CompilerGenerated]
			get
			{
				return <OpenVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<OpenVoltage>k__BackingField == value))
				{
					<OpenVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OpenVoltage);
				}
			}
		}

		public double PlatFormVoltage1
		{
			[CompilerGenerated]
			get
			{
				return <PlatFormVoltage1>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<PlatFormVoltage1>k__BackingField == value))
				{
					<PlatFormVoltage1>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlatFormVoltage1);
				}
			}
		}

		public double PlatFormVoltage2
		{
			[CompilerGenerated]
			get
			{
				return <PlatFormVoltage2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<PlatFormVoltage2>k__BackingField == value))
				{
					<PlatFormVoltage2>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlatFormVoltage2);
				}
			}
		}

		public double PlatFormVoltage3
		{
			[CompilerGenerated]
			get
			{
				return <PlatFormVoltage3>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<PlatFormVoltage3>k__BackingField == value))
				{
					<PlatFormVoltage3>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlatFormVoltage3);
				}
			}
		}

		public double PlatFormCapacity1
		{
			[CompilerGenerated]
			get
			{
				return <PlatFormCapacity1>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<PlatFormCapacity1>k__BackingField == value))
				{
					<PlatFormCapacity1>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlatFormCapacity1);
				}
			}
		}

		public double PlatFormCapacity2
		{
			[CompilerGenerated]
			get
			{
				return <PlatFormCapacity2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<PlatFormCapacity2>k__BackingField == value))
				{
					<PlatFormCapacity2>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlatFormCapacity2);
				}
			}
		}

		public double PlatFormCapacity3
		{
			[CompilerGenerated]
			get
			{
				return <PlatFormCapacity3>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<PlatFormCapacity3>k__BackingField == value))
				{
					<PlatFormCapacity3>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlatFormCapacity3);
				}
			}
		}

		public double PlatFormTime1
		{
			[CompilerGenerated]
			get
			{
				return <PlatFormTime1>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<PlatFormTime1>k__BackingField == value))
				{
					<PlatFormTime1>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlatFormTime1);
				}
			}
		}

		public double PlatFormTime2
		{
			[CompilerGenerated]
			get
			{
				return <PlatFormTime2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<PlatFormTime2>k__BackingField == value))
				{
					<PlatFormTime2>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlatFormTime2);
				}
			}
		}

		public double PlatFormTime3
		{
			[CompilerGenerated]
			get
			{
				return <PlatFormTime3>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<PlatFormTime3>k__BackingField == value))
				{
					<PlatFormTime3>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlatFormTime3);
				}
			}
		}

		public double BeginTemperature
		{
			[CompilerGenerated]
			get
			{
				return <BeginTemperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BeginTemperature>k__BackingField == value))
				{
					<BeginTemperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BeginTemperature);
				}
			}
		}

		public double EndTemperature
		{
			[CompilerGenerated]
			get
			{
				return <EndTemperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EndTemperature>k__BackingField == value))
				{
					<EndTemperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTemperature);
				}
			}
		}

		public string StartTemps
		{
			[CompilerGenerated]
			get
			{
				return <StartTemps>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StartTemps>k__BackingField, value, StringComparison.Ordinal))
				{
					<StartTemps>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTemps);
				}
			}
		}

		public string EndTemps
		{
			[CompilerGenerated]
			get
			{
				return <EndTemps>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<EndTemps>k__BackingField, value, StringComparison.Ordinal))
				{
					<EndTemps>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTemps);
				}
			}
		}

		[SugarColumn(ColumnDataType = "VARCHAR(128)")]
		public string AbsoluteTime
		{
			[CompilerGenerated]
			get
			{
				return <AbsoluteTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AbsoluteTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<AbsoluteTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AbsoluteTime);
				}
			}
		}

		public string StartVoltages
		{
			[CompilerGenerated]
			get
			{
				return <StartVoltages>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StartVoltages>k__BackingField, value, StringComparison.Ordinal))
				{
					<StartVoltages>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartVoltages);
				}
			}
		}

		public string EndVoltages
		{
			[CompilerGenerated]
			get
			{
				return <EndVoltages>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<EndVoltages>k__BackingField, value, StringComparison.Ordinal))
				{
					<EndVoltages>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndVoltages);
				}
			}
		}

		public int StopStatus
		{
			[CompilerGenerated]
			get
			{
				return <StopStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StopStatus>k__BackingField != value)
				{
					<StopStatus>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StopStatus);
				}
			}
		}

		public double CumulativeChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <CumulativeChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CumulativeChargeCapacity>k__BackingField == value))
				{
					<CumulativeChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CumulativeChargeCapacity);
				}
			}
		}

		public double CumulativeDischargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <CumulativeDischargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CumulativeDischargeCapacity>k__BackingField == value))
				{
					<CumulativeDischargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CumulativeDischargeCapacity);
				}
			}
		}

		public double CumulativeChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <CumulativeChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CumulativeChargeEnergy>k__BackingField == value))
				{
					<CumulativeChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CumulativeChargeEnergy);
				}
			}
		}

		public double CumulativeDischargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <CumulativeDischargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CumulativeDischargeEnergy>k__BackingField == value))
				{
					<CumulativeDischargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CumulativeDischargeEnergy);
				}
			}
		}

		public double MeanVoltage
		{
			[CompilerGenerated]
			get
			{
				return <MeanVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<MeanVoltage>k__BackingField == value))
				{
					<MeanVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MeanVoltage);
				}
			}
		}

		public double AverageVoltage
		{
			[CompilerGenerated]
			get
			{
				return <AverageVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<AverageVoltage>k__BackingField == value))
				{
					<AverageVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AverageVoltage);
				}
			}
		}

		public double StartCurrent
		{
			[CompilerGenerated]
			get
			{
				return <StartCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StartCurrent>k__BackingField == value))
				{
					<StartCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartCurrent);
				}
			}
		}

		public double EndCurrent
		{
			[CompilerGenerated]
			get
			{
				return <EndCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EndCurrent>k__BackingField == value))
				{
					<EndCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndCurrent);
				}
			}
		}

		public double CCCapacityRate
		{
			[CompilerGenerated]
			get
			{
				return <CCCapacityRate>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CCCapacityRate>k__BackingField == value))
				{
					<CCCapacityRate>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CCCapacityRate);
				}
			}
		}

		public double Energy
		{
			[CompilerGenerated]
			get
			{
				return <Energy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Energy>k__BackingField == value))
				{
					<Energy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Energy);
				}
			}
		}

		public string StartExForce
		{
			[CompilerGenerated]
			get
			{
				return <StartExForce>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StartExForce>k__BackingField, value, StringComparison.Ordinal))
				{
					<StartExForce>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartExForce);
				}
			}
		}

		public string EndExForce
		{
			[CompilerGenerated]
			get
			{
				return <EndExForce>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<EndExForce>k__BackingField, value, StringComparison.Ordinal))
				{
					<EndExForce>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndExForce);
				}
			}
		}

		public string MaxExForce
		{
			[CompilerGenerated]
			get
			{
				return <MaxExForce>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MaxExForce>k__BackingField, value, StringComparison.Ordinal))
				{
					<MaxExForce>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MaxExForce);
				}
			}
		}

		public string MinExForce
		{
			[CompilerGenerated]
			get
			{
				return <MinExForce>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MinExForce>k__BackingField, value, StringComparison.Ordinal))
				{
					<MinExForce>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MinExForce);
				}
			}
		}

		public string Remark
		{
			[CompilerGenerated]
			get
			{
				return <Remark>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Remark>k__BackingField, value, StringComparison.Ordinal))
				{
					<Remark>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Remark);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnStepNameChanged()
		{
			switch (StepName)
			{
			case "0":
				StepNameDisplay = "待机";
				break;
			case "1":
				StepNameDisplay = "恒流充电";
				break;
			case "2":
				StepNameDisplay = "恒压充电";
				break;
			case "3":
				StepNameDisplay = "恒功率充电";
				break;
			case "4":
				StepNameDisplay = "恒流恒压充电";
				break;
			case "5":
				StepNameDisplay = "恒流放电";
				break;
			case "6":
				StepNameDisplay = "恒压放电";
				break;
			case "7":
				StepNameDisplay = "恒功率放电";
				break;
			case "8":
				StepNameDisplay = "恒流恒压放电";
				break;
			case "9":
				StepNameDisplay = "恒阻放电";
				break;
			case "10":
				StepNameDisplay = "脉冲";
				break;
			case "11":
				StepNameDisplay = "搁置";
				break;
			case "12":
				StepNameDisplay = "循环";
				break;
			case "13":
				StepNameDisplay = "自定义";
				break;
			case "14":
				StepNameDisplay = "斜坡";
				break;
			case "15":
				StepNameDisplay = "电池组恒流恒压";
				break;
			case "16":
				StepNameDisplay = "工况";
				break;
			case "17":
				StepNameDisplay = "DC内阻测试";
				break;
			case "18":
				StepNameDisplay = "恒阻充电";
				break;
			case "19":
				StepNameDisplay = "如果";
				break;
			case "20":
				StepNameDisplay = "否则";
				break;
			case "21":
				StepNameDisplay = "暂停";
				break;
			case "22":
				StepNameDisplay = "指令配置";
				break;
			case "23":
				StepNameDisplay = "温箱配置";
				break;
			case "24":
				StepNameDisplay = "恒功率恒压充电";
				break;
			case "25":
				StepNameDisplay = "恒功率恒压放电";
				break;
			case "255":
				StepNameDisplay = "结束";
				break;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.Models
{
	[AttributeUsage(AttributeTargets.All)]
	public class DescriptionAttribute : Attribute
	{
		public string Description { get; set; }

		public OperateType OperateType { get; set; }

		public string AuthLevel { get; set; }

		public DescriptionAttribute()
		{
		}

		public DescriptionAttribute(string description)
		{
			Description = description;
		}

		public DescriptionAttribute(string description, OperateType operateTypes)
		{
			Description = description;
			OperateType = operateTypes;
		}

		public DescriptionAttribute(string description, string module, OperateType operatingType)
		{
			Description = description;
			AuthLevel = module;
			OperateType = operatingType;
		}
	}
	public static class DescriptionExtension
	{
		public static string GetDescription(this Enum em)
		{
			Type type = em.GetType();
			FieldInfo field = type.GetField(em.ToString());
			DescriptionAttribute customAttribute = field.GetCustomAttribute<DescriptionAttribute>();
			return (customAttribute == null) ? em.ToString() : customAttribute.Description;
		}

		public static string GetDescription(this Type type, string proName)
		{
			PropertyInfo property = type.GetProperty(proName);
			string result = proName;
			if (property != null)
			{
				result = property.GetDescription();
			}
			return result;
		}

		public static LogAttribute GetLogAttribute(this object myClass, string method)
		{
			return myClass.GetType().GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == method)?.GetCustomAttributes(typeof(LogAttribute), inherit: true).FirstOrDefault() as LogAttribute;
		}

		private static string GetDescription(this MemberInfo info)
		{
			DescriptionAttribute[] array = (DescriptionAttribute[])info.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false);
			string result = info.Name;
			DescriptionAttribute[] array2 = array;
			foreach (DescriptionAttribute descriptionAttribute in array2)
			{
				result = descriptionAttribute.Description;
			}
			return result;
		}
	}
	public enum ZCAN_DEVICE
	{
		ZCAN_PCI5121 = 1,
		ZCAN_PCI9810 = 2,
		ZCAN_USBCAN1 = 3,
		ZCAN_USBCAN2 = 4,
		ZCAN_PCI9820 = 5,
		ZCAN_CAN232 = 6,
		ZCAN_PCI5110 = 7,
		ZCAN_CANLITE = 8,
		ZCAN_ISA9620 = 9,
		ZCAN_ISA5420 = 10,
		ZCAN_PC104CAN = 11,
		ZCAN_CANETE = 12,
		ZCAN_DNP9810 = 13,
		ZCAN_PCI9840 = 14,
		ZCAN_PC104CAN2 = 15,
		ZCAN_PCI9820I = 16,
		ZCAN_CANETTCP = 17,
		ZCAN_PEC9920 = 18,
		ZCAN_PCI5010U = 19,
		ZCAN_USBCAN_E_U = 20,
		ZCAN_USBCAN_2E_U = 21,
		ZCAN_PCI5020U = 22,
		ZCAN_EG20T_CAN = 23,
		ZCAN_PCIE9221 = 24,
		ZCAN_WIFICAN_TCP = 25,
		ZCAN_WIFICAN_UDP = 26,
		ZCAN_PCIe9120 = 27,
		ZCAN_PCIe9110 = 28,
		ZCAN_PCIe9140 = 29,
		ZCAN_USBCAN_4E_U = 31,
		ZCAN_CANDTU_200UR = 32,
		ZCAN_CANDTU_MINI = 33,
		ZCAN_USBCAN_8E_U = 34,
		ZCAN_CANREPLAY = 35,
		ZCAN_CANDTU_NET = 36,
		ZCAN_CANDTU_100UR = 37,
		ZCAN_PCIE_CANFD_100U = 38,
		ZCAN_PCIE_CANFD_200U = 39,
		ZCAN_USBCANFD_200U = 41,
		ZCAN_USBCANFD_100U = 42,
		ZCAN_USBCANFD_MINI = 43,
		ZCAN_CANFDCOM_100IE = 44,
		ZCAN_CANSCOPE = 45,
		ZCAN_CANDTU_NET_400 = 47,
		ZCAN_CANFDNET_TCP = 48,
		ZCAN_CANFDNET_200U_TCP = 48,
		ZCAN_CANFDNET_200U_UDP = 49,
		ZCAN_CANFDNET_UDP = 49,
		ZCAN_CANFDWIFI_TCP = 50,
		ZCAN_CANFDWIFI_UDP = 51,
		ZCAN_CANFDNET_400U_TCP = 52,
		ZCAN_CANFDNET_400U_UDP = 53,
		ZCAN_CANFDBLUE_200U = 54,
		ZCAN_CANFDNET_100U_TCP = 55,
		ZCAN_CANFDNET_100U_UDP = 56,
		ZCAN_CANFDNET_800U_TCP = 57,
		ZCAN_CANFDNET_800U_UDP = 58,
		ZCAN_PCIE_CANFD_400U = 61,
		ZCAN_PCIE_CANFD_200U_EX = 62
	}
	public enum NETMODE
	{
		TCP_CLIENT,
		TCP_SERVER
	}
	public enum USBCANFDAbit
	{

	}
	public enum CMD
	{
		CMD_DESIP = 0,
		CMD_DESPORT = 1,
		CMD_SRCPORT = 2,
		CMD_CHGDESIPANDPORT = 2,
		CMD_TCP_TYPE = 4
	}
	public enum TCPTYPE
	{
		TCP_CLIENT,
		TCP_SERVER
	}
	public enum STANDARD
	{
		CANFD_ISO,
		CANFD_BOSCH
	}
	public enum FILTERING
	{
		STANDARD_FRAME,
		EXTENDED_FRAME,
		FORBIDDEN_ENERGY
	}
	public enum RESISTANCE
	{
		DISABLE,
		ENABLE
	}
	public enum MODEL
	{
		NORMAL,
		READONLY
	}
	public class ChargeMonitor : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime? <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <StepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <CycleNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StepTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepRunTimeDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <RunTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <RunTimeDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <Power>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Temperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <StepCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <AccumulatedChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <AccumulatedDischargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <StepEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <AccumulatedChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <AccumulatedDischargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double? <DCIR>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <Alarm>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ConcurrentDictionary<string, ThreadSafeList<VariableDetail>> <PeripheralValues>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Status>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ErrInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeStepType? <ChargeStepType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DCDC_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DCAC_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UI_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Version>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Mac>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <V_UperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <V_LowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <C_UperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <C_LowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <P_UperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <P_LowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StartStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <WorkModel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <WorkModelDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <SetValue>k__BackingField;

		public DateTime? StartTime
		{
			[CompilerGenerated]
			get
			{
				return <StartTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StartTime>k__BackingField, value))
				{
					<StartTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTime);
				}
			}
		}

		public int? StepIndex
		{
			[CompilerGenerated]
			get
			{
				return <StepIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StepIndex>k__BackingField, value))
				{
					<StepIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepIndex);
				}
			}
		}

		public int? CycleNumber
		{
			[CompilerGenerated]
			get
			{
				return <CycleNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<CycleNumber>k__BackingField, value))
				{
					<CycleNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycleNumber);
				}
			}
		}

		public double StepTime
		{
			[CompilerGenerated]
			get
			{
				return <StepTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StepTime>k__BackingField == value))
				{
					<StepTime>k__BackingField = value;
					OnStepTimeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepTime);
				}
			}
		}

		public string StepRunTimeDisplay
		{
			[CompilerGenerated]
			get
			{
				return <StepRunTimeDisplay>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepRunTimeDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepRunTimeDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepRunTimeDisplay);
				}
			}
		}

		public double RunTime
		{
			[CompilerGenerated]
			get
			{
				return <RunTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<RunTime>k__BackingField == value))
				{
					<RunTime>k__BackingField = value;
					OnRunTimeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RunTime);
				}
			}
		}

		public string RunTimeDisplay
		{
			[CompilerGenerated]
			get
			{
				return <RunTimeDisplay>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<RunTimeDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<RunTimeDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RunTimeDisplay);
				}
			}
		}

		public double? Voltage
		{
			[CompilerGenerated]
			get
			{
				return <Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Voltage>k__BackingField, value))
				{
					<Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Voltage);
				}
			}
		}

		public double? Current
		{
			[CompilerGenerated]
			get
			{
				return <Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Current>k__BackingField, value))
				{
					<Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Current);
				}
			}
		}

		public double? Power
		{
			[CompilerGenerated]
			get
			{
				return <Power>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<Power>k__BackingField, value))
				{
					<Power>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Power);
				}
			}
		}

		public double Temperature
		{
			[CompilerGenerated]
			get
			{
				return <Temperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Temperature>k__BackingField == value))
				{
					<Temperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Temperature);
				}
			}
		}

		public double? StepCapacity
		{
			[CompilerGenerated]
			get
			{
				return <StepCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StepCapacity>k__BackingField, value))
				{
					<StepCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepCapacity);
				}
			}
		}

		public double? AccumulatedChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <AccumulatedChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<AccumulatedChargeCapacity>k__BackingField, value))
				{
					<AccumulatedChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AccumulatedChargeCapacity);
				}
			}
		}

		public double? AccumulatedDischargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <AccumulatedDischargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<AccumulatedDischargeCapacity>k__BackingField, value))
				{
					<AccumulatedDischargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AccumulatedDischargeCapacity);
				}
			}
		}

		public double? StepEnergy
		{
			[CompilerGenerated]
			get
			{
				return <StepEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StepEnergy>k__BackingField, value))
				{
					<StepEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepEnergy);
				}
			}
		}

		public double? AccumulatedChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <AccumulatedChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<AccumulatedChargeEnergy>k__BackingField, value))
				{
					<AccumulatedChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AccumulatedChargeEnergy);
				}
			}
		}

		public double? AccumulatedDischargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <AccumulatedDischargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<AccumulatedDischargeEnergy>k__BackingField, value))
				{
					<AccumulatedDischargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AccumulatedDischargeEnergy);
				}
			}
		}

		public double? DCIR
		{
			[CompilerGenerated]
			get
			{
				return <DCIR>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<DCIR>k__BackingField, value))
				{
					<DCIR>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DCIR);
				}
			}
		}

		public List<string> Alarm
		{
			[CompilerGenerated]
			get
			{
				return <Alarm>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Alarm>k__BackingField, value))
				{
					<Alarm>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AlarmsDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Alarm);
				}
			}
		} = new List<string>();


		public string AlarmsDisplay => string.Join(',', Alarm);

		public ConcurrentDictionary<string, ThreadSafeList<VariableDetail>> PeripheralValues
		{
			[CompilerGenerated]
			get
			{
				return <PeripheralValues>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<PeripheralValues>k__BackingField, value))
				{
					<PeripheralValues>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PeripheralValues);
				}
			}
		} = new ConcurrentDictionary<string, ThreadSafeList<VariableDetail>>();


		public int Status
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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Status);
				}
			}
		}

		public string ErrInfo
		{
			[CompilerGenerated]
			get
			{
				return <ErrInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ErrInfo>k__BackingField, value, StringComparison.Ordinal))
				{
					<ErrInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ErrInfo);
				}
			}
		}

		public ChargeStepType? ChargeStepType
		{
			[CompilerGenerated]
			get
			{
				return <ChargeStepType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<ChargeStepType>k__BackingField, value))
				{
					<ChargeStepType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeStepType);
				}
			}
		}

		public string DCDC_Ver
		{
			[CompilerGenerated]
			get
			{
				return <DCDC_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DCDC_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<DCDC_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DCDC_Ver);
				}
			}
		}

		public string DCAC_Ver
		{
			[CompilerGenerated]
			get
			{
				return <DCAC_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DCAC_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<DCAC_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DCAC_Ver);
				}
			}
		}

		public string UI_Ver
		{
			[CompilerGenerated]
			get
			{
				return <UI_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UI_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<UI_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UI_Ver);
				}
			}
		}

		public string Version
		{
			[CompilerGenerated]
			get
			{
				return <Version>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Version>k__BackingField, value, StringComparison.Ordinal))
				{
					<Version>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Version);
				}
			}
		}

		public string Mac
		{
			[CompilerGenerated]
			get
			{
				return <Mac>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Mac>k__BackingField, value, StringComparison.Ordinal))
				{
					<Mac>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Mac);
				}
			}
		}

		public double V_UperLimit
		{
			[CompilerGenerated]
			get
			{
				return <V_UperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<V_UperLimit>k__BackingField == value))
				{
					<V_UperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.V_UperLimit);
				}
			}
		}

		public double V_LowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <V_LowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<V_LowerLimit>k__BackingField == value))
				{
					<V_LowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.V_LowerLimit);
				}
			}
		}

		public double C_UperLimit
		{
			[CompilerGenerated]
			get
			{
				return <C_UperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<C_UperLimit>k__BackingField == value))
				{
					<C_UperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.C_UperLimit);
				}
			}
		}

		public double C_LowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <C_LowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<C_LowerLimit>k__BackingField == value))
				{
					<C_LowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.C_LowerLimit);
				}
			}
		}

		public double P_UperLimit
		{
			[CompilerGenerated]
			get
			{
				return <P_UperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<P_UperLimit>k__BackingField == value))
				{
					<P_UperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.P_UperLimit);
				}
			}
		}

		public double P_LowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <P_LowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<P_LowerLimit>k__BackingField == value))
				{
					<P_LowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.P_LowerLimit);
				}
			}
		}

		public double StartStatus
		{
			[CompilerGenerated]
			get
			{
				return <StartStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StartStatus>k__BackingField == value))
				{
					<StartStatus>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartStatus);
				}
			}
		}

		public double WorkModel
		{
			[CompilerGenerated]
			get
			{
				return <WorkModel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<WorkModel>k__BackingField == value))
				{
					<WorkModel>k__BackingField = value;
					OnWorkModelChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WorkModel);
				}
			}
		}

		public string WorkModelDisplay
		{
			[CompilerGenerated]
			get
			{
				return <WorkModelDisplay>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<WorkModelDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<WorkModelDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WorkModelDisplay);
				}
			}
		} = "待机";


		public double SetValue
		{
			[CompilerGenerated]
			get
			{
				return <SetValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<SetValue>k__BackingField == value))
				{
					<SetValue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SetValue);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnStepTimeChanged()
		{
			StepRunTimeDisplay = TimeConvert(StepTime);
		}

		private void OnRunTimeChanged()
		{
			RunTimeDisplay = TimeConvert(RunTime);
		}

		private string TimeConvert(double time)
		{
			return TimeSpan.FromMilliseconds(time).ToString("hh\\:mm\\:ss");
		}

		private void OnWorkModelChanged()
		{
			double workModel = WorkModel;
			double num = workModel;
			if (num != 0.0)
			{
				if (num != 1.0)
				{
					if (num != 2.0)
					{
						if (num != 3.0)
						{
							if (num != 4.0)
							{
								if (num != 5.0)
								{
									if (num == 6.0)
									{
										WorkModelDisplay = "恒流恒压模式";
									}
								}
								else
								{
									WorkModelDisplay = "搁置";
								}
							}
							else
							{
								WorkModelDisplay = "恒阻模式";
							}
						}
						else
						{
							WorkModelDisplay = "恒功率模式";
						}
					}
					else
					{
						WorkModelDisplay = "恒流模式";
					}
				}
				else
				{
					WorkModelDisplay = "恒压模式";
				}
			}
			else
			{
				WorkModelDisplay = "待机";
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ChargePeripheralData
	{
		public string DeviceId { get; set; }

		public string Key { get; set; }

		public string Value { get; set; }
	}
	public class Volvo_OneEngine_ProtocolCommunication : INotifyPropertyChanged
	{
		public delegate void TestCompletedEventHandler(bool b);

		public delegate void PreTestCompleteEventHandler();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Rx>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Volvo_OneEngine_ProtocolCommunication_RxDetail> <Volvo_OneEngine_ProtocolCommunication_RxDetails>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Volvo_OneEngine_Tx_Item> <Volvo_OneEngine_ProtocolCommunication_TxDetails>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Toggle>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ServiceID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Completed>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ProcessStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ConcurrentQueue<Volvo_OneEngine_ProtocolCommunication_RxDetail> <ExecuteList>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SemaphoreSlim <Semaphore_RxChanged>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsChanged>k__BackingField;

		private string rxHis = string.Empty;

		private object locker = new object();

		public string Rx
		{
			[CompilerGenerated]
			get
			{
				return <Rx>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Rx>k__BackingField, value, StringComparison.Ordinal))
				{
					<Rx>k__BackingField = value;
					IsChanged = true;
					OnRxChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Rx);
				}
			}
		}

		public ObservableCollection<Volvo_OneEngine_ProtocolCommunication_RxDetail> Volvo_OneEngine_ProtocolCommunication_RxDetails
		{
			[CompilerGenerated]
			get
			{
				return <Volvo_OneEngine_ProtocolCommunication_RxDetails>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Volvo_OneEngine_ProtocolCommunication_RxDetails>k__BackingField, value))
				{
					<Volvo_OneEngine_ProtocolCommunication_RxDetails>k__BackingField = value;
					IsChanged = true;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Volvo_OneEngine_ProtocolCommunication_RxDetails);
				}
			}
		} = new ObservableCollection<Volvo_OneEngine_ProtocolCommunication_RxDetail>();


		public string Tx => string.Join("", Volvo_OneEngine_ProtocolCommunication_TxDetails.Select((Volvo_OneEngine_Tx_Item m) => m.Value));

		public ObservableCollection<Volvo_OneEngine_Tx_Item> Volvo_OneEngine_ProtocolCommunication_TxDetails
		{
			[CompilerGenerated]
			get
			{
				return <Volvo_OneEngine_ProtocolCommunication_TxDetails>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Volvo_OneEngine_ProtocolCommunication_TxDetails>k__BackingField, value))
				{
					<Volvo_OneEngine_ProtocolCommunication_TxDetails>k__BackingField = value;
					IsChanged = true;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Tx);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ServiceID_DTO);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Volvo_OneEngine_ProtocolCommunication_TxDetails);
				}
			}
		} = new ObservableCollection<Volvo_OneEngine_Tx_Item>();


		public Volvo_OneEngine_Tx_Item ServiceID_DTO => Volvo_OneEngine_ProtocolCommunication_TxDetails.First((Volvo_OneEngine_Tx_Item m) => m.StartByte == 0);

		public string Toggle
		{
			[CompilerGenerated]
			get
			{
				return <Toggle>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Toggle>k__BackingField, value, StringComparison.Ordinal))
				{
					<Toggle>k__BackingField = value;
					IsChanged = true;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Toggle);
				}
			}
		} = "00";


		public string ServiceID
		{
			[CompilerGenerated]
			get
			{
				return <ServiceID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ServiceID>k__BackingField, value, StringComparison.Ordinal))
				{
					<ServiceID>k__BackingField = value;
					IsChanged = true;
					OnServiceIDChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ServiceID);
				}
			}
		}

		public bool Completed
		{
			[CompilerGenerated]
			get
			{
				return <Completed>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Completed>k__BackingField != value)
				{
					<Completed>k__BackingField = value;
					IsChanged = true;
					OnCompletedChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Completed);
				}
			}
		} = false;


		public string ProcessStatus
		{
			[CompilerGenerated]
			get
			{
				return <ProcessStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ProcessStatus>k__BackingField, value, StringComparison.Ordinal))
				{
					<ProcessStatus>k__BackingField = value;
					IsChanged = true;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProcessStatus);
				}
			}
		}

		public ConcurrentQueue<Volvo_OneEngine_ProtocolCommunication_RxDetail> ExecuteList
		{
			[CompilerGenerated]
			get
			{
				return <ExecuteList>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ExecuteList>k__BackingField, value))
				{
					<ExecuteList>k__BackingField = value;
					IsChanged = true;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ExecuteList);
				}
			}
		} = new ConcurrentQueue<Volvo_OneEngine_ProtocolCommunication_RxDetail>();


		public SemaphoreSlim Semaphore_RxChanged
		{
			[CompilerGenerated]
			get
			{
				return <Semaphore_RxChanged>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Semaphore_RxChanged>k__BackingField, value))
				{
					<Semaphore_RxChanged>k__BackingField = value;
					IsChanged = true;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Semaphore_RxChanged);
				}
			}
		} = new SemaphoreSlim(0);


		public bool IsChanged
		{
			[CompilerGenerated]
			get
			{
				return <IsChanged>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsChanged>k__BackingField != value)
				{
					<IsChanged>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsChanged);
				}
			}
		} = false;


		public event TestCompletedEventHandler TestCompleted;

		public event PreTestCompleteEventHandler PreTestComplete;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnServiceIDChanged()
		{
			switch (ServiceID)
			{
			case "00":
				ProcessStatus = "No Service";
				break;
			case "01":
				ProcessStatus = "Initiate Test";
				break;
			case "02":
				ProcessStatus = "Current Sensor Response";
				break;
			case "03":
				ProcessStatus = "Isolation Measurement";
				break;
			case "04":
				ProcessStatus = "HVIL Resistance";
				break;
			case "05":
				ProcessStatus = "Crash Input Verification";
				break;
			case "06":
				ProcessStatus = "Pack Voltage Measurement";
				break;
			case "07":
				ProcessStatus = "Pack Resistance Measurement";
				break;
			case "08":
				ProcessStatus = "DC Charge Contactor Cycle";
				break;
			case "09":
				ProcessStatus = "Current Consumption Measurement";
				break;
			case "0A":
				ProcessStatus = "Test OK";
				Completed = true;
				break;
			case "0B":
				ProcessStatus = "Test NOK";
				Completed = true;
				break;
			case "FE":
				ProcessStatus = "Safety Abort";
				Completed = true;
				break;
			case "FF":
				ProcessStatus = "Machine Fault / Abort Condition";
				Completed = true;
				break;
			default:
				ProcessStatus = "ServiceID[" + ServiceID + "] not found";
				break;
			}
		}

		private void OnRxChanged()
		{
			lock (locker)
			{
				if (string.IsNullOrWhiteSpace(Rx) || rxHis == Rx)
				{
					return;
				}
				rxHis = Rx;
				foreach (Volvo_OneEngine_ProtocolCommunication_RxDetail volvo_OneEngine_ProtocolCommunication_RxDetail in Volvo_OneEngine_ProtocolCommunication_RxDetails)
				{
					string text = Rx.Substring(volvo_OneEngine_ProtocolCommunication_RxDetail.StartByte * 2, volvo_OneEngine_ProtocolCommunication_RxDetail.Len * 2);
					if (!(text != volvo_OneEngine_ProtocolCommunication_RxDetail.Value))
					{
						continue;
					}
					volvo_OneEngine_ProtocolCommunication_RxDetail.Value = text;
					if (volvo_OneEngine_ProtocolCommunication_RxDetail.Description.Contains("Toggle"))
					{
						Volvo_OneEngine_ProtocolCommunication_TxDetails.Where((Volvo_OneEngine_Tx_Item m) => m.Description.Contains("Toggle")).First().Value = ((Convert.ToInt32(text, 16) + 1 > 255) ? "00" : (Convert.ToInt32(text, 16) + 1).ToString("X2"));
					}
					else
					{
						ExecuteList.Enqueue(volvo_OneEngine_ProtocolCommunication_RxDetail);
						Semaphore_RxChanged.Release();
					}
					if (volvo_OneEngine_ProtocolCommunication_RxDetail.Description.Contains("Service ID"))
					{
						ServiceID = text;
					}
				}
			}
		}

		private void OnCompletedChanged()
		{
			this.TestCompleted?.Invoke(Completed);
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Volvo_OneEngine_ProtocolCommunication_RxDetail : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StartByte>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Len>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Volvo_FormatType <FormatType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Volvo_OneEngine_Condition> <Conditions>k__BackingField;

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		public int StartByte
		{
			[CompilerGenerated]
			get
			{
				return <StartByte>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StartByte>k__BackingField != value)
				{
					<StartByte>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartByte);
				}
			}
		}

		public int Len
		{
			[CompilerGenerated]
			get
			{
				return <Len>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Len>k__BackingField != value)
				{
					<Len>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Len);
				}
			}
		}

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		public Volvo_FormatType FormatType
		{
			[CompilerGenerated]
			get
			{
				return <FormatType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<FormatType>k__BackingField != value)
				{
					<FormatType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FormatType);
				}
			}
		}

		public ObservableCollection<Volvo_OneEngine_Condition> Conditions
		{
			[CompilerGenerated]
			get
			{
				return <Conditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Conditions>k__BackingField, value))
				{
					<Conditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Conditions);
				}
			}
		} = new ObservableCollection<Volvo_OneEngine_Condition>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class DiskInfo : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <TotalSize>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <TotalFreeSpace>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <UsedSize>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <UsedRatio>k__BackingField;

		public double TotalSize
		{
			[CompilerGenerated]
			get
			{
				return <TotalSize>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<TotalSize>k__BackingField == value))
				{
					<TotalSize>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalSizeStr);
					OnSizeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalSize);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public string TotalSizeStr => (TotalSize / 1024.0).ToString("f2") + "GB";

		public double TotalFreeSpace
		{
			[CompilerGenerated]
			get
			{
				return <TotalFreeSpace>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<TotalFreeSpace>k__BackingField == value))
				{
					<TotalFreeSpace>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalFreeSpaceStr);
					OnSizeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalFreeSpace);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public string TotalFreeSpaceStr
		{
			get
			{
				if (TotalFreeSpace > 1024.0)
				{
					return (TotalFreeSpace / 1024.0).ToString("f2") + "GB";
				}
				return TotalFreeSpace.ToString("f2") + "MB";
			}
		}

		public double UsedSize
		{
			[CompilerGenerated]
			get
			{
				return <UsedSize>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<UsedSize>k__BackingField == value))
				{
					<UsedSize>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UsedSizeStr);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UsedSize);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public string UsedSizeStr => UsedSize.ToString("f2") + "MB";

		public double UsedRatio
		{
			[CompilerGenerated]
			get
			{
				return <UsedRatio>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<UsedRatio>k__BackingField == value))
				{
					<UsedRatio>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UsedRatioStr);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UsedRatio);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public string UsedRatioStr => UsedRatio.ToString("f2") + "%";

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnSizeChanged()
		{
			if (TotalSize != 0.0 && TotalFreeSpace != 0.0)
			{
				UsedSize = TotalSize - TotalFreeSpace;
				UsedRatio = UsedSize / TotalSize * 100.0;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class TestData
	{
		public string StationName { get; set; }

		public int ChannelIndex { get; set; }

		private List<Variable> Variables { get; set; } = new List<Variable>();

	}
	public class InstructionDebug_Result : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <InstructionName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Info> <Infos>k__BackingField;

		public string InstructionName
		{
			[CompilerGenerated]
			get
			{
				return <InstructionName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<InstructionName>k__BackingField, value, StringComparison.Ordinal))
				{
					<InstructionName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.InstructionName);
				}
			}
		}

		public ObservableCollection<Info> Infos
		{
			[CompilerGenerated]
			get
			{
				return <Infos>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Infos>k__BackingField, value))
				{
					<Infos>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Infos);
				}
			}
		} = new ObservableCollection<Info>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Info : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <HasErr>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommandTx <Tx>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Errinfo>k__BackingField;

		public bool HasErr
		{
			[CompilerGenerated]
			get
			{
				return <HasErr>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<HasErr>k__BackingField != value)
				{
					<HasErr>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasErr);
				}
			}
		}

		public CommandTx Tx
		{
			[CompilerGenerated]
			get
			{
				return <Tx>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Tx>k__BackingField, value))
				{
					<Tx>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Tx);
				}
			}
		}

		public string Errinfo
		{
			[CompilerGenerated]
			get
			{
				return <Errinfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Errinfo>k__BackingField, value, StringComparison.Ordinal))
				{
					<Errinfo>k__BackingField = value;
					OnErrinfoChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Errinfo);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnErrinfoChanged()
		{
			if (!string.IsNullOrWhiteSpace(Errinfo))
			{
				HasErr = true;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class CommandTx : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Time>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CommandName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CommandContent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Variable> <Rx>k__BackingField;

		public string Time
		{
			[CompilerGenerated]
			get
			{
				return <Time>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Time>k__BackingField, value, StringComparison.Ordinal))
				{
					<Time>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TxTitleStr);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TxStr);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Time);
				}
			}
		} = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") ?? "";


		public string CommandName
		{
			[CompilerGenerated]
			get
			{
				return <CommandName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CommandName>k__BackingField, value, StringComparison.Ordinal))
				{
					<CommandName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TxTitleStr);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TxStr);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommandName);
				}
			}
		}

		public string CommandContent
		{
			[CompilerGenerated]
			get
			{
				return <CommandContent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CommandContent>k__BackingField, value, StringComparison.Ordinal))
				{
					<CommandContent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TxStr);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommandContent);
				}
			}
		}

		public string DeviceName
		{
			[CompilerGenerated]
			get
			{
				return <DeviceName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DeviceName>k__BackingField, value, StringComparison.Ordinal))
				{
					<DeviceName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TxStr);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceName);
				}
			}
		}

		public ObservableCollection<Variable> Rx
		{
			[CompilerGenerated]
			get
			{
				return <Rx>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Rx>k__BackingField, value))
				{
					<Rx>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Rx);
				}
			}
		} = new ObservableCollection<Variable>();


		[Newtonsoft.Json.JsonIgnore]
		public string TxTitleStr => "[" + Time + "] " + CommandName;

		[Newtonsoft.Json.JsonIgnore]
		public string TxStr => $"[{Time}][{DeviceName}]\r\n{CommandName}: {CommandContent}";

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	[Description("生命周期")]
	public enum LifeCycle
	{
		[Description("瞬时")]
		Transient,
		[Description("作用域")]
		Scoped,
		[Description("单例")]
		Singleton
	}
	[Description("操作类型")]
	public enum OperateType
	{
		[Description("查询")]
		Query,
		[Description("新增")]
		Add,
		[Description("修改")]
		Edit,
		[Description("删除")]
		Del,
		[Description("登录")]
		Login,
		[Description("系统")]
		System,
		[Description("导入")]
		Import,
		[Description("导出")]
		Export,
		[Description("执行")]
		Execute
	}
	[Description("回车键功能")]
	public enum EnterMethod
	{
		BeginTest,
		AppendBarcode
	}
	[Description("测试UI模式")]
	public enum TestModel
	{
		EolOnly,
		HasCharge
	}
	public enum LogType
	{
		SystemError,
		SystemWarn,
		SystemInfo,
		OperateInfo
	}
	[Description("通讯实例")]
	public enum CommnuicationClass
	{
		[Description("串口通讯")]
		[EnumMember(Value = "SerialPortComm")]
		SerialPortComm = 0,
		[Description("TCP客户端")]
		[EnumMember(Value = "TcpClientComm")]
		TcpClientComm = 1,
		[Description("欧姆龙PLC")]
		[EnumMember(Value = "OmromPLCComm")]
		OmromPLCComm = 2,
		[Description("PCI板卡")]
		[EnumMember(Value = "PciComm")]
		PciComm = 3,
		[Description("UDP客户端")]
		[EnumMember(Value = "UdpClientComm")]
		UdpClientComm = 4,
		[Description("VectorCAN")]
		[EnumMember(Value = "VectorCanComm")]
		VectorCanComm = 5,
		[Description("西门子PLC")]
		[EnumMember(Value = "SiemensPLCComm")]
		SiemensPLCComm = 6,
		[Description("周立功CAN")]
		[EnumMember(Value = "ZLGCanComm")]
		ZLGCanComm = 7,
		[Description("ISO SPI")]
		[EnumMember(Value = "ISO SPI")]
		IsoSPIComm = 8,
		[Description("PCAN")]
		[EnumMember(Value = "PCAN")]
		PCanComm = 9,
		[Description("Allen-Bradley PLC")]
		[EnumMember(Value = "AllenBradleyPLCComm")]
		AllenBradleyPLCComm = 10,
		[Description("HTTP")]
		[EnumMember(Value = "HTTP")]
		HttpComm = 11,
		[Description("ModbusTcp")]
		[EnumMember(Value = "ModbusTcp")]
		ModbusTcpComm = 12,
		[Description("EIS")]
		[EnumMember(Value = "EISComm")]
		EISComm = 50,
		[Description("IPS_BTC1B")]
		[EnumMember(Value = "IPS_BTC1B")]
		IPS_BTC1BComm = 100,
		[Description("SX系列充放电设备")]
		[EnumMember(Value = "SXChargeComm")]
		SXChargeComm = 255
	}
	[Description("通讯类型")]
	public enum CommnuicationType
	{
		[Description("COM")]
		[EnumMember(Value = "COM")]
		COM = 0,
		[Description("TCP")]
		[EnumMember(Value = "TCP")]
		TCP = 1,
		[Description("ZCAN")]
		[EnumMember(Value = "ZCAN")]
		ZCAN = 2,
		[Description("PCI")]
		[EnumMember(Value = "PCI")]
		PCI = 3,
		[Description("SMSPLC")]
		[EnumMember(Value = "SMSPLC")]
		SMSPLC = 4,
		[Description("OMRPLC")]
		[EnumMember(Value = "OMRPLC")]
		OMRPLC = 5,
		[Description("UDP")]
		[EnumMember(Value = "UDP")]
		UDP = 6,
		[Description("VECTOR")]
		[EnumMember(Value = "VECTOR")]
		VECTOR = 7,
		[Description("isoSPI")]
		[EnumMember(Value = "isoSPI")]
		isoSPI = 8,
		[Description("PCAN")]
		[EnumMember(Value = "PCAN")]
		PCAN = 9,
		[Description("ABPLC")]
		[EnumMember(Value = "ABPLC")]
		ABPLC = 10,
		[Description("HTTP")]
		[EnumMember(Value = "HTTP")]
		HTTP = 11,
		[Description("ModbusTcp")]
		[EnumMember(Value = "ModbusTcp")]
		MODBUSTCP = 12,
		[Description("EIS")]
		[EnumMember(Value = "EIS")]
		EIS = 50,
		[Description("IPS_BTC1B")]
		[EnumMember(Value = "IPS_BTC1B")]
		IPS_BTC1B = 100,
		[Description("Charge")]
		[EnumMember(Value = "Charge")]
		Charge = 255
	}
	public enum AppendQualifier
	{
		NONE = 0,
		LF = 1,
		CR = 2,
		CR_LF = 3,
		CRC16LH = 4,
		CRC16HL = 5,
		CHECKSUM = 6,
		CHECKSUM256 = 7,
		SUMCRC = 8,
		CRC16XMODEM = 9,
		AND = 99
	}
	public enum ChanStatusType
	{
		StayBy = 255,
		TestOK = 0,
		Testing = 1,
		Pause = 2,
		Warn = -1,
		TestNOK = -2,
		ManualStop = -3,
		EmergencyStop = -4
	}
	[Description("条件类型")]
	public enum ConditionType
	{
		[Description("IF")]
		IF,
		[Description("ELSE_IF")]
		ELSE_IF,
		[Description("ELSE")]
		ELSE
	}
	[Description("跳转类型")]
	public enum JumpType
	{
		[Description("跳转到工步")]
		Step,
		[Description("跳转到指令")]
		Instruction,
		[Description("结束测试")]
		Stop
	}
	[Description("工步名称")]
	public enum ChargeStepName
	{
		[Description("恒流充电")]
		ConstCurrentCharge = 1,
		[Description("恒压充电")]
		ConstVoltageCharge = 2,
		[Description("恒功率充电")]
		ConstPowerCharge = 3,
		[Description("恒压恒流充电")]
		ConstVoltageAndCurrentCharge = 4,
		[Description("恒流放电")]
		ConstCurrentDischarge = 5,
		[Description("恒压放电")]
		ConstVoltageDischarge = 6,
		[Description("恒功率放电")]
		ConstPowerDischarge = 7,
		[Description("恒流恒压放电")]
		ConstCurrentAndVoltageDischarge = 8,
		[Description("脉冲")]
		Pulse = 10,
		[Description("搁置")]
		Shelve = 11,
		[Description("循环")]
		Cycle = 12,
		[Description("自定义")]
		Customize = 13,
		[Description("斜坡")]
		CurveSlope = 14,
		[Description("暂停")]
		Pause = 21,
		[Description("结束")]
		Finish = 255
	}
	[Description("传输数据类型")]
	public enum ChargeTransmitDataType
	{
		ResultOfExecution = 0,
		ExecuteInfo = 1,
		WarnInfo = 2,
		ProtectInfo = 3,
		FaultDetail = 4,
		Completed = 10,
		Peripheral = 20,
		BmsRealData = 100,
		SxRealTimeData = 200,
		SxAuxRealData = 201,
		SxBmsRealData = 202,
		SxDcirRealData = 203,
		SxChargeStepInfo = 204,
		SxRealVoltData = 205,
		SxDeviceInfo = 206
	}
	[Description("充放电默认指令类型")]
	public enum ChargeMethod
	{
		EquipmentInfo,
		StepInfo,
		StartProcess,
		StopProcess,
		PauseProcess,
		ContinueProcess,
		JumpStep,
		Reset
	}
	[Description("外部设备类型")]
	public enum PeripheralType
	{
		CAN = 0,
		DataAcquisitionInstrument = 1,
		TemperatureBox = 2,
		Chiller = 3,
		Fan = 4,
		Other = 255
	}
	public enum ChargeInstructionType
	{
		Once,
		Cycle,
		Abort
	}
	public enum ChargeStatusType
	{
		StayBy = 0,
		Completed = 1,
		Running = 2,
		Pause = 3,
		Warn = -1,
		Protect = -2,
		Fault = -3,
		ManualStop = -4,
		EmergencyStop = -5,
		Offline = -6,
		WaitForTemperature = 67
	}
	[Description("系统权限")]
	public enum PermissionsType
	{
		[Description("管理员")]
		Administrator,
		[Description("工程师")]
		Engineer,
		[Description("操作员")]
		Operator,
		[Description("远程管理")]
		RemoteManage,
		[Description("远程操作")]
		RemoteOperator,
		[Description("远程查看")]
		RemoteView,
		[Description("统计报表")]
		Report
	}
	[Description("通道状态")]
	public enum StationState
	{
		[Description("准备中")]
		StandBy,
		[Description("测试中")]
		Testing,
		[Description("暂停中")]
		Pause,
		[Description("紧急停止")]
		EmergencyStop,
		[Description("手动停止")]
		ManualStop,
		[Description("维修")]
		Maintenance,
		[Description("无异常")]
		Normal
	}
	[Description("测试类型")]
	public enum TestType
	{
		[Description("EOL")]
		Eol,
		[Description("充放电")]
		Charge
	}
	public enum UDS
	{
		NONE = 0,
		SERVER10 = 1,
		SERVER11 = 2,
		SERVER14 = 3,
		SERVER19 = 4,
		SERVER22 = 5,
		SERVER27 = 6,
		SERVER2E = 7,
		SERVER2F = 8,
		SERVER31 = 9,
		SERVER34 = 10,
		SERVER36 = 11,
		PARSEFILES = 255
	}
	public enum DiagnosticSession
	{
		Default = 1,
		Programming,
		Extended
	}
	public enum TextLayout
	{
		Left,
		Right,
		Top,
		Bottom,
		Middle
	}
	public enum OrderBy_Can
	{
		LSB,
		MSB
	}
	public enum WriteDataType
	{
		DEFAULT,
		ASCII
	}
	public class TypeEunm
	{
		public static T GetEnum<T>(string name)
		{
			return (T)Enum.Parse(typeof(T), name);
		}
	}
	public enum MessageType
	{
		INFO = 0,
		WARN = 1,
		FAIL = 2,
		DISPLAYVAL = 3,
		COMPLETE = 4,
		CANFRAME = 5,
		EXCEPTIONSTOP = 6,
		EOLSTART = 7,
		HMI = 8,
		SIGNAL = 9,
		MESSAGEBOX = 10,
		EOLPN = 11,
		Upload = 12,
		HEARTBEAT = 13,
		INPUTBOX = 14,
		SETBARCODE = 15,
		EXTERNAL = 20,
		AlARM = 30,
		CHARGEINFO = 40,
		EISBASICINFO = 50,
		EISDISPLAY = 51,
		EISINFO = 52,
		EISWARN = 53,
		EISERR = 54,
		EISTESTBEGIN = 55,
		EISTESTCOMPLETED = 56,
		CHARGESERVICE = 100,
		CHARGESERVICE_Status = 101,
		OESTART = 200,
		CONTINUE = 254,
		PAUSE = 255
	}
	public enum DisplayValType
	{
		Default,
		Dynamic,
		BasicInfo,
		Request,
		Respond,
		DisplayOnly,
		StepRepTest
	}
	public enum TransmissionDirection
	{
		Tx,
		Rx
	}
	public enum DialogType
	{
		Category,
		Scheme,
		Instruction,
		Rename,
		Channel,
		OneEngineCondition,
		Add,
		Input
	}
	public enum GlobalMessageType
	{
		Info,
		Warn,
		Error,
		Success
	}
	public enum PLCParamsType
	{
		BOOL,
		BYTE,
		SHORT,
		INT,
		FLOAT,
		CHAR,
		STRING
	}
	public enum ReportType
	{
		DEFAULT = 0,
		ONEENGINE = 1,
		CHARGE = 2,
		EIS = 254,
		OCV = 255
	}
	public enum CarType
	{
		FAW_pp23 = 41
	}
	public enum ErrCode
	{
		None = 0,
		Success = 1,
		BatteryTestService_InitTest_Condition_EmergencyStop = 16843263,
		BatteryTestService_InitTest_Condition_ExtServicesNotFound = 16843009,
		BatteryTestService_InitTest_Condition_Testting = 16843010,
		BatteryTestService_InitTest_Condition_Pause = 16843011,
		BatteryTestService_InitTest_Condition_UnexpectedSituations = 16843012,
		BatteryTestService_InitTest_Exception_CreateInstance = 16843521,
		BatteryTestService_BeginTest_Condition_InitError = 16908545,
		BatteryTestService_ProStop_Condition_NotFound = 16974081,
		BatteryTestService_ProStop_Exception_StopTest = 16974593,
		BatteryTestService_ProStop_Exception_PauseTest = 16974594,
		BatteryTestService_ProStop_Exception_ContinueTest = 16974595,
		BatteryTestService_ConfirmMessagebox_Condition_NotFound = 17039617,
		BatteryTestService_ConfirmMessagebox_Exception_Confirm = 17040129,
		BatteryTestService_ChargeComplete_Condition_NotFound = 17105153,
		BatteryTestService_ChargeComplete_Exception_Complete = 17105665,
		BatteryTestService_ChargeDataReport_Condition_NotFound = 17170689,
		BatteryTestService_ChargeDataReport_Exception_Complete = 17171201,
		CanService_AnalyzeDBC_Condition_FileExist = 33620225,
		CanService_AnalyzeDBC_Condition_InsertError = 33620226,
		CanService_AnalyzeDBC_Exception_Analyze = 33620737,
		CanService_AnalyzeDBC_Exception_GetFrameId = 33620738,
		CanService_AnalyzeDBC_Exception_GetFrameDetail = 33620739,
		CanService_AnalyzeDBC_Exception_FindOver8 = 33620740,
		CanService_MonitorCan_Condition_DeviceNotFound = 33685761,
		CanService_MonitorCan_Exception_StartMonitor = 33686273,
		CanService_MonitorCan_Exception_StopMonitor = 33686274,
		CanService_UnMonitorCan_Condition_CloseErr = 33751297,
		CanService_DeleteSingleDBC_Condition_Fail = 33816833,
		CanService_ClearDBC_Condition_Fail = 33882369,
		CanService_SetSingleDBC_Condition_Fail = 33947905,
		CanService_SetAllDBC_Condition_Fail = 34013441,
		ChannelService_DeleteChannel_Condition_Fail = 50397441,
		ChannelService_DeleteAllChannel_Condition_Fail = 50462977,
		ChannelService_InitAllChannel_Condition_Fail = 50528513,
		ChannelService_SetChannelTestFlag_Condition_Fail = 50594049,
		ChannelService_SetChannelTestFlag_Condition_NotFound = 50594050,
		ChannelService_SetChannelPause_Condition_Fail = 50659585,
		ChannelService_SetChannelPause_Condition_NotFound = 50659586,
		ChannelService_SetChannelEmergencyStop_Condition_Fail = 50725121,
		ChannelService_SetChannelEmergencyStop_Condition_NotFound = 50725122,
		ChannelService_SetChannelManualStop_Condition_Fail = 50790657,
		ChannelService_SetChannelManualStop_Condition_NotFound = 50790658,
		ChannelService_LoadScheme_Condition_Fail = 50856193,
		ChannelService_LoadScheme_Condition_NotFound = 50856194,
		ChannelService_LoadBarcode_Condition_Fail = 50921729,
		ChannelService_LoadBarcode_Condition_NotFound = 50921730,
		DashBoardService_GetDiskInfo_Condition_Fail = 67174657,
		DashBoardService_DeviceConnect_Condition_Fail = 67240193,
		DataReportService_DeleteEolData_Condition_InconsistentQuantity = 83951873,
		DataReportService_RecoverEolData_Condition_InconsistentQuantity = 84017409,
		DataReportService_GetReport_Exception_SystemErr = 84083457,
		DataUploadService_PostFailedUploadData_Condition_UrlIsNull = 100729089,
		DataUploadService_PostFailedUploadData_Exception_PostFailedUploadData = 100729601,
		DataUploadService_DelSingleFailedUploadData_Condition_DeleteFail = 100794625,
		DataUploadService_DelSingleFailedUploadData_Exception_PostFailedUploadData = 100795137,
		DebugService_PingIPAdress_Exception_SystemError = 117506817,
		DebugService_GetTemperatureHumidity_Condition_ConfigInstructionNotFound = 117571841,
		DebugService_GetTemperatureHumidity_Exception_SystemError = 117572353,
		DebugService_GetTemperatureHumidity_Exception_ControllerError = 117571842,
		GuidingProcessService_GuidingProcessRun_Exception_SystemError = 134284033,
		GuidingProcessService_GuidingProcessStop_Exception_SystemError = 134349569,
		GuidingProcessService_CheckCondition_Exception_SystemError = 134415105,
		GuidingProcessService_SetGuidingProcess_Condition_SetError = 134414593,
		GuidingProcessService_DelGuidingProcess_Condition_DelError = 134480129,
		GuidingProcessService_ImportGuidingProcessess_Condition_ImportError = 134545665,
		HMIService_AppendHMI_Exception_SystemError = 151061249,
		HMIService_Monitor_Commnuication_DeviceNotFound = 151126529,
		HMIService_Monitor_Condition_VarAnalyzeFail = 151126273,
		HMIService_Monitor_Exception_SystemError = 151126785,
		HMIService_Trigger_MonitorValue_Commnuication_DeviceNotFound = 151192065,
		HMIService_Trigger_MonitorValue_Condition_VarAnalyzeFail = 151191809,
		HMIService_Trigger_MonitorValue_Condition_CommandNotFound = 151191810,
		HMIService_Trigger_MonitorValue_Exception_SystemError = 151192321,
		HMIService_Trigger_Button_Commnuication_DeviceNotFound = 151257601,
		HMIService_Trigger_Button_Commnuication_SendMessageFail = 151257602,
		HMIService_Trigger_Button_Exception_SystemError = 151257857,
		HMIService_SetSignal_Condition_SetError = 151322881,
		HMIService_SetSignals_Condition_SetError = 151388417,
		HMIService_DeleteSignal_Condition_DelError = 151453953,
		HMIService_SignalMonitor_PLC_Commnuication_DeviceNotFound = 151519745,
		HMIService_SignalMonitor_PLC_Condition_MonitorProcessNotFound = 151519489,
		HMIService_SignalMonitor_PLC_Exception_SystemError = 151520001,
		HMIService_SendSignal_Commnuication_DeviceNotFound = 151585281,
		HMIService_SendSignal_Commnuication_SendMessageFail = 151585282,
		HMIService_ImportAlarmSignal_Condition_ClearHistoryFail = 151650561,
		HMIService_ImportAlarmSignal_Condition_CreateNewDataFail = 151650562,
		HMIService_Monitor_AlarmSignal_Condition_AlarmSignalNotFound = 151716097,
		HMIService_Monitor_AlarmSignal_Commnuication_DeviceNotFound = 151716353,
		HMIService_Monitor_AlarmSignal_Commnuication_SystemError = 151716609,
		HMIService_UnMonitor_AlarmSignal_Commnuication_SystemError = 151782145,
		ProExecuteService_InitTest_Condition_SchemeNotFound = 167837953,
		ProExecuteService_BeginTest_Condition_ManualStop = 167903489,
		ProExecuteService_BeginTest_Exception_RunStepException = 167904001,
		ProExecuteService_BeginTest_Exception_BeginTestException = 167904002,
		ProExecuteService_BeginTest_Exception_FinallyStepException = 167904003,
		ProExecuteService_AnalyzeCommandVar_Condition_VarAnalyzeFail = 167969025,
		ProExecuteService_AnalyzeCommandVar_Condition_ReTest = 167969026,
		ProExecuteService_AnalyzeCommandVar_Exception_SystemError = 167969537,
		ProExecuteService_AnalyzeCusVar_Exception_SystemError = 168035073,
		ProExecuteService_Execute_Condition_ManualStopTest = 168100097,
		ProExecuteService_Execute_Condition_ManualStopCharge = 168100098,
		ProExecuteService_Execute_Exception_ChargeSystemError = 168100609,
		ProExecuteService_Execute_Exception_SystemError = 168100610,
		ProExecuteService_Execute_Exception_CheckSignalError = 168100611,
		ProExecuteService_Execute_Exception_CusInstructionError = 168100612,
		ProExecuteService_Execute_StepEnd_Exception_SystemError = 168166145,
		ProExecuteService_Execute_StepEnd_Exception_CusInstructionError = 168166146,
		ProExecuteService_ProStop_Exception_SystemError = 168231681,
		ProExecuteService_ConfirmMessagebox_Exception_Confirm = 168297217,
		ProExecuteService_ChargeDataReport_Condition_DataIsNull = 168362241,
		ProExecuteService_Report_FinalCheck_Exception_SysteException = 168428289,
		RoleService_DeleteRoles_Condition_DeleteFail = 184615169,
		RoleService_ReplaceOneRole_Condition_UpdateFail = 184680705,
		SchemeService_GetAllEnableDevices_Exception_SystemError = 201392897,
		SchemeService_SetSingleScheme_Condition_SetSingleSchemeFailed = 201457921,
		SchemeService_DelSingleScheme_Condition_DeleteSingleSchemeFailed = 201523457,
		SchemeService_SetManyScheme_Condition_SetManySchemeFailed = 201588993,
		SchemeService_DelManySchemeByCategory_Condition_DelManySchemeByCategoryFailed = 201654529,
		SchemeService_GetSingleInstructionById_Condition_GetSingleInstructionByIdFailed = 201720065,
		SchemeService_SetInstruction_Condition_SetInstructionFailed = 201785601,
		SchemeService_SetInstructions_Condition_SetInstructionsFailed = 201851137,
		SchemeService_DelInstruction_Condition_DelInstructionFailed = 201916673,
		SchemeService_ReNameInstructionCategory_Condition_ReNameInstructionCategoryFailed = 201982209,
		SchemeService_DelInstructionCategory_Condition_DelInstructionCategoryFailed = 202047745,
		SchemeService_ImportInstruction_Condition_ImportInstructionFailed = 202113281,
		SystemConfigService_SetDevices_Exception_SystemError = 218170113,
		SystemConfigService_DatabaseBackup_Condition_FailedToStart = 218235137,
		SystemConfigService_DatabaseBackup_Exception_SystemError = 218235649,
		SystemConfigService_DatabaseBackup_Exception_CreateBackupFileError = 218235650,
		SystemConfigService_DatabaseRestore_Exception_ExtractToDirectoryError = 218301185,
		SystemConfigService_DatabaseRestore_Exception_SystemError = 218301186,
		SystemConfigService_DatabaseRestore_Condition_FailedToStart = 218300673,
		SystemConfigService_SetBurnRobotConfig_Condition_UpdateFailed = 218366209,
		SystemConfigService_DelBurnRobotConfig_Condition_DeleteFailed = 218431745,
		SystemConfigService_GetOneEngineRemoteStartParameters_Condition_IPNotFound = 218497281,
		SystemConfigService_GetOneEngineRemoteStartParameters_Condition_RemotePortNotFound = 218497282,
		SystemConfigService_GetOneEngineRemoteStartParameters_Condition_RemotePortError = 218497283,
		SystemConfigService_SetOneEngineRemoteStartParameters_Exception_SystemError = 218563329,
		SystemConfigService_SetOneEngineRemoteStartParameters_Condition_UpdateFailed = 218562817,
		SystemConfigService_VerifyServiceSoftwareVersion_Condition_VersionMismatch = 218628353,
		SystemConfigService_VerifyServiceSoftwareVersion_Condition_ServiceVersionMismatch = 218628354,
		SystemConfigService_SetSystemConfig_Condition_SetSystemConfigFailed = 218693889,
		SystemConfigService_SetSingleSystemConfig_Condition_SetSingleSystemConfigFailed = 218759425,
		SystemConfigService_ChangeSystemRunMode_Condition_ChangeSystemRunModeFailed = 218824961,
		SystemConfigService_UnicodeChanged_Condition_UnicodeChangedFailed = 218890497,
		SystemConfigService_SetDevices_Condition_SetDevicesFailed = 218956033,
		SystemConfigService_DelDevice_Condition_DeleteDeviceFailed = 219021569,
		SystemConfigService_SetPN_CodeFilters_Condition_SetPNCodeFiltersFailed = 219087105,
		SystemConfigService_DelSinglePN_CodeFilterById_Condition_DelSinglePNCodeFilterByIdFailed = 219152641,
		SystemConfigService_UpdateBackupInfo_Condition_UpdateBackupInfoFailed = 219218177,
		SystemConfigService_DatabaseBackup_Condition_DatabaseBackupFailed = 219283713,
		SystemConfigService_DatabaseRestore_Condition_DatabaseRestoreFailed = 219349249,
		SystemConfigService_GetSupportUnicode_Exception_SystemException = 219415297,
		SystemConfigService_ImportDevices_Exception_SystemException = 219480833,
		SystemLogService_SetFaultRecords_Condition_SetFaultRecordsFailed = 234946817,
		UserService_GetOnlineUserById_Exception_SystemError = 251724545,
		UserService_CreateUser_Exception_SystemError = 251790081,
		UserService_Login_Condition_AuthenticatedFailed = 251855105,
		UserService_GetOnlineUserInfo_Condition_GetOnlineUserInfoFailed = 251920641,
		UserService_GetOnlineUserInfo_Exception_SystemException = 251921153,
		UserService_CreateUser_Condition_CreateUserFailed = 251986177,
		UserService_GetUserInfo_Condition_GetUserInfoFailed = 252051713,
		UserService_SetUser_Condition_SetUserFailed = 252117249,
		UserService_DeleteUser_Condition_DeleteUserFailed = 252182785,
		WebSocketService_Invoke_Exception_SystemError = 268501761,
		AnalyzeMethod_OCV_MultiResult_Exception_SystemError = 285278977,
		AnalyzeMethod_FormulaAnalyze_String_Exception_SystemError = 285344513,
		AnalyzeMethod_FormulaAnalyze_Byte_Exception_SystemError = 285410049,
		AnalyzeMethod_DynamicCalc_Exception_SystemError = 285475585,
		AnalyzeMethod_AnalyzeMethods_Exception_SystemError = 285541121,
		AnalyzeMethod_AnalyzeCanFrame_Exception_SystemError = 285606657,
		AnalyzeMethod_AnalyzeSignal_Exception_SystemError = 285606658,
		DoMethod_SimpleSend_Instruction_Condition_AnalyzeCommandFail = 302055681,
		DoMethod_SimpleSend_Instruction_Condition_VarAnalyzeFail = 302055682,
		DoMethod_SimpleSend_Instruction_Commnuication_DeviceNotFound = 302055937,
		DoMethod_SimpleSend_Instruction_Commnuication_SendMessageFail = 302055938,
		DoMethod_StdProcess_Commnuication_DeviceNotFound = 302121473,
		DoMethod_StdProcess_Condition_AnalyzeCommandFail = 302121217,
		DoMethod_StdProcess_Exception_SystemError = 302121729,
		TrySendAgain_Commnuication_DeviceNotFound = 302187009,
		TrySendAgain_Commnuication_SendMessageFail = 302187010,
		DoMethod_Guiding_Instruction_Condition_AnalyzeCommandFail = 302252289,
		DoMethod_Guiding_Instruction_Condition_VarAnalyzeFail = 302252290,
		DoMethod_Guiding_Instruction_Condition_DoCusInstructionFail = 302252291,
		DoMethod_Guiding_Instruction_Commnuication_DeviceNotFound = 302252545,
		DoMethod_Guiding_Instruction_Commnuication_SendMessageFail = 302252546,
		DoMethod_Guiding_Instruction_Exception_SystemError = 302252801,
		DoMethod_Cus_Exception_SystemError = 318833409,
		DoMethod_Cus_Wait_Exception_SystemError = 318833410,
		DoMethod_Cus_Delay_Exception_SystemError = 318833411,
		DoMethod_Cus_Pci_Openall_Exception_SystemError = 318833412,
		DoMethod_Cus_RemoteBoot_Exception_SystemError = 318833413,
		DoMethod_Cus_AutoSelectScheme_Exception_SystemError = 318833414,
		DoMethod_Cus_GetLock_Exception_SystemError = 318833433,
		DoMethod_Cus_ChargeStart_Exception_SystemError = 318833415,
		DoMethod_Cus_ChargePause_Exception_SystemError = 318833416,
		DoMethod_Cus_chargeContinuation_Exception_SystemError = 318833417,
		DoMethod_Cus_ChargeJumpStep_Exception_SystemError = 318833418,
		DoMethod_Cus_ChargeStop_Exception_SystemError = 318833419,
		DoMethod_Cus_ChargeReset_Exception_SystemError = 318833420,
		DoMethod_Cus_ChargeQueryData_Exception_SystemError = 318833421,
		DoMethod_Cus_PostData_Exception_SystemError = 318833422,
		DoMethod_Cus_SendHeartbeat_Exception_SystemError = 318833423,
		DoMethod_Cus_SetCache_Exception_SystemError = 318833424,
		DoMethod_Cus_WriteBarcode_UDS_Exception_SystemError = 318833425,
		DoMethod_Cus_WriteProduceId_UDS_Exception_SystemError = 318833426,
		DoMethod_Cus_WriteShuntTraceabilityCode_UDS_Exception_SystemError = 318833427,
		DoMethod_Cus_WriteShuntCalibration_UDS_Exception_SystemError = 318833428,
		DoMethod_Cus_WriteBatteryPackType_UDS_Exception_SystemError = 318833429,
		DoMethod_Cus_CheckCanbusData_Exception_SystemError = 318833430,
		DoMethod_Cus_BurnRobot_Exception_SystemError = 318833431,
		DoMethod_Cus_RemoteOE_Exception_SystemError = 318833432,
		DoMethod_Cus_Pci_Openall_Commnuication_DeviceNotFound = 318833153,
		DoMethod_Cus_SendHeartbeat_Commnuication_DeviceNotFound = 318833154,
		DoMethod_Cus_SendHeartbeat_Commnuication_SendMessageFail = 318833155,
		DoMethod_Cus_BurnRobot_Commnuication_DeviceNotFound = 318833156,
		DoMethod_Cus_BurnRobot_Commnuication_DeviceOpenFailed = 318833157,
		DoMethod_Cus_RemoteOE_Commnuication_SendMessageFail = 318833158,
		DoMethod_Cus_RemoteBoot_Condition_ParameterError = 318832897,
		DoMethod_Cus_AutoSelectScheme_Condition_ParameterError = 318832898,
		DoMethod_Cus_GetLock_Condition_Timeout = 318832899,
		DoMethod_Cus_Unlock_Condition_RepeatedUnlock = 318832900,
		DoMethod_Cus_QueryTestStatus_Condition_ParameterError = 318832901,
		DoMethod_Cus_ChargeStart_Condition_ClassNotFound = 318832902,
		DoMethod_Cus_ChargePause_Condition_ClassNotFound = 318832903,
		DoMethod_Cus_ChargeContinuation_Condition_ClassNotFound = 318832904,
		DoMethod_Cus_ChargeJumpStep_Condition_ClassNotFound = 318832905,
		DoMethod_Cus_ChargeStop_Condition_ClassNotFound = 318832906,
		DoMethod_Cus_ChargeReset_Condition_ClassNotFound = 318832907,
		DoMethod_Cus_ChargeQueryData_Condition_ClassNotFound = 318832908,
		DoMethod_Cus_SetCache_Condition_ParameterError = 318832909,
		DoMethod_Cus_BurnRobot_Condition_ProcessNotFound = 318832910,
		DoMethod_Cus_BindByte_Condition_BtyeNameNotFound = 318832911,
		DoMethod_Cus_BindByte_Condition_VariableNotFound = 318832912,
		DoMethod_Cus_RemoteOE_Condition_ParameterErrorIP = 318832913,
		DoMethod_Cus_RemoteOE_Condition_ParameterErrorRemotePort = 318832914,
		F85017_CustomizedMethod_WriteBarcode_UDS_Condition_VariableNotFound = 335610113,
		F85017_CustomizedMethod_WriteBarcode_UDS_Condition_VariableIsNull = 335610114,
		F85017_CustomizedMethod_WriteProduceID_UDS_Condition_VariableNotFound = 335675649,
		F85017_CustomizedMethod_WriteProduceID_UDS_Condition_VariableIsNull = 335675650,
		F85017_CustomizedMethod_WriteShuntTraceabilityCode_UDS_Exception_SystemError = 335741697,
		F85017_CustomizedMethod_WriteShuntTraceabilityCode_UDS_Condition_VariableNotFound = 335741185,
		F85017_CustomizedMethod_WriteShuntTraceabilityCode_UDS_Condition_VariableIsNull = 335741186,
		F85017_CustomizedMethod_WriteShuntTraceabilityCode_UDS_Condition_FormatError = 335741187,
		F85017_CustomizedMethod_WriteShuntCalibration_UDS_Exception_SystemError = 335807233,
		F85017_CustomizedMethod_WriteShuntCalibration_UDS_Condition_VariableNotFound = 335806721,
		F85017_CustomizedMethod_WriteShuntCalibration_UDS_Condition_VariableIsNull = 335806722,
		F85017_CustomizedMethod_WriteShuntCalibration_UDS_Condition_FormatError = 335806723,
		F85017_CustomizedMethod_WriteBatteryPackType_UDS_Condition_VariableNotFound = 335872257,
		F85017_CustomizedMethod_WriteBatteryPackType_UDS_Condition_VariableIsNull = 335872258,
		F85017_CustomizedMethod_WriteBatteryPackType_UDS_Condition_TypeNotFound = 335872259,
		F85017_CustomizedMethod_CheckCanBusData_Commnuication_DeviceNotFound = 335938049,
		F85017_CustomizedMethod_CheckCanBusData_Condition_DeviceTypeError = 335937793,
		KWCharge_CheckParameters_Condition_ParameterLengthError = 352387329,
		KWCharge_ChargeStart_Condition_InitFailed = 352452865,
		KWCharge_ChargeStart_Condition_StartFailed = 352452866,
		KWCharge_ChargeStart_Exception_SystemError = 352453377,
		KWCharge_ChargeStop_Condition_StopFailed = 352518401,
		KWCharge_ChargeStop_Exception_SystemError = 352518913,
		KWCharge_ChargeReset_Condition_StopFailed = 352583937,
		KWCharge_ChargeReset_Exception_SystemError = 352584449,
		KWCharge_CheckProRun_Exception_SystemError = 352649985,
		KWCharge_InitStatus_Exception_SystemError = 352715521,
		KWCharge_CheckStatus_Exception_SystemError = 352781057,
		DPCharge_ChargeContinuation_Condition_ContinuationFailed = 369164545,
		DPCharge_ChargeContinuation_Commnuication_APIConnectFailed = 369164801,
		DPCharge_ChargeContinuation_Exception_SystemError = 369165057,
		DPCharge_ChargePause_Condition_PauseFailed = 369230081,
		DPCharge_ChargePause_Commnuication_APIConnectFailed = 369230337,
		DPCharge_ChargePause_Exception_SystemError = 369230593,
		DPCharge_ChargeStart_Condition_StartFailed = 369295617,
		DPCharge_ChargeStart_Commnuication_APIConnectFailed = 369295873,
		DPCharge_ChargeStart_Exception_SystemError = 369296129,
		DPCharge_ChargeStop_Condition_StopFailed = 369361153,
		DPCharge_ChargeStop_Commnuication_APIConnectFailed = 369361409,
		DPCharge_ChargeStop_Exception_SystemError = 369361665,
		DPCharge_ChargeQueryData_Condition_QueryDataFailed = 369426689,
		DPCharge_ChargeQueryData_Commnuication_APIConnectFailed = 369426945,
		DPCharge_ChargeQueryData_Exception_SystemError = 369427201,
		DPCharge_ChargeJumpStep_Condition_JumpStepFailed = 369492225,
		DPCharge_ChargeJumpStep_Commnuication_APIConnectFailed = 369492481,
		DPCharge_ChargeJumpStep_Exception_SystemError = 369492737,
		DPCharge_ChargeResult_Condition_ChargeResultFailed = 369557761,
		DPCharge_ChargeResult_Commnuication_APIConnectFailed = 369558017,
		DPCharge_ChargeResult_Exception_SystemError = 369558273,
		OneEngineProtocolService_DelProtocol_Condition_DeleteFailed = 385941761,
		OneEngineProtocolService_DelProtocolRx_Condition_DeleteFailed = 386007297,
		OneEngineProtocolService_DelProtocolTx_Condition_DeleteFailed = 386072833,
		OneEngineProtocolService_GetProtocol_Condition_ProtocolIsNull = 386138369,
		OneEngineProtocolService_GetProtocolRx_Condition_ProtocolRxIsNull = 386203905,
		OneEngineProtocolService_GetProtocolTx_Condition_ProtocolTxIsNull = 386269441,
		OneEngineProtocolService_SetProtocol_Condition_UpdateProtocolFailed = 386334977,
		OneEngineProtocolService_SetProtocol_Exception_SystemError = 386335489,
		OneEngineProtocolService_SetProtocolRx_Condition_UpdateProtocolFailed = 386400513,
		OneEngineProtocolService_SetProtocolRx_Exception_SystemError = 386401025,
		OneEngineProtocolService_SetProtocolTx_Condition_UpdateProtocolFailed = 386466049,
		OneEngineProtocolService_SetProtocolTx_Exception_SystemError = 386466561,
		OneEngineProtocolService_ClearProtocol_Condition_DeleteFailed = 386531585,
		OneEngineProtocolService_ClearProtocolRx_Condition_DeleteFailed = 386597121,
		OneEngineProtocolService_ClearProtocolTx_Condition_DeleteFailed = 386662657,
		OneEngineProtocolService_CreateEolDataReport_Exception_SystemError = 386728705,
		ProExecuteService_Volvo_OneEngine_StructProtocol_Exception_SystemError = 402719489,
		ProExecuteService_Volvo_OneEngine_InitTest_Condition_RemoteStartOEFailed = 402784513,
		ProExecuteService_Volvo_OneEngine_InitTest_Condition_StructProtocolFailed = 402784514,
		ProExecuteService_Volvo_OneEngine_BeginTest_Condition_ReceiveTimeout = 402850049,
		ProExecuteService_Volvo_OneEngine_CheckSignal_Exception_SystemError = 402916097,
		ProExecuteService_Volvo_OneEngine_Execute_Exception_SystemError = 402981633,
		ProExecuteService_Volvo_OneEngine_Execute_Task_Exception_SystemError = 403047169,
		ProExecuteService_Volvo_OneEngine_Execute_Instruction_Commnuication_DeviceNotFound = 403112449,
		ProExecuteService_Volvo_OneEngine_Execute_Instruction_Condition_AnalyzeCommandFailed = 403112193,
		ProExecuteService_Volvo_OneEngine_Execute_Instruction_Condition_AnalyzeMethodError = 403112194,
		ProExecuteService_Volvo_OneEngine_Execute_Instruction_Exception_SystemError = 403112705,
		ProExecuteService_Volvo_OneEngine_TrySendAgain_Commnuication_DeviceNotFound = 403177985,
		ProExecuteService_Volvo_OneEngine_TrySendAgain_Commnuication_SendMessageFailed = 403177986,
		ProExecuteService_Volvo_OneEngine_Execute_Bind_Condition_BindByteNotFound = 403243265,
		ProExecuteService_Volvo_OneEngine_Execute_Respond_Condition_DynamicCalcFailed = 403243266,
		ProExecuteService_Volvo_OneEngine_Execute_MeasurementValue_Condition_DynamicCalcFailed = 403308801,
		ProExecuteService_Volvo_OneEngine_DynamicCondition_Exception_SystemError = 403374337,
		ProExecuteService_Volvo_OneEngine_VolvoEngineClient_Exception_MonitorException = 403439873,
		CommMGT_CommnuicationCreate_Exception_SystemError = 419496705,
		CommMGT_CommnuicationClose_Exception_SystemError = 419496706,
		CommMGT_TryCommnuicationCreate_Exception_SystemError = 419496707,
		CommMGT_CommnuicationClose_Commnuication_DeviceNotFound = 419496449,
		ZLGCanComm_CommnuicationOpen_Commnuication_StartDeviceException = 436273665,
		ZLGCanComm_CommnuicationClose_Commnuication_CloseDeviceException = 436273666,
		ZLGCanComm_CommnuicationCreate_Commnuication_OpenDeviceException = 436273667,
		ZLGCanComm_CommnuicationCreate_Commnuication_SetWorkModelException = 436273668,
		ZLGCanComm_CommnuicationCreate_Commnuication_SetRemoteAddressException = 436273669,
		ZLGCanComm_CommnuicationCreate_Commnuication_SetRemotePortException = 436273670,
		ZLGCanComm_CommnuicationCreate_Commnuication_SetLocalAddressException = 436273671,
		ZLGCanComm_CommnuicationCreate_Commnuication_SetCANFDStandardException = 436273672,
		ZLGCanComm_CommnuicationCreate_Commnuication_SetBaudRateException = 436273673,
		ZLGCanComm_CommnuicationCreate_Commnuication_SetRecvMergeException = 436273674,
		ZLGCanComm_CommnuicationCreate_Commnuication_SetAbitBaudRateException = 436273675,
		ZLGCanComm_CommnuicationCreate_Commnuication_SetDbitBaudRateException = 436273676,
		ZLGCanComm_CommnuicationCreate_Commnuication_InitCANException = 436273677,
		ZLGCanComm_CommnuicationCreate_Commnuication_InitenalResistanceException = 436273678,
		ZLGCanComm_CommnuicationCreate_Commnuication_FilterClearException = 436273679,
		ZLGCanComm_CommnuicationCreate_Commnuication_FilterModeException = 436273680,
		ZLGCanComm_CommnuicationCreate_Commnuication_FilterStartException = 436273681,
		ZLGCanComm_CommnuicationCreate_Commnuication_FilterEndException = 436273682,
		ZLGCanComm_CommnuicationCreate_Commnuication_FilterAskException = 436273683,
		ZLGCanComm_Receive_Commnuication_ReceiveException = 436339201,
		ZLGCanComm_Send_Condition_ServiceNotFound = 436404481,
		ZLGCanComm_Send_Commnuication_SendMessageFailed = 436404737,
		ZLGCanComm_TransmitUDS_Condition_PosRespondTimeout = 436470017,
		ZLGCanComm_TransmitUDS_Commnuication_DoNotReceiveResponse = 436470273,
		ZLGCanComm_TransmitUDS_Exception_SystemError = 436470529,
		ZLGCanComm_TransmitUDS_Single_Commnuication_SendMessageFailed = 436535809,
		ZLGCanComm_TransmitUDS_Single_Commnuication_DoNotReceiveResponse = 436535810,
		ZLGCanComm_TransmitUDS_Multi_Commnuication_SendMessageFailed = 436601345,
		ZLGCanComm_TransmitUDS_Multi_Commnuication_NoFlowControlFrame = 436601346,
		ZLGCanComm_TransmitUDS_Multi_Commnuication_PosRespondTimeout = 436601347,
		ZLGCanComm_HandlePosData_Commnuication_WaittingForMultiPackTimeout = 436601348,
		ZLGCanComm_HandlePosData_Commnuication_DoNotReceiveResponse = 436601349,
		ZLGCanComm_SecurityAccess_Exception_KeepLevel = 436667137,
		ZLGCanComm_SecurityAccess_Condition_SecurityAccessMethodNotFound = 436666625,
		ZLGCanComm_SecurityAccess_Condition_SecurityAccessKeyCalcFailed = 436666626,
		VectorCanComm_CommnuicationCreate_Commnuication_CreateException = 453050881,
		VectorCanComm_Send_Commnuication_ConvertFrameIdFailed = 453050882,
		VectorCanComm_Send_Commnuication_SendMessageFailed = 453050883,
		UdpClientComm_CommnuicationClose_Commnuication_CloseDeviceException = 469828097,
		UdpClientComm_CommnuicationCreate_Commnuication_CreateDeviceException = 469893633,
		UdpClientComm_Send_Commnuication_SendMessageFailed = 469959169,
		UdpClientComm_Send_Exception_SendMessageException = 469959425,
		UdpClientComm_Received_Commnuication_ReceiveTimeout = 470024705,
		TcpClientComm_CommnuicationClose_Commnuication_CloseDeviceException = 486605313,
		TcpClientComm_CommnuicationCreate_Commnuication_CreateDeviceException = 486670849,
		TcpClientComm_CommnuicationCreate_Exception_CreateDeviceException = 486671105,
		TcpClientComm_Send_Commnuication_SendMessageFailed = 486736385,
		TcpClientComm_Send_Exception_SendMessageException = 486736641,
		TcpClientComm_Received_Exception_ReceiveException = 486802177,
		TcpClientComm_Received_Commnuication_ReceiveTimeout = 486801921,
		SiemensPLCComm_CommnuicationClose_Commnuication_CloseDeviceException = 503382529,
		SiemensPLCComm_CommnuicationCreate_Commnuication_ConnectFailed = 503448065,
		SiemensPLCComm_CommnuicationCreate_Exception_CreateDeviceException = 503448321,
		SiemensPLCComm_CommnuicationOpen_Commnuication_ConnectFailed = 503513601,
		SiemensPLCComm_Read_Condition_DBAddressError = 503578881,
		SiemensPLCComm_Read_Condition_DataTypeError = 503578882,
		SiemensPLCComm_Read_Exception_SystemError = 503579393,
		SiemensPLCComm_Send_Condition_DBAddressError = 503644417,
		SiemensPLCComm_Send_Condition_StringLengthError = 503644418,
		SiemensPLCComm_Send_Exception_SystemError = 503644929,
		SiemensPLCComm_SendStandard_Commnuication_ConnectException = 503710209,
		SiemensPLCComm_SendStandard_Condition_SendTypeNotFound = 503709953,
		SiemensPLCComm_Rbool_Exception_SystemException = 503776001,
		SiemensPLCComm_Wbool_Exception_SystemException = 503841537,
		SiemensPLCComm_Rbyte_Exception_SystemException = 503907073,
		SiemensPLCComm_Wbyte_Exception_SystemException = 503972609,
		SiemensPLCComm_Rshort_Exception_SystemException = 504038145,
		SiemensPLCComm_Wshort_Exception_SystemException = 504103681,
		SiemensPLCComm_Rint_Exception_SystemException = 504169217,
		SiemensPLCComm_Wint_Exception_SystemException = 504234753,
		SiemensPLCComm_Rfloat_Exception_SystemException = 504300289,
		SiemensPLCComm_Wfloat_Exception_SystemException = 504365825,
		SiemensPLCComm_Rchar_Exception_SystemException = 504431361,
		SiemensPLCComm_Wchar_Exception_SystemException = 504496897,
		SiemensPLCComm_Rstring_Exception_SystemException = 504562433,
		SiemensPLCComm_Rstring_Condition_PLCDataTypeIsNotString = 504561921,
		SiemensPLCComm_Wstring_Exception_SystemException = 504627969,
		SiemensPLCComm_Wstring_Condition_StringsLengthLongerThanPLCStringType = 504627457,
		SerialPortComm_CheckOpenStatus_Exception_SystemException = 520160001,
		SerialPortComm_CommnuicationCreate_Commnuication_CreateException = 520225281,
		SerialPortComm_CommnuicationOpen_Commnuication_OpenSerialPortException = 520290817,
		SerialPortComm_Send_Exception_SendMessageException = 520356609,
		SerialPortComm_Received_Commnuication_ReceiveTimeout = 520421889,
		SerialPortComm_Received_Exception_ReceiveException = 520422145,
		PciComm_CommnuicationClose_Commnuication_CloseDeviceException = 536936961,
		PciComm_CommnuicationCreate_Commnuication_CreateDeviceException = 537002497,
		PciComm_CommnuicationCreate_Commnuication_CreateDeviceDiException = 537002498,
		PciComm_CommnuicationOpen_Commnuication_NotDeviceSelectedOrOpenFailed = 537068033,
		PciComm_CommnuicationOpen_Exception_OpenDeviceException = 537068289,
		PciComm_Send_Commnuication_TryOpenDeviceFailed = 537133569,
		PciComm_ReadDi_Exception_SystemException = 537199361,
		PciComm_ReadDi_Commnuication_ReadDiFailed = 537199105,
		PciComm_WriteDo_Condition_PararmeterError = 537264385,
		PciComm_InitializePortState_Exception_ReadException = 537330433,
		PciComm_InitializePortState_Exception_SystemException = 537330434,
		PciComm_InitializePortState_Commnuication_ReadStatusFailed = 537330177,
		PciComm_WriteDo_Exception_WriteException = 537395969,
		PciComm_WriteDo_Exception_SystemException = 537395970,
		PciComm_WriteDo_Commnuication_WriteFailed = 537395713,
		PciComm_WriteAllDo_Commnuication_WriteFailed = 537461249,
		PciComm_WriteAllDo_Exception_WriteException = 537461505,
		PciComm_WriteAllDo_Exception_SystemException = 537461506,
		PciComm_IntToBoolean_Exception_SystemException = 537527041,
		OmromPLCComm_CommnuicationCreate_Exception_CreateDeviceException = 553714433,
		OmromPLCComm_CommnuicationCreate_Commnuication_ConnectFailed = 553714177,
		OmromPLCComm_CommnuicationOpen_Commnuication_ConnectFailed = 553779713,
		OmromPLCComm_CommnuicationClose_Exception_CloseDeviceException = 553845505,
		OmromPLCComm_SendStandard_Commnuication_ConnectFailed = 553910785,
		OmromPLCComm_Send_Commnuication_ReadFailed = 553976321,
		OmromPLCComm_Send_Commnuication_SendFailed = 553976322,
		OmromPLCComm_SendStandard_Condition_SendTypeNotFound = 553976323,
		EmergencyStop = 65535,
		ManualStop = 65279,
		ProcessStop = 65534,
		JudgmentFailed = 2,
		PreRunTimeError = 3,
		GlobalException = 4,
		IsAuthenticatedException = 5,
		SoftwareValidityError = 6,
		DbContext_MongoDB_DbSet_Exception_SystemException = 587268865,
		DbContext_MongoDB_Exception_SystemException = 587334401,
		DbContext_MongoDB_Insert_Single_Exception_SystemException = 587399937,
		DbContext_MongoDB_Insert_Many_Exception_SystemException = 587465473,
		DbContext_MongoDB_Delete_Single_Exception_SystemException = 587531009,
		DbContext_MongoDB_Delete_Many_Exception_SystemException = 587596545,
		DbContext_MongoDB_Delete_Expression_Exception_SystemException = 587662081,
		DbContext_MongoDB_SetEntity_Single_Exception_SystemException = 587727617,
		DbContext_MongoDB_SetEntity_Expression_Exception_SystemException = 587793153,
		DbContext_MongoDB_UpdateEntity_Expression_Exception_SystemException = 587858689,
		DbContext_MongoDB_SetEntity_Many_Exception_SystemException = 587924225,
		DbContext_MongoDB_Query_SingleExpression_Exception_SystemException = 587989761,
		DbContext_MongoDB_Query_Expression_Exception_SystemException = 588055297,
		DbContext_MongoDB_Query_PagePartition_Exception_SystemException = 588120833,
		DbContext_MongoDB_GroupByFieId_Exception_SystemException = 588186369,
		DbContext_MongoDB_Query_CountExpression_Exception_SystemException = 588251905,
		DbContext_MongoDB_Db_Exception_SystemException = 588317441,
		DbContext_MongoDB_Insert_SingleAsync_Exception_SystemException = 588382977,
		DbContext_MongoDB_Insert_ManyAsync_Exception_SystemException = 588448513,
		DbContext_MongoDB_Delete_SingleAsync_Exception_SystemException = 588514049,
		DbContext_MongoDB_Delete_ManyAsync_Exception_SystemException = 588579585,
		DbContext_MongoDB_Delete_ExpressionAsync_Exception_SystemException = 588645121,
		DbContext_MongoDB_SetEntity_SingleAsync_Exception_SystemException = 588710657,
		DbContext_MongoDB_SetEntity_ExpressionAsync_Exception_SystemException = 588776193,
		DbContext_MongoDB_SetEntity_ManyAsync_Exception_SystemException = 588841729,
		DbContext_MongoDB_Query_SingleExpressionAsync_Exception_SystemException = 588907265,
		DbContext_MongoDB_Query_ExpressionAsync_Exception_SystemException = 588972801,
		LoggerAsync_ListenSaveAsync_Exception_SystemException = 604046081,
		ExtensionServicesMethod_DynamicCalc_Exception_SystemException = 620823297,
		ExtensionServicesMethod_VarAnalyze_Exception_SystemException = 620888833,
		ExtensionServicesMethod_ExpressionCompose_Exception_SystemException = 620954369,
		HttpHelper_GetRequestT_Exception_SystemException = 637600513,
		HttpHelper_PostRequestT_Exception_ReadDataException = 637666049,
		HttpHelper_PostRequestT_Exception_SystemException = 637666050,
		HttpHelper_PostRequest_Exception_SystemException = 637731586,
		IniFileHelper_GetFileData_Exception_SystemException = 654377729,
		IniFileHelper_SaveFileData_Exception_SystemException = 654443265,
		CustomizedMethod_WriteBarcode_UDS_Condition_BarcodeNotFound = 671154433,
		LoadTheme_Exception = 1611662081,
		LoadAppsettings_Exception = 1611662082,
		UnicodeChanged_Exception = 1611662083,
		UnicodeResources_Exception = 1611662084,
		HttpActionLoad_Exception = 1611662085,
		HttpAction_Failed_Exception = 1611662086,
		GetRequestT_Exception = 1611662087,
		GetRequest_Exception = 1611662088,
		PostRequestT_Exception = 1611662089,
		PostRequest_Exception = 1611662090,
		TcpConnect_Exception = 1611662091,
		TcpHeartBit_Exception = 1611662092,
		TcpReConnect_Exception = 1611662093,
		TcpMessageSend_Exception = 1611662094,
		ListViewGroup_Exception = 1611662095,
		ReadFile_Exception = 1611662096,
		WriteFile_Exception = 1611662097,
		ShowDialogInput_DialogInputTypeNotFound = 1611661569,
		HMP4030CircuitTypeView_ISO_SetSwitchs_Exception = 1611662098,
		HMP4030CircuitTypeView_KL3031_SetSwitchs_Exception = 1611662099,
		HMP4030CircuitTypeView_KL3031_ConvertData_Exception = 1611662100,
		HMP4030CircuitTypeView_Multimeter_SetSwitchs_Exception = 1611662101,
		HMP4030CircuitTypeView_Multimeter_ConvertData_Exception = 1611662102,
		HMP4030CircuitTypeView_PowerBox_SetSwitchs_Exception = 1611662103,
		HMP4030CircuitTypeView_PowerBox_ConvertData_Exception = 1611662104,
		OneEngineProtocolRxView_Export_Exception = 1611662105,
		OneEngineProtocolTxView_Export_Exception = 1611662106,
		OneEngineProtocolView_ImportProtocolRx_Exception = 1611662107,
		OneEngineProtocolView_SynchronizedRx_Exception = 1611662108,
		OneEngineProtocolView_ClearRx_Exception = 1611662109,
		OneEngineProtocolView_ConditionAdd_Exception = 1611662110,
		OneEngineProtocolView_ConditionEdit_Exception = 1611662111,
		OneEngineProtocolView_ConditionEditConfirm_Exception = 1611662112,
		OneEngineProtocolView_ConditionDel_Exception = 1611662113,
		OneEngineProtocolView_ActionAdd_Exception = 1611662114,
		OneEngineProtocolView_ActionDel_Exception = 1611662115,
		OneEngineProtocolView_ExecuteConditionAdd_Exception = 1611662116,
		OneEngineProtocolView_ExecuteConditionEdit_Exception = 1611662117,
		OneEngineProtocolView_ExecuteConditionDel_Exception = 1611662118,
		OneEngineProtocolView_ExecuteConditionEditConfirm_Exception = 1611662119,
		OneEngineProtocolView_PreviewMouseWheel_Exception = 1611662120,
		OneEngineProtocolView_Export_Exception = 1611662121,
		DashBoardMainView_ChangedTheme_Exception = 1611662122,
		DashBoardMainView_TemperatureAndHumidityRefresh_Exception = 1611662123,
		DashBoardMainView_DataConvert_Exception = 1611662124,
		DashBoardMainView_NotificationToDisk_Exception = 1611662125,
		DashBoardMainView_DevConnect_Exception = 1611662126,
		DashBoardMainView_DevDisconnect_Exception = 1611662127,
		DashBoardMainView_StatisticsOnTheNumberOfPersonnelTests_Exception = 1611662128,
		DashBoardMainView_StatisticsOnTheProportionOfSuccessAndFailure_Exception = 1611662129,
		DashBoardMainView_TemperatureAndHumidity_Exception = 1611662130,
		EolDataReportView_Export_Exception = 1611662131,
		EolDataReportView_ExportOneEngine_Exception = 1611662132,
		InstructionView_InstructionDebug_Exception = 1611662133,
		InstructionView_Export_Exception = 1611662134,
		PLC_HmiMainView_MouseWheel_Exception = 1611662135,
		PLC_HmiMainView_ConvertData_Exception = 1611662136,
		BatteryTestSchemeView_PreviewMouseWheel_Exception = 1611662137,
		BatteryTestSchemeView_AddSchemeCategory_Exception = 1611662138,
		BatteryTestSchemeView_Export_Exception = 1611662139,
		DataUploadView_PostData_Exception = 1611662141,
		InstructionDetailsView_PreviewMouseWheel_Exception = 1611662142,
		GuidingProcessView_Export_Exception = 1611662143,
		GuidingProcessView_SignalInstruction_Del_Exception = 1611662144,
		GuidingProcessView_SignalList_Del_Exception = 1611662145,
		GuidingProcessView_ConditionsForExecution_Del_Exception = 1611662146,
		GuidingProcessView_ExecuteInstruction_Del_Exception = 1611662147,
		DeviceConfigView_PreviewMouseWheel_Exception = 1611662148,
		FileManagementDBCView_GetDBCs_Exception = 1611662149,
		SystemConfigView_ServiceReset_Exception = 1611662150,
		SystemConfigView_ServiceStart_Exception = 1611662151,
		SystemConfigView_ServiceStop_Exception = 1611662152,
		SystemConfigView_GetTemperatureInstruction_Exception = 1611662153,
		BatteryTestView_TestComplete_Exception = 1611662154,
		BatteryTestView_DisplayDataConvert_Exception = 1611662155,
		LoginView_Init_Exception = 1611662156,
		WebSocketClient_Connect_Exception = 1611662157,
		WebSocketClient_Listener_Exception = 1611662158,
		SystemConfigView_LanguageChanged_UnicodeIsNull = 1611662159,
		UnobservedTaskException = 1611662160,
		UnhandledException = 1611662161,
		DispatcherUnhandledException = 1611662162,
		VerifySoftwareValidityException = 1611662163,
		CheckServiceStartException = 1611662164,
		SXChargeComm_CommnuicationCreate_Commnuication_ChargeServiceConnectErr = 687931905,
		SXChargeComm_CommnuicationCreate_Exception_SystemException = 687932161,
		SXChargeComm_CommnuicationClose_Exception_SystemException = 687997697,
		SXChargeComm_CommnuicationOpen_Exception_SystemException = 688063233,
		SXChargeComm_Send_Commnuication_CommnuicationOpenFailed = 688128513,
		SXChargeComm_Send_Condition_ChargeMethodNotFound = 688128257,
		SXChargeComm_StartProcess_Condition_ChargeSchemeNotFound = 688193793,
		SXChargeComm_StartProcess_Condition_ChargeSchemeHasError = 688193794,
		SXChargeComm_StartProcess_Exception_SystemException = 688194305,
		SXChargeTcpClient_Connect_Condition_ConnectHasError = 688259329,
		SXChargeTcpClient_Connect_Exception_SystemException = 688259841,
		SXChargeTcpClient_DisConnect_Condition_ConnectHasError = 688324865,
		SXChargeTcpClient_DisConnect_Exception_SystemException = 688325377,
		SXChargeTcpClient_SendMessage_Condition_CommandSendError = 688390401,
		SXChargeTcpClient_SendMessage_Exception_SystemException = 688390913,
		SXChargeTcpClient_StatusMonitor_Exception_SystemException = 688456449,
		SXChargeTcpClient_StatusUnmonitor_Exception_SystemException = 688521985,
		SxChargeService_RegisterChargeChannel_Condition_ChannelMappingNotFound = 704708865,
		SxChargeService_RegisterChargeChannel_Commnuication_DeviceNotFound = 704709121,
		DeviceWorkService_InitDevices_Exception_SystemErr = 721486593,
		DeviceWorkService_DeviceExist_Commnuication_DeviceNotFound = 721551873,
		DeviceWorkService_OpenCan_Commnuication_DeviceNotFound = 721617409,
		DeviceWorkService_OpenCan_Commnuication_OpenCanFailed = 721617410
	}
	public enum ErrCodeType
	{
		None = 0,
		Condition = 1,
		Commnuication = 2,
		Exception = 3,
		EmergencyStop = 15,
		ManualStop = 14,
		NotFound = 4
	}
	public static class ErrCodeExtension
	{
		public static string OutputErrCode(this ErrCode code)
		{
			int num = (int)code;
			return "0x" + num.ToString("X8");
		}

		public static ErrCodeType GetErrType(this ErrCode code)
		{
			int num = (int)code;
			return ("0x" + num.ToString("X8")).Substring(7, 1) switch
			{
				"0" => ErrCodeType.None, 
				"1" => ErrCodeType.Condition, 
				"2" => ErrCodeType.Commnuication, 
				"3" => ErrCodeType.Exception, 
				"F" => ErrCodeType.EmergencyStop, 
				"E" => ErrCodeType.ManualStop, 
				_ => ErrCodeType.NotFound, 
			};
		}
	}
	public class ErrInfo<T> : INotifyPropertyChanged
	{
		public bool HasErr
		{
			[CompilerGenerated]
			get
			{
				return <HasErr>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<HasErr>k__BackingField != value)
				{
					<HasErr>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasErr);
				}
			}
		}

		public ErrCode ErrCode
		{
			[CompilerGenerated]
			get
			{
				return <ErrCode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ErrCode>k__BackingField != value)
				{
					<ErrCode>k__BackingField = value;
					OnErrCodeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ErrCode);
				}
			}
		} = ErrCode.None;


		public T Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Value>k__BackingField, value))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		public string Msg
		{
			[CompilerGenerated]
			get
			{
				return <Msg>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Msg>k__BackingField, value, StringComparison.Ordinal))
				{
					<Msg>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Msg);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnErrCodeChanged()
		{
			HasErr = ErrCode != ErrCode.Success && ErrCode != ErrCode.None;
		}

		public static ErrInfo<T> SetSuccess(T data, string msg = "Successfully")
		{
			return new ErrInfo<T>
			{
				Value = data,
				Msg = msg
			};
		}

		public static ErrInfo<T> SetErr(ErrCode errCode, T data, string msg = "")
		{
			DataTools.SaveDebugModeToDisk(errCode, msg);
			return new ErrInfo<T>
			{
				ErrCode = errCode,
				Value = data,
				Msg = msg
			};
		}

		public static ErrInfo<T> SetErr(ErrCode errCode, string msg = "")
		{
			DataTools.SaveDebugModeToDisk(errCode, msg);
			return new ErrInfo<T>
			{
				ErrCode = errCode,
				Msg = msg
			};
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	[Description("JWT配置")]
	public class JwtConfig
	{
		[Description("密钥")]
		[JsonProperty("secret")]
		public string Secret { get; set; }

		[Description("发行人")]
		[JsonProperty("issuer")]
		public string Issuer { get; set; }

		[Description("观众")]
		[JsonProperty("audience")]
		public string Audience { get; set; }

		[Description("过期时间")]
		[JsonProperty("accessexpiration")]
		public int AccessExpiration { get; set; }

		[Description("刷新过期时间")]
		[JsonProperty("refreshexpiration")]
		public int RefreshExpiration { get; set; }
	}
	public class ChannelQuery
	{
		public string StationName { get; set; }

		public int ChannelIndex { get; set; }
	}
	public class QueryPage
	{
		[JsonProperty("pageNo")]
		public int PageNo { get; set; } = 1;


		[JsonProperty("pageSize")]
		public int PageSize { get; set; } = 20;

	}
	public class SystemRegisterInfo
	{
		public string Assembliy { get; set; }

		public string FullName { get; set; }

		public string Name { get; set; }

		public string Description { get; set; }

		public LifeCycle LifeCycle { get; set; }
	}
	public class Result
	{
		[JsonProperty("code")]
		public int Code { get; set; } = 0;


		[JsonProperty("isSuccess")]
		public bool IsSuccess
		{
			get
			{
				if (Code >= 0)
				{
					return true;
				}
				return false;
			}
		}

		[JsonProperty("hasData")]
		public bool HasData
		{
			get
			{
				if (Data == null)
				{
					return false;
				}
				return true;
			}
		}

		[JsonProperty("msg")]
		public string Msg { get; set; }

		[JsonProperty("data")]
		public object Data { get; set; }

		[JsonProperty("statusCode")]
		public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;


		[JsonProperty("errCode")]
		public ErrCode ErrCode { get; set; } = ErrCode.Success;


		public static Result SetErr(ErrCode errCode, string msg = "", object data = null, int code = -1)
		{
			DataTools.SaveDebugModeToDisk(errCode, msg);
			return new Result
			{
				Code = code,
				Msg = msg,
				Data = data,
				ErrCode = errCode
			};
		}

		public static Result SetInternalServerError(string msg = "", object data = null, int code = -1, HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
		{
			return new Result
			{
				Code = code,
				Msg = msg,
				Data = data,
				StatusCode = statusCode
			};
		}

		public static Result SetSuccess(object data = null, ErrCode errCode = ErrCode.Success, string msg = "Successfully")
		{
			return new Result
			{
				Msg = msg,
				Data = data,
				ErrCode = errCode
			};
		}

		public static Result SetSuccess(int code, object data = null, ErrCode errCode = ErrCode.Success, string msg = "Successfully")
		{
			return new Result
			{
				Code = code,
				Msg = msg,
				Data = data
			};
		}
	}
	public class ReData
	{
		[JsonProperty("statusCode")]
		public HttpStatusCode StatusCode { get; set; }

		[JsonProperty("code")]
		public int Code { get; set; }

		[JsonProperty("msg")]
		public string Msg { get; set; }

		[JsonProperty("data")]
		public object Data { get; set; }
	}
	public class ApiResult<T>
	{
		[JsonProperty("statusCode")]
		public HttpStatusCode StatusCode { get; set; }

		[JsonProperty("code")]
		public int Code { get; set; }

		[JsonProperty("msg")]
		public string Msg { get; set; }

		[JsonProperty("data")]
		public T Data { get; set; }
	}
	public class Login : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UserId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Password>k__BackingField;

		[JsonProperty("userid")]
		[Required]
		public string UserId
		{
			[CompilerGenerated]
			get
			{
				return <UserId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UserId>k__BackingField, value, StringComparison.Ordinal))
				{
					<UserId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UserId);
				}
			}
		}

		[JsonProperty("password")]
		[Required]
		public string Password
		{
			[CompilerGenerated]
			get
			{
				return <Password>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Password>k__BackingField, value, StringComparison.Ordinal))
				{
					<Password>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Password);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class OnlineUser : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ConnectionId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UserName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UserId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Avatar>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<Role> <Roles>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <FirstName>k__BackingField;

		[JsonProperty("connectionId")]
		public string ConnectionId
		{
			[CompilerGenerated]
			get
			{
				return <ConnectionId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ConnectionId>k__BackingField, value, StringComparison.Ordinal))
				{
					<ConnectionId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ConnectionId);
				}
			}
		}

		[JsonProperty("username")]
		public string UserName
		{
			[CompilerGenerated]
			get
			{
				return <UserName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UserName>k__BackingField, value, StringComparison.Ordinal))
				{
					<UserName>k__BackingField = value;
					OnUserNameChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UserName);
				}
			}
		}

		[JsonProperty("userId")]
		public string UserId
		{
			[CompilerGenerated]
			get
			{
				return <UserId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UserId>k__BackingField, value, StringComparison.Ordinal))
				{
					<UserId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UserId);
				}
			}
		}

		[JsonProperty("avatar")]
		public string Avatar
		{
			[CompilerGenerated]
			get
			{
				return <Avatar>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Avatar>k__BackingField, value, StringComparison.Ordinal))
				{
					<Avatar>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Avatar);
				}
			}
		}

		[JsonProperty("roles")]
		public List<Role> Roles
		{
			[CompilerGenerated]
			get
			{
				return <Roles>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Roles>k__BackingField, value))
				{
					<Roles>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Roles);
				}
			}
		}

		public string FirstName
		{
			[CompilerGenerated]
			get
			{
				return <FirstName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<FirstName>k__BackingField, value, StringComparison.Ordinal))
				{
					<FirstName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FirstName);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnUserNameChanged()
		{
			if (!string.IsNullOrWhiteSpace(UserName))
			{
				FirstName = UserName[0].ToString();
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SocketMessage
	{
		public int BindChannel { get; set; }

		public string MappingId { get; set; }

		public MessageType MessageType { get; set; }

		public string ClientId { get; set; }

		public string Msg { get; set; }
	}
	public class WebSocketClient
	{
		public string Id { get; set; }

		public WebSocket WebSocket { get; set; }
	}
	public static class WebSocketClientCollection
	{
		private static Dictionary<string, WebSocketClient> clients = new Dictionary<string, WebSocketClient>();

		private static object locker = new object();

		public static void Add(string key, WebSocketClient client)
		{
			lock (locker)
			{
				if (!clients.TryAdd(key, client))
				{
					clients[key] = client;
				}
			}
		}

		public static WebSocketClient Client(string key)
		{
			lock (locker)
			{
				if (clients.TryGetValue(key, out var value))
				{
					return value;
				}
				return null;
			}
		}

		public static async void MessageSend(this WebSocketClient client, SocketMessage message)
		{
			lock (locker)
			{
				if (client == null)
				{
					return;
				}
				if (string.IsNullOrWhiteSpace(message.ClientId))
				{
					client.WebSocket.SendAsync(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(message)), WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None).Wait();
				}
				else if (client.Id == message.ClientId)
				{
					client.WebSocket.SendAsync(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(message)), WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None).Wait();
				}
			}
		}
	}
}
namespace Entity.Models.WorkStation
{
	public class OcvTransferData : INotifyPropertyChanged
	{
		private Dictionary<string, string> Qa = new Dictionary<string, string>
		{
			{ "0", "Normal" },
			{ "1", "Overload of the auxiliary input" },
			{ "2", "Temperature below –50°" }
		};

		private Dictionary<string, string> OD = new Dictionary<string, string>
		{
			{ "0", "Normal" },
			{ "1", "Fault at Force connection or wrong polarity" },
			{ "2", "Fault at Sense connection" },
			{ "3", "Overdrive" }
		};

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <OverloadVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Auxiliary>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <OverloadAuxiliary>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <VoltageComparatorEnable>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <VoltageComparatorMonitor>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <OverDriven>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BatteryRange>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MeasurementSequence>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Re>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Im>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Be>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Ph>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <BasicValue>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <ImpedanceValue>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SamplingFrequency>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <RequestDate>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <ResponseDate>k__BackingField;

		private string OriData = string.Empty;

		public string DeviceType
		{
			[CompilerGenerated]
			get
			{
				return <DeviceType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DeviceType>k__BackingField, value, StringComparison.Ordinal))
				{
					<DeviceType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceType);
				}
			}
		}

		public string Voltage
		{
			[CompilerGenerated]
			get
			{
				return <Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Voltage>k__BackingField, value, StringComparison.Ordinal))
				{
					<Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Voltage);
				}
			}
		}

		public string OverloadVoltage
		{
			[CompilerGenerated]
			get
			{
				return <OverloadVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<OverloadVoltage>k__BackingField, value, StringComparison.Ordinal))
				{
					<OverloadVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OverloadVoltage);
				}
			}
		}

		public string Auxiliary
		{
			[CompilerGenerated]
			get
			{
				return <Auxiliary>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Auxiliary>k__BackingField, value, StringComparison.Ordinal))
				{
					<Auxiliary>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Auxiliary);
				}
			}
		}

		public string OverloadAuxiliary
		{
			[CompilerGenerated]
			get
			{
				return <OverloadAuxiliary>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<OverloadAuxiliary>k__BackingField, value, StringComparison.Ordinal))
				{
					<OverloadAuxiliary>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OverloadAuxiliary);
				}
			}
		}

		public string VoltageComparatorEnable
		{
			[CompilerGenerated]
			get
			{
				return <VoltageComparatorEnable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<VoltageComparatorEnable>k__BackingField, value, StringComparison.Ordinal))
				{
					<VoltageComparatorEnable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VoltageComparatorEnable);
				}
			}
		}

		public string VoltageComparatorMonitor
		{
			[CompilerGenerated]
			get
			{
				return <VoltageComparatorMonitor>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<VoltageComparatorMonitor>k__BackingField, value, StringComparison.Ordinal))
				{
					<VoltageComparatorMonitor>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VoltageComparatorMonitor);
				}
			}
		}

		public string OverDriven
		{
			[CompilerGenerated]
			get
			{
				return <OverDriven>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<OverDriven>k__BackingField, value, StringComparison.Ordinal))
				{
					<OverDriven>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OverDriven);
				}
			}
		}

		public string BatteryRange
		{
			[CompilerGenerated]
			get
			{
				return <BatteryRange>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BatteryRange>k__BackingField, value, StringComparison.Ordinal))
				{
					<BatteryRange>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryRange);
				}
			}
		}

		public string MeasurementSequence
		{
			[CompilerGenerated]
			get
			{
				return <MeasurementSequence>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MeasurementSequence>k__BackingField, value, StringComparison.Ordinal))
				{
					<MeasurementSequence>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MeasurementSequence);
				}
			}
		}

		public double Re
		{
			[CompilerGenerated]
			get
			{
				return <Re>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Re>k__BackingField == value))
				{
					<Re>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Re);
				}
			}
		}

		public double Im
		{
			[CompilerGenerated]
			get
			{
				return <Im>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Im>k__BackingField == value))
				{
					<Im>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Im);
				}
			}
		}

		public double Be
		{
			[CompilerGenerated]
			get
			{
				return <Be>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Be>k__BackingField == value))
				{
					<Be>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Be);
				}
			}
		}

		public double Ph
		{
			[CompilerGenerated]
			get
			{
				return <Ph>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Ph>k__BackingField == value))
				{
					<Ph>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Ph);
				}
			}
		}

		public bool BasicValue
		{
			[CompilerGenerated]
			get
			{
				return <BasicValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BasicValue>k__BackingField != value)
				{
					<BasicValue>k__BackingField = value;
					CheckDataIntegrity();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BasicValue);
				}
			}
		}

		public bool ImpedanceValue
		{
			[CompilerGenerated]
			get
			{
				return <ImpedanceValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ImpedanceValue>k__BackingField != value)
				{
					<ImpedanceValue>k__BackingField = value;
					CheckDataIntegrity();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ImpedanceValue);
				}
			}
		}

		public string SamplingFrequency
		{
			[CompilerGenerated]
			get
			{
				return <SamplingFrequency>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SamplingFrequency>k__BackingField, value, StringComparison.Ordinal))
				{
					<SamplingFrequency>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SamplingFrequency);
				}
			}
		}

		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
		public DateTime RequestDate
		{
			[CompilerGenerated]
			get
			{
				return <RequestDate>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<RequestDate>k__BackingField, value))
				{
					<RequestDate>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RequestDate);
				}
			}
		}

		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
		public DateTime ResponseDate
		{
			[CompilerGenerated]
			get
			{
				return <ResponseDate>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<ResponseDate>k__BackingField, value))
				{
					<ResponseDate>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ResponseDate);
				}
			}
		}

		public event EventHandler<string> DataTransfer;

		public event EventHandler<string> ConvertDataErr;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public void DataConvert(string data)
		{
			try
			{
				if (!data.StartsWith("@$ D0") && !data.StartsWith("@0"))
				{
					return;
				}
				string[] array = data.Split(',');
				if (array.Length < 4)
				{
					return;
				}
				if (array[0].StartsWith("@$"))
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>
					{
						{ "0", "Normal" },
						{ "1", "Overload of the auxiliary input" },
						{ "2", "Temperature below –50°" }
					};
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>
					{
						{ "0", "Normal" },
						{ "1", "Fault at Force connection or wrong polarity" },
						{ "2", "Fault at Sense connection" },
						{ "3", "Overdrive" }
					};
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>
					{
						{ "0", "0-5V" },
						{ "1", "1-60V" }
					};
					DeviceType = array[1];
					string[] array2 = array[2].Split(':');
					Voltage = ((array2 != null) ? array2[1].Trim() : null);
					string[] array3 = array[3].Split(':');
					OverloadVoltage = ((array3 != null) ? array3[1].Trim() : null);
					string[] array4 = array[4].Split(':');
					Auxiliary = ((array4 != null) ? array4[1].Trim() : null);
					string[] array5 = array[5].Split(':');
					OverloadAuxiliary = dictionary[(array5 != null) ? array5[1].Trim() : null];
					string[] array6 = array[6].Split(':');
					OverDriven = dictionary2[(array6 != null) ? array6[1].Trim() : null];
					string[] array7 = array[7].Split(':');
					BatteryRange = dictionary3[(array7 != null) ? array7[1].Trim() : null];
					string[] array8 = array[9].Split(':');
					MeasurementSequence = ((((array8 != null) ? array8[1].Trim() : null) == "0") ? "continously" : "single");
					OriData = OriData + data + "\r\n";
					BasicValue = true;
				}
				if (!array[0].StartsWith("@0 Re"))
				{
					return;
				}
				string[] array9 = array[0].Split(":");
				if (double.TryParse((array9 != null) ? array9[1].Trim() : null, out var result))
				{
					string[] array10 = array[1].Split(":");
					if (double.TryParse((array10 != null) ? array10[1].Trim() : null, out var result2))
					{
						string[] array11 = array[2].Split(":");
						if (double.TryParse((array11 != null) ? array11[1].Trim() : null, out var result3))
						{
							string[] array12 = array[3].Split(":");
							if (double.TryParse((array12 != null) ? array12[1].Trim() : null, out var result4))
							{
								Re = result;
								Im = result2;
								Be = result3;
								Ph = result4;
								OriData = OriData + data + "\r\n";
								ImpedanceValue = true;
								return;
							}
						}
					}
				}
				this.ConvertDataErr?.Invoke(this, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: 阻抗数据转换错误，原始数据: " + data);
			}
			catch (Exception ex)
			{
				this.ConvertDataErr?.Invoke(this, $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: 数据转换异常: 原始数据: {data}\r\n{ex.Message}");
			}
		}

		private void CheckDataIntegrity()
		{
			if (BasicValue && ImpedanceValue)
			{
				ResponseDate = DateTime.Now;
				this.DataTransfer?.Invoke(this, OriData.TrimEnd(Environment.NewLine.ToCharArray()));
				OriData = string.Empty;
				bool basicValue = (ImpedanceValue = false);
				BasicValue = basicValue;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.Models.ToolClass
{
	public class BidirectionalDictionary<TKey, TValue>
	{
		private readonly Dictionary<TKey, TValue> _keyToValue = new Dictionary<TKey, TValue>();

		private readonly Dictionary<TValue, TKey> _valueToKey = new Dictionary<TValue, TKey>();

		public IEnumerable<TValue> Values => _keyToValue.Values;

		public IEnumerable<TKey> Keys => _keyToValue.Keys;

		public TValue this[TKey key]
		{
			get
			{
				if (_keyToValue.TryGetValue(key, out var value))
				{
					return value;
				}
				throw new KeyNotFoundException($"Key '{key}' not found.");
			}
		}

		public TKey this[TValue value]
		{
			get
			{
				if (_valueToKey.TryGetValue(value, out var value2))
				{
					return value2;
				}
				throw new KeyNotFoundException($"Value '{value}' not found.");
			}
		}

		public bool TryAdd(TKey key, TValue value)
		{
			if (_keyToValue.ContainsKey(key) || _valueToKey.ContainsKey(value))
			{
				return false;
			}
			Add(key, value);
			return true;
		}

		public void Add(TKey key, TValue value)
		{
			if (_keyToValue.ContainsKey(key))
			{
				throw new ArgumentException($"Key '{key}' already exists.");
			}
			if (_valueToKey.ContainsKey(value))
			{
				throw new ArgumentException($"Value '{value}' already exists.");
			}
			_keyToValue.Add(key, value);
			_valueToKey.Add(value, key);
		}

		public bool RemoveByKey(TKey key)
		{
			if (_keyToValue.TryGetValue(key, out var value))
			{
				_keyToValue.Remove(key);
				_valueToKey.Remove(value);
				return true;
			}
			return false;
		}

		public bool RemoveByValue(TValue value)
		{
			if (_valueToKey.TryGetValue(value, out var value2))
			{
				_valueToKey.Remove(value);
				_keyToValue.Remove(value2);
				return true;
			}
			return false;
		}

		public bool ContainsKey(TKey key)
		{
			return _keyToValue.ContainsKey(key);
		}

		public bool ContainsValue(TValue value)
		{
			return _valueToKey.ContainsKey(value);
		}

		public void Clear()
		{
			_keyToValue.Clear();
			_valueToKey.Clear();
		}

		public bool TryGetKey(TValue value, out TKey key)
		{
			return _valueToKey.TryGetValue(value, out key);
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			return _keyToValue.TryGetValue(key, out value);
		}
	}
	public class ObservableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, INotifyPropertyChanged, INotifyCollectionChanged
	{
		public new TValue this[TKey key]
		{
			get
			{
				return base[key];
			}
			set
			{
				base[key] = value;
				OnPropertyChanged($"Item[{key}]");
				this.CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, value, key));
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public event NotifyCollectionChangedEventHandler? CollectionChanged;

		protected virtual void OnPropertyChanged(string propertyName)
		{
			this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
	public class ThreadSafeList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IDisposable where T : new()
	{
		private readonly List<T> _list = new List<T>();

		private object _lock = new object();

		private bool _disposed = false;

		public T this[int index]
		{
			get
			{
				lock (_lock)
				{
					try
					{
						return _list[index];
					}
					finally
					{
					}
				}
			}
			set
			{
				lock (_lock)
				{
					try
					{
						_list[index] = value;
					}
					finally
					{
					}
				}
			}
		}

		public int Count
		{
			get
			{
				lock (_lock)
				{
					try
					{
						return _list.Count;
					}
					finally
					{
					}
				}
			}
		}

		public bool IsReadOnly { get; set; }

		public ThreadSafeList()
		{
		}

		public ThreadSafeList(List<T> list)
		{
			_list = list;
		}

		public void Add(T item)
		{
			lock (_lock)
			{
				try
				{
					_list.Add(item);
				}
				finally
				{
				}
			}
		}

		public bool Remove(T item)
		{
			lock (_lock)
			{
				try
				{
					return _list.Remove(item);
				}
				finally
				{
				}
			}
		}

		public void RemoveAt(int index)
		{
			lock (_lock)
			{
				try
				{
					_list.RemoveAt(index);
				}
				finally
				{
				}
			}
		}

		public List<T> ToList()
		{
			lock (_lock)
			{
				try
				{
					return new List<T>(_list);
				}
				finally
				{
				}
			}
		}

		public void Clear()
		{
			lock (_lock)
			{
				try
				{
					_list.Clear();
				}
				finally
				{
				}
			}
		}

		public bool Contains(T item)
		{
			lock (_lock)
			{
				try
				{
					return _list.Contains(item);
				}
				finally
				{
				}
			}
		}

		public T FirstOrDefault()
		{
			lock (_lock)
			{
				try
				{
					return _list.FirstOrDefault();
				}
				finally
				{
				}
			}
		}

		public T FirstOrDefault(Func<T, bool> predicate)
		{
			lock (_lock)
			{
				try
				{
					return _list.FirstOrDefault(predicate);
				}
				finally
				{
				}
			}
		}

		public T Last()
		{
			lock (_lock)
			{
				try
				{
					return _list.Last();
				}
				finally
				{
				}
			}
		}

		public T Last(Func<T, bool> predicate)
		{
			lock (_lock)
			{
				try
				{
					return _list.Last(predicate);
				}
				finally
				{
				}
			}
		}

		public IEnumerable<TResult> Select<TResult>(Func<T, TResult> selector)
		{
			lock (_lock)
			{
				try
				{
					return _list.Select(selector);
				}
				finally
				{
				}
			}
		}

		public bool Any(Func<T, bool> predicate)
		{
			lock (_lock)
			{
				try
				{
					return _list.Any(predicate);
				}
				finally
				{
				}
			}
		}

		public (bool, ThreadSafeList<T>) Exist(Func<T, bool> predicate)
		{
			lock (_lock)
			{
				try
				{
					if (_list.Any(predicate))
					{
						return (true, this);
					}
					return (false, this);
				}
				finally
				{
				}
			}
		}

		public void AddRange(IEnumerable<T> values)
		{
			lock (_lock)
			{
				_list.AddRange(values);
			}
		}

		public void RemoveRange(int index, int count)
		{
			lock (_lock)
			{
				_list.RemoveRange(index, count);
			}
		}

		public T GetOrAdd(Func<T, bool> predicate, T item)
		{
			lock (_lock)
			{
				try
				{
					int num = _list.FindIndex(predicate.Invoke);
					if (num >= 0)
					{
						return _list[num];
					}
					_list.Add(item);
					return item;
				}
				catch (Exception)
				{
					return default(T);
				}
			}
		}

		public T AddOrUpdate(Func<T, bool> predicate, T item)
		{
			lock (_lock)
			{
				try
				{
					int num = _list.FindIndex(predicate.Invoke);
					if (num >= 0)
					{
						_list[num] = item;
					}
					else
					{
						_list.Add(item);
					}
					return item;
				}
				catch (SEHException)
				{
					return default(T);
				}
				catch (Exception)
				{
					return default(T);
				}
				finally
				{
				}
			}
		}

		public void RemoveAll(Predicate<T> predicate)
		{
			lock (_lock)
			{
				try
				{
					_list.RemoveAll(predicate);
				}
				finally
				{
				}
			}
		}

		public IEnumerator<T> GetEnumerator()
		{
			lock (_lock)
			{
				try
				{
					return new List<T>(_list).GetEnumerator();
				}
				finally
				{
				}
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public int IndexOf(T item)
		{
			lock (_lock)
			{
				try
				{
					return _list.IndexOf(item);
				}
				finally
				{
				}
			}
		}

		public void Insert(int index, T item)
		{
			lock (_lock)
			{
				try
				{
					_list.Insert(index, item);
				}
				finally
				{
				}
			}
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			lock (_lock)
			{
				try
				{
					_list.CopyTo(array, arrayIndex);
				}
				finally
				{
				}
			}
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				_disposed = true;
			}
		}
	}
}
namespace Entity.Models.TempModels
{
	public class SelectCategoryModel : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsChecked>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Category>k__BackingField;

		public bool IsChecked
		{
			[CompilerGenerated]
			get
			{
				return <IsChecked>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsChecked>k__BackingField != value)
				{
					<IsChecked>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsChecked);
				}
			}
		}

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return <Category>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Category>k__BackingField, value, StringComparison.Ordinal))
				{
					<Category>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Category);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class VariableDetail
	{
		public string Name { get; set; }

		public string Value { get; set; }

		public string Unit { get; set; }
	}
}
namespace Entity.Models.RequestModels
{
	public class ExportCanRequest
	{
		public string FK { get; set; }

		public string Path { get; set; }
	}
	public class ProbeRequest
	{
		public string ProbeName { get; set; }

		public int BindChannel { get; set; }
	}
	public class SimpleModel : IEquatable<SimpleModel>, INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Key>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value>k__BackingField;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return <Key>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Key>k__BackingField, value, StringComparison.Ordinal))
				{
					<Key>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Key);
				}
			}
		}

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public bool Equals([AllowNull] SimpleModel other)
		{
			return other?.Key == Key && other?.Value == Value;
		}

		public override int GetHashCode()
		{
			return Key.GetHashCode();
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.Models.QueryCondition
{
	public class DataQuery<T> : INotifyPropertyChanged
	{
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
		} = string.Empty;


		public DateTime? StartTime
		{
			[CompilerGenerated]
			get
			{
				return <StartTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StartTime>k__BackingField, value))
				{
					<StartTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTime);
				}
			}
		}

		public DateTime? EndTime
		{
			[CompilerGenerated]
			get
			{
				return <EndTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<EndTime>k__BackingField, value))
				{
					<EndTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
				}
			}
		}

		public string TestResult
		{
			[CompilerGenerated]
			get
			{
				return <TestResult>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TestResult>k__BackingField, value, StringComparison.Ordinal))
				{
					<TestResult>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestResult);
				}
			}
		} = string.Empty;


		public string Tester
		{
			[CompilerGenerated]
			get
			{
				return <Tester>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Tester>k__BackingField, value, StringComparison.Ordinal))
				{
					<Tester>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Tester);
				}
			}
		} = string.Empty;


		public int TimeSortMode
		{
			[CompilerGenerated]
			get
			{
				return <TimeSortMode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<TimeSortMode>k__BackingField != value)
				{
					<TimeSortMode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TimeSortMode);
				}
			}
		}

		public List<string> TestResultSource
		{
			[CompilerGenerated]
			get
			{
				return <TestResultSource>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TestResultSource>k__BackingField, value))
				{
					<TestResultSource>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestResultSource);
				}
			}
		}

		public List<string> TesterSource
		{
			[CompilerGenerated]
			get
			{
				return <TesterSource>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TesterSource>k__BackingField, value))
				{
					<TesterSource>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TesterSource);
				}
			}
		}

		public PageInfo PageInfo
		{
			[CompilerGenerated]
			get
			{
				return <PageInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<PageInfo>k__BackingField, value))
				{
					<PageInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageInfo);
				}
			}
		} = new PageInfo();


		[JsonProperty("data")]
		public ObservableCollection<T> Data
		{
			[CompilerGenerated]
			get
			{
				return <Data>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Data>k__BackingField, value))
				{
					<Data>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Data);
				}
			}
		} = new ObservableCollection<T>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class DataQueryCondition<T> : INotifyPropertyChanged where T : BaseEntity
	{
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
		} = string.Empty;


		public DateTime? StartTime
		{
			[CompilerGenerated]
			get
			{
				return <StartTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StartTime>k__BackingField, value))
				{
					<StartTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTime);
				}
			}
		}

		public DateTime? EndTime
		{
			[CompilerGenerated]
			get
			{
				return <EndTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<EndTime>k__BackingField, value))
				{
					<EndTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
				}
			}
		}

		public string TestResult
		{
			[CompilerGenerated]
			get
			{
				return <TestResult>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TestResult>k__BackingField, value, StringComparison.Ordinal))
				{
					<TestResult>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestResult);
				}
			}
		} = string.Empty;


		public string Tester
		{
			[CompilerGenerated]
			get
			{
				return <Tester>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Tester>k__BackingField, value, StringComparison.Ordinal))
				{
					<Tester>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Tester);
				}
			}
		} = string.Empty;


		public int TimeSortMode
		{
			[CompilerGenerated]
			get
			{
				return <TimeSortMode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<TimeSortMode>k__BackingField != value)
				{
					<TimeSortMode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TimeSortMode);
				}
			}
		}

		public List<string> TestResultSource
		{
			[CompilerGenerated]
			get
			{
				return <TestResultSource>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TestResultSource>k__BackingField, value))
				{
					<TestResultSource>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TestResultSource);
				}
			}
		}

		public List<string> TesterSource
		{
			[CompilerGenerated]
			get
			{
				return <TesterSource>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TesterSource>k__BackingField, value))
				{
					<TesterSource>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TesterSource);
				}
			}
		}

		public PageInfo PageInfo
		{
			[CompilerGenerated]
			get
			{
				return <PageInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<PageInfo>k__BackingField, value))
				{
					<PageInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageInfo);
				}
			}
		} = new PageInfo();


		[JsonProperty("data")]
		public ObservableCollection<T> Data
		{
			[CompilerGenerated]
			get
			{
				return <Data>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Data>k__BackingField, value))
				{
					<Data>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Data);
				}
			}
		} = new ObservableCollection<T>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class LogQueryCondition : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private LogType? <logType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private OperateType? <operateType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime? <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime? <EndTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <User>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <UserSource>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private PageInfo <PageInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<SystemLogView> <LogInfos>k__BackingField;

		public LogType? logType
		{
			[CompilerGenerated]
			get
			{
				return <logType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<logType>k__BackingField, value))
				{
					<logType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.logType);
				}
			}
		}

		public OperateType? operateType
		{
			[CompilerGenerated]
			get
			{
				return <operateType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<operateType>k__BackingField, value))
				{
					<operateType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.operateType);
				}
			}
		}

		public DateTime? StartTime
		{
			[CompilerGenerated]
			get
			{
				return <StartTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StartTime>k__BackingField, value))
				{
					<StartTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTime);
				}
			}
		}

		public DateTime? EndTime
		{
			[CompilerGenerated]
			get
			{
				return <EndTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<EndTime>k__BackingField, value))
				{
					<EndTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
				}
			}
		}

		public string User
		{
			[CompilerGenerated]
			get
			{
				return <User>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<User>k__BackingField, value, StringComparison.Ordinal))
				{
					<User>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.User);
				}
			}
		}

		public List<string> UserSource
		{
			[CompilerGenerated]
			get
			{
				return <UserSource>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<UserSource>k__BackingField, value))
				{
					<UserSource>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UserSource);
				}
			}
		} = new List<string>();


		public PageInfo PageInfo
		{
			[CompilerGenerated]
			get
			{
				return <PageInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<PageInfo>k__BackingField, value))
				{
					<PageInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageInfo);
				}
			}
		} = new PageInfo();


		public List<SystemLogView> LogInfos
		{
			[CompilerGenerated]
			get
			{
				return <LogInfos>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<LogInfos>k__BackingField, value))
				{
					<LogInfos>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LogInfos);
				}
			}
		} = new List<SystemLogView>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.Models.HMI
{
	public class Button_Trigger<T>
	{
		public string Address { get; set; }

		public T Value { get; set; }
	}
	public class RequestSignalMonitor
	{
		public string DeviceID { get; set; }

		public string SignalID { get; set; }
	}
	public class Transmit_HMI
	{
		public string Title { get; set; }

		public List<Switch> Switchs { get; set; } = new List<Switch>();


		public List<MonitorValue> MonitorValues { get; set; } = new List<MonitorValue>();

	}
	public class Switch
	{
		public string Name { get; set; }

		public bool IsSwitch { get; set; }
	}
	public class MonitorValue
	{
		public string Title { get; set; }

		public string Value { get; set; }

		public Instruction MonitorInstruction { get; set; }
	}
	public class Transmit_PLC
	{
		public string Group { get; set; }

		public string SignalName { get; set; }

		public string SignalValue { get; set; }

		public string ReadAddress { get; set; }

		public bool LostConnect { get; set; } = false;

	}
}
namespace Entity.Models.FunctionModel
{
	public class LoopHelperModel : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <LoopKey>k__BackingField;

		private bool canLoop = false;

		private Stopwatch stopwatch = Stopwatch.StartNew();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private long? <LoopTimeout>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <LoopLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <LoopCount>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Frequency>k__BackingField;

		public string LoopKey
		{
			[CompilerGenerated]
			get
			{
				return <LoopKey>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<LoopKey>k__BackingField, value, StringComparison.Ordinal))
				{
					<LoopKey>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LoopKey);
				}
			}
		}

		public bool CanLoop
		{
			get
			{
				LoopCount++;
				Thread.Sleep(1);
				return canLoop;
			}
		}

		public long? LoopTimeout
		{
			[CompilerGenerated]
			get
			{
				return <LoopTimeout>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<LoopTimeout>k__BackingField, value))
				{
					<LoopTimeout>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LoopTimeout);
				}
			}
		}

		public int? LoopLimit
		{
			[CompilerGenerated]
			get
			{
				return <LoopLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<LoopLimit>k__BackingField, value))
				{
					<LoopLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LoopLimit);
				}
			}
		}

		public int LoopCount
		{
			[CompilerGenerated]
			get
			{
				return <LoopCount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<LoopCount>k__BackingField != value)
				{
					<LoopCount>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CanLoop);
					OnLoopCountChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LoopCount);
				}
			}
		}

		public int Frequency
		{
			[CompilerGenerated]
			get
			{
				return <Frequency>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Frequency>k__BackingField != value)
				{
					<Frequency>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Frequency);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public void PauseLoop()
		{
			stopwatch.Stop();
		}

		public void ContinueLoop()
		{
			stopwatch.Start();
		}

		private void OnLoopCountChanged()
		{
			bool flag = false;
			bool flag2 = false;
			if (LoopLimit.HasValue)
			{
				flag = LoopLimit > LoopCount;
			}
			if (LoopTimeout.HasValue)
			{
				flag2 = stopwatch.ElapsedMilliseconds < LoopTimeout;
			}
			canLoop = flag || flag2;
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.Models.DataUpload
{
	public class FailedUploadData : BaseEntity
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BaseAddress>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Action>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ConditionKey>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ConditionValue>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <JsonData>k__BackingField;

		public string BaseAddress
		{
			[CompilerGenerated]
			get
			{
				return <BaseAddress>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BaseAddress>k__BackingField, value, StringComparison.Ordinal))
				{
					<BaseAddress>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BaseAddress);
				}
			}
		}

		public string Action
		{
			[CompilerGenerated]
			get
			{
				return <Action>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Action>k__BackingField, value, StringComparison.Ordinal))
				{
					<Action>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Action);
				}
			}
		}

		[JsonProperty("barcode")]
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

		[JsonProperty("result")]
		public string Result
		{
			[CompilerGenerated]
			get
			{
				return <Result>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result);
				}
			}
		}

		[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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

		[JsonProperty("conditionkey")]
		public string ConditionKey
		{
			[CompilerGenerated]
			get
			{
				return <ConditionKey>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ConditionKey>k__BackingField, value, StringComparison.Ordinal))
				{
					<ConditionKey>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ConditionKey);
				}
			}
		}

		[JsonProperty("conditionvalue")]
		public string ConditionValue
		{
			[CompilerGenerated]
			get
			{
				return <ConditionValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ConditionValue>k__BackingField, value, StringComparison.Ordinal))
				{
					<ConditionValue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ConditionValue);
				}
			}
		}

		[JsonProperty("jsondata")]
		public string JsonData
		{
			[CompilerGenerated]
			get
			{
				return <JsonData>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<JsonData>k__BackingField, value, StringComparison.Ordinal))
				{
					<JsonData>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.JsonData);
				}
			}
		}

		public FailedUploadData(Uri uri, DataReport dataReport, Variable variable, string json)
		{
			if (uri != null)
			{
				if (uri.IsDefaultPort)
				{
					BaseAddress = uri.Scheme + "://" + uri.Host;
				}
				else
				{
					BaseAddress = $"{uri.Scheme}://{uri.Host}:{uri.Port}";
				}
				Action = uri.PathAndQuery;
			}
			Barcode = dataReport.Barcode;
			StartTime = dataReport.StartTime;
			Result = dataReport.Result;
			ConditionKey = variable.Key;
			ConditionValue = variable.Formula;
			JsonData = json;
		}

		public FailedUploadData()
		{
		}
	}
	public class FailedUploadDataQuery : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<FailedUploadData> <Data>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private PageInfo <PageInfo>k__BackingField;

		public ObservableCollection<FailedUploadData> Data
		{
			[CompilerGenerated]
			get
			{
				return <Data>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Data>k__BackingField, value))
				{
					<Data>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Data);
				}
			}
		} = new ObservableCollection<FailedUploadData>();


		public PageInfo PageInfo
		{
			[CompilerGenerated]
			get
			{
				return <PageInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<PageInfo>k__BackingField, value))
				{
					<PageInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageInfo);
				}
			}
		} = new PageInfo();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class OCV_Multi
	{
		public List<Dictionary<string, object>> Data { get; set; } = new List<Dictionary<string, object>>();

	}
}
namespace Entity.Models.DashBoard
{
	public class DeviceInfo
	{
		public string DevName { get; set; }

		public bool IsConnect { get; set; }
	}
}
namespace Entity.Models.CustomModels.Volvo
{
	public class Volvo_RemoteStartParameter : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Address>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Port>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <PopID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Commmand>k__BackingField;

		public string Address
		{
			[CompilerGenerated]
			get
			{
				return <Address>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Address>k__BackingField, value, StringComparison.Ordinal))
				{
					<Address>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Address);
				}
			}
		}

		public int Port
		{
			[CompilerGenerated]
			get
			{
				return <Port>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Port>k__BackingField != value)
				{
					<Port>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Port);
				}
			}
		}

		public string PopID
		{
			[CompilerGenerated]
			get
			{
				return <PopID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<PopID>k__BackingField, value, StringComparison.Ordinal))
				{
					<PopID>k__BackingField = value;
					OnPopIDChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PopID);
				}
			}
		}

		public string Commmand
		{
			[CompilerGenerated]
			get
			{
				return <Commmand>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Commmand>k__BackingField, value, StringComparison.Ordinal))
				{
					<Commmand>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Commmand);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnPopIDChanged()
		{
			string text = Encoding.ASCII.GetBytes(PopID).ByteToHexString();
			Commmand = "00 02 " + text + " 20 20 20 20 20 20 20 20 20 20";
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.Models.CustomModels.VF
{
	public class StationInfo
	{
		public static Dictionary<string, string> VF_Index_Station { get; set; } = new Dictionary<string, string>
		{
			{ "1", "A6-1" },
			{ "2", "A6-2" },
			{ "3", "A6-3" },
			{ "4", "A6-4" },
			{ "5", "A7-1" },
			{ "6", "A7-2" },
			{ "7", "A7-3" },
			{ "8", "A7-4" },
			{ "9", "A8-1" },
			{ "10", "A8-2" },
			{ "11", "A8-3" },
			{ "12", "A8-4" },
			{ "13", "A9-1" },
			{ "14", "A9-2" },
			{ "15", "A9-3" },
			{ "16", "A9-4" },
			{ "17", "B5-2" },
			{ "18", "B5-3" },
			{ "19", "B5-4" },
			{ "20", "B5-1" },
			{ "21", "B6-1" },
			{ "22", "B6-2" },
			{ "23", "B6-3" },
			{ "24", "B6-4" },
			{ "25", "B7-1" },
			{ "26", "B7-2" },
			{ "27", "B7-3" },
			{ "28", "B7-4" },
			{ "29", "B8-1" },
			{ "30", "B8-2" },
			{ "31", "B8-3" },
			{ "32", "B8-4" },
			{ "33", "B9-1" },
			{ "34", "B9-2" },
			{ "35", "B9-3" },
			{ "36", "B9-4" }
		};


		public static Dictionary<int, int> VF_Index_Channel { get; set; } = new Dictionary<int, int>
		{
			{ 1, 1 },
			{ 2, 2 },
			{ 3, 3 },
			{ 4, 4 },
			{ 5, 1 },
			{ 6, 2 },
			{ 7, 3 },
			{ 8, 4 },
			{ 9, 1 },
			{ 10, 2 },
			{ 11, 3 },
			{ 12, 4 },
			{ 13, 1 },
			{ 14, 2 },
			{ 15, 3 },
			{ 16, 4 },
			{ 17, 1 },
			{ 18, 2 },
			{ 19, 3 },
			{ 20, 1 },
			{ 21, 2 },
			{ 22, 3 },
			{ 23, 4 },
			{ 24, 1 },
			{ 25, 2 },
			{ 26, 3 },
			{ 27, 4 },
			{ 28, 1 },
			{ 29, 2 },
			{ 30, 3 },
			{ 31, 4 },
			{ 32, 1 },
			{ 33, 2 },
			{ 34, 3 },
			{ 35, 4 }
		};

	}
	public class TemperatureInfo
	{
		[JsonProperty("locationList")]
		public List<Temperautre> LocationList { get; set; }
	}
	public class Temperautre
	{
		[JsonProperty("locationCode")]
		public string LocationCode { get; set; }

		[JsonProperty("temperature")]
		public string Temperature { get; set; }
	}
}
namespace Entity.Models.Comparison
{
	public class IPS_BTC1B_FrequencyItem : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Frq>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Frequency>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ImpMsec>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Imp>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ImpUbattMsec>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ImpUbatt>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ZUTMsec>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ZUT>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <FrequencyIndex>k__BackingField;

		public string Frq
		{
			[CompilerGenerated]
			get
			{
				return <Frq>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!string.Equals(<Frq>k__BackingField, value, StringComparison.Ordinal))
				{
					<Frq>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Frq);
				}
			}
		} = "Frq. / Hz";


		public double Frequency
		{
			[CompilerGenerated]
			get
			{
				return <Frequency>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!(<Frequency>k__BackingField == value))
				{
					<Frequency>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Frequency);
				}
			}
		} = 1000.0;


		public string ImpMsec
		{
			[CompilerGenerated]
			get
			{
				return <ImpMsec>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!string.Equals(<ImpMsec>k__BackingField, value, StringComparison.Ordinal))
				{
					<ImpMsec>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ImpMsec);
				}
			}
		} = "Imp. t[msec]";


		public double Imp
		{
			[CompilerGenerated]
			get
			{
				return <Imp>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!(<Imp>k__BackingField == value))
				{
					<Imp>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Imp);
				}
			}
		} = 647.0;


		public string ImpUbattMsec
		{
			[CompilerGenerated]
			get
			{
				return <ImpUbattMsec>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!string.Equals(<ImpUbattMsec>k__BackingField, value, StringComparison.Ordinal))
				{
					<ImpUbattMsec>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ImpUbattMsec);
				}
			}
		} = "Imp.+Ubatt t[msec]";


		public double ImpUbatt
		{
			[CompilerGenerated]
			get
			{
				return <ImpUbatt>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!(<ImpUbatt>k__BackingField == value))
				{
					<ImpUbatt>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ImpUbatt);
				}
			}
		} = 804.0;


		public string ZUTMsec
		{
			[CompilerGenerated]
			get
			{
				return <ZUTMsec>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!string.Equals(<ZUTMsec>k__BackingField, value, StringComparison.Ordinal))
				{
					<ZUTMsec>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ZUTMsec);
				}
			}
		} = "Z+U+T t[msec]";


		public double ZUT
		{
			[CompilerGenerated]
			get
			{
				return <ZUT>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!(<ZUT>k__BackingField == value))
				{
					<ZUT>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ToolTip);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ZUT);
				}
			}
		} = 966.0;


		public string ToolTip => $"{Frq}: {Frequency}\r\n{ImpMsec}: {Imp}\r\n{ImpUbattMsec}: {ImpUbatt}\r\n{ZUTMsec}: {ZUT}";

		public int FrequencyIndex
		{
			[CompilerGenerated]
			get
			{
				return <FrequencyIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<FrequencyIndex>k__BackingField != value)
				{
					<FrequencyIndex>k__BackingField = value;
					OnFrequencyIndexChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FrequencyIndex);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnFrequencyIndexChanged()
		{
			switch (FrequencyIndex)
			{
			case 0:
				Frequency = 1000.0;
				Imp = 647.0;
				ImpUbatt = 804.0;
				ZUT = 966.0;
				break;
			case 1:
				Frequency = 500.0;
				Imp = 649.0;
				ImpUbatt = 806.0;
				ZUT = 967.0;
				break;
			case 2:
				Frequency = 333.0;
				Imp = 600.0;
				ImpUbatt = 757.0;
				ZUT = 918.0;
				break;
			case 3:
				Frequency = 250.0;
				Imp = 651.0;
				ImpUbatt = 808.0;
				ZUT = 970.0;
				break;
			case 4:
				Frequency = 143.0;
				Imp = 645.0;
				ImpUbatt = 802.0;
				ZUT = 963.0;
				break;
			case 5:
				Frequency = 100.0;
				Imp = 658.0;
				ImpUbatt = 816.0;
				ZUT = 977.0;
				break;
			case 6:
				Frequency = 66.7;
				Imp = 690.0;
				ImpUbatt = 847.0;
				ZUT = 1008.0;
				break;
			case 7:
				Frequency = 47.6;
				Imp = 697.0;
				ImpUbatt = 854.0;
				ZUT = 1016.0;
				break;
			case 8:
				Frequency = 33.3;
				Imp = 783.0;
				ImpUbatt = 941.0;
				ZUT = 1102.0;
				break;
			case 9:
				Frequency = 21.7;
				Imp = 755.0;
				ImpUbatt = 913.0;
				ZUT = 1074.0;
				break;
			case 10:
				Frequency = 15.2;
				Imp = 823.0;
				ImpUbatt = 980.0;
				ZUT = 1141.0;
				break;
			case 11:
				Frequency = 10.0;
				Imp = 749.0;
				ImpUbatt = 906.0;
				ZUT = 1067.0;
				break;
			case 12:
				Frequency = 6.8;
				Imp = 899.0;
				ImpUbatt = 1056.0;
				ZUT = 1217.0;
				break;
			case 13:
				Frequency = 4.7;
				Imp = 988.0;
				ImpUbatt = 1144.0;
				ZUT = 1306.0;
				break;
			case 14:
				Frequency = 3.3;
				Imp = 1048.0;
				ImpUbatt = 1204.0;
				ZUT = 1366.0;
				break;
			case 15:
				Frequency = 2.2;
				Imp = 1048.0;
				ImpUbatt = 1204.0;
				ZUT = 1366.0;
				break;
			case 16:
				Frequency = 1.5;
				Imp = 1488.0;
				ImpUbatt = 1644.0;
				ZUT = 1806.0;
				break;
			case 17:
				Frequency = 1.0;
				Imp = 2148.0;
				ImpUbatt = 2304.0;
				ZUT = 2464.0;
				break;
			case 18:
				Frequency = 0.68;
				Imp = 3088.0;
				ImpUbatt = 3244.0;
				ZUT = 3400.0;
				break;
			case 19:
				Frequency = 0.47;
				Imp = 4408.0;
				ImpUbatt = 4560.0;
				ZUT = 4720.0;
				break;
			case 20:
				Frequency = 0.33;
				Imp = 6210.0;
				ImpUbatt = 6360.0;
				ZUT = 6520.0;
				break;
			case 21:
				Frequency = 0.22;
				Imp = 9250.0;
				ImpUbatt = 9400.0;
				ZUT = 9560.0;
				break;
			case 22:
				Frequency = 0.15;
				Imp = 13480.0;
				ImpUbatt = 13640.0;
				ZUT = 13800.0;
				break;
			case 23:
				Frequency = 0.1;
				Imp = 20140.0;
				ImpUbatt = 20300.0;
				ZUT = 20460.0;
				break;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.Models.Charge
{
	public class ChargeArgs<T>
	{
		public string MappingId { get; set; }

		public T Args { get; set; }
	}
	public class ChargeBeginTest
	{
		public string SchemeId { get; set; }

		public string Barcode { get; set; }

		public string DeviceMappingId { get; set; }

		public string MappingId { get; set; }

		public string CtrlPara { get; set; }
	}
	public class ChargeChanStatus
	{
		public ChargeStatusType ChargeStatus { get; set; }

		public string StepStatus { get; set; } = "Stand by";

	}
}
namespace Entity.Models.CAN
{
	public class CycleFrame : INotifyPropertyChanged
	{
		private Stopwatch Stopwatch = Stopwatch.StartNew();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<List<byte>> <Frames>k__BackingField;

		private object locker = new object();

		private int index = 0;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsOn>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Period>k__BackingField;

		public List<List<byte>> Frames
		{
			[CompilerGenerated]
			get
			{
				return <Frames>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Frames>k__BackingField, value))
				{
					<Frames>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Frames);
				}
			}
		} = new List<List<byte>>();


		public int Index
		{
			get
			{
				lock (locker)
				{
					return index;
				}
			}
			set
			{
				if (index == value)
				{
					return;
				}
				lock (locker)
				{
					index = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Index);
				}
			}
		}

		private bool IsOn
		{
			[CompilerGenerated]
			get
			{
				return <IsOn>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsOn>k__BackingField != value)
				{
					<IsOn>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsOn);
				}
			}
		} = false;


		public double Period
		{
			[CompilerGenerated]
			get
			{
				return <Period>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Period>k__BackingField == value))
				{
					<Period>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Period);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public bool SetOn()
		{
			if (Frames.Count == 32)
			{
				IsOn = true;
			}
			return IsOn;
		}

		public bool SetOff()
		{
			IsOn = false;
			return !IsOn;
		}

		public void TransmitFrame(Func<List<byte>, bool> func)
		{
			try
			{
				if (!((double)Stopwatch.ElapsedMilliseconds < Period) && func(Frames[Index + (IsOn ? 16 : 0)]))
				{
					if (Frames.Count == 1)
					{
						Index = 0;
					}
					else if (Index + 1 == 16)
					{
						Index = 0;
					}
					else
					{
						Index++;
					}
					Stopwatch.Restart();
				}
			}
			catch (Exception)
			{
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.Models.BatteryTest
{
	public class BeginTestModel
	{
		public string SchemeId { get; set; }

		public int Channel { get; set; }

		public string Barcode { get; set; }

		public string DeviceId { get; set; }

		public bool IsExtProcess { get; set; } = false;


		public HttpContext HttpContext { get; set; }
	}
	public class UpsertVariableModel : BeginTestModel
	{
		public SimpleModel Variable { get; set; }
	}
}
namespace Entity.Models.AttributeEntity
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public class LogAttribute : Attribute
	{
		public string MethodName { get; set; }

		public LogType LogType { get; set; }

		public OperateType OperateType { get; set; }

		public LogAttribute(string method, LogType logType = LogType.SystemInfo)
			: this(method, logType, OperateType.System)
		{
		}

		public LogAttribute(string method, LogType logType, OperateType operateType)
		{
			MethodName = method;
			LogType = logType;
			OperateType = operateType;
		}
	}
}
namespace Entity.Models.API
{
	public class ApiChargeData
	{
		[JsonProperty("key")]
		public string Key { get; set; }

		[JsonProperty("value")]
		public string Value { get; set; }

		[JsonProperty("unit")]
		public string Unit { get; set; }

		[JsonProperty("stepName")]
		public string StepName { get; set; }
	}
	public class DeviceDataRequestBasic
	{
		public string DeviceId { get; set; }
	}
	public class TriggerMeasureRequest : DeviceDataRequestBasic
	{
		public List<Instruction> Instructions { get; set; }
	}
	public class RecentvalueRequest : DeviceDataRequestBasic
	{
		public string Key { get; set; }

		public List<string> Keys { get; set; }
	}
	public class RemotePara
	{
		[JsonProperty("channel")]
		public int Channel { get; set; }

		[JsonProperty("barcode")]
		public string Barcode { get; set; }

		[JsonProperty("pn")]
		public string Pn { get; set; }

		[JsonProperty("beginTest")]
		public bool BeginTest { get; set; }

		[JsonProperty("rackNumber")]
		public string RackNumber
		{
			get
			{
				return Barcode;
			}
			set
			{
				Barcode = value;
			}
		}

		[JsonProperty("packNumber")]
		public string PackNumber
		{
			get
			{
				return Barcode;
			}
			set
			{
				Barcode = value;
			}
		}
	}
}
namespace Entity.Models.API.DPCharge
{
	public class ReqStatusReport
	{
		[JsonProperty("status")]
		public int Status { get; set; }

		[JsonProperty("channel")]
		public int Channel { get; set; }

		[JsonProperty("errInfo")]
		public string ErrInfo { get; set; }
	}
	public class ReqDataReport
	{
		[JsonProperty("channel")]
		public int Channel { get; set; }

		[JsonProperty("datas")]
		public List<ApiChargeData> Datas { get; set; }
	}
	public class ReqActionProject
	{
		public int Action { get; set; } = 1;


		public int ChannelNum { get; set; } = 1;


		public int StepNum { get; set; } = 1;


		public string ProjectName { get; set; }

		public string BarCode { get; set; }

		public string TestRecordName { get; set; }
	}
	public class ApiResult
	{
		public bool Success { get; set; }

		public string Message { get; set; }

		public ApiDataModel Data { get; set; }
	}
	public class ApiDataModel : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceState>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <FaultCause>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepRunTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepState>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepModels>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SysTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Volt>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Capa>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceTestState>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChannelPower>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DCR>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepName>k__BackingField;

		public string DeviceState
		{
			[CompilerGenerated]
			get
			{
				return <DeviceState>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DeviceState>k__BackingField, value, StringComparison.Ordinal))
				{
					<DeviceState>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceState);
				}
			}
		}

		public string FaultCause
		{
			[CompilerGenerated]
			get
			{
				return <FaultCause>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<FaultCause>k__BackingField, value, StringComparison.Ordinal))
				{
					<FaultCause>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FaultCause);
				}
			}
		}

		public string StepRunTime
		{
			[CompilerGenerated]
			get
			{
				return <StepRunTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepRunTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepRunTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepRunTime);
				}
			}
		}

		public int StepNum
		{
			[CompilerGenerated]
			get
			{
				return <StepNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepNum>k__BackingField != value)
				{
					<StepNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepNum);
				}
			}
		}

		public string StepState
		{
			[CompilerGenerated]
			get
			{
				return <StepState>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepState>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepState>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepState);
				}
			}
		}

		public string StepModels
		{
			[CompilerGenerated]
			get
			{
				return <StepModels>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepModels>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepModels>k__BackingField = value;
					OnStepModelsChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepModels);
				}
			}
		}

		public string SysTime
		{
			[CompilerGenerated]
			get
			{
				return <SysTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SysTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<SysTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SysTime);
				}
			}
		}

		public double Volt
		{
			[CompilerGenerated]
			get
			{
				return <Volt>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Volt>k__BackingField == value))
				{
					<Volt>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Volt);
				}
			}
		}

		public double Current
		{
			[CompilerGenerated]
			get
			{
				return <Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Current>k__BackingField == value))
				{
					<Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Current);
				}
			}
		}

		public double Capa
		{
			[CompilerGenerated]
			get
			{
				return <Capa>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Capa>k__BackingField == value))
				{
					<Capa>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Capa);
				}
			}
		}

		public string DeviceTestState
		{
			[CompilerGenerated]
			get
			{
				return <DeviceTestState>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DeviceTestState>k__BackingField, value, StringComparison.Ordinal))
				{
					<DeviceTestState>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceTestState);
				}
			}
		}

		public string ChannelPower
		{
			[CompilerGenerated]
			get
			{
				return <ChannelPower>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChannelPower>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChannelPower>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannelPower);
				}
			}
		}

		public string DCR
		{
			[CompilerGenerated]
			get
			{
				return <DCR>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DCR>k__BackingField, value, StringComparison.Ordinal))
				{
					<DCR>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DCR);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public string StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnStepModelsChanged()
		{
			switch (StepModels)
			{
			case "1":
				StepName = "恒电压";
				break;
			case "2":
				StepName = "恒电流";
				break;
			case "3":
				StepName = "恒功率";
				break;
			case "4":
				StepName = "恒压限流";
				break;
			case "5":
				StepName = "恒负载";
				break;
			case "6":
				StepName = "电流斜坡";
				break;
			case "7":
				StepName = "功率斜坡";
				break;
			case "8":
				StepName = "直流内阻";
				break;
			case "9":
				StepName = "电流脉冲";
				break;
			case "10":
				StepName = "混合脉冲";
				break;
			case "11":
				StepName = "模拟工况";
				break;
			case "14":
				StepName = "恒BMS电压";
				break;
			case "15":
				StepName = "恒单体电压";
				break;
			case "16":
				StepName = "国标快充";
				break;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.ExtProgram.ElectricityMeter
{
	public class SDM640E
	{
		public string id { get; set; }

		public string datetime { get; set; }

		public string engPoQ { get; set; }

		public string PFc { get; set; }

		public string Pb { get; set; }

		public string Pc { get; set; }

		public string Pa { get; set; }

		public string engNeQ { get; set; }

		public string engNeP { get; set; }

		public string Hz { get; set; }

		public string eng { get; set; }

		public string Ubc { get; set; }

		public string PFa { get; set; }

		public string Qs { get; set; }

		public string PFb { get; set; }

		public string Ss { get; set; }

		public string Qa { get; set; }

		public string Qc { get; set; }

		public string Qb { get; set; }

		public string Sc { get; set; }

		public string Sb { get; set; }

		public string Sa { get; set; }

		public string Ua { get; set; }

		public string Uc { get; set; }

		public string Ub { get; set; }

		public string Uab { get; set; }

		public string PFs { get; set; }

		public string Pall { get; set; }

		public string Uca { get; set; }

		public string Ia { get; set; }

		public string Ic { get; set; }

		public string Ib { get; set; }
	}
}
namespace Entity.ExtProgram.EIS
{
	public class BaseEisDevice : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Id>k__BackingField;

		[JsonProperty("id")]
		public string Id
		{
			[CompilerGenerated]
			get
			{
				return <Id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Id>k__BackingField, value, StringComparison.Ordinal))
				{
					<Id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Id);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EisDeviceModel : BaseEisDevice
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DeviceType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Note>k__BackingField;

		[JsonProperty("name")]
		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		[JsonProperty("deviceType")]
		public string DeviceType
		{
			[CompilerGenerated]
			get
			{
				return <DeviceType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DeviceType>k__BackingField, value, StringComparison.Ordinal))
				{
					<DeviceType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DeviceType);
				}
			}
		}

		[JsonProperty("note")]
		public string Note
		{
			[CompilerGenerated]
			get
			{
				return <Note>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Note>k__BackingField, value, StringComparison.Ordinal))
				{
					<Note>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Note);
				}
			}
		}
	}
	public class BaseEisDeviceChannel : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Channel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <State>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TaskId>k__BackingField;

		[JsonProperty("channel")]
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

		[JsonProperty("state")]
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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.State);
				}
			}
		}

		[JsonProperty("taskId")]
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

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class BasePageModel : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <PageNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <PageSize>k__BackingField;

		[JsonProperty("pageNumber")]
		public int PageNumber
		{
			[CompilerGenerated]
			get
			{
				return <PageNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<PageNumber>k__BackingField != value)
				{
					<PageNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageNumber);
				}
			}
		}

		[JsonProperty("pageSize")]
		public int PageSize
		{
			[CompilerGenerated]
			get
			{
				return <PageSize>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<PageSize>k__BackingField != value)
				{
					<PageSize>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageSize);
				}
			}
		} = 30;


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class BaseStepRecord : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TaskId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepSequenceNumber>k__BackingField;

		[JsonProperty("taskId")]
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

		[JsonProperty("stepSequenceNumber")]
		public int StepSequenceNumber
		{
			[CompilerGenerated]
			get
			{
				return <StepSequenceNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepSequenceNumber>k__BackingField != value)
				{
					<StepSequenceNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepSequenceNumber);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public BaseStepRecord()
		{
		}

		public BaseStepRecord(string taskid)
		{
			TaskId = taskid;
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class BasicInfo : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SN>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <NickName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <State>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<DeviceChannel_BasicInfo> <Channels>k__BackingField;

		[JsonProperty("id")]
		public string Id
		{
			[CompilerGenerated]
			get
			{
				return <Id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Id>k__BackingField, value, StringComparison.Ordinal))
				{
					<Id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Id);
				}
			}
		}

		[JsonProperty("sn")]
		public string SN
		{
			[CompilerGenerated]
			get
			{
				return <SN>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SN>k__BackingField, value, StringComparison.Ordinal))
				{
					<SN>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SN);
				}
			}
		}

		[JsonProperty("nickname")]
		public string NickName
		{
			[CompilerGenerated]
			get
			{
				return <NickName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<NickName>k__BackingField, value, StringComparison.Ordinal))
				{
					<NickName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.NickName);
				}
			}
		}

		[JsonProperty("state")]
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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.State);
				}
			}
		}

		[JsonProperty("channels")]
		public List<DeviceChannel_BasicInfo> Channels
		{
			[CompilerGenerated]
			get
			{
				return <Channels>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Channels>k__BackingField, value))
				{
					<Channels>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channels);
				}
			}
		} = new List<DeviceChannel_BasicInfo>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class DeviceChannel_BasicInfo : BaseEisDeviceChannel
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ChannelType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ErrorMsg>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CurrentProjectId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CurrentProjectName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CurrentTaskProgress>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CurrentBlockName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Energy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Charge>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Temperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<ProjectStep> <Steps>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CurrentStepIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Diagram <Diagram>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <HasExternalDeviceChannelMapping>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <UnreadNotificationCount>k__BackingField;

		[JsonProperty("channelType")]
		public string ChannelType
		{
			[CompilerGenerated]
			get
			{
				return <ChannelType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ChannelType>k__BackingField, value, StringComparison.Ordinal))
				{
					<ChannelType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannelType);
				}
			}
		}

		[JsonProperty("errorMsg")]
		public string ErrorMsg
		{
			[CompilerGenerated]
			get
			{
				return <ErrorMsg>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ErrorMsg>k__BackingField, value, StringComparison.Ordinal))
				{
					<ErrorMsg>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ErrorMsg);
				}
			}
		}

		[JsonProperty("currentProjectId")]
		public string CurrentProjectId
		{
			[CompilerGenerated]
			get
			{
				return <CurrentProjectId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CurrentProjectId>k__BackingField, value, StringComparison.Ordinal))
				{
					<CurrentProjectId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentProjectId);
				}
			}
		}

		[JsonProperty("currentProjectName")]
		public string CurrentProjectName
		{
			[CompilerGenerated]
			get
			{
				return <CurrentProjectName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CurrentProjectName>k__BackingField, value, StringComparison.Ordinal))
				{
					<CurrentProjectName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentProjectName);
				}
			}
		}

		[JsonProperty("currentTaskProgress")]
		public string CurrentTaskProgress
		{
			[CompilerGenerated]
			get
			{
				return <CurrentTaskProgress>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CurrentTaskProgress>k__BackingField, value, StringComparison.Ordinal))
				{
					<CurrentTaskProgress>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentTaskProgress);
				}
			}
		}

		[JsonProperty("currentBlockName")]
		public string CurrentBlockName
		{
			[CompilerGenerated]
			get
			{
				return <CurrentBlockName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CurrentBlockName>k__BackingField, value, StringComparison.Ordinal))
				{
					<CurrentBlockName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentBlockName);
				}
			}
		}

		[JsonProperty("voltage")]
		public string Voltage
		{
			[CompilerGenerated]
			get
			{
				return <Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Voltage>k__BackingField, value, StringComparison.Ordinal))
				{
					<Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Voltage);
				}
			}
		}

		[JsonProperty("current")]
		public string Current
		{
			[CompilerGenerated]
			get
			{
				return <Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Current>k__BackingField, value, StringComparison.Ordinal))
				{
					<Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Current);
				}
			}
		}

		[JsonProperty("energy")]
		public string Energy
		{
			[CompilerGenerated]
			get
			{
				return <Energy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Energy>k__BackingField, value, StringComparison.Ordinal))
				{
					<Energy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Energy);
				}
			}
		}

		[JsonProperty("charge")]
		public string Charge
		{
			[CompilerGenerated]
			get
			{
				return <Charge>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Charge>k__BackingField, value, StringComparison.Ordinal))
				{
					<Charge>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Charge);
				}
			}
		}

		[JsonProperty("temperature")]
		public string Temperature
		{
			[CompilerGenerated]
			get
			{
				return <Temperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Temperature>k__BackingField, value, StringComparison.Ordinal))
				{
					<Temperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Temperature);
				}
			}
		}

		[JsonProperty("steps")]
		public List<ProjectStep> Steps
		{
			[CompilerGenerated]
			get
			{
				return <Steps>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Steps>k__BackingField, value))
				{
					<Steps>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Steps);
				}
			}
		} = new List<ProjectStep>();


		[JsonProperty("currentStepIndex")]
		public int CurrentStepIndex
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
		} = -1;


		[JsonProperty("diagram")]
		public Diagram Diagram
		{
			[CompilerGenerated]
			get
			{
				return <Diagram>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Diagram>k__BackingField, value))
				{
					<Diagram>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Diagram);
				}
			}
		}

		[JsonProperty("hasExternalDeviceChannelMapping")]
		public bool HasExternalDeviceChannelMapping
		{
			[CompilerGenerated]
			get
			{
				return <HasExternalDeviceChannelMapping>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<HasExternalDeviceChannelMapping>k__BackingField != value)
				{
					<HasExternalDeviceChannelMapping>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.HasExternalDeviceChannelMapping);
				}
			}
		}

		[JsonProperty("unreadNotificationCount")]
		public int UnreadNotificationCount
		{
			[CompilerGenerated]
			get
			{
				return <UnreadNotificationCount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<UnreadNotificationCount>k__BackingField != value)
				{
					<UnreadNotificationCount>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UnreadNotificationCount);
				}
			}
		}
	}
	public class ProjectStep : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Type>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Progress>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Detail>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Duration>k__BackingField;

		[JsonProperty("name")]
		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		[JsonProperty("type")]
		public string Type
		{
			[CompilerGenerated]
			get
			{
				return <Type>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Type>k__BackingField, value, StringComparison.Ordinal))
				{
					<Type>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Type);
				}
			}
		}

		[JsonProperty("progress")]
		public string Progress
		{
			[CompilerGenerated]
			get
			{
				return <Progress>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Progress>k__BackingField, value, StringComparison.Ordinal))
				{
					<Progress>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Progress);
				}
			}
		}

		[JsonProperty("detail")]
		public string Detail
		{
			[CompilerGenerated]
			get
			{
				return <Detail>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Detail>k__BackingField, value, StringComparison.Ordinal))
				{
					<Detail>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Detail);
				}
			}
		}

		[JsonProperty("duration")]
		public double Duration
		{
			[CompilerGenerated]
			get
			{
				return <Duration>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Duration>k__BackingField == value))
				{
					<Duration>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Duration);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class BasicStartTest<T> : INotifyPropertyChanged
	{
		[JsonProperty("devices")]
		public List<T> Devices
		{
			[CompilerGenerated]
			get
			{
				return <Devices>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Devices>k__BackingField, value))
				{
					<Devices>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Devices);
				}
			}
		} = new List<T>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class RequestStartTestDevice : BaseEisDevice
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<int> <Channels>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <BatteryCodes>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<ExtendedParam> <ExtendedParams>k__BackingField;

		[JsonProperty("channels")]
		public List<int> Channels
		{
			[CompilerGenerated]
			get
			{
				return <Channels>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Channels>k__BackingField, value))
				{
					<Channels>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channels);
				}
			}
		} = new List<int>();


		[JsonProperty("batteryCodes")]
		public List<string> BatteryCodes
		{
			[CompilerGenerated]
			get
			{
				return <BatteryCodes>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<BatteryCodes>k__BackingField, value))
				{
					<BatteryCodes>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryCodes);
				}
			}
		} = new List<string>();


		[JsonProperty("extendedParams")]
		public List<ExtendedParam> ExtendedParams
		{
			[CompilerGenerated]
			get
			{
				return <ExtendedParams>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ExtendedParams>k__BackingField, value))
				{
					<ExtendedParams>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ExtendedParams);
				}
			}
		}
	}
	public class ExtendedParam
	{
		[JsonProperty("mode")]
		public int Mode { get; set; } = 1;

	}
	public class RequestResetDevice : BaseEisDevice
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<int> <Channels>k__BackingField;

		[JsonProperty("channels")]
		public List<int> Channels
		{
			[CompilerGenerated]
			get
			{
				return <Channels>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Channels>k__BackingField, value))
				{
					<Channels>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channels);
				}
			}
		} = new List<int>();

	}
	public class RespondStartTestDevice : BaseEisDevice
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Success>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<RespondStartTestChannel> <Channels>k__BackingField;

		[JsonProperty("success")]
		public bool Success
		{
			[CompilerGenerated]
			get
			{
				return <Success>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Success>k__BackingField != value)
				{
					<Success>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Success);
				}
			}
		}

		[JsonProperty("channels")]
		public List<RespondStartTestChannel> Channels
		{
			[CompilerGenerated]
			get
			{
				return <Channels>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Channels>k__BackingField, value))
				{
					<Channels>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channels);
				}
			}
		} = new List<RespondStartTestChannel>();

	}
	public class RespondStartTestChannel : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Channel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Success>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TaskId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BatteryCode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ErrorMsg>k__BackingField;

		[JsonProperty("channel")]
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

		[JsonProperty("success")]
		public bool Success
		{
			[CompilerGenerated]
			get
			{
				return <Success>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Success>k__BackingField != value)
				{
					<Success>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Success);
				}
			}
		}

		[JsonProperty("taskId")]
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

		[JsonProperty("batteryCode")]
		public string BatteryCode
		{
			[CompilerGenerated]
			get
			{
				return <BatteryCode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BatteryCode>k__BackingField, value, StringComparison.Ordinal))
				{
					<BatteryCode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryCode);
				}
			}
		}

		[JsonProperty("errorMsg")]
		public string ErrorMsg
		{
			[CompilerGenerated]
			get
			{
				return <ErrorMsg>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ErrorMsg>k__BackingField, value, StringComparison.Ordinal))
				{
					<ErrorMsg>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ErrorMsg);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class BindProjectRequest : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<BindProjectDevice> <Devices>k__BackingField;

		[JsonProperty("devices")]
		public List<BindProjectDevice> Devices
		{
			[CompilerGenerated]
			get
			{
				return <Devices>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Devices>k__BackingField, value))
				{
					<Devices>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Devices);
				}
			}
		} = new List<BindProjectDevice>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class BindProjectDevice : BaseEisDevice
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<Pair> <Pairs>k__BackingField;

		[JsonProperty("pairs")]
		public List<Pair> Pairs
		{
			[CompilerGenerated]
			get
			{
				return <Pairs>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Pairs>k__BackingField, value))
				{
					<Pairs>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Pairs);
				}
			}
		}
	}
	public class Pair : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Channel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ProjectId>k__BackingField;

		[JsonProperty("channel")]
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

		[JsonProperty("projectId")]
		public string ProjectId
		{
			[CompilerGenerated]
			get
			{
				return <ProjectId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ProjectId>k__BackingField, value, StringComparison.Ordinal))
				{
					<ProjectId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProjectId);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Diagram : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Diagram_BasicValue <Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Diagram_BasicValue <Current>k__BackingField;

		[JsonProperty("voltage")]
		public Diagram_BasicValue Voltage
		{
			[CompilerGenerated]
			get
			{
				return <Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Voltage>k__BackingField, value))
				{
					<Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Voltage);
				}
			}
		}

		[JsonProperty("current")]
		public Diagram_BasicValue Current
		{
			[CompilerGenerated]
			get
			{
				return <Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Current>k__BackingField, value))
				{
					<Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Current);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Diagram_BasicValue : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<List<double>> <Value>k__BackingField;

		[JsonProperty("value")]
		public List<List<double>> Value
		{
			[CompilerGenerated]
			get
			{
				return <Value>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Value>k__BackingField, value))
				{
					<Value>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value);
				}
			}
		} = new List<List<double>>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class DisplayBasicInfo : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Temperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Energy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Charge>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TaskProgress>k__BackingField;

		public string Voltage
		{
			[CompilerGenerated]
			get
			{
				return <Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Voltage>k__BackingField, value, StringComparison.Ordinal))
				{
					<Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Voltage);
				}
			}
		}

		public string Current
		{
			[CompilerGenerated]
			get
			{
				return <Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Current>k__BackingField, value, StringComparison.Ordinal))
				{
					<Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Current);
				}
			}
		}

		public string Temperature
		{
			[CompilerGenerated]
			get
			{
				return <Temperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Temperature>k__BackingField, value, StringComparison.Ordinal))
				{
					<Temperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Temperature);
				}
			}
		}

		public string Energy
		{
			[CompilerGenerated]
			get
			{
				return <Energy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Energy>k__BackingField, value, StringComparison.Ordinal))
				{
					<Energy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Energy);
				}
			}
		}

		public string Charge
		{
			[CompilerGenerated]
			get
			{
				return <Charge>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Charge>k__BackingField, value, StringComparison.Ordinal))
				{
					<Charge>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Charge);
				}
			}
		}

		public string TaskProgress
		{
			[CompilerGenerated]
			get
			{
				return <TaskProgress>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TaskProgress>k__BackingField, value, StringComparison.Ordinal))
				{
					<TaskProgress>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TaskProgress);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public static DisplayBasicInfo DataConvert(DeviceChannel_BasicInfo basicInfo)
		{
			return new DisplayBasicInfo
			{
				Voltage = basicInfo.Voltage,
				Current = basicInfo.Current,
				Temperature = basicInfo.Temperature,
				Energy = basicInfo.Energy,
				Charge = basicInfo.Charge,
				TaskProgress = basicInfo.CurrentTaskProgress
			};
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EISDevice : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ChannelCount>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<int> <Channels>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CurrentChannel>k__BackingField;

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return <Id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Id>k__BackingField, value, StringComparison.Ordinal))
				{
					<Id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Id);
				}
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		public string StepType
		{
			[CompilerGenerated]
			get
			{
				return <StepType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepType>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepType);
				}
			}
		}

		public int ChannelCount
		{
			[CompilerGenerated]
			get
			{
				return <ChannelCount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChannelCount>k__BackingField != value)
				{
					<ChannelCount>k__BackingField = value;
					OnChannelCountChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannelCount);
				}
			}
		}

		public List<int> Channels
		{
			[CompilerGenerated]
			get
			{
				return <Channels>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Channels>k__BackingField, value))
				{
					<Channels>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channels);
				}
			}
		} = new List<int>();


		public int CurrentChannel
		{
			[CompilerGenerated]
			get
			{
				return <CurrentChannel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CurrentChannel>k__BackingField != value)
				{
					<CurrentChannel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentChannel);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnChannelCountChanged()
		{
			for (int i = 0; i < ChannelCount; i++)
			{
				Channels.Add(i + 1);
			}
			if (ChannelCount == 1)
			{
				CurrentChannel = 1;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EisDeviceInfoRespond : BaseEisDevice
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <sn>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <nickname>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Ip>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Port>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private EisDeviceModel <EisDeviceModel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <State>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<BaseEisDeviceChannel> <Channels>k__BackingField;

		public string sn
		{
			[CompilerGenerated]
			get
			{
				return <sn>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<sn>k__BackingField, value, StringComparison.Ordinal))
				{
					<sn>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.sn);
				}
			}
		}

		public string nickname
		{
			[CompilerGenerated]
			get
			{
				return <nickname>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<nickname>k__BackingField, value, StringComparison.Ordinal))
				{
					<nickname>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.nickname);
				}
			}
		}

		[JsonProperty("ip")]
		public string Ip
		{
			[CompilerGenerated]
			get
			{
				return <Ip>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Ip>k__BackingField, value, StringComparison.Ordinal))
				{
					<Ip>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Ip);
				}
			}
		}

		[JsonProperty("port")]
		public int Port
		{
			[CompilerGenerated]
			get
			{
				return <Port>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Port>k__BackingField != value)
				{
					<Port>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Port);
				}
			}
		}

		[JsonProperty("eisDeviceModel")]
		public EisDeviceModel EisDeviceModel
		{
			[CompilerGenerated]
			get
			{
				return <EisDeviceModel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<EisDeviceModel>k__BackingField, value))
				{
					<EisDeviceModel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EisDeviceModel);
				}
			}
		}

		[JsonProperty("state")]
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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.State);
				}
			}
		}

		[JsonProperty("channels")]
		public List<BaseEisDeviceChannel> Channels
		{
			[CompilerGenerated]
			get
			{
				return <Channels>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Channels>k__BackingField, value))
				{
					<Channels>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Channels);
				}
			}
		} = new List<BaseEisDeviceChannel>();

	}
	public class EisHisIndex : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ProjectName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private TimeSpan <TotalTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsChecked>k__BackingField;

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return <Id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Id>k__BackingField, value, StringComparison.Ordinal))
				{
					<Id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Id);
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

		public string ProjectName
		{
			[CompilerGenerated]
			get
			{
				return <ProjectName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ProjectName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ProjectName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProjectName);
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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTime);
				}
			}
		}

		public DateTime EndTime => StartTime + TotalTime;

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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RunTime);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalTime);
				}
			}
		}

		public string Result
		{
			[CompilerGenerated]
			get
			{
				return <Result>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public bool IsChecked
		{
			[CompilerGenerated]
			get
			{
				return <IsChecked>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsChecked>k__BackingField != value)
				{
					<IsChecked>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsChecked);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public string RunTime => $"{TotalTime.Hours}:{TotalTime.Minutes}:{TotalTime.Seconds}.{TotalTime.Milliseconds}";

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EisPageInfo : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <PageNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <PageSize>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <TotalPageNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Total>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<EisTaskIndex> <Content>k__BackingField;

		[JsonProperty("pageNumber")]
		public int PageNumber
		{
			[CompilerGenerated]
			get
			{
				return <PageNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<PageNumber>k__BackingField != value)
				{
					<PageNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisplayPageInfo);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageNumber);
				}
			}
		}

		[JsonProperty("pageSize")]
		public int PageSize
		{
			[CompilerGenerated]
			get
			{
				return <PageSize>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<PageSize>k__BackingField != value)
				{
					<PageSize>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PageSize);
				}
			}
		}

		[JsonProperty("totalPageNumber")]
		public int TotalPageNumber
		{
			[CompilerGenerated]
			get
			{
				return <TotalPageNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<TotalPageNumber>k__BackingField != value)
				{
					<TotalPageNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DisplayPageInfo);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalPageNumber);
				}
			}
		}

		[JsonProperty("total")]
		public int Total
		{
			[CompilerGenerated]
			get
			{
				return <Total>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Total>k__BackingField != value)
				{
					<Total>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Total);
				}
			}
		}

		[JsonProperty("content")]
		public List<EisTaskIndex> Content
		{
			[CompilerGenerated]
			get
			{
				return <Content>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Content>k__BackingField, value))
				{
					<Content>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Content);
				}
			}
		} = new List<EisTaskIndex>();


		[Newtonsoft.Json.JsonIgnore]
		public string DisplayPageInfo => $"{PageNumber + 1} / {TotalPageNumber}";

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EISRequestBasic
	{
		public EISDevice EISDevice { get; set; }
	}
	public class EisResponseBasic<T>
	{
		[JsonProperty("success")]
		public bool Success { get; set; }

		[JsonProperty("errorCode")]
		public int ErrorCode { get; set; }

		[JsonProperty("errorMsg")]
		public string ErrorMsg { get; set; }

		[JsonProperty("data")]
		public T Data { get; set; }
	}
	public class EisResetResponse
	{
		[JsonProperty("success")]
		public bool Success { get; set; }
	}
	public class EisTaskIndex : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TaskId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ProjectName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BatteryCode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <EndTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <State>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Result>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ResultInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsChecked>k__BackingField;

		[JsonProperty("id")]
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

		[JsonProperty("projectName")]
		public string ProjectName
		{
			[CompilerGenerated]
			get
			{
				return <ProjectName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ProjectName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ProjectName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProjectName);
				}
			}
		}

		[JsonProperty("batteryCode")]
		public string BatteryCode
		{
			[CompilerGenerated]
			get
			{
				return <BatteryCode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BatteryCode>k__BackingField, value, StringComparison.Ordinal))
				{
					<BatteryCode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryCode);
				}
			}
		}

		[JsonProperty("startTime")]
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

		[JsonProperty("endTime")]
		public DateTime EndTime
		{
			[CompilerGenerated]
			get
			{
				return <EndTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<EndTime>k__BackingField, value))
				{
					<EndTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
				}
			}
		}

		[JsonProperty("state")]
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
					<>OnPropertyChanged(<>PropertyChangedEventArgs.State);
				}
			}
		}

		[JsonProperty("result")]
		public string Result
		{
			[CompilerGenerated]
			get
			{
				return <Result>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Result>k__BackingField, value, StringComparison.Ordinal))
				{
					<Result>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result);
				}
			}
		}

		[JsonProperty("resultInfo")]
		public string ResultInfo
		{
			[CompilerGenerated]
			get
			{
				return <ResultInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ResultInfo>k__BackingField, value, StringComparison.Ordinal))
				{
					<ResultInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ResultInfo);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public bool IsChecked
		{
			[CompilerGenerated]
			get
			{
				return <IsChecked>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsChecked>k__BackingField != value)
				{
					<IsChecked>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsChecked);
				}
			}
		} = true;


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EisTaskQueryRequest
	{
		[JsonProperty("timeRange")]
		public List<string> TimeRange { get; set; }

		[JsonProperty("batteryCode")]
		public string BatteryCode { get; set; }

		[JsonProperty("pageNumber")]
		public int PageNumber { get; set; }

		[JsonProperty("pageSize")]
		public int PageSize { get; set; }

		[JsonProperty("sort")]
		public Sort Sort { get; set; } = new Sort();

	}
	public class PageRequest : BasePageModel
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Sort <Sort>k__BackingField;

		[JsonProperty("name")]
		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		[JsonProperty("sort")]
		public Sort Sort
		{
			[CompilerGenerated]
			get
			{
				return <Sort>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Sort>k__BackingField, value))
				{
					<Sort>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Sort);
				}
			}
		}
	}
	public class Sort : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<Orders> <Orders>k__BackingField;

		[JsonProperty("orders")]
		public ObservableCollection<Orders> Orders
		{
			[CompilerGenerated]
			get
			{
				return <Orders>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Orders>k__BackingField, value))
				{
					<Orders>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Orders);
				}
			}
		} = new ObservableCollection<Orders>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class Orders : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Direction>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Property>k__BackingField;

		[JsonProperty("direction")]
		public string Direction
		{
			[CompilerGenerated]
			get
			{
				return <Direction>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Direction>k__BackingField, value, StringComparison.Ordinal))
				{
					<Direction>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Direction);
				}
			}
		} = "DESC";


		[JsonProperty("property")]
		public string Property
		{
			[CompilerGenerated]
			get
			{
				return <Property>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Property>k__BackingField, value, StringComparison.Ordinal))
				{
					<Property>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Property);
				}
			}
		} = "updatedTime";


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class PageRespond<T> : BasePageModel
	{
		[JsonProperty("totalPageNumber")]
		public int TotalPageNumber
		{
			[CompilerGenerated]
			get
			{
				return <TotalPageNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<TotalPageNumber>k__BackingField != value)
				{
					<TotalPageNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalPageNumber);
				}
			}
		}

		[JsonProperty("total")]
		public int Total
		{
			[CompilerGenerated]
			get
			{
				return <Total>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Total>k__BackingField != value)
				{
					<Total>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Total);
				}
			}
		}

		[JsonProperty("content")]
		public List<T> Content
		{
			[CompilerGenerated]
			get
			{
				return <Content>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Content>k__BackingField, value))
				{
					<Content>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Content);
				}
			}
		} = new List<T>();

	}
	public class ProjectDetail : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Description>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private BatteryProfile <BatteryProfile>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private EisDeviceModel <EisDeviceModel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private KeyInfo <KeyInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CreatedTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UpdatedTime>k__BackingField;

		[JsonProperty("id")]
		public string Id
		{
			[CompilerGenerated]
			get
			{
				return <Id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Id>k__BackingField, value, StringComparison.Ordinal))
				{
					<Id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Id);
				}
			}
		}

		[JsonProperty("name")]
		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		[JsonProperty("description")]
		public string Description
		{
			[CompilerGenerated]
			get
			{
				return <Description>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Description>k__BackingField, value, StringComparison.Ordinal))
				{
					<Description>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Description);
				}
			}
		}

		[JsonProperty("batteryProfile")]
		public BatteryProfile BatteryProfile
		{
			[CompilerGenerated]
			get
			{
				return <BatteryProfile>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<BatteryProfile>k__BackingField, value))
				{
					<BatteryProfile>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryProfile);
				}
			}
		}

		[JsonProperty("eisDeviceModel")]
		public EisDeviceModel EisDeviceModel
		{
			[CompilerGenerated]
			get
			{
				return <EisDeviceModel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<EisDeviceModel>k__BackingField, value))
				{
					<EisDeviceModel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EisDeviceModel);
				}
			}
		}

		[JsonProperty("keyInfo")]
		public KeyInfo KeyInfo
		{
			[CompilerGenerated]
			get
			{
				return <KeyInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<KeyInfo>k__BackingField, value))
				{
					<KeyInfo>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.KeyInfo);
				}
			}
		}

		[JsonProperty("createdTime")]
		public string CreatedTime
		{
			[CompilerGenerated]
			get
			{
				return <CreatedTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CreatedTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<CreatedTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CreatedTime);
				}
			}
		}

		[JsonProperty("updatedTime")]
		public string UpdatedTime
		{
			[CompilerGenerated]
			get
			{
				return <UpdatedTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UpdatedTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<UpdatedTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UpdatedTime);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class BatteryProfile : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BatteryType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <NominalCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BatchNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Note>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CreatedTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UpdatedTime>k__BackingField;

		[JsonProperty("id")]
		public string Id
		{
			[CompilerGenerated]
			get
			{
				return <Id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Id>k__BackingField, value, StringComparison.Ordinal))
				{
					<Id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Id);
				}
			}
		}

		[JsonProperty("name")]
		public string Name
		{
			[CompilerGenerated]
			get
			{
				return <Name>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Name>k__BackingField, value, StringComparison.Ordinal))
				{
					<Name>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Name);
				}
			}
		}

		[JsonProperty("batteryType")]
		public string BatteryType
		{
			[CompilerGenerated]
			get
			{
				return <BatteryType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BatteryType>k__BackingField, value, StringComparison.Ordinal))
				{
					<BatteryType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryType);
				}
			}
		}

		[JsonProperty("nominalCapacity")]
		public double NominalCapacity
		{
			[CompilerGenerated]
			get
			{
				return <NominalCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<NominalCapacity>k__BackingField == value))
				{
					<NominalCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.NominalCapacity);
				}
			}
		}

		[JsonProperty("batchNumber")]
		public string BatchNumber
		{
			[CompilerGenerated]
			get
			{
				return <BatchNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BatchNumber>k__BackingField, value, StringComparison.Ordinal))
				{
					<BatchNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatchNumber);
				}
			}
		}

		[JsonProperty("note")]
		public string Note
		{
			[CompilerGenerated]
			get
			{
				return <Note>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Note>k__BackingField, value, StringComparison.Ordinal))
				{
					<Note>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Note);
				}
			}
		}

		[JsonProperty("createdTime")]
		public string CreatedTime
		{
			[CompilerGenerated]
			get
			{
				return <CreatedTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CreatedTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<CreatedTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CreatedTime);
				}
			}
		}

		[JsonProperty("updatedTime")]
		public string UpdatedTime
		{
			[CompilerGenerated]
			get
			{
				return <UpdatedTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UpdatedTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<UpdatedTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UpdatedTime);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class KeyInfo : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BatteryCount>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ExcitationCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private FreqRange <FreqRange>k__BackingField;

		[JsonProperty("batteryCount")]
		public int BatteryCount
		{
			[CompilerGenerated]
			get
			{
				return <BatteryCount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BatteryCount>k__BackingField != value)
				{
					<BatteryCount>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryCount);
				}
			}
		}

		[JsonProperty("excitationCurrent")]
		public double ExcitationCurrent
		{
			[CompilerGenerated]
			get
			{
				return <ExcitationCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ExcitationCurrent>k__BackingField == value))
				{
					<ExcitationCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ExcitationCurrent);
				}
			}
		}

		[JsonProperty("freqRange")]
		public FreqRange FreqRange
		{
			[CompilerGenerated]
			get
			{
				return <FreqRange>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<FreqRange>k__BackingField, value))
				{
					<FreqRange>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.FreqRange);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class FreqRange : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Min>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Max>k__BackingField;

		[JsonProperty("min")]
		public double Min
		{
			[CompilerGenerated]
			get
			{
				return <Min>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Min>k__BackingField == value))
				{
					<Min>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Min);
				}
			}
		}

		[JsonProperty("max")]
		public bool Max
		{
			[CompilerGenerated]
			get
			{
				return <Max>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Max>k__BackingField != value)
				{
					<Max>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Max);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class StartTestRequest : BasicStartTest<RequestStartTestDevice>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <BatteryCodeAutoGeneration>k__BackingField;

		[JsonProperty("batteryCodeAutoGeneration")]
		public bool BatteryCodeAutoGeneration
		{
			[CompilerGenerated]
			get
			{
				return <BatteryCodeAutoGeneration>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BatteryCodeAutoGeneration>k__BackingField != value)
				{
					<BatteryCodeAutoGeneration>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryCodeAutoGeneration);
				}
			}
		}
	}
	public class StartTestRespond : BasicStartTest<RespondStartTestDevice>
	{
	}
	public class StepDataRecordRequest : BaseStepRecord
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StartSequenceNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Size>k__BackingField;

		[JsonProperty("startSequenceNumber")]
		public int StartSequenceNumber
		{
			[CompilerGenerated]
			get
			{
				return <StartSequenceNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StartSequenceNumber>k__BackingField != value)
				{
					<StartSequenceNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartSequenceNumber);
				}
			}
		}

		[JsonProperty("size")]
		public int Size
		{
			[CompilerGenerated]
			get
			{
				return <Size>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Size>k__BackingField != value)
				{
					<Size>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Size);
				}
			}
		} = 25000;


		public StepDataRecordRequest(string taskid)
			: base(taskid)
		{
		}
	}
	public class StepDataRespond : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TaskId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<EisStepData> <Data>k__BackingField;

		[JsonProperty("taskId")]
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

		[JsonProperty("data")]
		public List<EisStepData> Data
		{
			[CompilerGenerated]
			get
			{
				return <Data>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Data>k__BackingField, value))
				{
					<Data>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Data);
				}
			}
		} = new List<EisStepData>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EisStepData : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <SequenceNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepSequenceNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Timestamp>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Temperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DateTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <EisNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ElectricPairNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Frequency>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Real>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Imaginary>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Magnitude>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Phase>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EisVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EisCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Cs>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Cp>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Ocv>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsEndpoint>k__BackingField;

		[JsonProperty("sequenceNumber")]
		public int SequenceNumber
		{
			[CompilerGenerated]
			get
			{
				return <SequenceNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<SequenceNumber>k__BackingField != value)
				{
					<SequenceNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SequenceNumber);
				}
			}
		}

		[JsonProperty("stepSequenceNumber")]
		public int StepSequenceNumber
		{
			[CompilerGenerated]
			get
			{
				return <StepSequenceNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepSequenceNumber>k__BackingField != value)
				{
					<StepSequenceNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepSequenceNumber);
				}
			}
		}

		[JsonProperty("timestamp")]
		public double Timestamp
		{
			[CompilerGenerated]
			get
			{
				return <Timestamp>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Timestamp>k__BackingField == value))
				{
					<Timestamp>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Timestamp);
				}
			}
		}

		[JsonProperty("temperature")]
		public double Temperature
		{
			[CompilerGenerated]
			get
			{
				return <Temperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Temperature>k__BackingField == value))
				{
					<Temperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Temperature);
				}
			}
		}

		[JsonProperty("dateTime")]
		public string DateTime
		{
			[CompilerGenerated]
			get
			{
				return <DateTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DateTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<DateTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DateTime);
				}
			}
		}

		[JsonProperty("eisNumber")]
		public int EisNumber
		{
			[CompilerGenerated]
			get
			{
				return <EisNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<EisNumber>k__BackingField != value)
				{
					<EisNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EisNumber);
				}
			}
		}

		[JsonProperty("electricPairNumber")]
		public int ElectricPairNumber
		{
			[CompilerGenerated]
			get
			{
				return <ElectricPairNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ElectricPairNumber>k__BackingField != value)
				{
					<ElectricPairNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ElectricPairNumber);
				}
			}
		}

		[JsonProperty("frequency")]
		public double Frequency
		{
			[CompilerGenerated]
			get
			{
				return <Frequency>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Frequency>k__BackingField == value))
				{
					<Frequency>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Frequency);
				}
			}
		}

		[JsonProperty("real")]
		public double Real
		{
			[CompilerGenerated]
			get
			{
				return <Real>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Real>k__BackingField == value))
				{
					<Real>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RealDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Real);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public double RealDisplay => Math.Round(Real * 1000.0, 3);

		[JsonProperty("imaginary")]
		public double Imaginary
		{
			[CompilerGenerated]
			get
			{
				return <Imaginary>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Imaginary>k__BackingField == value))
				{
					<Imaginary>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ImaginaryDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Imaginary);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public double ImaginaryDisplay => Math.Round(Imaginary * 1000.0, 3);

		[JsonProperty("magnitude")]
		public double Magnitude
		{
			[CompilerGenerated]
			get
			{
				return <Magnitude>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Magnitude>k__BackingField == value))
				{
					<Magnitude>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MagnitudeDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Magnitude);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public double MagnitudeDisplay => Math.Round(Magnitude * 1000.0, 3);

		[JsonProperty("phase")]
		public double Phase
		{
			[CompilerGenerated]
			get
			{
				return <Phase>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Phase>k__BackingField == value))
				{
					<Phase>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Phase);
				}
			}
		}

		[JsonProperty("eisVoltage")]
		public double EisVoltage
		{
			[CompilerGenerated]
			get
			{
				return <EisVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EisVoltage>k__BackingField == value))
				{
					<EisVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EisVoltage);
				}
			}
		}

		[JsonProperty("eisCurrent")]
		public double EisCurrent
		{
			[CompilerGenerated]
			get
			{
				return <EisCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EisCurrent>k__BackingField == value))
				{
					<EisCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EisCurrent);
				}
			}
		}

		[JsonProperty("cs")]
		public double Cs
		{
			[CompilerGenerated]
			get
			{
				return <Cs>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Cs>k__BackingField == value))
				{
					<Cs>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Cs);
				}
			}
		}

		[JsonProperty("cp")]
		public double Cp
		{
			[CompilerGenerated]
			get
			{
				return <Cp>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Cp>k__BackingField == value))
				{
					<Cp>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Cp);
				}
			}
		}

		[JsonProperty("ocv")]
		public double Ocv
		{
			[CompilerGenerated]
			get
			{
				return <Ocv>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Ocv>k__BackingField == value))
				{
					<Ocv>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.OcvDisplay);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Ocv);
				}
			}
		}

		[Newtonsoft.Json.JsonIgnore]
		public double OcvDisplay => Math.Round(Ocv, 5);

		[JsonProperty("isEndpoint")]
		public bool IsEndpoint
		{
			[CompilerGenerated]
			get
			{
				return <IsEndpoint>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsEndpoint>k__BackingField != value)
				{
					<IsEndpoint>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsEndpoint);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public override bool Equals(object obj)
		{
			if (!(obj is EisStepData eisStepData))
			{
				return false;
			}
			return eisStepData.SequenceNumber == SequenceNumber;
		}

		public override int GetHashCode()
		{
			return SequenceNumber.GetHashCode();
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class StepRecordRequest : BaseStepRecord
	{
		public StepRecordRequest(string taskid)
			: base(taskid)
		{
		}
	}
	public class StepRecordRespond : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TaskId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ProjectId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ProjectName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<StepRecord> <Records>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private object <BlockInfoMap>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Done>k__BackingField;

		[JsonProperty("taskId")]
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

		[JsonProperty("projectId")]
		public string ProjectId
		{
			[CompilerGenerated]
			get
			{
				return <ProjectId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ProjectId>k__BackingField, value, StringComparison.Ordinal))
				{
					<ProjectId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProjectId);
				}
			}
		}

		[JsonProperty("projectName")]
		public string ProjectName
		{
			[CompilerGenerated]
			get
			{
				return <ProjectName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ProjectName>k__BackingField, value, StringComparison.Ordinal))
				{
					<ProjectName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProjectName);
				}
			}
		}

		[JsonProperty("records")]
		public List<StepRecord> Records
		{
			[CompilerGenerated]
			get
			{
				return <Records>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Records>k__BackingField, value))
				{
					<Records>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Records);
				}
			}
		} = new List<StepRecord>();


		[JsonProperty("blockInfoMap")]
		public object BlockInfoMap
		{
			[CompilerGenerated]
			get
			{
				return <BlockInfoMap>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<BlockInfoMap>k__BackingField, value))
				{
					<BlockInfoMap>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BlockInfoMap);
				}
			}
		}

		[JsonProperty("done")]
		public bool Done
		{
			[CompilerGenerated]
			get
			{
				return <Done>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Done>k__BackingField != value)
				{
					<Done>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Done);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class StepRecord : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepSequenceNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StartDataSequenceNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private StepParam <StepParam>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ProjectCycleNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BlockNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BlockCycleNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <StepNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <Duration>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <TotalDuration>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StartTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <EndTime>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StartTotalTimestamp>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private EisChargeData <ChargeData>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private EisData <EisData>k__BackingField;

		[JsonProperty("stepSequenceNumber")]
		public int StepSequenceNumber
		{
			[CompilerGenerated]
			get
			{
				return <StepSequenceNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepSequenceNumber>k__BackingField != value)
				{
					<StepSequenceNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepSequenceNumber);
				}
			}
		}

		[JsonProperty("startDataSequenceNumber")]
		public int StartDataSequenceNumber
		{
			[CompilerGenerated]
			get
			{
				return <StartDataSequenceNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StartDataSequenceNumber>k__BackingField != value)
				{
					<StartDataSequenceNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartDataSequenceNumber);
				}
			}
		}

		[JsonProperty("stepName")]
		public string StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		[JsonProperty("stepType")]
		public string StepType
		{
			[CompilerGenerated]
			get
			{
				return <StepType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepType>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepType);
				}
			}
		}

		[JsonProperty("stepParam")]
		public StepParam StepParam
		{
			[CompilerGenerated]
			get
			{
				return <StepParam>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<StepParam>k__BackingField, value))
				{
					<StepParam>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepParam);
				}
			}
		}

		[JsonProperty("projectCycleNumber")]
		public int ProjectCycleNumber
		{
			[CompilerGenerated]
			get
			{
				return <ProjectCycleNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ProjectCycleNumber>k__BackingField != value)
				{
					<ProjectCycleNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProjectCycleNumber);
				}
			}
		}

		[JsonProperty("blockNumber")]
		public int BlockNumber
		{
			[CompilerGenerated]
			get
			{
				return <BlockNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BlockNumber>k__BackingField != value)
				{
					<BlockNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BlockNumber);
				}
			}
		}

		[JsonProperty("blockCycleNumber")]
		public int BlockCycleNumber
		{
			[CompilerGenerated]
			get
			{
				return <BlockCycleNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BlockCycleNumber>k__BackingField != value)
				{
					<BlockCycleNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BlockCycleNumber);
				}
			}
		}

		[JsonProperty("stepNumber")]
		public int StepNumber
		{
			[CompilerGenerated]
			get
			{
				return <StepNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepNumber>k__BackingField != value)
				{
					<StepNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepNumber);
				}
			}
		}

		[JsonProperty("duration")]
		public int Duration
		{
			[CompilerGenerated]
			get
			{
				return <Duration>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Duration>k__BackingField != value)
				{
					<Duration>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Duration);
				}
			}
		}

		[JsonProperty("totalDuration")]
		public int TotalDuration
		{
			[CompilerGenerated]
			get
			{
				return <TotalDuration>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<TotalDuration>k__BackingField != value)
				{
					<TotalDuration>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TotalDuration);
				}
			}
		}

		[JsonProperty("startTime")]
		public string StartTime
		{
			[CompilerGenerated]
			get
			{
				return <StartTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StartTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<StartTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTime);
				}
			}
		}

		[JsonProperty("endTime")]
		public string EndTime
		{
			[CompilerGenerated]
			get
			{
				return <EndTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<EndTime>k__BackingField, value, StringComparison.Ordinal))
				{
					<EndTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndTime);
				}
			}
		}

		[JsonProperty("startTotalTimestamp")]
		public double StartTotalTimestamp
		{
			[CompilerGenerated]
			get
			{
				return <StartTotalTimestamp>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StartTotalTimestamp>k__BackingField == value))
				{
					<StartTotalTimestamp>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartTotalTimestamp);
				}
			}
		}

		[JsonProperty("chargeData")]
		public EisChargeData ChargeData
		{
			[CompilerGenerated]
			get
			{
				return <ChargeData>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChargeData>k__BackingField, value))
				{
					<ChargeData>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeData);
				}
			}
		}

		[JsonProperty("eisData")]
		public EisData EisData
		{
			[CompilerGenerated]
			get
			{
				return <EisData>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<EisData>k__BackingField, value))
				{
					<EisData>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EisData);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class StepParam : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ExcitationCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SampleMode <SampleMode>k__BackingField;

		[JsonProperty("excitationCurrent")]
		public double ExcitationCurrent
		{
			[CompilerGenerated]
			get
			{
				return <ExcitationCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ExcitationCurrent>k__BackingField == value))
				{
					<ExcitationCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ExcitationCurrent);
				}
			}
		}

		[JsonProperty("sampleMode")]
		public SampleMode SampleMode
		{
			[CompilerGenerated]
			get
			{
				return <SampleMode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<SampleMode>k__BackingField, value))
				{
					<SampleMode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SampleMode);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SampleMode : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <AuxChannel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsCurrentStable>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsVoltageStable>k__BackingField;

		[JsonProperty("auxChannel")]
		public int AuxChannel
		{
			[CompilerGenerated]
			get
			{
				return <AuxChannel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<AuxChannel>k__BackingField != value)
				{
					<AuxChannel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AuxChannel);
				}
			}
		}

		[JsonProperty("isCurrentStable")]
		public bool IsCurrentStable
		{
			[CompilerGenerated]
			get
			{
				return <IsCurrentStable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsCurrentStable>k__BackingField != value)
				{
					<IsCurrentStable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsCurrentStable);
				}
			}
		}

		[JsonProperty("isVoltageStable")]
		public bool IsVoltageStable
		{
			[CompilerGenerated]
			get
			{
				return <IsVoltageStable>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsVoltageStable>k__BackingField != value)
				{
					<IsVoltageStable>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsVoltageStable);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EisChargeData : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Capacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Energy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StartVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EndVoltage>k__BackingField;

		[JsonProperty("capacity")]
		public double Capacity
		{
			[CompilerGenerated]
			get
			{
				return <Capacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Capacity>k__BackingField == value))
				{
					<Capacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Capacity);
				}
			}
		}

		[JsonProperty("energy")]
		public double Energy
		{
			[CompilerGenerated]
			get
			{
				return <Energy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Energy>k__BackingField == value))
				{
					<Energy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Energy);
				}
			}
		}

		[JsonProperty("startVoltage")]
		public double StartVoltage
		{
			[CompilerGenerated]
			get
			{
				return <StartVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StartVoltage>k__BackingField == value))
				{
					<StartVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartVoltage);
				}
			}
		}

		[JsonProperty("endVoltage")]
		public double EndVoltage
		{
			[CompilerGenerated]
			get
			{
				return <EndVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EndVoltage>k__BackingField == value))
				{
					<EndVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EndVoltage);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class EisData : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <EisNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ElectricPairNumber>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Frequency>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Real>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Imaginary>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Magnitude>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Phase>k__BackingField;

		[JsonProperty("eisNumber")]
		public double EisNumber
		{
			[CompilerGenerated]
			get
			{
				return <EisNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<EisNumber>k__BackingField == value))
				{
					<EisNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.EisNumber);
				}
			}
		}

		[JsonProperty("electricPairNumber")]
		public double ElectricPairNumber
		{
			[CompilerGenerated]
			get
			{
				return <ElectricPairNumber>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ElectricPairNumber>k__BackingField == value))
				{
					<ElectricPairNumber>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ElectricPairNumber);
				}
			}
		}

		[JsonProperty("frequency")]
		public double Frequency
		{
			[CompilerGenerated]
			get
			{
				return <Frequency>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Frequency>k__BackingField == value))
				{
					<Frequency>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Frequency);
				}
			}
		}

		[JsonProperty("real")]
		public double Real
		{
			[CompilerGenerated]
			get
			{
				return <Real>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Real>k__BackingField == value))
				{
					<Real>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Real);
				}
			}
		}

		[JsonProperty("imaginary")]
		public double Imaginary
		{
			[CompilerGenerated]
			get
			{
				return <Imaginary>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Imaginary>k__BackingField == value))
				{
					<Imaginary>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Imaginary);
				}
			}
		}

		[JsonProperty("magnitude")]
		public double Magnitude
		{
			[CompilerGenerated]
			get
			{
				return <Magnitude>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Magnitude>k__BackingField == value))
				{
					<Magnitude>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Magnitude);
				}
			}
		}

		[JsonProperty("phase")]
		public double Phase
		{
			[CompilerGenerated]
			get
			{
				return <Phase>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Phase>k__BackingField == value))
				{
					<Phase>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Phase);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.ArrayExtensions
{
	public static class ArrayExtensions
	{
		public static void ForEach(this Array array, Action<Array, int[]> action)
		{
			if (array.LongLength != 0)
			{
				ArrayTraverse arrayTraverse = new ArrayTraverse(array);
				do
				{
					action(array, arrayTraverse.Position);
				}
				while (arrayTraverse.Step());
			}
		}
	}
	internal class ArrayTraverse
	{
		public int[] Position;

		private int[] maxLengths;

		public ArrayTraverse(Array array)
		{
			maxLengths = new int[array.Rank];
			for (int i = 0; i < array.Rank; i++)
			{
				maxLengths[i] = array.GetLength(i) - 1;
			}
			Position = new int[array.Rank];
		}

		public bool Step()
		{
			for (int i = 0; i < Position.Length; i++)
			{
				if (Position[i] < maxLengths[i])
				{
					Position[i]++;
					for (int j = 0; j < i; j++)
					{
						Position[j] = 0;
					}
					return true;
				}
			}
			return false;
		}
	}
}
namespace Entity.Config
{
	public class BatteryServiceAddress
	{
		public string BaseAddress { get; set; }

		public int Port { get; set; }
	}
	public class DbConfig
	{
		public string EolConnectionString { get; set; }

		public string ChargeConnectionString { get; set; }
	}
	public class LocalAddress
	{
		public string BaseAddress { get; set; }

		public int Port { get; set; }

		public string Address => $"{BaseAddress}:{Port}";
	}
	public class ChargeServiceAddress : LocalAddress
	{
	}
	public class SystemplatformAddress : LocalAddress
	{
	}
	public class SysConfig
	{
		public string ChargeSeries { get; set; }
	}
}
namespace Entity.Charge
{
	public class ChargeTransmitDataModel : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeTransmitDataType <DataType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ResultOfExecution <ResultOfExecution>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Dictionary<string, string> <TransmitData>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <JsonData>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Msg>k__BackingField;

		public ChargeTransmitDataType DataType
		{
			[CompilerGenerated]
			get
			{
				return <DataType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<DataType>k__BackingField != value)
				{
					<DataType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataType);
				}
			}
		}

		public ResultOfExecution ResultOfExecution
		{
			[CompilerGenerated]
			get
			{
				return <ResultOfExecution>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ResultOfExecution>k__BackingField, value))
				{
					<ResultOfExecution>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ResultOfExecution);
				}
			}
		}

		public Dictionary<string, string> TransmitData
		{
			[CompilerGenerated]
			get
			{
				return <TransmitData>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<TransmitData>k__BackingField, value))
				{
					<TransmitData>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TransmitData);
				}
			}
		} = new Dictionary<string, string>();


		public string JsonData
		{
			[CompilerGenerated]
			get
			{
				return <JsonData>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<JsonData>k__BackingField, value, StringComparison.Ordinal))
				{
					<JsonData>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.JsonData);
				}
			}
		}

		public string Msg
		{
			[CompilerGenerated]
			get
			{
				return <Msg>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Msg>k__BackingField, value, StringComparison.Ordinal))
				{
					<Msg>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Msg);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ResultOfExecution : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ExecutionCommand>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <IsSuccessfully>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Message>k__BackingField;

		public string ExecutionCommand
		{
			[CompilerGenerated]
			get
			{
				return <ExecutionCommand>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ExecutionCommand>k__BackingField, value, StringComparison.Ordinal))
				{
					<ExecutionCommand>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ExecutionCommand);
				}
			}
		}

		public bool IsSuccessfully
		{
			[CompilerGenerated]
			get
			{
				return <IsSuccessfully>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<IsSuccessfully>k__BackingField != value)
				{
					<IsSuccessfully>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsSuccessfully);
				}
			}
		}

		public string Message
		{
			[CompilerGenerated]
			get
			{
				return <Message>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Message>k__BackingField, value, StringComparison.Ordinal))
				{
					<Message>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Message);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class GlobalCondition
	{
		public class GlobalConditionItem
		{
			public string Key { get; set; }

			public string Value { get; set; }

			public bool UpperLimit { get; set; }

			public bool Enable { get; set; }
		}

		public List<GlobalConditionItem> GlobalConditionItems { get; set; } = new List<GlobalConditionItem>
		{
			new GlobalConditionItem
			{
				Key = "Volt_UpperLimit",
				UpperLimit = true
			},
			new GlobalConditionItem
			{
				Key = "Volt_LowerLimit"
			},
			new GlobalConditionItem
			{
				Key = "Curr_UpperLimit",
				UpperLimit = true
			},
			new GlobalConditionItem
			{
				Key = "Curr_LowerLimit"
			},
			new GlobalConditionItem
			{
				Key = "Power_UpperLimit",
				UpperLimit = true
			},
			new GlobalConditionItem
			{
				Key = "Power_LowerLimit"
			},
			new GlobalConditionItem
			{
				Key = "VoltFall_CC"
			},
			new GlobalConditionItem
			{
				Key = "VoltRamp_CCD"
			},
			new GlobalConditionItem
			{
				Key = "CurrRamp_CV"
			},
			new GlobalConditionItem
			{
				Key = "Volt_RampLimit",
				UpperLimit = true
			},
			new GlobalConditionItem
			{
				Key = "Volt_FallLimit"
			},
			new GlobalConditionItem
			{
				Key = "Capacity_UpperLimit_Charge",
				UpperLimit = true
			},
			new GlobalConditionItem
			{
				Key = "Capacity_UpperLimit_Discharge",
				UpperLimit = true
			},
			new GlobalConditionItem
			{
				Key = "Capacity_UpperLimit_Cycle",
				UpperLimit = true
			}
		};

	}
}
namespace Entity.Charge.SX
{
	public class SxChargeDispalyViewModel_Scheme : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BlockId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<MountCanDevice> <MountCanDevices>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<ChargeInstructionCondition> <ChargeInstructionConditions>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SxChargeScheme <SxChargeScheme>k__BackingField;

		public string BlockId
		{
			[CompilerGenerated]
			get
			{
				return <BlockId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BlockId>k__BackingField, value, StringComparison.Ordinal))
				{
					<BlockId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BlockId);
				}
			}
		}

		public ObservableCollection<MountCanDevice> MountCanDevices
		{
			[CompilerGenerated]
			get
			{
				return <MountCanDevices>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<MountCanDevices>k__BackingField, value))
				{
					<MountCanDevices>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MountCanDevices);
				}
			}
		} = new ObservableCollection<MountCanDevice>();


		public ObservableCollection<ChargeInstructionCondition> ChargeInstructionConditions
		{
			[CompilerGenerated]
			get
			{
				return <ChargeInstructionConditions>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChargeInstructionConditions>k__BackingField, value))
				{
					<ChargeInstructionConditions>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeInstructionConditions);
				}
			}
		} = new ObservableCollection<ChargeInstructionCondition>();


		public SxChargeScheme SxChargeScheme
		{
			[CompilerGenerated]
			get
			{
				return <SxChargeScheme>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<SxChargeScheme>k__BackingField, value))
				{
					<SxChargeScheme>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SxChargeScheme);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SxChargeDisplayViewModel_SchemeIndex : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BlockId>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <SchemeName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Category>k__BackingField;

		public string BlockId
		{
			[CompilerGenerated]
			get
			{
				return <BlockId>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BlockId>k__BackingField, value, StringComparison.Ordinal))
				{
					<BlockId>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BlockId);
				}
			}
		}

		public string SchemeName
		{
			[CompilerGenerated]
			get
			{
				return <SchemeName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<SchemeName>k__BackingField, value, StringComparison.Ordinal))
				{
					<SchemeName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SchemeName);
				}
			}
		}

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return <Category>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Category>k__BackingField, value, StringComparison.Ordinal))
				{
					<Category>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Category);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
}
namespace Entity.Charge.SX.TypeEnum
{
	public enum ChargeStepType
	{
		CC = 1,
		CV = 2,
		CP = 3,
		CC_CV = 4,
		CC_D = 5,
		CV_D = 6,
		CP_D = 7,
		CC_CV_D = 8,
		Pulse = 10,
		Shelve = 11,
		Cycle = 12,
		CurveSlope = 14,
		DCIR = 17,
		Pause = 21,
		Finish = 255
	}
	public enum CutParaType
	{
		主通道条件,
		辅助通道条件,
		BMS数据条件,
		自定义参数,
		用户自定义条件,
		第三方设备参数
	}
	public enum MainCutParaType
	{
		Stepruntime = 1,
		Voltage = 2,
		Current = 3,
		Capacity = 4,
		Energy = 5,
		NegativeVoltageIncrement = 10,
		AccumulatedChargingCapacity = 49,
		AccumulatedDischargingCapacity = 50,
		AccumulatedChargingEnergy = 51,
		AccumulatedDischargingEnergy = 52,
		TotalTime = 61
	}
	public enum CutLogicType
	{
		OR = 1,
		AND
	}
	public enum StepNextType
	{
		Next = 0,
		End = 1,
		Protect = 2,
		Step = 3,
		Pause = 5,
		Instruction = 255
	}
	public enum GloProName
	{
		总容量过充 = 1,
		总容量过放,
		电压上限,
		电压下限,
		电流上限,
		电流下限,
		功率上限,
		功率下限
	}
	public enum CutSignType
	{
		[EnumMember(Value = ">")]
		大于 = 1,
		[EnumMember(Value = "<")]
		小于,
		[EnumMember(Value = ">=")]
		大于等于,
		[EnumMember(Value = "<=")]
		小于等于,
		[EnumMember(Value = "=")]
		等于
	}
	public enum GloProGoto
	{
		保护 = 1
	}
}
namespace Entity.Charge.SX.SxRealDataModel
{
	public class SxAuxRealData
	{
		public string Adrr { get; set; }

		public string Chid { get; set; }

		public int VNum { get; set; }

		public List<double> AuxV { get; set; }

		public int TNum { get; set; }

		public List<double> AuxT { get; set; }
	}
	public class SxBasicRealData
	{
		public string adrr { get; set; }

		public List<List<object>> data { get; set; }

		public List<SxRealTimeData> ConvertToRealTimeDatas(string sHost)
		{
			List<SxRealTimeData> list = new List<SxRealTimeData>();
			foreach (List<object> datum in data)
			{
				try
				{
					SxRealTimeData sxRealTimeData = new SxRealTimeData();
					sxRealTimeData.Adrr = adrr;
					sxRealTimeData.masterIp = sHost;
					sxRealTimeData.Channel = Convert.ToString(datum[0]);
					sxRealTimeData.Status = Convert.ToInt32(datum[1]);
					sxRealTimeData.Starttime = Convert.ToDouble(datum[2]);
					sxRealTimeData.Stepruntime = Convert.ToDouble(datum[3]);
					sxRealTimeData.Runtime = Convert.ToDouble(datum[4]);
					sxRealTimeData.Cycleid = Convert.ToInt32(datum[5]);
					sxRealTimeData.Stepid = Convert.ToInt32(datum[6]);
					sxRealTimeData.Stepnum = Convert.ToInt32(datum[7]);
					sxRealTimeData.Stepname = Convert.ToInt32(datum[8]);
					sxRealTimeData.Voltage = Convert.ToDouble(datum[9]);
					sxRealTimeData.Current = Convert.ToDouble(datum[10]);
					sxRealTimeData.Temperature = Convert.ToDouble(datum[11]);
					sxRealTimeData.Capacity = Convert.ToDouble(datum[12]);
					sxRealTimeData.Energy = Convert.ToDouble(datum[13]);
					sxRealTimeData.Resistance = Convert.ToDouble(datum[14]);
					sxRealTimeData.CycChagerCapacity = Convert.ToDouble(datum[15]);
					sxRealTimeData.CycChagerEnergy = Convert.ToDouble(datum[16]);
					sxRealTimeData.CycDischagerCapacity = Convert.ToDouble(datum[17]);
					sxRealTimeData.CycDischagerEnergy = Convert.ToDouble(datum[18]);
					sxRealTimeData.Dcalarm = Convert.ToInt64(datum[19]);
					sxRealTimeData.Acalarm = Convert.ToInt64(datum[20]);
					list.Add(sxRealTimeData);
				}
				catch (Exception)
				{
				}
			}
			return list;
		}

		public List<SxAuxRealData> ConvertToAuxRealDatas()
		{
			List<SxAuxRealData> list = new List<SxAuxRealData>();
			try
			{
				foreach (List<object> datum in data)
				{
					SxAuxRealData sxAuxRealData = new SxAuxRealData();
					sxAuxRealData.Adrr = adrr;
					sxAuxRealData.Chid = Convert.ToString(datum[0]);
					sxAuxRealData.VNum = Convert.ToInt32(datum[1]);
					sxAuxRealData.AuxV = JsonConvert.DeserializeObject<List<double>>(datum[2].ToString());
					sxAuxRealData.TNum = Convert.ToInt32(datum[3]);
					sxAuxRealData.AuxT = JsonConvert.DeserializeObject<List<double>>(datum[4].ToString());
					list.Add(sxAuxRealData);
				}
			}
			catch (Exception)
			{
			}
			return list;
		}

		public List<SxBmsRealData> ConvertToBmsRealDatas()
		{
			List<SxBmsRealData> list = new List<SxBmsRealData>();
			try
			{
				foreach (List<object> datum in data)
				{
					SxBmsRealData sxBmsRealData = new SxBmsRealData();
					sxBmsRealData.adrr = adrr;
					sxBmsRealData.channel = datum[0].ToString();
					List<List<string>> list2 = JsonConvert.DeserializeObject<List<List<string>>>(datum[1].ToString());
					for (int i = 0; i < list2.Count; i++)
					{
						sxBmsRealData.bmsDatas.Add(new SxBmsDataDetail
						{
							ParaName = list2[i][0],
							ParaValue = list2[i][1]
						});
					}
					list.Add(sxBmsRealData);
				}
			}
			catch (Exception)
			{
			}
			return list;
		}
	}
	public class SxBmsRealData
	{
		public string adrr { get; set; }

		public string channel { get; set; }

		public List<SxBmsDataDetail> bmsDatas { get; set; } = new List<SxBmsDataDetail>();

	}
	public class SxBmsDataDetail
	{
		public string ParaName { get; set; }

		public string ParaValue { get; set; }
	}
	public class SxDcirRealData
	{
		public string masterIp { get; set; }

		public string adrr { get; set; }

		public string channel { get; set; }

		public string dcirResult { get; set; }
	}
	public class SxRealTimeData
	{
		public int tag { get; set; }

		public string masterIp { get; set; }

		public string Adrr { get; set; }

		public string Channel { get; set; }

		public int Status { get; set; }

		public double Starttime { get; set; }

		public double Stepruntime { get; set; }

		public double Runtime { get; set; }

		public int Cycleid { get; set; }

		public int Stepid { get; set; }

		public int Stepnum { get; set; }

		public int Stepname { get; set; }

		public double Voltage { get; set; }

		public double Current { get; set; }

		public double Temperature { get; set; }

		public double Capacity { get; set; }

		public double Energy { get; set; }

		public double Resistance { get; set; }

		public long Acalarm { get; set; }

		public long Dcalarm { get; set; }

		public double CycChagerCapacity { get; set; }

		public double CycDischagerCapacity { get; set; }

		public double CycChagerEnergy { get; set; }

		public double CycDischagerEnergy { get; set; }
	}
	public class SxRealVoltData
	{
		public string masterIp { get; set; }

		public string adrr { get; set; }

		public string channel { get; set; }

		public double voltResult { get; set; }
	}
}
namespace Entity.Charge.SX.SxModel
{
	public class SxChargeDataExchange
	{
		public string Cmd { get; set; }

		public string Jstring { get; set; }
	}
	public class SxChargeStepInfo
	{
		public List<ChargeStepType> Steps { get; set; }

		public string DataGuid { get; set; }

		public string StepGuid { get; set; }

		public string Addr { get; set; }

		public string Channel { get; set; }
	}
	public class SxDeviceInfo
	{
		public string MasterIp { get; set; }

		public string Addr { get; set; }

		public string Chanel { get; set; }

		public ObservableCollection<SxChargeStep> LstepInfo { get; set; }

		public string StepFilePath { get; set; }

		public string Remark { get; set; }

		public int StartStep { get; set; }

		public string BarCode { get; set; }

		public string Operator { get; set; }

		public ObservableCollection<SxGlobalCondition> GlobalCondition { get; set; }

		public string DataPath { get; set; }

		public List<string> FileNameSet { get; set; }

		public string StepName { get; set; }

		public List<CustomVariable> LCustomVariable { get; set; }

		public override bool Equals(object obj)
		{
			if (!(obj is SxDeviceInfo sxDeviceInfo))
			{
				return false;
			}
			return sxDeviceInfo.MasterIp == MasterIp && sxDeviceInfo.Addr == Addr && sxDeviceInfo.Chanel == Chanel;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(MasterIp, Addr, Chanel);
		}
	}
	public class CustomVariable
	{
		public string VarParaName { get; set; }

		public string VarParaValue { get; set; }

		public int StepId { get; set; }

		public string Unit { get; set; }

		public int CycleId { get; set; }
	}
	public class SxResultOfExecution
	{
		public string MasterIp { get; set; }

		public string Adrr { get; set; }

		public string Channel { get; set; }

		public bool IsOK { get; set; }

		public string Message { get; set; }

		[Newtonsoft.Json.JsonIgnore]
		public string CMD { get; set; }
	}
}
namespace Entity.Charge.SX.SxChargeSchemeModel
{
	public class SxChargeScheme : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Barcode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<SxChargeStep> <Steps>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private GlobalCondition <GlobalCondition>k__BackingField;

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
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

		public ObservableCollection<SxChargeStep> Steps
		{
			[CompilerGenerated]
			get
			{
				return <Steps>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Steps>k__BackingField, value))
				{
					<Steps>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Steps);
				}
			}
		} = new ObservableCollection<SxChargeStep>();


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
		} = new GlobalCondition();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SxChargeStep : ChargeStepAbstract
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeStepType? <StepNameType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<SxChargeStepParameter> <StepPara>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ObservableCollection<SxCutContditionParameter> <CutConditionPara>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TimeInterval>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <VoltageInterval>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <CurrentInterval>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <SpecialStep>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Executed>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CycleCount>k__BackingField;

		public ChargeStepType? StepNameType
		{
			[CompilerGenerated]
			get
			{
				return <StepNameType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!Nullable.Equals(<StepNameType>k__BackingField, value))
				{
					<StepNameType>k__BackingField = value;
					OnStepNameTypeChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepNameType);
				}
			}
		}

		public ObservableCollection<SxChargeStepParameter> StepPara
		{
			[CompilerGenerated]
			get
			{
				return <StepPara>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<StepPara>k__BackingField, value))
				{
					<StepPara>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepPara);
				}
			}
		}

		public ObservableCollection<SxCutContditionParameter> CutConditionPara
		{
			[CompilerGenerated]
			get
			{
				return <CutConditionPara>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<CutConditionPara>k__BackingField, value))
				{
					<CutConditionPara>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CutConditionPara);
				}
			}
		} = new ObservableCollection<SxCutContditionParameter>();


		public string TimeInterval
		{
			[CompilerGenerated]
			get
			{
				return <TimeInterval>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TimeInterval>k__BackingField, value, StringComparison.Ordinal))
				{
					<TimeInterval>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TimeInterval);
				}
			}
		}

		public string VoltageInterval
		{
			[CompilerGenerated]
			get
			{
				return <VoltageInterval>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<VoltageInterval>k__BackingField, value, StringComparison.Ordinal))
				{
					<VoltageInterval>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VoltageInterval);
				}
			}
		}

		public string CurrentInterval
		{
			[CompilerGenerated]
			get
			{
				return <CurrentInterval>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<CurrentInterval>k__BackingField, value, StringComparison.Ordinal))
				{
					<CurrentInterval>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentInterval);
				}
			}
		}

		[BsonIgnore]
		public bool SpecialStep
		{
			[CompilerGenerated]
			get
			{
				return <SpecialStep>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<SpecialStep>k__BackingField != value)
				{
					<SpecialStep>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SpecialStep);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public bool Executed
		{
			[CompilerGenerated]
			get
			{
				return <Executed>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Executed>k__BackingField != value)
				{
					<Executed>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Executed);
				}
			}
		}

		[BsonIgnore]
		[Newtonsoft.Json.JsonIgnore]
		public int CycleCount
		{
			[CompilerGenerated]
			get
			{
				return <CycleCount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CycleCount>k__BackingField != value)
				{
					<CycleCount>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CycleCount);
				}
			}
		} = 1;


		private void OnStepNameTypeChanged()
		{
			if (StepNameType.HasValue)
			{
				SpecialStep = StepNameType.GetValueOrDefault() == ChargeStepType.Pulse || StepNameType.GetValueOrDefault() == ChargeStepType.CurveSlope || StepNameType.GetValueOrDefault() == ChargeStepType.DCIR;
				if (ConstValue.SxStepParameterComparison.TryGetValue((int)StepNameType.Value, out var value))
				{
					StepPara = value.DeepClone<ObservableCollection<SxChargeStepParameter>>();
				}
				else
				{
					StepPara = null;
				}
			}
		}
	}
	public class SxChargeStepParameter
	{
		public string StepName { get; set; }

		public int StepValue { get; set; }

		public string ParaName { get; set; }

		public double? ParaValue { get; set; }

		public string Unit { get; set; }

		public int ParaType { get; set; }
	}
	public class SxCutContditionParameter : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CutParaType <CutParaType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <MainCutPara>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value1>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value2>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Value3>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CutLogicType <CutLogic>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CutSignType <CutSign>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private StepNextType <StepNext>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ChargeInstruction <Instruction>k__BackingField;

		public CutParaType CutParaType
		{
			[CompilerGenerated]
			get
			{
				return <CutParaType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CutParaType>k__BackingField != value)
				{
					<CutParaType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CutParaType);
				}
			}
		}

		public string MainCutPara
		{
			[CompilerGenerated]
			get
			{
				return <MainCutPara>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<MainCutPara>k__BackingField, value, StringComparison.Ordinal))
				{
					<MainCutPara>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.MainCutPara);
				}
			}
		}

		public string Value1
		{
			[CompilerGenerated]
			get
			{
				return <Value1>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value1>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value1>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value1);
				}
			}
		}

		public string Value2
		{
			[CompilerGenerated]
			get
			{
				return <Value2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value2>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value2>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value2);
				}
			}
		}

		public string Value3
		{
			[CompilerGenerated]
			get
			{
				return <Value3>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Value3>k__BackingField, value, StringComparison.Ordinal))
				{
					<Value3>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Value3);
				}
			}
		}

		public CutLogicType CutLogic
		{
			[CompilerGenerated]
			get
			{
				return <CutLogic>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CutLogic>k__BackingField != value)
				{
					<CutLogic>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CutLogic);
				}
			}
		}

		public CutSignType CutSign
		{
			[CompilerGenerated]
			get
			{
				return <CutSign>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CutSign>k__BackingField != value)
				{
					<CutSign>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CutSign);
				}
			}
		}

		public StepNextType StepNext
		{
			[CompilerGenerated]
			get
			{
				return <StepNext>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<StepNext>k__BackingField != value)
				{
					<StepNext>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepNext);
				}
			}
		}

		public ChargeInstruction Instruction
		{
			[CompilerGenerated]
			get
			{
				return <Instruction>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Instruction>k__BackingField, value))
				{
					<Instruction>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Instruction);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SxGlobalCondition
	{
		public GloProName ConditionName { get; set; }

		public CutSignType Sign { get; set; }

		public List<string> Values { get; set; }

		public GloProGoto GloProGoto { get; set; }
	}
}
namespace Entity.Charge.SxProtocol
{
	public class ChanInit
	{
		public short ChanNum { get; set; } = 1;


		public double ChargeCapacity { get; set; } = 0.0;


		public double DischargeCapacity { get; set; } = 0.0;


		public double ChargeEnergy { get; set; } = 0.0;


		public double DischargeEnergy { get; set; } = 0.0;


		public double Cut_V_UperLimit { get; set; } = double.MaxValue;


		public double Cut_V_LowerLimit { get; set; } = double.MinValue;


		public double Cut_C_UperLimit { get; set; } = double.MaxValue;


		public double Cut_C_LowerLimit { get; set; } = double.MinValue;


		public double Cut_ChargeCapacity { get; set; } = double.MaxValue;


		public double Cut_DischargeCapacity { get; set; } = double.MinValue;


		public double Cut_ChageEnergy { get; set; } = double.MaxValue;


		public double Cut_DischageEnergy { get; set; } = double.MaxValue;


		public List<byte> Protocol
		{
			get
			{
				List<byte> list = new List<byte>(new List<byte>(BitConverter.GetBytes((short)12315)));
				list.AddRange(BitConverter.GetBytes((short)1));
				list.AddRange(BitConverter.GetBytes(ChanNum));
				list.AddRange(BitConverter.GetBytes((short)112));
				list.AddRange(BitConverter.GetBytes(0.0));
				list.AddRange(BitConverter.GetBytes(ChargeCapacity));
				list.AddRange(BitConverter.GetBytes(DischargeCapacity));
				list.AddRange(BitConverter.GetBytes(double.MaxValue));
				list.AddRange(BitConverter.GetBytes(Cut_V_UperLimit));
				list.AddRange(BitConverter.GetBytes(Cut_V_LowerLimit));
				list.AddRange(BitConverter.GetBytes(Cut_C_UperLimit));
				list.AddRange(BitConverter.GetBytes(Cut_C_LowerLimit));
				list.AddRange(BitConverter.GetBytes(Cut_ChargeCapacity));
				list.AddRange(BitConverter.GetBytes(Cut_DischargeCapacity));
				list.AddRange(BitConverter.GetBytes(ChargeEnergy));
				list.AddRange(BitConverter.GetBytes(DischargeEnergy));
				list.AddRange(BitConverter.GetBytes(double.MaxValue));
				list.AddRange(BitConverter.GetBytes(double.MaxValue));
				return list;
			}
		}

		public ChanInit()
		{
		}

		public ChanInit(short chan)
		{
			ChanNum = chan;
		}
	}
	public class ChargeStep : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <StepName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private short <ChanCount>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<short> <ChanNumList>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <V_UperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <V_LowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <C_UperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <C_LowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <P_UperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <P_LowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ProtocolCmdCode <ProtocolCmdCode>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SxEquipmentWorkModel <WorkModel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private short <ParameterCount>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <WorkValue>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Amplitude>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <DoWork>k__BackingField;

		public string StepName
		{
			[CompilerGenerated]
			get
			{
				return <StepName>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<StepName>k__BackingField, value, StringComparison.Ordinal))
				{
					<StepName>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepName);
				}
			}
		}

		public short ChanCount
		{
			[CompilerGenerated]
			get
			{
				return <ChanCount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChanCount>k__BackingField != value)
				{
					<ChanCount>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanCount);
				}
			}
		} = 1;


		public List<short> ChanNumList
		{
			[CompilerGenerated]
			get
			{
				return <ChanNumList>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<ChanNumList>k__BackingField, value))
				{
					<ChanNumList>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChanNumList);
				}
			}
		} = new List<short>();


		public double V_UperLimit
		{
			[CompilerGenerated]
			get
			{
				return <V_UperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<V_UperLimit>k__BackingField == value))
				{
					<V_UperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.V_UperLimit);
				}
			}
		}

		public double V_LowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <V_LowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<V_LowerLimit>k__BackingField == value))
				{
					<V_LowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.V_LowerLimit);
				}
			}
		}

		public double C_UperLimit
		{
			[CompilerGenerated]
			get
			{
				return <C_UperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<C_UperLimit>k__BackingField == value))
				{
					<C_UperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.C_UperLimit);
				}
			}
		}

		public double C_LowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <C_LowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<C_LowerLimit>k__BackingField == value))
				{
					<C_LowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.C_LowerLimit);
				}
			}
		}

		public double P_UperLimit
		{
			[CompilerGenerated]
			get
			{
				return <P_UperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<P_UperLimit>k__BackingField == value))
				{
					<P_UperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.P_UperLimit);
				}
			}
		}

		public double P_LowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <P_LowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<P_LowerLimit>k__BackingField == value))
				{
					<P_LowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.P_LowerLimit);
				}
			}
		}

		public ProtocolCmdCode ProtocolCmdCode
		{
			[CompilerGenerated]
			get
			{
				return <ProtocolCmdCode>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ProtocolCmdCode>k__BackingField != value)
				{
					<ProtocolCmdCode>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ProtocolCmdCode);
				}
			}
		} = ProtocolCmdCode.DCParameterSet;


		public SxEquipmentWorkModel WorkModel
		{
			[CompilerGenerated]
			get
			{
				return <WorkModel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<WorkModel>k__BackingField != value)
				{
					<WorkModel>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					OnWorkModelChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WorkModel);
				}
			}
		}

		public short ParameterCount
		{
			[CompilerGenerated]
			get
			{
				return <ParameterCount>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ParameterCount>k__BackingField != value)
				{
					<ParameterCount>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ParameterCount);
				}
			}
		} = 9;


		public double WorkValue
		{
			[CompilerGenerated]
			get
			{
				return <WorkValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<WorkValue>k__BackingField == value))
				{
					<WorkValue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WorkValue);
				}
			}
		}

		public double Amplitude
		{
			[CompilerGenerated]
			get
			{
				return <Amplitude>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Amplitude>k__BackingField == value))
				{
					<Amplitude>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Amplitude);
				}
			}
		}

		public bool DoWork
		{
			[CompilerGenerated]
			get
			{
				return <DoWork>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<DoWork>k__BackingField != value)
				{
					<DoWork>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DoWork);
				}
			}
		}

		public List<byte> Protocol
		{
			get
			{
				List<byte> list = new List<byte>(BitConverter.GetBytes((short)ProtocolCmdCode));
				ChanCount = (short)ChanNumList.Count;
				list.AddRange(BitConverter.GetBytes(ChanCount));
				foreach (short chanNum in ChanNumList)
				{
					list.AddRange(BitConverter.GetBytes(chanNum));
				}
				list.AddRange(BitConverter.GetBytes(ParameterCount));
				list.AddRange(BitConverter.GetBytes((short)1));
				list.AddRange(BitConverter.GetBytes(V_UperLimit));
				list.AddRange(BitConverter.GetBytes((short)2));
				list.AddRange(BitConverter.GetBytes(V_LowerLimit));
				list.AddRange(BitConverter.GetBytes((short)3));
				list.AddRange(BitConverter.GetBytes(C_UperLimit));
				list.AddRange(BitConverter.GetBytes((short)4));
				list.AddRange(BitConverter.GetBytes(C_LowerLimit));
				list.AddRange(BitConverter.GetBytes((short)5));
				list.AddRange(BitConverter.GetBytes(P_UperLimit));
				list.AddRange(BitConverter.GetBytes((short)6));
				list.AddRange(BitConverter.GetBytes(P_LowerLimit));
				list.AddRange(BitConverter.GetBytes((short)17));
				list.AddRange(BitConverter.GetBytes((double)WorkModel));
				list.AddRange(BitConverter.GetBytes((short)18));
				list.AddRange(BitConverter.GetBytes(WorkValue));
				if (ParameterCount == 10)
				{
					list.AddRange(BitConverter.GetBytes((short)20));
					list.AddRange(BitConverter.GetBytes(Amplitude));
				}
				list.AddRange(BitConverter.GetBytes((short)16));
				list.AddRange(DoWork ? BitConverter.GetBytes(1.0) : BitConverter.GetBytes(0.0));
				return list;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnWorkModelChanged()
		{
			if (WorkModel == SxEquipmentWorkModel.CCCV)
			{
				ParameterCount = 10;
			}
			else
			{
				ParameterCount = 9;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class ClearFault
	{
		public short ChanCount { get; set; } = 1;


		public List<short> ChanNumList { get; set; } = new List<short>();


		public List<byte> Protocol
		{
			get
			{
				List<byte> list = new List<byte>(new List<byte>(BitConverter.GetBytes((short)12289)));
				ChanCount = (short)ChanNumList.Count;
				list.AddRange(BitConverter.GetBytes(ChanCount));
				foreach (short chanNum in ChanNumList)
				{
					list.AddRange(BitConverter.GetBytes(chanNum));
				}
				list.AddRange(BitConverter.GetBytes((short)1));
				list.AddRange(BitConverter.GetBytes((short)19));
				list.AddRange(BitConverter.GetBytes(1.0));
				return list;
			}
		}
	}
	public class CommPackage : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<byte> <Identifier>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private byte <Version>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private byte <Sn>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<byte> <Content>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<byte> <End>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<List<byte>> <Messages>k__BackingField;

		public List<byte> Identifier
		{
			[CompilerGenerated]
			get
			{
				return <Identifier>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Identifier>k__BackingField, value))
				{
					<Identifier>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Identifier);
				}
			}
		} = new List<byte> { 239, 239, 239, 239, 239, 239, 239, 239 };


		public byte Version
		{
			[CompilerGenerated]
			get
			{
				return <Version>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Version>k__BackingField != value)
				{
					<Version>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Version);
				}
			}
		}

		public byte Sn
		{
			[CompilerGenerated]
			get
			{
				return <Sn>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Sn>k__BackingField != value)
				{
					<Sn>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Sn);
				}
			}
		}

		public byte PackageCount => (byte)(Content.Count / 1394 + 1);

		public List<byte> Content
		{
			[CompilerGenerated]
			get
			{
				return <Content>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Content>k__BackingField, value))
				{
					<Content>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PackageCount);
					OnContentChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Content);
				}
			}
		} = new List<byte>();


		public List<byte> End
		{
			[CompilerGenerated]
			get
			{
				return <End>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<End>k__BackingField, value))
				{
					<End>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.End);
				}
			}
		} = new List<byte> { 238, 238 };


		public List<List<byte>> Messages
		{
			[CompilerGenerated]
			get
			{
				return <Messages>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Messages>k__BackingField, value))
				{
					<Messages>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Messages);
				}
			}
		} = new List<List<byte>>();


		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnContentChanged()
		{
			if (Content != null && Content.Any())
			{
				UnPackage();
			}
		}

		public List<List<byte>> UnPackage()
		{
			Messages.Clear();
			int num = 1394;
			if (Content.Count <= num)
			{
				List<byte> list = new List<byte>(Identifier)
				{
					(byte)((uint)(Content.Count + 6) & 0xFFu),
					(byte)((uint)(Content.Count + 6 >> 8) & 0xFFu),
					Version,
					Sn,
					PackageCount,
					1
				};
				list.AddRange(Content);
				list.AddRange(End);
				Messages.Add(list);
			}
			else
			{
				int num2 = 0;
				while (true)
				{
					List<byte> list2 = Content.Skip(num2 * num).Take(num).ToList();
					if (!list2.Any())
					{
						break;
					}
					num2++;
					List<byte> list3 = new List<byte>(Identifier)
					{
						(byte)((uint)(list2.Count + 6) & 0xFFu),
						(byte)((uint)(list2.Count + 6 >> 8) & 0xFFu),
						Version,
						(byte)(Sn + num2),
						PackageCount,
						(byte)num2
					};
					list3.AddRange(list2);
					list3.AddRange(End);
					Messages.Add(list3);
				}
			}
			return Messages;
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class CommContent
	{
		public class ControlDC
		{
			public List<List<byte>> ProtocolContent(ChargeStep step, ref byte sn)
			{
				try
				{
					return new CommPackage
					{
						Version = 1,
						Sn = sn,
						Content = step.Protocol
					}.Messages;
				}
				catch
				{
					return new List<List<byte>>();
				}
				finally
				{
				}
			}

			public List<List<byte>> ProtocolContent(ChanInit chanInit, ref byte sn)
			{
				try
				{
					return new CommPackage
					{
						Version = 1,
						Sn = sn,
						Content = chanInit.Protocol
					}.Messages;
				}
				catch
				{
					return new List<List<byte>>();
				}
				finally
				{
				}
			}

			public List<List<byte>> ProtocolContent(ClearFault clear, ref byte sn)
			{
				try
				{
					return new CommPackage
					{
						Version = 1,
						Sn = sn,
						Content = clear.Protocol
					}.Messages;
				}
				catch
				{
					return new List<List<byte>>();
				}
				finally
				{
				}
			}
		}

		public class QueryDC
		{
			public List<List<byte>> ProtocolContent(ProtocolCmdCode code, List<short> chanNumList, ref byte sn)
			{
				try
				{
					List<byte> list = new List<byte>(BitConverter.GetBytes((short)code));
					list.AddRange(BitConverter.GetBytes((short)chanNumList.Count));
					foreach (short chanNum in chanNumList)
					{
						list.AddRange(BitConverter.GetBytes(chanNum));
					}
					return new CommPackage
					{
						Version = 1,
						Sn = sn,
						Content = list
					}.Messages;
				}
				catch
				{
					return new List<List<byte>>();
				}
				finally
				{
				}
			}
		}

		public class VersionSxEquipment
		{
			public List<List<byte>> ProtocolContent(ref byte sn)
			{
				try
				{
					return new CommPackage
					{
						Version = 1,
						Sn = sn,
						Content = BitConverter.GetBytes((ushort)12320).ToList()
					}.Messages;
				}
				catch
				{
					return new List<List<byte>>();
				}
				finally
				{
				}
			}
		}

		public static ControlDC Control => new ControlDC();

		public static QueryDC Query => new QueryDC();

		public static VersionSxEquipment Version => new VersionSxEquipment();
	}
	public enum ProtocolCmdCode
	{
		DCParameterSet = 12289,
		DCModuleInfo = 12305,
		DCChanInfo = 12306,
		DCChanInfoExt = 12314,
		DCParameterInit = 12315,
		DCChanParameter = 12308,
		VersionInfo = 12320,
		Packet = 65534,
		Error = 65535,
		StatusInfo = 65281,
		LogInfo = 65282
	}
	public enum SxEquipmentWorkModel
	{
		StayBy,
		CV,
		CC,
		CP,
		CR,
		Shelve,
		CCCV
	}
	public class SxChanData : SxInfoBasic
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CommStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ChannStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BatteryVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BatteryCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BatteryResistance>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve2>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeEnergy>k__BackingField;

		public int CommStatus
		{
			[CompilerGenerated]
			get
			{
				return <CommStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CommStatus>k__BackingField != value)
				{
					<CommStatus>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommStatus);
				}
			}
		}

		public int ChannStatus
		{
			[CompilerGenerated]
			get
			{
				return <ChannStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChannStatus>k__BackingField != value)
				{
					<ChannStatus>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannStatus);
				}
			}
		}

		public double BatteryVoltage
		{
			[CompilerGenerated]
			get
			{
				return <BatteryVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BatteryVoltage>k__BackingField == value))
				{
					<BatteryVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Power);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryVoltage);
				}
			}
		}

		public double BatteryCurrent
		{
			[CompilerGenerated]
			get
			{
				return <BatteryCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BatteryCurrent>k__BackingField == value))
				{
					<BatteryCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Power);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryCurrent);
				}
			}
		}

		public double Power => BatteryVoltage * BatteryCurrent;

		public double BatteryResistance
		{
			[CompilerGenerated]
			get
			{
				return <BatteryResistance>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BatteryResistance>k__BackingField == value))
				{
					<BatteryResistance>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryResistance);
				}
			}
		}

		public double Reserve
		{
			[CompilerGenerated]
			get
			{
				return <Reserve>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve>k__BackingField == value))
				{
					<Reserve>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve);
				}
			}
		}

		public double ChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <ChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeCapacity>k__BackingField == value))
				{
					<ChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCapacity);
				}
			}
		}

		public double DischargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <DischargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeCapacity>k__BackingField == value))
				{
					<DischargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeCapacity);
				}
			}
		}

		public double Reserve2
		{
			[CompilerGenerated]
			get
			{
				return <Reserve2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve2>k__BackingField == value))
				{
					<Reserve2>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve2);
				}
			}
		}

		public double ChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <ChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeEnergy>k__BackingField == value))
				{
					<ChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeEnergy);
				}
			}
		}

		public double DischargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <DischargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeEnergy>k__BackingField == value))
				{
					<DischargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeEnergy);
				}
			}
		}
	}
	public class SxChanDataExt : SxInfoBasic
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CommStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ChannStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BatteryVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BatteryCurrent>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BatteryResistance>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StepCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeCapacity>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StepEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ChargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DischargeEnergy>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve1>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve2>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve3>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve4>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve5>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve6>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve7>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Reserve8>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <RunTime>k__BackingField;

		public int CommStatus
		{
			[CompilerGenerated]
			get
			{
				return <CommStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CommStatus>k__BackingField != value)
				{
					<CommStatus>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommStatus);
				}
			}
		}

		public int ChannStatus
		{
			[CompilerGenerated]
			get
			{
				return <ChannStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChannStatus>k__BackingField != value)
				{
					<ChannStatus>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannStatus);
				}
			}
		}

		public double BatteryVoltage
		{
			[CompilerGenerated]
			get
			{
				return <BatteryVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BatteryVoltage>k__BackingField == value))
				{
					<BatteryVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Power);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryVoltage);
				}
			}
		}

		public double BatteryCurrent
		{
			[CompilerGenerated]
			get
			{
				return <BatteryCurrent>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BatteryCurrent>k__BackingField == value))
				{
					<BatteryCurrent>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Power);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryCurrent);
				}
			}
		}

		public double Power => BatteryVoltage * BatteryCurrent;

		public double BatteryResistance
		{
			[CompilerGenerated]
			get
			{
				return <BatteryResistance>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BatteryResistance>k__BackingField == value))
				{
					<BatteryResistance>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryResistance);
				}
			}
		}

		public double StepCapacity
		{
			[CompilerGenerated]
			get
			{
				return <StepCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StepCapacity>k__BackingField == value))
				{
					<StepCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepCapacity);
				}
			}
		}

		public double ChargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <ChargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeCapacity>k__BackingField == value))
				{
					<ChargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeCapacity);
				}
			}
		}

		public double DischargeCapacity
		{
			[CompilerGenerated]
			get
			{
				return <DischargeCapacity>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeCapacity>k__BackingField == value))
				{
					<DischargeCapacity>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeCapacity);
				}
			}
		}

		public double StepEnergy
		{
			[CompilerGenerated]
			get
			{
				return <StepEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StepEnergy>k__BackingField == value))
				{
					<StepEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StepEnergy);
				}
			}
		}

		public double ChargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <ChargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ChargeEnergy>k__BackingField == value))
				{
					<ChargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChargeEnergy);
				}
			}
		}

		public double DischargeEnergy
		{
			[CompilerGenerated]
			get
			{
				return <DischargeEnergy>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DischargeEnergy>k__BackingField == value))
				{
					<DischargeEnergy>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DischargeEnergy);
				}
			}
		}

		public double Reserve1
		{
			[CompilerGenerated]
			get
			{
				return <Reserve1>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve1>k__BackingField == value))
				{
					<Reserve1>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve1);
				}
			}
		}

		public double Reserve2
		{
			[CompilerGenerated]
			get
			{
				return <Reserve2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve2>k__BackingField == value))
				{
					<Reserve2>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve2);
				}
			}
		}

		public double Reserve3
		{
			[CompilerGenerated]
			get
			{
				return <Reserve3>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve3>k__BackingField == value))
				{
					<Reserve3>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve3);
				}
			}
		}

		public double Reserve4
		{
			[CompilerGenerated]
			get
			{
				return <Reserve4>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve4>k__BackingField == value))
				{
					<Reserve4>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve4);
				}
			}
		}

		public double Reserve5
		{
			[CompilerGenerated]
			get
			{
				return <Reserve5>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve5>k__BackingField == value))
				{
					<Reserve5>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve5);
				}
			}
		}

		public double Reserve6
		{
			[CompilerGenerated]
			get
			{
				return <Reserve6>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve6>k__BackingField == value))
				{
					<Reserve6>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve6);
				}
			}
		}

		public double Reserve7
		{
			[CompilerGenerated]
			get
			{
				return <Reserve7>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve7>k__BackingField == value))
				{
					<Reserve7>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve7);
				}
			}
		}

		public double Reserve8
		{
			[CompilerGenerated]
			get
			{
				return <Reserve8>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Reserve8>k__BackingField == value))
				{
					<Reserve8>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Reserve8);
				}
			}
		}

		public double RunTime
		{
			[CompilerGenerated]
			get
			{
				return <RunTime>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<RunTime>k__BackingField == value))
				{
					<RunTime>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.RunTime);
				}
			}
		}
	}
	public class SxChanParamsInfo : SxInfoBasic
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <V_UperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <V_LowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <C_UperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <C_LowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <P_UperLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <P_LowerLimit>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <StartStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <WorkModel>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <WorkModelDisplay>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <SetValue>k__BackingField;

		public double V_UperLimit
		{
			[CompilerGenerated]
			get
			{
				return <V_UperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<V_UperLimit>k__BackingField == value))
				{
					<V_UperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.V_UperLimit);
				}
			}
		}

		public double V_LowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <V_LowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<V_LowerLimit>k__BackingField == value))
				{
					<V_LowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.V_LowerLimit);
				}
			}
		}

		public double C_UperLimit
		{
			[CompilerGenerated]
			get
			{
				return <C_UperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<C_UperLimit>k__BackingField == value))
				{
					<C_UperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.C_UperLimit);
				}
			}
		}

		public double C_LowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <C_LowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<C_LowerLimit>k__BackingField == value))
				{
					<C_LowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.C_LowerLimit);
				}
			}
		}

		public double P_UperLimit
		{
			[CompilerGenerated]
			get
			{
				return <P_UperLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<P_UperLimit>k__BackingField == value))
				{
					<P_UperLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.P_UperLimit);
				}
			}
		}

		public double P_LowerLimit
		{
			[CompilerGenerated]
			get
			{
				return <P_LowerLimit>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<P_LowerLimit>k__BackingField == value))
				{
					<P_LowerLimit>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.P_LowerLimit);
				}
			}
		}

		public double StartStatus
		{
			[CompilerGenerated]
			get
			{
				return <StartStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<StartStatus>k__BackingField == value))
				{
					<StartStatus>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.StartStatus);
				}
			}
		}

		public double WorkModel
		{
			[CompilerGenerated]
			get
			{
				return <WorkModel>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<WorkModel>k__BackingField == value))
				{
					<WorkModel>k__BackingField = value;
					OnWorkModelChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WorkModel);
				}
			}
		}

		public string WorkModelDisplay
		{
			[CompilerGenerated]
			get
			{
				return <WorkModelDisplay>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<WorkModelDisplay>k__BackingField, value, StringComparison.Ordinal))
				{
					<WorkModelDisplay>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.WorkModelDisplay);
				}
			}
		} = "待机";


		public double SetValue
		{
			[CompilerGenerated]
			get
			{
				return <SetValue>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<SetValue>k__BackingField == value))
				{
					<SetValue>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.SetValue);
				}
			}
		}

		private void OnWorkModelChanged()
		{
			double workModel = WorkModel;
			double num = workModel;
			if (num != 0.0)
			{
				if (num != 1.0)
				{
					if (num != 2.0)
					{
						if (num != 3.0)
						{
							if (num != 4.0)
							{
								if (num != 5.0)
								{
									if (num == 6.0)
									{
										WorkModelDisplay = "恒流恒压模式";
									}
								}
								else
								{
									WorkModelDisplay = "搁置";
								}
							}
							else
							{
								WorkModelDisplay = "恒阻模式";
							}
						}
						else
						{
							WorkModelDisplay = "恒功率模式";
						}
					}
					else
					{
						WorkModelDisplay = "恒流模式";
					}
				}
				else
				{
					WorkModelDisplay = "恒压模式";
				}
			}
			else
			{
				WorkModelDisplay = "待机";
			}
		}
	}
	public class SxControlResult : SxInfoBasic
	{
	}
	public class SxEquipmentVersion : SxInfoBasic
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DCDC_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DCAC_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <UI_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BG_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <TCP_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <AUX_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <BMS_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <NET_Ver>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Version>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Mac>k__BackingField;

		public string DCDC_Ver
		{
			[CompilerGenerated]
			get
			{
				return <DCDC_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DCDC_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<DCDC_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DCDC_Ver);
				}
			}
		}

		public string DCAC_Ver
		{
			[CompilerGenerated]
			get
			{
				return <DCAC_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DCAC_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<DCAC_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DCAC_Ver);
				}
			}
		}

		public string UI_Ver
		{
			[CompilerGenerated]
			get
			{
				return <UI_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<UI_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<UI_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.UI_Ver);
				}
			}
		}

		public string BG_Ver
		{
			[CompilerGenerated]
			get
			{
				return <BG_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BG_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<BG_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BG_Ver);
				}
			}
		}

		public string TCP_Ver
		{
			[CompilerGenerated]
			get
			{
				return <TCP_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<TCP_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<TCP_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.TCP_Ver);
				}
			}
		}

		public string AUX_Ver
		{
			[CompilerGenerated]
			get
			{
				return <AUX_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<AUX_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<AUX_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AUX_Ver);
				}
			}
		}

		public string BMS_Ver
		{
			[CompilerGenerated]
			get
			{
				return <BMS_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<BMS_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<BMS_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BMS_Ver);
				}
			}
		}

		public string NET_Ver
		{
			[CompilerGenerated]
			get
			{
				return <NET_Ver>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<NET_Ver>k__BackingField, value, StringComparison.Ordinal))
				{
					<NET_Ver>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.NET_Ver);
				}
			}
		}

		public string Version
		{
			[CompilerGenerated]
			get
			{
				return <Version>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Version>k__BackingField, value, StringComparison.Ordinal))
				{
					<Version>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Version);
				}
			}
		}

		public string Mac
		{
			[CompilerGenerated]
			get
			{
				return <Mac>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Mac>k__BackingField, value, StringComparison.Ordinal))
				{
					<Mac>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Mac);
				}
			}
		}
	}
	public class SxInfoBasic : INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private DateTime <DataDate>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Id>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <Result>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <ErrInfo>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ChannNum>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private byte <Sn>k__BackingField;

		public DateTime DataDate
		{
			[CompilerGenerated]
			get
			{
				return <DataDate>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!DateTime.Equals(<DataDate>k__BackingField, value))
				{
					<DataDate>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DataDate);
				}
			}
		} = DateTime.Now;


		public string Id
		{
			[CompilerGenerated]
			get
			{
				return <Id>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<Id>k__BackingField, value, StringComparison.Ordinal))
				{
					<Id>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Id);
				}
			}
		}

		public bool Result
		{
			[CompilerGenerated]
			get
			{
				return <Result>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Result>k__BackingField != value)
				{
					<Result>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Result);
				}
			}
		}

		public string ErrInfo
		{
			[CompilerGenerated]
			get
			{
				return <ErrInfo>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<ErrInfo>k__BackingField, value, StringComparison.Ordinal))
				{
					<ErrInfo>k__BackingField = value;
					OnErrInfoChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ErrInfo);
				}
			}
		}

		public int ChannNum
		{
			[CompilerGenerated]
			get
			{
				return <ChannNum>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ChannNum>k__BackingField != value)
				{
					<ChannNum>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ChannNum);
				}
			}
		}

		public byte Sn
		{
			[CompilerGenerated]
			get
			{
				return <Sn>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Sn>k__BackingField != value)
				{
					<Sn>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Sn);
				}
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		private void OnErrInfoChanged()
		{
			Result = string.IsNullOrEmpty(ErrInfo);
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SxModuleInfo : SxInfoBasic
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <CommStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <ModuleStatus>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <VoltageVersion>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CurrentVersion>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CPLD_Version>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DSP_Version>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <ModuleTemperature>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BUS_Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Voltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BatteryVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BusVoltage>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <AP_Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <BP_Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <CP_Current>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DebugVal1>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DebugVal2>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DebugVal3>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <DebugVal4>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private double <Alarm>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private List<string> <AlarmDC>k__BackingField;

		private Dictionary<int, string> FaultDC = new Dictionary<int, string>
		{
			{ 0, "bBusOvVoltAlarm" },
			{ 1, "bBusLowVoltAlarm" },
			{ 2, "bBatRelayOpenFault" },
			{ 3, "bBattOvVoltAlarm" },
			{ 4, "bBattLowVoltAlarm" },
			{ 5, "bBattOvCurrAlarm" },
			{ 6, "bBattLostAlarm" },
			{ 7, "bIGBTtempover" },
			{ 8, "bbussoftfail" },
			{ 9, "bmodparacommfail" },
			{ 10, "bneigdcdcfaultflag" },
			{ 11, "bPowerFault" },
			{ 12, "bFanFault" },
			{ 13, "bBusRelayShortFault" },
			{ 14, "bBusRelayOpenFault" },
			{ 15, "bBatRelayShortFault" },
			{ 16, "bcommfail" },
			{ 17, "bstartfail" },
			{ 18, "bInitSettingFail" },
			{ 19, "bEPO" },
			{ 20, "bmodleconfig" },
			{ 21, "bBusCurrentUpRange" },
			{ 22, "bBattCurrentLineInv" },
			{ 23, "bBattCurrentLineOpen" },
			{ 24, "bPhaseCurrentUnbalance" },
			{ 25, "bUserDefWorkModeFail" },
			{ 26, "bBattVoltageLineInv" },
			{ 27, "bInputOvVoltAlarm" },
			{ 28, "bInputLowVoltAlarm" },
			{ 29, "bChError" },
			{ 30, "bIDFault" },
			{ 31, "bTranTempOver" },
			{ 32, "bBatCellOver" },
			{ 33, "bBatCellunder" },
			{ 34, "bBatOverTemp" },
			{ 35, "bBatLowTemp" },
			{ 36, "bBattVoltageLineOpen" },
			{ 37, "bBootLoaderError" },
			{ 38, "bBattVoltTrendError" },
			{ 39, "bNegCurrentError" },
			{ 40, "bBatOvPowerAlarm" },
			{ 41, "bSimTimeError" },
			{ 42, "bMasterSlaveBatVoltDiffer" },
			{ 43, "bChSetonError" },
			{ 44, "bCaliError" },
			{ 45, "bOutputCurrError" },
			{ 46, "ADCError" },
			{ 47, "SoftwareLogicError" }
		};

		public int CommStatus
		{
			[CompilerGenerated]
			get
			{
				return <CommStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<CommStatus>k__BackingField != value)
				{
					<CommStatus>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CommStatus);
				}
			}
		}

		public int ModuleStatus
		{
			[CompilerGenerated]
			get
			{
				return <ModuleStatus>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<ModuleStatus>k__BackingField != value)
				{
					<ModuleStatus>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ModuleStatus);
				}
			}
		}

		public double VoltageVersion
		{
			[CompilerGenerated]
			get
			{
				return <VoltageVersion>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<VoltageVersion>k__BackingField == value))
				{
					<VoltageVersion>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.VoltageVersion);
				}
			}
		}

		public double CurrentVersion
		{
			[CompilerGenerated]
			get
			{
				return <CurrentVersion>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CurrentVersion>k__BackingField == value))
				{
					<CurrentVersion>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CurrentVersion);
				}
			}
		}

		public double CPLD_Version
		{
			[CompilerGenerated]
			get
			{
				return <CPLD_Version>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CPLD_Version>k__BackingField == value))
				{
					<CPLD_Version>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CPLD_Version);
				}
			}
		}

		public double DSP_Version
		{
			[CompilerGenerated]
			get
			{
				return <DSP_Version>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DSP_Version>k__BackingField == value))
				{
					<DSP_Version>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DSP_Version);
				}
			}
		}

		public double ModuleTemperature
		{
			[CompilerGenerated]
			get
			{
				return <ModuleTemperature>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<ModuleTemperature>k__BackingField == value))
				{
					<ModuleTemperature>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.ModuleTemperature);
				}
			}
		}

		public double BUS_Voltage
		{
			[CompilerGenerated]
			get
			{
				return <BUS_Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BUS_Voltage>k__BackingField == value))
				{
					<BUS_Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BUS_Voltage);
				}
			}
		}

		public double Voltage
		{
			[CompilerGenerated]
			get
			{
				return <Voltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Voltage>k__BackingField == value))
				{
					<Voltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Voltage);
				}
			}
		}

		public double Current
		{
			[CompilerGenerated]
			get
			{
				return <Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Current>k__BackingField == value))
				{
					<Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Current);
				}
			}
		}

		public double BatteryVoltage
		{
			[CompilerGenerated]
			get
			{
				return <BatteryVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BatteryVoltage>k__BackingField == value))
				{
					<BatteryVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BatteryVoltage);
				}
			}
		}

		public double BusVoltage
		{
			[CompilerGenerated]
			get
			{
				return <BusVoltage>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BusVoltage>k__BackingField == value))
				{
					<BusVoltage>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BusVoltage);
				}
			}
		}

		public double AP_Current
		{
			[CompilerGenerated]
			get
			{
				return <AP_Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<AP_Current>k__BackingField == value))
				{
					<AP_Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AP_Current);
				}
			}
		}

		public double BP_Current
		{
			[CompilerGenerated]
			get
			{
				return <BP_Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<BP_Current>k__BackingField == value))
				{
					<BP_Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BP_Current);
				}
			}
		}

		public double CP_Current
		{
			[CompilerGenerated]
			get
			{
				return <CP_Current>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<CP_Current>k__BackingField == value))
				{
					<CP_Current>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.CP_Current);
				}
			}
		}

		public double DebugVal1
		{
			[CompilerGenerated]
			get
			{
				return <DebugVal1>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DebugVal1>k__BackingField == value))
				{
					<DebugVal1>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DebugVal1);
				}
			}
		}

		public double DebugVal2
		{
			[CompilerGenerated]
			get
			{
				return <DebugVal2>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DebugVal2>k__BackingField == value))
				{
					<DebugVal2>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DebugVal2);
				}
			}
		}

		public double DebugVal3
		{
			[CompilerGenerated]
			get
			{
				return <DebugVal3>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DebugVal3>k__BackingField == value))
				{
					<DebugVal3>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DebugVal3);
				}
			}
		}

		public double DebugVal4
		{
			[CompilerGenerated]
			get
			{
				return <DebugVal4>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<DebugVal4>k__BackingField == value))
				{
					<DebugVal4>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DebugVal4);
				}
			}
		}

		public double Alarm
		{
			[CompilerGenerated]
			get
			{
				return <Alarm>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!(<Alarm>k__BackingField == value))
				{
					<Alarm>k__BackingField = value;
					OnAlarmChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Alarm);
				}
			}
		}

		public List<string> AlarmDC
		{
			[CompilerGenerated]
			get
			{
				return <AlarmDC>k__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				if (!object.Equals(<AlarmDC>k__BackingField, value))
				{
					<AlarmDC>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.AlarmDC);
				}
			}
		} = new List<string>();


		private void OnAlarmChanged()
		{
			if (Alarm != 0.0)
			{
				BitArray bitArray = new BitArray(BitConverter.GetBytes(Alarm));
				List<int> list = (from x in Enumerable.Range(0, bitArray.Count)
					where bitArray[x]
					select x).ToList();
				{
					foreach (int item in list)
					{
						if (FaultDC.TryGetValue(item, out var value))
						{
							AlarmDC.Add(value);
						}
					}
					return;
				}
			}
			AlarmDC.Clear();
		}
	}
}
namespace Entity
{
	[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
	[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
	[DebuggerNonUserCode]
	internal static class <>PropertyChangedEventArgs
	{
		internal static readonly PropertyChangedEventArgs _DeviceId = new PropertyChangedEventArgs("_DeviceId");

		internal static readonly PropertyChangedEventArgs _id = new PropertyChangedEventArgs("_id");

		internal static readonly PropertyChangedEventArgs AbsoluteTime = new PropertyChangedEventArgs("AbsoluteTime");

		internal static readonly PropertyChangedEventArgs AccCode = new PropertyChangedEventArgs("AccCode");

		internal static readonly PropertyChangedEventArgs AccFilter = new PropertyChangedEventArgs("AccFilter");

		internal static readonly PropertyChangedEventArgs AccMask = new PropertyChangedEventArgs("AccMask");

		internal static readonly PropertyChangedEventArgs AccumulatedChargeCapacity = new PropertyChangedEventArgs("AccumulatedChargeCapacity");

		internal static readonly PropertyChangedEventArgs AccumulatedChargeEnergy = new PropertyChangedEventArgs("AccumulatedChargeEnergy");

		internal static readonly PropertyChangedEventArgs AccumulatedDischargeCapacity = new PropertyChangedEventArgs("AccumulatedDischargeCapacity");

		internal static readonly PropertyChangedEventArgs AccumulatedDischargeEnergy = new PropertyChangedEventArgs("AccumulatedDischargeEnergy");

		internal static readonly PropertyChangedEventArgs Action = new PropertyChangedEventArgs("Action");

		internal static readonly PropertyChangedEventArgs Actions = new PropertyChangedEventArgs("Actions");

		internal static readonly PropertyChangedEventArgs ActionType = new PropertyChangedEventArgs("ActionType");

		internal static readonly PropertyChangedEventArgs ActivePower = new PropertyChangedEventArgs("ActivePower");

		internal static readonly PropertyChangedEventArgs AdBaud = new PropertyChangedEventArgs("AdBaud");

		internal static readonly PropertyChangedEventArgs AdBaudrate = new PropertyChangedEventArgs("AdBaudrate");

		internal static readonly PropertyChangedEventArgs Address = new PropertyChangedEventArgs("Address");

		internal static readonly PropertyChangedEventArgs Alarm = new PropertyChangedEventArgs("Alarm");

		internal static readonly PropertyChangedEventArgs AlarmDC = new PropertyChangedEventArgs("AlarmDC");

		internal static readonly PropertyChangedEventArgs AlarmsDisplay = new PropertyChangedEventArgs("AlarmsDisplay");

		internal static readonly PropertyChangedEventArgs AlarmSignals = new PropertyChangedEventArgs("AlarmSignals");

		internal static readonly PropertyChangedEventArgs AllSendId = new PropertyChangedEventArgs("AllSendId");

		internal static readonly PropertyChangedEventArgs Amplitude = new PropertyChangedEventArgs("Amplitude");

		internal static readonly PropertyChangedEventArgs AnalyzeMethod = new PropertyChangedEventArgs("AnalyzeMethod");

		internal static readonly PropertyChangedEventArgs AP_Current = new PropertyChangedEventArgs("AP_Current");

		internal static readonly PropertyChangedEventArgs AppendQualifier = new PropertyChangedEventArgs("AppendQualifier");

		internal static readonly PropertyChangedEventArgs AppsFilePath = new PropertyChangedEventArgs("AppsFilePath");

		internal static readonly PropertyChangedEventArgs Area = new PropertyChangedEventArgs("Area");

		internal static readonly PropertyChangedEventArgs AttenuationRation = new PropertyChangedEventArgs("AttenuationRation");

		internal static readonly PropertyChangedEventArgs AUX_Ver = new PropertyChangedEventArgs("AUX_Ver");

		internal static readonly PropertyChangedEventArgs AuxChannel = new PropertyChangedEventArgs("AuxChannel");

		internal static readonly PropertyChangedEventArgs Auxiliary = new PropertyChangedEventArgs("Auxiliary");

		internal static readonly PropertyChangedEventArgs AuxPresureList = new PropertyChangedEventArgs("AuxPresureList");

		internal static readonly PropertyChangedEventArgs AuxTemList = new PropertyChangedEventArgs("AuxTemList");

		internal static readonly PropertyChangedEventArgs AuxVoltageList = new PropertyChangedEventArgs("AuxVoltageList");

		internal static readonly PropertyChangedEventArgs AuxVoltageSum = new PropertyChangedEventArgs("AuxVoltageSum");

		internal static readonly PropertyChangedEventArgs Avatar = new PropertyChangedEventArgs("Avatar");

		internal static readonly PropertyChangedEventArgs AverageVoltage = new PropertyChangedEventArgs("AverageVoltage");

		internal static readonly PropertyChangedEventArgs Barcode = new PropertyChangedEventArgs("Barcode");

		internal static readonly PropertyChangedEventArgs BarCode = new PropertyChangedEventArgs("BarCode");

		internal static readonly PropertyChangedEventArgs BarcodeRule = new PropertyChangedEventArgs("BarcodeRule");

		internal static readonly PropertyChangedEventArgs BaseAddress = new PropertyChangedEventArgs("BaseAddress");

		internal static readonly PropertyChangedEventArgs BasicValue = new PropertyChangedEventArgs("BasicValue");

		internal static readonly PropertyChangedEventArgs BatchNumber = new PropertyChangedEventArgs("BatchNumber");

		internal static readonly PropertyChangedEventArgs Battery_Contactors_Are_Closed = new PropertyChangedEventArgs("Battery_Contactors_Are_Closed");

		internal static readonly PropertyChangedEventArgs Battery_Market = new PropertyChangedEventArgs("Battery_Market");

		internal static readonly PropertyChangedEventArgs Battery_WheelDrive = new PropertyChangedEventArgs("Battery_WheelDrive");

		internal static readonly PropertyChangedEventArgs BatteryCode = new PropertyChangedEventArgs("BatteryCode");

		internal static readonly PropertyChangedEventArgs BatteryCodeAutoGeneration = new PropertyChangedEventArgs("BatteryCodeAutoGeneration");

		internal static readonly PropertyChangedEventArgs BatteryCodes = new PropertyChangedEventArgs("BatteryCodes");

		internal static readonly PropertyChangedEventArgs BatteryCount = new PropertyChangedEventArgs("BatteryCount");

		internal static readonly PropertyChangedEventArgs BatteryCurrent = new PropertyChangedEventArgs("BatteryCurrent");

		internal static readonly PropertyChangedEventArgs BatteryIdentificationNumber = new PropertyChangedEventArgs("BatteryIdentificationNumber");

		internal static readonly PropertyChangedEventArgs BatteryProfile = new PropertyChangedEventArgs("BatteryProfile");

		internal static readonly PropertyChangedEventArgs BatteryRange = new PropertyChangedEventArgs("BatteryRange");

		internal static readonly PropertyChangedEventArgs BatteryResistance = new PropertyChangedEventArgs("BatteryResistance");

		internal static readonly PropertyChangedEventArgs BatteryTestDatas = new PropertyChangedEventArgs("BatteryTestDatas");

		internal static readonly PropertyChangedEventArgs BatteryType = new PropertyChangedEventArgs("BatteryType");

		internal static readonly PropertyChangedEventArgs BatteryVoltage = new PropertyChangedEventArgs("BatteryVoltage");

		internal static readonly PropertyChangedEventArgs BaudRate = new PropertyChangedEventArgs("BaudRate");

		internal static readonly PropertyChangedEventArgs BaudRatePrescaler = new PropertyChangedEventArgs("BaudRatePrescaler");

		internal static readonly PropertyChangedEventArgs Be = new PropertyChangedEventArgs("Be");

		internal static readonly PropertyChangedEventArgs BeginCurrent = new PropertyChangedEventArgs("BeginCurrent");

		internal static readonly PropertyChangedEventArgs BegingTime = new PropertyChangedEventArgs("BegingTime");

		internal static readonly PropertyChangedEventArgs BeginTemperature = new PropertyChangedEventArgs("BeginTemperature");

		internal static readonly PropertyChangedEventArgs BeginVoltage = new PropertyChangedEventArgs("BeginVoltage");

		internal static readonly PropertyChangedEventArgs BG_Ver = new PropertyChangedEventArgs("BG_Ver");

		internal static readonly PropertyChangedEventArgs BindChannel = new PropertyChangedEventArgs("BindChannel");

		internal static readonly PropertyChangedEventArgs BitLen = new PropertyChangedEventArgs("BitLen");

		internal static readonly PropertyChangedEventArgs BITStatus = new PropertyChangedEventArgs("BITStatus");

		internal static readonly PropertyChangedEventArgs BitTimeDisplay = new PropertyChangedEventArgs("BitTimeDisplay");

		internal static readonly PropertyChangedEventArgs BlockCycleNumber = new PropertyChangedEventArgs("BlockCycleNumber");

		internal static readonly PropertyChangedEventArgs BlockId = new PropertyChangedEventArgs("BlockId");

		internal static readonly PropertyChangedEventArgs BlockInfoMap = new PropertyChangedEventArgs("BlockInfoMap");

		internal static readonly PropertyChangedEventArgs BlockNumber = new PropertyChangedEventArgs("BlockNumber");

		internal static readonly PropertyChangedEventArgs BMS_Ver = new PropertyChangedEventArgs("BMS_Ver");

		internal static readonly PropertyChangedEventArgs BP_Current = new PropertyChangedEventArgs("BP_Current");

		internal static readonly PropertyChangedEventArgs BUS_Voltage = new PropertyChangedEventArgs("BUS_Voltage");

		internal static readonly PropertyChangedEventArgs BusVoltage = new PropertyChangedEventArgs("BusVoltage");

		internal static readonly PropertyChangedEventArgs C_LowerLimit = new PropertyChangedEventArgs("C_LowerLimit");

		internal static readonly PropertyChangedEventArgs C_UperLimit = new PropertyChangedEventArgs("C_UperLimit");

		internal static readonly PropertyChangedEventArgs Cache = new PropertyChangedEventArgs("Cache");

		internal static readonly PropertyChangedEventArgs CacheId = new PropertyChangedEventArgs("CacheId");

		internal static readonly PropertyChangedEventArgs Calibration = new PropertyChangedEventArgs("Calibration");

		internal static readonly PropertyChangedEventArgs CalibrationsFliePath = new PropertyChangedEventArgs("CalibrationsFliePath");

		internal static readonly PropertyChangedEventArgs CanBaudRateDisplay = new PropertyChangedEventArgs("CanBaudRateDisplay");

		internal static readonly PropertyChangedEventArgs CanDeviceIndex = new PropertyChangedEventArgs("CanDeviceIndex");

		internal static readonly PropertyChangedEventArgs CanFD_Exp = new PropertyChangedEventArgs("CanFD_Exp");

		internal static readonly PropertyChangedEventArgs CanLoop = new PropertyChangedEventArgs("CanLoop");

		internal static readonly PropertyChangedEventArgs Capa = new PropertyChangedEventArgs("Capa");

		internal static readonly PropertyChangedEventArgs Capacity = new PropertyChangedEventArgs("Capacity");

		internal static readonly PropertyChangedEventArgs Category = new PropertyChangedEventArgs("Category");

		internal static readonly PropertyChangedEventArgs CCCapacityRate = new PropertyChangedEventArgs("CCCapacityRate");

		internal static readonly PropertyChangedEventArgs Chan = new PropertyChangedEventArgs("Chan");

		internal static readonly PropertyChangedEventArgs ChanCount = new PropertyChangedEventArgs("ChanCount");

		internal static readonly PropertyChangedEventArgs ChanDisplay = new PropertyChangedEventArgs("ChanDisplay");

		internal static readonly PropertyChangedEventArgs ChanName = new PropertyChangedEventArgs("ChanName");

		internal static readonly PropertyChangedEventArgs Channel = new PropertyChangedEventArgs("Channel");

		internal static readonly PropertyChangedEventArgs ChannelCount = new PropertyChangedEventArgs("ChannelCount");

		internal static readonly PropertyChangedEventArgs ChannelId = new PropertyChangedEventArgs("ChannelId");

		internal static readonly PropertyChangedEventArgs ChannelIndex = new PropertyChangedEventArgs("ChannelIndex");

		internal static readonly PropertyChangedEventArgs ChannelName = new PropertyChangedEventArgs("ChannelName");

		internal static readonly PropertyChangedEventArgs ChannelPower = new PropertyChangedEventArgs("ChannelPower");

		internal static readonly PropertyChangedEventArgs Channels = new PropertyChangedEventArgs("Channels");

		internal static readonly PropertyChangedEventArgs ChannelType = new PropertyChangedEventArgs("ChannelType");

		internal static readonly PropertyChangedEventArgs ChannNum = new PropertyChangedEventArgs("ChannNum");

		internal static readonly PropertyChangedEventArgs ChannStatus = new PropertyChangedEventArgs("ChannStatus");

		internal static readonly PropertyChangedEventArgs ChanNum = new PropertyChangedEventArgs("ChanNum");

		internal static readonly PropertyChangedEventArgs ChanNumList = new PropertyChangedEventArgs("ChanNumList");

		internal static readonly PropertyChangedEventArgs ChaOrDChTimeout = new PropertyChangedEventArgs("ChaOrDChTimeout");

		internal static readonly PropertyChangedEventArgs Charge = new PropertyChangedEventArgs("Charge");

		internal static readonly PropertyChangedEventArgs ChargeCapacity = new PropertyChangedEventArgs("ChargeCapacity");

		internal static readonly PropertyChangedEventArgs ChargeCapacityRatio = new PropertyChangedEventArgs("ChargeCapacityRatio");

		internal static readonly PropertyChangedEventArgs ChargeCurrent = new PropertyChangedEventArgs("ChargeCurrent");

		internal static readonly PropertyChangedEventArgs ChargeData = new PropertyChangedEventArgs("ChargeData");

		internal static readonly PropertyChangedEventArgs ChargeDevice = new PropertyChangedEventArgs("ChargeDevice");

		internal static readonly PropertyChangedEventArgs ChargeDischargeEfficiency = new PropertyChangedEventArgs("ChargeDischargeEfficiency");

		internal static readonly PropertyChangedEventArgs ChargeDischargeEnergyEfficiency = new PropertyChangedEventArgs("ChargeDischargeEnergyEfficiency");

		internal static readonly PropertyChangedEventArgs ChargeEnergy = new PropertyChangedEventArgs("ChargeEnergy");

		internal static readonly PropertyChangedEventArgs ChargeEnergyRatio = new PropertyChangedEventArgs("ChargeEnergyRatio");

		internal static readonly PropertyChangedEventArgs ChargeExtDataReport = new PropertyChangedEventArgs("ChargeExtDataReport");

		internal static readonly PropertyChangedEventArgs ChargeId = new PropertyChangedEventArgs("ChargeId");

		internal static readonly PropertyChangedEventArgs ChargeInstructionConditions = new PropertyChangedEventArgs("ChargeInstructionConditions");

		internal static readonly PropertyChangedEventArgs ChargeMeanVoltage = new PropertyChangedEventArgs("ChargeMeanVoltage");

		internal static readonly PropertyChangedEventArgs ChargeMethod = new PropertyChangedEventArgs("ChargeMethod");

		internal static readonly PropertyChangedEventArgs ChargeSchemeAbstract = new PropertyChangedEventArgs("ChargeSchemeAbstract");

		internal static readonly PropertyChangedEventArgs ChargeStepAbstract = new PropertyChangedEventArgs("ChargeStepAbstract");

		internal static readonly PropertyChangedEventArgs ChargeStepName = new PropertyChangedEventArgs("ChargeStepName");

		internal static readonly PropertyChangedEventArgs ChargeSteps = new PropertyChangedEventArgs("ChargeSteps");

		internal static readonly PropertyChangedEventArgs ChargeStepType = new PropertyChangedEventArgs("ChargeStepType");

		internal static readonly PropertyChangedEventArgs ChargeTime = new PropertyChangedEventArgs("ChargeTime");

		internal static readonly PropertyChangedEventArgs ChargeTimeDisplay = new PropertyChangedEventArgs("ChargeTimeDisplay");

		internal static readonly PropertyChangedEventArgs ChargingMedianVoltage = new PropertyChangedEventArgs("ChargingMedianVoltage");

		internal static readonly PropertyChangedEventArgs Checked = new PropertyChangedEventArgs("Checked");

		internal static readonly PropertyChangedEventArgs ChillCurrentFlow = new PropertyChangedEventArgs("ChillCurrentFlow");

		internal static readonly PropertyChangedEventArgs ChillCurrentTemperature = new PropertyChangedEventArgs("ChillCurrentTemperature");

		internal static readonly PropertyChangedEventArgs ChillCycModel = new PropertyChangedEventArgs("ChillCycModel");

		internal static readonly PropertyChangedEventArgs ChillOutletPressure = new PropertyChangedEventArgs("ChillOutletPressure");

		internal static readonly PropertyChangedEventArgs ChillReturnTemperature = new PropertyChangedEventArgs("ChillReturnTemperature");

		internal static readonly PropertyChangedEventArgs ChillSetFlow = new PropertyChangedEventArgs("ChillSetFlow");

		internal static readonly PropertyChangedEventArgs ChillSetPower = new PropertyChangedEventArgs("ChillSetPower");

		internal static readonly PropertyChangedEventArgs ChillSetPressure = new PropertyChangedEventArgs("ChillSetPressure");

		internal static readonly PropertyChangedEventArgs ChillSetSuperCool = new PropertyChangedEventArgs("ChillSetSuperCool");

		internal static readonly PropertyChangedEventArgs ChillSetSuperHeat = new PropertyChangedEventArgs("ChillSetSuperHeat");

		internal static readonly PropertyChangedEventArgs ChillSetTemperature = new PropertyChangedEventArgs("ChillSetTemperature");

		internal static readonly PropertyChangedEventArgs ChilReturnPressure = new PropertyChangedEventArgs("ChilReturnPressure");

		internal static readonly PropertyChangedEventArgs ChIndex = new PropertyChangedEventArgs("ChIndex");

		internal static readonly PropertyChangedEventArgs Clock = new PropertyChangedEventArgs("Clock");

		internal static readonly PropertyChangedEventArgs CommandContent = new PropertyChangedEventArgs("CommandContent");

		internal static readonly PropertyChangedEventArgs CommandName = new PropertyChangedEventArgs("CommandName");

		internal static readonly PropertyChangedEventArgs Commands = new PropertyChangedEventArgs("Commands");

		internal static readonly PropertyChangedEventArgs Commmand = new PropertyChangedEventArgs("Commmand");

		internal static readonly PropertyChangedEventArgs CommnuicationClass = new PropertyChangedEventArgs("CommnuicationClass");

		internal static readonly PropertyChangedEventArgs CommnuicationType = new PropertyChangedEventArgs("CommnuicationType");

		internal static readonly PropertyChangedEventArgs CommStatus = new PropertyChangedEventArgs("CommStatus");

		internal static readonly PropertyChangedEventArgs ComparisonInfo = new PropertyChangedEventArgs("ComparisonInfo");

		internal static readonly PropertyChangedEventArgs Compensation = new PropertyChangedEventArgs("Compensation");

		internal static readonly PropertyChangedEventArgs Completed = new PropertyChangedEventArgs("Completed");

		internal static readonly PropertyChangedEventArgs Condition = new PropertyChangedEventArgs("Condition");

		internal static readonly PropertyChangedEventArgs ConditionKey = new PropertyChangedEventArgs("ConditionKey");

		internal static readonly PropertyChangedEventArgs Conditions = new PropertyChangedEventArgs("Conditions");

		internal static readonly PropertyChangedEventArgs ConditionValue = new PropertyChangedEventArgs("ConditionValue");

		internal static readonly PropertyChangedEventArgs ConfigurationItem = new PropertyChangedEventArgs("ConfigurationItem");

		internal static readonly PropertyChangedEventArgs ConnectionId = new PropertyChangedEventArgs("ConnectionId");

		internal static readonly PropertyChangedEventArgs ConstantCurrentThan = new PropertyChangedEventArgs("ConstantCurrentThan");

		internal static readonly PropertyChangedEventArgs ConstantVolatgeThan = new PropertyChangedEventArgs("ConstantVolatgeThan");

		internal static readonly PropertyChangedEventArgs Content = new PropertyChangedEventArgs("Content");

		internal static readonly PropertyChangedEventArgs Conver = new PropertyChangedEventArgs("Conver");

		internal static readonly PropertyChangedEventArgs Cp = new PropertyChangedEventArgs("Cp");

		internal static readonly PropertyChangedEventArgs CP_Current = new PropertyChangedEventArgs("CP_Current");

		internal static readonly PropertyChangedEventArgs CPLD_Version = new PropertyChangedEventArgs("CPLD_Version");

		internal static readonly PropertyChangedEventArgs CreatedTime = new PropertyChangedEventArgs("CreatedTime");

		internal static readonly PropertyChangedEventArgs CreateTime = new PropertyChangedEventArgs("CreateTime");

		internal static readonly PropertyChangedEventArgs CreatorId = new PropertyChangedEventArgs("CreatorId");

		internal static readonly PropertyChangedEventArgs Cs = new PropertyChangedEventArgs("Cs");

		internal static readonly PropertyChangedEventArgs CumulativeChargeCapacity = new PropertyChangedEventArgs("CumulativeChargeCapacity");

		internal static readonly PropertyChangedEventArgs CumulativeChargeEnergy = new PropertyChangedEventArgs("CumulativeChargeEnergy");

		internal static readonly PropertyChangedEventArgs CumulativeDischargeCapacity = new PropertyChangedEventArgs("CumulativeDischargeCapacity");

		internal static readonly PropertyChangedEventArgs CumulativeDischargeEnergy = new PropertyChangedEventArgs("CumulativeDischargeEnergy");

		internal static readonly PropertyChangedEventArgs CurData = new PropertyChangedEventArgs("CurData");

		internal static readonly PropertyChangedEventArgs CurrCarType = new PropertyChangedEventArgs("CurrCarType");

		internal static readonly PropertyChangedEventArgs Current = new PropertyChangedEventArgs("Current");

		internal static readonly PropertyChangedEventArgs CurrentBlockName = new PropertyChangedEventArgs("CurrentBlockName");

		internal static readonly PropertyChangedEventArgs CurrentChannel = new PropertyChangedEventArgs("CurrentChannel");

		internal static readonly PropertyChangedEventArgs CurrentInterval = new PropertyChangedEventArgs("CurrentInterval");

		internal static readonly PropertyChangedEventArgs CurrentProjectId = new PropertyChangedEventArgs("CurrentProjectId");

		internal static readonly PropertyChangedEventArgs CurrentProjectName = new PropertyChangedEventArgs("CurrentProjectName");

		internal static readonly PropertyChangedEventArgs CurrentStepIndex = new PropertyChangedEventArgs("CurrentStepIndex");

		internal static readonly PropertyChangedEventArgs CurrentTaskProgress = new PropertyChangedEventArgs("CurrentTaskProgress");

		internal static readonly PropertyChangedEventArgs CurrentValue = new PropertyChangedEventArgs("CurrentValue");

		internal static readonly PropertyChangedEventArgs CurrentVersion = new PropertyChangedEventArgs("CurrentVersion");

		internal static readonly PropertyChangedEventArgs CusValFormula = new PropertyChangedEventArgs("CusValFormula");

		internal static readonly PropertyChangedEventArgs CutConditionPara = new PropertyChangedEventArgs("CutConditionPara");

		internal static readonly PropertyChangedEventArgs CutLogic = new PropertyChangedEventArgs("CutLogic");

		internal static readonly PropertyChangedEventArgs CutParaType = new PropertyChangedEventArgs("CutParaType");

		internal static readonly PropertyChangedEventArgs CutSign = new PropertyChangedEventArgs("CutSign");

		internal static readonly PropertyChangedEventArgs CycChagerCapacity = new PropertyChangedEventArgs("CycChagerCapacity");

		internal static readonly PropertyChangedEventArgs CycChagerEnergy = new PropertyChangedEventArgs("CycChagerEnergy");

		internal static readonly PropertyChangedEventArgs CycDischagerCapacity = new PropertyChangedEventArgs("CycDischagerCapacity");

		internal static readonly PropertyChangedEventArgs CycDischagerEnergy = new PropertyChangedEventArgs("CycDischagerEnergy");

		internal static readonly PropertyChangedEventArgs Cycle = new PropertyChangedEventArgs("Cycle");

		internal static readonly PropertyChangedEventArgs CycleCount = new PropertyChangedEventArgs("CycleCount");

		internal static readonly PropertyChangedEventArgs CycleId = new PropertyChangedEventArgs("CycleId");

		internal static readonly PropertyChangedEventArgs CycleNum = new PropertyChangedEventArgs("CycleNum");

		internal static readonly PropertyChangedEventArgs CycleNumber = new PropertyChangedEventArgs("CycleNumber");

		internal static readonly PropertyChangedEventArgs DA2 = new PropertyChangedEventArgs("DA2");

		internal static readonly PropertyChangedEventArgs Data = new PropertyChangedEventArgs("Data");

		internal static readonly PropertyChangedEventArgs DataBits = new PropertyChangedEventArgs("DataBits");

		internal static readonly PropertyChangedEventArgs DataDate = new PropertyChangedEventArgs("DataDate");

		internal static readonly PropertyChangedEventArgs DataFormat = new PropertyChangedEventArgs("DataFormat");

		internal static readonly PropertyChangedEventArgs DataLength = new PropertyChangedEventArgs("DataLength");

		internal static readonly PropertyChangedEventArgs DataMaxLength = new PropertyChangedEventArgs("DataMaxLength");

		internal static readonly PropertyChangedEventArgs DataPath = new PropertyChangedEventArgs("DataPath");

		internal static readonly PropertyChangedEventArgs Datas = new PropertyChangedEventArgs("Datas");

		internal static readonly PropertyChangedEventArgs DataStr = new PropertyChangedEventArgs("DataStr");

		internal static readonly PropertyChangedEventArgs DataType = new PropertyChangedEventArgs("DataType");

		internal static readonly PropertyChangedEventArgs DateTime = new PropertyChangedEventArgs("DateTime");

		internal static readonly PropertyChangedEventArgs Db_Address = new PropertyChangedEventArgs("Db_Address");

		internal static readonly PropertyChangedEventArgs Db_Length = new PropertyChangedEventArgs("Db_Length");

		internal static readonly PropertyChangedEventArgs Db_Number = new PropertyChangedEventArgs("Db_Number");

		internal static readonly PropertyChangedEventArgs DbBaud = new PropertyChangedEventArgs("DbBaud");

		internal static readonly PropertyChangedEventArgs DBCFrameContents = new PropertyChangedEventArgs("DBCFrameContents");

		internal static readonly PropertyChangedEventArgs DBCId = new PropertyChangedEventArgs("DBCId");

		internal static readonly PropertyChangedEventArgs DBCName = new PropertyChangedEventArgs("DBCName");

		internal static readonly PropertyChangedEventArgs DCAC_Ver = new PropertyChangedEventArgs("DCAC_Ver");

		internal static readonly PropertyChangedEventArgs DCDC_Ver = new PropertyChangedEventArgs("DCDC_Ver");

		internal static readonly PropertyChangedEventArgs DCIR = new PropertyChangedEventArgs("DCIR");

		internal static readonly PropertyChangedEventArgs DCR = new PropertyChangedEventArgs("DCR");

		internal static readonly PropertyChangedEventArgs DdBaudrate = new PropertyChangedEventArgs("DdBaudrate");

		internal static readonly PropertyChangedEventArgs DebugVal1 = new PropertyChangedEventArgs("DebugVal1");

		internal static readonly PropertyChangedEventArgs DebugVal2 = new PropertyChangedEventArgs("DebugVal2");

		internal static readonly PropertyChangedEventArgs DebugVal3 = new PropertyChangedEventArgs("DebugVal3");

		internal static readonly PropertyChangedEventArgs DebugVal4 = new PropertyChangedEventArgs("DebugVal4");

		internal static readonly PropertyChangedEventArgs DefaultHeight = new PropertyChangedEventArgs("DefaultHeight");

		internal static readonly PropertyChangedEventArgs DefaultValue = new PropertyChangedEventArgs("DefaultValue");

		internal static readonly PropertyChangedEventArgs DefaultWidth = new PropertyChangedEventArgs("DefaultWidth");

		internal static readonly PropertyChangedEventArgs DelayTime = new PropertyChangedEventArgs("DelayTime");

		internal static readonly PropertyChangedEventArgs Deleted = new PropertyChangedEventArgs("Deleted");

		internal static readonly PropertyChangedEventArgs Describe = new PropertyChangedEventArgs("Describe");

		internal static readonly PropertyChangedEventArgs Description = new PropertyChangedEventArgs("Description");

		internal static readonly PropertyChangedEventArgs Detail = new PropertyChangedEventArgs("Detail");

		internal static readonly PropertyChangedEventArgs DevCanFD = new PropertyChangedEventArgs("DevCanFD");

		internal static readonly PropertyChangedEventArgs DevDescription = new PropertyChangedEventArgs("DevDescription");

		internal static readonly PropertyChangedEventArgs Device = new PropertyChangedEventArgs("Device");

		internal static readonly PropertyChangedEventArgs DeviceId = new PropertyChangedEventArgs("DeviceId");

		internal static readonly PropertyChangedEventArgs DeviceName = new PropertyChangedEventArgs("DeviceName");

		internal static readonly PropertyChangedEventArgs Devices = new PropertyChangedEventArgs("Devices");

		internal static readonly PropertyChangedEventArgs DeviceState = new PropertyChangedEventArgs("DeviceState");

		internal static readonly PropertyChangedEventArgs DeviceTestState = new PropertyChangedEventArgs("DeviceTestState");

		internal static readonly PropertyChangedEventArgs DeviceType = new PropertyChangedEventArgs("DeviceType");

		internal static readonly PropertyChangedEventArgs DevName = new PropertyChangedEventArgs("DevName");

		internal static readonly PropertyChangedEventArgs Diagram = new PropertyChangedEventArgs("Diagram");

		internal static readonly PropertyChangedEventArgs Dir = new PropertyChangedEventArgs("Dir");

		internal static readonly PropertyChangedEventArgs Direction = new PropertyChangedEventArgs("Direction");

		internal static readonly PropertyChangedEventArgs DischargeCapacity = new PropertyChangedEventArgs("DischargeCapacity");

		internal static readonly PropertyChangedEventArgs DisChargeCapacity = new PropertyChangedEventArgs("DisChargeCapacity");

		internal static readonly PropertyChangedEventArgs DischargeCurrent = new PropertyChangedEventArgs("DischargeCurrent");

		internal static readonly PropertyChangedEventArgs DischargeEnergy = new PropertyChangedEventArgs("DischargeEnergy");

		internal static readonly PropertyChangedEventArgs DisChargeEnergy = new PropertyChangedEventArgs("DisChargeEnergy");

		internal static readonly PropertyChangedEventArgs DischargeMeanVoltage = new PropertyChangedEventArgs("DischargeMeanVoltage");

		internal static readonly PropertyChangedEventArgs DischargePower = new PropertyChangedEventArgs("DischargePower");

		internal static readonly PropertyChangedEventArgs DischargeTime = new PropertyChangedEventArgs("DischargeTime");

		internal static readonly PropertyChangedEventArgs DischargeTimeDisplay = new PropertyChangedEventArgs("DischargeTimeDisplay");

		internal static readonly PropertyChangedEventArgs DischargeVoltage = new PropertyChangedEventArgs("DischargeVoltage");

		internal static readonly PropertyChangedEventArgs DischargingMedianVoltage = new PropertyChangedEventArgs("DischargingMedianVoltage");

		internal static readonly PropertyChangedEventArgs Discrepancy = new PropertyChangedEventArgs("Discrepancy");

		internal static readonly PropertyChangedEventArgs DisplayName = new PropertyChangedEventArgs("DisplayName");

		internal static readonly PropertyChangedEventArgs DisPlayName = new PropertyChangedEventArgs("DisPlayName");

		internal static readonly PropertyChangedEventArgs DisplayPageInfo = new PropertyChangedEventArgs("DisplayPageInfo");

		internal static readonly PropertyChangedEventArgs DisplayValType = new PropertyChangedEventArgs("DisplayValType");

		internal static readonly PropertyChangedEventArgs DisplayValue = new PropertyChangedEventArgs("DisplayValue");

		internal static readonly PropertyChangedEventArgs Dlc = new PropertyChangedEventArgs("Dlc");

		internal static readonly PropertyChangedEventArgs Done = new PropertyChangedEventArgs("Done");

		internal static readonly PropertyChangedEventArgs DoWork = new PropertyChangedEventArgs("DoWork");

		internal static readonly PropertyChangedEventArgs DriverFilePath = new PropertyChangedEventArgs("DriverFilePath");

		internal static readonly PropertyChangedEventArgs DSP_Version = new PropertyChangedEventArgs("DSP_Version");

		internal static readonly PropertyChangedEventArgs Duration = new PropertyChangedEventArgs("Duration");

		internal static readonly PropertyChangedEventArgs DvIndex = new PropertyChangedEventArgs("DvIndex");

		internal static readonly PropertyChangedEventArgs EisCurrent = new PropertyChangedEventArgs("EisCurrent");

		internal static readonly PropertyChangedEventArgs EisData = new PropertyChangedEventArgs("EisData");

		internal static readonly PropertyChangedEventArgs EisDeviceModel = new PropertyChangedEventArgs("EisDeviceModel");

		internal static readonly PropertyChangedEventArgs EisNumber = new PropertyChangedEventArgs("EisNumber");

		internal static readonly PropertyChangedEventArgs EisVoltage = new PropertyChangedEventArgs("EisVoltage");

		internal static readonly PropertyChangedEventArgs ElapsedTime = new PropertyChangedEventArgs("ElapsedTime");

		internal static readonly PropertyChangedEventArgs ElectricPairNumber = new PropertyChangedEventArgs("ElectricPairNumber");

		internal static readonly PropertyChangedEventArgs Enable = new PropertyChangedEventArgs("Enable");

		internal static readonly PropertyChangedEventArgs EnablePeripheral = new PropertyChangedEventArgs("EnablePeripheral");

		internal static readonly PropertyChangedEventArgs End = new PropertyChangedEventArgs("End");

		internal static readonly PropertyChangedEventArgs EndCurrent = new PropertyChangedEventArgs("EndCurrent");

		internal static readonly PropertyChangedEventArgs EndExForce = new PropertyChangedEventArgs("EndExForce");

		internal static readonly PropertyChangedEventArgs EndId = new PropertyChangedEventArgs("EndId");

		internal static readonly PropertyChangedEventArgs EndID = new PropertyChangedEventArgs("EndID");

		internal static readonly PropertyChangedEventArgs EndTemperature = new PropertyChangedEventArgs("EndTemperature");

		internal static readonly PropertyChangedEventArgs EndTemps = new PropertyChangedEventArgs("EndTemps");

		internal static readonly PropertyChangedEventArgs EndTime = new PropertyChangedEventArgs("EndTime");

		internal static readonly PropertyChangedEventArgs EndVoltage = new PropertyChangedEventArgs("EndVoltage");

		internal static readonly PropertyChangedEventArgs EndVoltages = new PropertyChangedEventArgs("EndVoltages");

		internal static readonly PropertyChangedEventArgs Energy = new PropertyChangedEventArgs("Energy");

		internal static readonly PropertyChangedEventArgs Entities = new PropertyChangedEventArgs("Entities");

		internal static readonly PropertyChangedEventArgs EolDatas = new PropertyChangedEventArgs("EolDatas");

		internal static readonly PropertyChangedEventArgs EolStepDatas = new PropertyChangedEventArgs("EolStepDatas");

		internal static readonly PropertyChangedEventArgs ErrCode = new PropertyChangedEventArgs("ErrCode");

		internal static readonly PropertyChangedEventArgs Errinfo = new PropertyChangedEventArgs("Errinfo");

		internal static readonly PropertyChangedEventArgs ErrInfo = new PropertyChangedEventArgs("ErrInfo");

		internal static readonly PropertyChangedEventArgs ErrorMsg = new PropertyChangedEventArgs("ErrorMsg");

		internal static readonly PropertyChangedEventArgs ExcitationCurrent = new PropertyChangedEventArgs("ExcitationCurrent");

		internal static readonly PropertyChangedEventArgs Executed = new PropertyChangedEventArgs("Executed");

		internal static readonly PropertyChangedEventArgs ExecuteList = new PropertyChangedEventArgs("ExecuteList");

		internal static readonly PropertyChangedEventArgs ExecuteLog = new PropertyChangedEventArgs("ExecuteLog");

		internal static readonly PropertyChangedEventArgs ExecuteType = new PropertyChangedEventArgs("ExecuteType");

		internal static readonly PropertyChangedEventArgs ExecutionCommand = new PropertyChangedEventArgs("ExecutionCommand");

		internal static readonly PropertyChangedEventArgs ExecutionConditions = new PropertyChangedEventArgs("ExecutionConditions");

		internal static readonly PropertyChangedEventArgs ExtendedParams = new PropertyChangedEventArgs("ExtendedParams");

		internal static readonly PropertyChangedEventArgs Factor = new PropertyChangedEventArgs("Factor");

		internal static readonly PropertyChangedEventArgs FaultCause = new PropertyChangedEventArgs("FaultCause");

		internal static readonly PropertyChangedEventArgs FaultCode = new PropertyChangedEventArgs("FaultCode");

		internal static readonly PropertyChangedEventArgs Filter = new PropertyChangedEventArgs("Filter");

		internal static readonly PropertyChangedEventArgs FirstName = new PropertyChangedEventArgs("FirstName");

		internal static readonly PropertyChangedEventArgs Flag = new PropertyChangedEventArgs("Flag");

		internal static readonly PropertyChangedEventArgs FlowId = new PropertyChangedEventArgs("FlowId");

		internal static readonly PropertyChangedEventArgs FormatType = new PropertyChangedEventArgs("FormatType");

		internal static readonly PropertyChangedEventArgs Formula = new PropertyChangedEventArgs("Formula");

		internal static readonly PropertyChangedEventArgs FrameContents = new PropertyChangedEventArgs("FrameContents");

		internal static readonly PropertyChangedEventArgs FrameData = new PropertyChangedEventArgs("FrameData");

		internal static readonly PropertyChangedEventArgs FrameDetails = new PropertyChangedEventArgs("FrameDetails");

		internal static readonly PropertyChangedEventArgs FrameId = new PropertyChangedEventArgs("FrameId");

		internal static readonly PropertyChangedEventArgs Frames = new PropertyChangedEventArgs("Frames");

		internal static readonly PropertyChangedEventArgs FrameType = new PropertyChangedEventArgs("FrameType");

		internal static readonly PropertyChangedEventArgs FrameView = new PropertyChangedEventArgs("FrameView");

		internal static readonly PropertyChangedEventArgs FreqRange = new PropertyChangedEventArgs("FreqRange");

		internal static readonly PropertyChangedEventArgs Frequency = new PropertyChangedEventArgs("Frequency");

		internal static readonly PropertyChangedEventArgs FrequencyConversion = new PropertyChangedEventArgs("FrequencyConversion");

		internal static readonly PropertyChangedEventArgs FrequencyEnd = new PropertyChangedEventArgs("FrequencyEnd");

		internal static readonly PropertyChangedEventArgs FrequencyIndex = new PropertyChangedEventArgs("FrequencyIndex");

		internal static readonly PropertyChangedEventArgs FrequencyStart = new PropertyChangedEventArgs("FrequencyStart");

		internal static readonly PropertyChangedEventArgs Frq = new PropertyChangedEventArgs("Frq");

		internal static readonly PropertyChangedEventArgs GlobalCondition = new PropertyChangedEventArgs("GlobalCondition");

		internal static readonly PropertyChangedEventArgs Group = new PropertyChangedEventArgs("Group");

		internal static readonly PropertyChangedEventArgs Hardware = new PropertyChangedEventArgs("Hardware");

		internal static readonly PropertyChangedEventArgs HasCanLog = new PropertyChangedEventArgs("HasCanLog");

		internal static readonly PropertyChangedEventArgs HasErr = new PropertyChangedEventArgs("HasErr");

		internal static readonly PropertyChangedEventArgs HasExecutionCondition = new PropertyChangedEventArgs("HasExecutionCondition");

		internal static readonly PropertyChangedEventArgs HasExternalDeviceChannelMapping = new PropertyChangedEventArgs("HasExternalDeviceChannelMapping");

		internal static readonly PropertyChangedEventArgs HasJudgmentCondition = new PropertyChangedEventArgs("HasJudgmentCondition");

		internal static readonly PropertyChangedEventArgs HasJumpCondition = new PropertyChangedEventArgs("HasJumpCondition");

		internal static readonly PropertyChangedEventArgs HasKey = new PropertyChangedEventArgs("HasKey");

		internal static readonly PropertyChangedEventArgs HasLoopCondition = new PropertyChangedEventArgs("HasLoopCondition");

		internal static readonly PropertyChangedEventArgs HasSensor = new PropertyChangedEventArgs("HasSensor");

		internal static readonly PropertyChangedEventArgs HistoryDatas = new PropertyChangedEventArgs("HistoryDatas");

		internal static readonly PropertyChangedEventArgs HistoryKey = new PropertyChangedEventArgs("HistoryKey");

		internal static readonly PropertyChangedEventArgs Host = new PropertyChangedEventArgs("Host");

		internal static readonly PropertyChangedEventArgs HostName = new PropertyChangedEventArgs("HostName");

		internal static readonly PropertyChangedEventArgs Hour = new PropertyChangedEventArgs("Hour");

		internal static readonly PropertyChangedEventArgs HV_Plug = new PropertyChangedEventArgs("HV_Plug");

		internal static readonly PropertyChangedEventArgs iChillerState = new PropertyChangedEventArgs("iChillerState");

		internal static readonly PropertyChangedEventArgs ICount = new PropertyChangedEventArgs("ICount");

		internal static readonly PropertyChangedEventArgs id = new PropertyChangedEventArgs("id");

		internal static readonly PropertyChangedEventArgs Id = new PropertyChangedEventArgs("Id");

		internal static readonly PropertyChangedEventArgs Identifier = new PropertyChangedEventArgs("Identifier");

		internal static readonly PropertyChangedEventArgs Im = new PropertyChangedEventArgs("Im");

		internal static readonly PropertyChangedEventArgs Imaginary = new PropertyChangedEventArgs("Imaginary");

		internal static readonly PropertyChangedEventArgs ImaginaryDisplay = new PropertyChangedEventArgs("ImaginaryDisplay");

		internal static readonly PropertyChangedEventArgs Imp = new PropertyChangedEventArgs("Imp");

		internal static readonly PropertyChangedEventArgs ImpedanceValue = new PropertyChangedEventArgs("ImpedanceValue");

		internal static readonly PropertyChangedEventArgs ImpMsec = new PropertyChangedEventArgs("ImpMsec");

		internal static readonly PropertyChangedEventArgs ImpUbatt = new PropertyChangedEventArgs("ImpUbatt");

		internal static readonly PropertyChangedEventArgs ImpUbattMsec = new PropertyChangedEventArgs("ImpUbattMsec");

		internal static readonly PropertyChangedEventArgs IncubatorHum = new PropertyChangedEventArgs("IncubatorHum");

		internal static readonly PropertyChangedEventArgs IncubatorTemp = new PropertyChangedEventArgs("IncubatorTemp");

		internal static readonly PropertyChangedEventArgs Index = new PropertyChangedEventArgs("Index");

		internal static readonly PropertyChangedEventArgs Index_CAN = new PropertyChangedEventArgs("Index_CAN");

		internal static readonly PropertyChangedEventArgs Index_FK = new PropertyChangedEventArgs("Index_FK");

		internal static readonly PropertyChangedEventArgs Index_PK = new PropertyChangedEventArgs("Index_PK");

		internal static readonly PropertyChangedEventArgs InEdit = new PropertyChangedEventArgs("InEdit");

		internal static readonly PropertyChangedEventArgs Info = new PropertyChangedEventArgs("Info");

		internal static readonly PropertyChangedEventArgs Infos = new PropertyChangedEventArgs("Infos");

		internal static readonly PropertyChangedEventArgs Instruction = new PropertyChangedEventArgs("Instruction");

		internal static readonly PropertyChangedEventArgs InstructionId = new PropertyChangedEventArgs("InstructionId");

		internal static readonly PropertyChangedEventArgs InstructionName = new PropertyChangedEventArgs("InstructionName");

		internal static readonly PropertyChangedEventArgs instructions = new PropertyChangedEventArgs("instructions");

		internal static readonly PropertyChangedEventArgs Instructions = new PropertyChangedEventArgs("Instructions");

		internal static readonly PropertyChangedEventArgs InternalResistance = new PropertyChangedEventArgs("InternalResistance");

		internal static readonly PropertyChangedEventArgs Interval = new PropertyChangedEventArgs("Interval");

		internal static readonly PropertyChangedEventArgs Introduce = new PropertyChangedEventArgs("Introduce");

		internal static readonly PropertyChangedEventArgs IO_Input_Port_0 = new PropertyChangedEventArgs("IO_Input_Port_0");

		internal static readonly PropertyChangedEventArgs IO_Input_Port_1 = new PropertyChangedEventArgs("IO_Input_Port_1");

		internal static readonly PropertyChangedEventArgs IO_Input_Port_2 = new PropertyChangedEventArgs("IO_Input_Port_2");

		internal static readonly PropertyChangedEventArgs IO_Input_Port_3 = new PropertyChangedEventArgs("IO_Input_Port_3");

		internal static readonly PropertyChangedEventArgs IO_Input_Port_4 = new PropertyChangedEventArgs("IO_Input_Port_4");

		internal static readonly PropertyChangedEventArgs IO_Input_Port_5 = new PropertyChangedEventArgs("IO_Input_Port_5");

		internal static readonly PropertyChangedEventArgs IO_Input_Port_6 = new PropertyChangedEventArgs("IO_Input_Port_6");

		internal static readonly PropertyChangedEventArgs IO_Input_Port_7 = new PropertyChangedEventArgs("IO_Input_Port_7");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_0 = new PropertyChangedEventArgs("IO_Output_Port_0");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_1 = new PropertyChangedEventArgs("IO_Output_Port_1");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_10 = new PropertyChangedEventArgs("IO_Output_Port_10");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_11 = new PropertyChangedEventArgs("IO_Output_Port_11");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_12 = new PropertyChangedEventArgs("IO_Output_Port_12");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_13 = new PropertyChangedEventArgs("IO_Output_Port_13");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_14 = new PropertyChangedEventArgs("IO_Output_Port_14");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_15 = new PropertyChangedEventArgs("IO_Output_Port_15");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_2 = new PropertyChangedEventArgs("IO_Output_Port_2");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_3 = new PropertyChangedEventArgs("IO_Output_Port_3");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_4 = new PropertyChangedEventArgs("IO_Output_Port_4");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_5 = new PropertyChangedEventArgs("IO_Output_Port_5");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_6 = new PropertyChangedEventArgs("IO_Output_Port_6");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_7 = new PropertyChangedEventArgs("IO_Output_Port_7");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_8 = new PropertyChangedEventArgs("IO_Output_Port_8");

		internal static readonly PropertyChangedEventArgs IO_Output_Port_9 = new PropertyChangedEventArgs("IO_Output_Port_9");

		internal static readonly PropertyChangedEventArgs Ip = new PropertyChangedEventArgs("Ip");

		internal static readonly PropertyChangedEventArgs IP = new PropertyChangedEventArgs("IP");

		internal static readonly PropertyChangedEventArgs IsCan = new PropertyChangedEventArgs("IsCan");

		internal static readonly PropertyChangedEventArgs IsCanFD = new PropertyChangedEventArgs("IsCanFD");

		internal static readonly PropertyChangedEventArgs IsChanged = new PropertyChangedEventArgs("IsChanged");

		internal static readonly PropertyChangedEventArgs IsCharge = new PropertyChangedEventArgs("IsCharge");

		internal static readonly PropertyChangedEventArgs IsChecked = new PropertyChangedEventArgs("IsChecked");

		internal static readonly PropertyChangedEventArgs IsCurrentStable = new PropertyChangedEventArgs("IsCurrentStable");

		internal static readonly PropertyChangedEventArgs IsData = new PropertyChangedEventArgs("IsData");

		internal static readonly PropertyChangedEventArgs IsDischarge = new PropertyChangedEventArgs("IsDischarge");

		internal static readonly PropertyChangedEventArgs IsDisplay = new PropertyChangedEventArgs("IsDisplay");

		internal static readonly PropertyChangedEventArgs IsEdit = new PropertyChangedEventArgs("IsEdit");

		internal static readonly PropertyChangedEventArgs IsEnable = new PropertyChangedEventArgs("IsEnable");

		internal static readonly PropertyChangedEventArgs IsEndpoint = new PropertyChangedEventArgs("IsEndpoint");

		internal static readonly PropertyChangedEventArgs IsExecuted = new PropertyChangedEventArgs("IsExecuted");

		internal static readonly PropertyChangedEventArgs IsExecutionConditionEdit = new PropertyChangedEventArgs("IsExecutionConditionEdit");

		internal static readonly PropertyChangedEventArgs IsExpanded = new PropertyChangedEventArgs("IsExpanded");

		internal static readonly PropertyChangedEventArgs IsExtendedFrame = new PropertyChangedEventArgs("IsExtendedFrame");

		internal static readonly PropertyChangedEventArgs IsLimited = new PropertyChangedEventArgs("IsLimited");

		internal static readonly PropertyChangedEventArgs IsNotFirst = new PropertyChangedEventArgs("IsNotFirst");

		internal static readonly PropertyChangedEventArgs IsNotLast = new PropertyChangedEventArgs("IsNotLast");

		internal static readonly PropertyChangedEventArgs IsolationMeasurement_HV_CircuitOutsideContactor_Neg = new PropertyChangedEventArgs("IsolationMeasurement_HV_CircuitOutsideContactor_Neg");

		internal static readonly PropertyChangedEventArgs IsolationMeasurement_HV_CircuitOutsideContactor_Pos = new PropertyChangedEventArgs("IsolationMeasurement_HV_CircuitOutsideContactor_Pos");

		internal static readonly PropertyChangedEventArgs IsolationMeasurement_MainPole_A = new PropertyChangedEventArgs("IsolationMeasurement_MainPole_A");

		internal static readonly PropertyChangedEventArgs IsolationMeasurement_MainPole_E = new PropertyChangedEventArgs("IsolationMeasurement_MainPole_E");

		internal static readonly PropertyChangedEventArgs IsolationMeasurement_Point_B = new PropertyChangedEventArgs("IsolationMeasurement_Point_B");

		internal static readonly PropertyChangedEventArgs IsolationMeasurement_Point_C = new PropertyChangedEventArgs("IsolationMeasurement_Point_C");

		internal static readonly PropertyChangedEventArgs IsolationMeasurement_Point_D = new PropertyChangedEventArgs("IsolationMeasurement_Point_D");

		internal static readonly PropertyChangedEventArgs IsOn = new PropertyChangedEventArgs("IsOn");

		internal static readonly PropertyChangedEventArgs IsOutput = new PropertyChangedEventArgs("IsOutput");

		internal static readonly PropertyChangedEventArgs IsPass = new PropertyChangedEventArgs("IsPass");

		internal static readonly PropertyChangedEventArgs IsPlcRead = new PropertyChangedEventArgs("IsPlcRead");

		internal static readonly PropertyChangedEventArgs IsPointOpen = new PropertyChangedEventArgs("IsPointOpen");

		internal static readonly PropertyChangedEventArgs IsReceive = new PropertyChangedEventArgs("IsReceive");

		internal static readonly PropertyChangedEventArgs IsRemoteFrame = new PropertyChangedEventArgs("IsRemoteFrame");

		internal static readonly PropertyChangedEventArgs IsStandVariable = new PropertyChangedEventArgs("IsStandVariable");

		internal static readonly PropertyChangedEventArgs IsSuccessfully = new PropertyChangedEventArgs("IsSuccessfully");

		internal static readonly PropertyChangedEventArgs IsSwitch = new PropertyChangedEventArgs("IsSwitch");

		internal static readonly PropertyChangedEventArgs IsTips = new PropertyChangedEventArgs("IsTips");

		internal static readonly PropertyChangedEventArgs IsUds = new PropertyChangedEventArgs("IsUds");

		internal static readonly PropertyChangedEventArgs IsUDS = new PropertyChangedEventArgs("IsUDS");

		internal static readonly PropertyChangedEventArgs IsUpload = new PropertyChangedEventArgs("IsUpload");

		internal static readonly PropertyChangedEventArgs IsVoltageStable = new PropertyChangedEventArgs("IsVoltageStable");

		internal static readonly PropertyChangedEventArgs JsonData = new PropertyChangedEventArgs("JsonData");

		internal static readonly PropertyChangedEventArgs JudgmentConditions = new PropertyChangedEventArgs("JudgmentConditions");

		internal static readonly PropertyChangedEventArgs JumpConditions = new PropertyChangedEventArgs("JumpConditions");

		internal static readonly PropertyChangedEventArgs JumpToStep_False = new PropertyChangedEventArgs("JumpToStep_False");

		internal static readonly PropertyChangedEventArgs JumpToStep_True = new PropertyChangedEventArgs("JumpToStep_True");

		internal static readonly PropertyChangedEventArgs Key = new PropertyChangedEventArgs("Key");

		internal static readonly PropertyChangedEventArgs KeyDescription = new PropertyChangedEventArgs("KeyDescription");

		internal static readonly PropertyChangedEventArgs KeyInfo = new PropertyChangedEventArgs("KeyInfo");

		internal static readonly PropertyChangedEventArgs LastBackupPath = new PropertyChangedEventArgs("LastBackupPath");

		internal static readonly PropertyChangedEventArgs LastBackupTime = new PropertyChangedEventArgs("LastBackupTime");

		internal static readonly PropertyChangedEventArgs LastBackupUser = new PropertyChangedEventArgs("LastBackupUser");

		internal static readonly PropertyChangedEventArgs LastPos = new PropertyChangedEventArgs("LastPos");

		internal static readonly PropertyChangedEventArgs LastRestoreTime = new PropertyChangedEventArgs("LastRestoreTime");

		internal static readonly PropertyChangedEventArgs LastRestoreUser = new PropertyChangedEventArgs("LastRestoreUser");

		internal static readonly PropertyChangedEventArgs LastTime = new PropertyChangedEventArgs("LastTime");

		internal static readonly PropertyChangedEventArgs Len = new PropertyChangedEventArgs("Len");

		internal static readonly PropertyChangedEventArgs Limit = new PropertyChangedEventArgs("Limit");

		internal static readonly PropertyChangedEventArgs LocalPort = new PropertyChangedEventArgs("LocalPort");

		internal static readonly PropertyChangedEventArgs LocationFactory = new PropertyChangedEventArgs("LocationFactory");

		internal static readonly PropertyChangedEventArgs LogInfos = new PropertyChangedEventArgs("LogInfos");

		internal static readonly PropertyChangedEventArgs logType = new PropertyChangedEventArgs("logType");

		internal static readonly PropertyChangedEventArgs LogType = new PropertyChangedEventArgs("LogType");

		internal static readonly PropertyChangedEventArgs LoopConditions = new PropertyChangedEventArgs("LoopConditions");

		internal static readonly PropertyChangedEventArgs LoopCount = new PropertyChangedEventArgs("LoopCount");

		internal static readonly PropertyChangedEventArgs LoopKey = new PropertyChangedEventArgs("LoopKey");

		internal static readonly PropertyChangedEventArgs LoopLimit = new PropertyChangedEventArgs("LoopLimit");

		internal static readonly PropertyChangedEventArgs LoopTimeout = new PropertyChangedEventArgs("LoopTimeout");

		internal static readonly PropertyChangedEventArgs Low_Voltage_Measurement_Point_1 = new PropertyChangedEventArgs("Low_Voltage_Measurement_Point_1");

		internal static readonly PropertyChangedEventArgs Low_Voltage_Measurement_Point_2 = new PropertyChangedEventArgs("Low_Voltage_Measurement_Point_2");

		internal static readonly PropertyChangedEventArgs Low_Voltage_Measurement_Point_3 = new PropertyChangedEventArgs("Low_Voltage_Measurement_Point_3");

		internal static readonly PropertyChangedEventArgs Low_Voltage_Measurement_Request = new PropertyChangedEventArgs("Low_Voltage_Measurement_Request");

		internal static readonly PropertyChangedEventArgs LV_PSU = new PropertyChangedEventArgs("LV_PSU");

		internal static readonly PropertyChangedEventArgs LV_PSU_Max_Current = new PropertyChangedEventArgs("LV_PSU_Max_Current");

		internal static readonly PropertyChangedEventArgs LV_PSU_Max_Voltage = new PropertyChangedEventArgs("LV_PSU_Max_Voltage");

		internal static readonly PropertyChangedEventArgs LV_PSU_Over_Voltage_Protection = new PropertyChangedEventArgs("LV_PSU_Over_Voltage_Protection");

		internal static readonly PropertyChangedEventArgs Mac = new PropertyChangedEventArgs("Mac");

		internal static readonly PropertyChangedEventArgs Magnitude = new PropertyChangedEventArgs("Magnitude");

		internal static readonly PropertyChangedEventArgs MagnitudeDisplay = new PropertyChangedEventArgs("MagnitudeDisplay");

		internal static readonly PropertyChangedEventArgs MainCutPara = new PropertyChangedEventArgs("MainCutPara");

		internal static readonly PropertyChangedEventArgs MappingMaster = new PropertyChangedEventArgs("MappingMaster");

		internal static readonly PropertyChangedEventArgs MappingName = new PropertyChangedEventArgs("MappingName");

		internal static readonly PropertyChangedEventArgs Max = new PropertyChangedEventArgs("Max");

		internal static readonly PropertyChangedEventArgs MaxExForce = new PropertyChangedEventArgs("MaxExForce");

		internal static readonly PropertyChangedEventArgs MeanVoltage = new PropertyChangedEventArgs("MeanVoltage");

		internal static readonly PropertyChangedEventArgs MeasurementSequence = new PropertyChangedEventArgs("MeasurementSequence");

		internal static readonly PropertyChangedEventArgs MedianMachineDisplay = new PropertyChangedEventArgs("MedianMachineDisplay");

		internal static readonly PropertyChangedEventArgs MedianMachineName = new PropertyChangedEventArgs("MedianMachineName");

		internal static readonly PropertyChangedEventArgs Message = new PropertyChangedEventArgs("Message");

		internal static readonly PropertyChangedEventArgs Messages = new PropertyChangedEventArgs("Messages");

		internal static readonly PropertyChangedEventArgs Method = new PropertyChangedEventArgs("Method");

		internal static readonly PropertyChangedEventArgs Min = new PropertyChangedEventArgs("Min");

		internal static readonly PropertyChangedEventArgs MinExForce = new PropertyChangedEventArgs("MinExForce");

		internal static readonly PropertyChangedEventArgs Minute = new PropertyChangedEventArgs("Minute");

		internal static readonly PropertyChangedEventArgs MODEL = new PropertyChangedEventArgs("MODEL");

		internal static readonly PropertyChangedEventArgs Modules = new PropertyChangedEventArgs("Modules");

		internal static readonly PropertyChangedEventArgs ModuleStatus = new PropertyChangedEventArgs("ModuleStatus");

		internal static readonly PropertyChangedEventArgs ModuleTemperature = new PropertyChangedEventArgs("ModuleTemperature");

		internal static readonly PropertyChangedEventArgs MonitorInstruction = new PropertyChangedEventArgs("MonitorInstruction");

		internal static readonly PropertyChangedEventArgs MonitorValues = new PropertyChangedEventArgs("MonitorValues");

		internal static readonly PropertyChangedEventArgs MountCanDevices = new PropertyChangedEventArgs("MountCanDevices");

		internal static readonly PropertyChangedEventArgs MSD_Relay = new PropertyChangedEventArgs("MSD_Relay");

		internal static readonly PropertyChangedEventArgs Msg = new PropertyChangedEventArgs("Msg");

		internal static readonly PropertyChangedEventArgs Multiplex = new PropertyChangedEventArgs("Multiplex");

		internal static readonly PropertyChangedEventArgs Name = new PropertyChangedEventArgs("Name");

		internal static readonly PropertyChangedEventArgs NameFirst = new PropertyChangedEventArgs("NameFirst");

		internal static readonly PropertyChangedEventArgs NET_Ver = new PropertyChangedEventArgs("NET_Ver");

		internal static readonly PropertyChangedEventArgs NetCan = new PropertyChangedEventArgs("NetCan");

		internal static readonly PropertyChangedEventArgs NETMODE = new PropertyChangedEventArgs("NETMODE");

		internal static readonly PropertyChangedEventArgs NextTime = new PropertyChangedEventArgs("NextTime");

		internal static readonly PropertyChangedEventArgs nickname = new PropertyChangedEventArgs("nickname");

		internal static readonly PropertyChangedEventArgs NickName = new PropertyChangedEventArgs("NickName");

		internal static readonly PropertyChangedEventArgs NominalCapacity = new PropertyChangedEventArgs("NominalCapacity");

		internal static readonly PropertyChangedEventArgs None = new PropertyChangedEventArgs("None");

		internal static readonly PropertyChangedEventArgs Note = new PropertyChangedEventArgs("Note");

		internal static readonly PropertyChangedEventArgs Ocv = new PropertyChangedEventArgs("Ocv");

		internal static readonly PropertyChangedEventArgs OCV = new PropertyChangedEventArgs("OCV");

		internal static readonly PropertyChangedEventArgs OcvDisplay = new PropertyChangedEventArgs("OcvDisplay");

		internal static readonly PropertyChangedEventArgs Off = new PropertyChangedEventArgs("Off");

		internal static readonly PropertyChangedEventArgs Offset = new PropertyChangedEventArgs("Offset");

		internal static readonly PropertyChangedEventArgs On = new PropertyChangedEventArgs("On");

		internal static readonly PropertyChangedEventArgs OpenVoltage = new PropertyChangedEventArgs("OpenVoltage");

		internal static readonly PropertyChangedEventArgs operateType = new PropertyChangedEventArgs("operateType");

		internal static readonly PropertyChangedEventArgs OperateType = new PropertyChangedEventArgs("OperateType");

		internal static readonly PropertyChangedEventArgs OperateUser = new PropertyChangedEventArgs("OperateUser");

		internal static readonly PropertyChangedEventArgs OrderBy = new PropertyChangedEventArgs("OrderBy");

		internal static readonly PropertyChangedEventArgs OrderbyDescending = new PropertyChangedEventArgs("OrderbyDescending");

		internal static readonly PropertyChangedEventArgs OrderNum = new PropertyChangedEventArgs("OrderNum");

		internal static readonly PropertyChangedEventArgs Orders = new PropertyChangedEventArgs("Orders");

		internal static readonly PropertyChangedEventArgs OriData = new PropertyChangedEventArgs("OriData");

		internal static readonly PropertyChangedEventArgs OriDataHis = new PropertyChangedEventArgs("OriDataHis");

		internal static readonly PropertyChangedEventArgs OriVal = new PropertyChangedEventArgs("OriVal");

		internal static readonly PropertyChangedEventArgs OverDriven = new PropertyChangedEventArgs("OverDriven");

		internal static readonly PropertyChangedEventArgs OverloadAuxiliary = new PropertyChangedEventArgs("OverloadAuxiliary");

		internal static readonly PropertyChangedEventArgs OverloadVoltage = new PropertyChangedEventArgs("OverloadVoltage");

		internal static readonly PropertyChangedEventArgs P_LowerLimit = new PropertyChangedEventArgs("P_LowerLimit");

		internal static readonly PropertyChangedEventArgs P_UperLimit = new PropertyChangedEventArgs("P_UperLimit");

		internal static readonly PropertyChangedEventArgs PackageCount = new PropertyChangedEventArgs("PackageCount");

		internal static readonly PropertyChangedEventArgs PackVoltage_02_U_Main_Relay_HV_Neg = new PropertyChangedEventArgs("PackVoltage_02_U_Main_Relay_HV_Neg");

		internal static readonly PropertyChangedEventArgs PackVoltage_17_U_Main_Relay_HV_Pos = new PropertyChangedEventArgs("PackVoltage_17_U_Main_Relay_HV_Pos");

		internal static readonly PropertyChangedEventArgs PackVoltage_CIDD_POS_1 = new PropertyChangedEventArgs("PackVoltage_CIDD_POS_1");

		internal static readonly PropertyChangedEventArgs PackVoltage_DC_Charge_N1 = new PropertyChangedEventArgs("PackVoltage_DC_Charge_N1");

		internal static readonly PropertyChangedEventArgs PackVoltage_DC_Charge_P1 = new PropertyChangedEventArgs("PackVoltage_DC_Charge_P1");

		internal static readonly PropertyChangedEventArgs PackVoltage_IEM_Neg = new PropertyChangedEventArgs("PackVoltage_IEM_Neg");

		internal static readonly PropertyChangedEventArgs PackVoltage_MSD_02_U_Main_Relay_HV_Neg = new PropertyChangedEventArgs("PackVoltage_MSD_02_U_Main_Relay_HV_Neg");

		internal static readonly PropertyChangedEventArgs PackVoltage_MSD_17_U_Main_Relay_HV_Pos = new PropertyChangedEventArgs("PackVoltage_MSD_17_U_Main_Relay_HV_Pos");

		internal static readonly PropertyChangedEventArgs PageID = new PropertyChangedEventArgs("PageID");

		internal static readonly PropertyChangedEventArgs PageInfo = new PropertyChangedEventArgs("PageInfo");

		internal static readonly PropertyChangedEventArgs PageInfoDisplay = new PropertyChangedEventArgs("PageInfoDisplay");

		internal static readonly PropertyChangedEventArgs PageName = new PropertyChangedEventArgs("PageName");

		internal static readonly PropertyChangedEventArgs PageNo = new PropertyChangedEventArgs("PageNo");

		internal static readonly PropertyChangedEventArgs PageNumber = new PropertyChangedEventArgs("PageNumber");

		internal static readonly PropertyChangedEventArgs PageSize = new PropertyChangedEventArgs("PageSize");

		internal static readonly PropertyChangedEventArgs Pairs = new PropertyChangedEventArgs("Pairs");

		internal static readonly PropertyChangedEventArgs Parameter = new PropertyChangedEventArgs("Parameter");

		internal static readonly PropertyChangedEventArgs ParameterCount = new PropertyChangedEventArgs("ParameterCount");

		internal static readonly PropertyChangedEventArgs Params = new PropertyChangedEventArgs("Params");

		internal static readonly PropertyChangedEventArgs Parity = new PropertyChangedEventArgs("Parity");

		internal static readonly PropertyChangedEventArgs Password = new PropertyChangedEventArgs("Password");

		internal static readonly PropertyChangedEventArgs Path = new PropertyChangedEventArgs("Path");

		internal static readonly PropertyChangedEventArgs PcieCanFD = new PropertyChangedEventArgs("PcieCanFD");

		internal static readonly PropertyChangedEventArgs Period = new PropertyChangedEventArgs("Period");

		internal static readonly PropertyChangedEventArgs PeripheralDevices = new PropertyChangedEventArgs("PeripheralDevices");

		internal static readonly PropertyChangedEventArgs PeripheralType = new PropertyChangedEventArgs("PeripheralType");

		internal static readonly PropertyChangedEventArgs PeripheralValues = new PropertyChangedEventArgs("PeripheralValues");

		internal static readonly PropertyChangedEventArgs Permissions = new PropertyChangedEventArgs("Permissions");

		internal static readonly PropertyChangedEventArgs Ph = new PropertyChangedEventArgs("Ph");

		internal static readonly PropertyChangedEventArgs Phase = new PropertyChangedEventArgs("Phase");

		internal static readonly PropertyChangedEventArgs Phase_Seg1 = new PropertyChangedEventArgs("Phase_Seg1");

		internal static readonly PropertyChangedEventArgs Phase_Seg2 = new PropertyChangedEventArgs("Phase_Seg2");

		internal static readonly PropertyChangedEventArgs PlatFormCapacity1 = new PropertyChangedEventArgs("PlatFormCapacity1");

		internal static readonly PropertyChangedEventArgs PlatFormCapacity2 = new PropertyChangedEventArgs("PlatFormCapacity2");

		internal static readonly PropertyChangedEventArgs PlatFormCapacity3 = new PropertyChangedEventArgs("PlatFormCapacity3");

		internal static readonly PropertyChangedEventArgs PlatFormTime1 = new PropertyChangedEventArgs("PlatFormTime1");

		internal static readonly PropertyChangedEventArgs PlatFormTime2 = new PropertyChangedEventArgs("PlatFormTime2");

		internal static readonly PropertyChangedEventArgs PlatFormTime3 = new PropertyChangedEventArgs("PlatFormTime3");

		internal static readonly PropertyChangedEventArgs PlatFormVoltage1 = new PropertyChangedEventArgs("PlatFormVoltage1");

		internal static readonly PropertyChangedEventArgs PlatFormVoltage2 = new PropertyChangedEventArgs("PlatFormVoltage2");

		internal static readonly PropertyChangedEventArgs PlatFormVoltage3 = new PropertyChangedEventArgs("PlatFormVoltage3");

		internal static readonly PropertyChangedEventArgs PN = new PropertyChangedEventArgs("PN");

		internal static readonly PropertyChangedEventArgs PointNumber = new PropertyChangedEventArgs("PointNumber");

		internal static readonly PropertyChangedEventArgs PopID = new PropertyChangedEventArgs("PopID");

		internal static readonly PropertyChangedEventArgs Port = new PropertyChangedEventArgs("Port");

		internal static readonly PropertyChangedEventArgs PortName = new PropertyChangedEventArgs("PortName");

		internal static readonly PropertyChangedEventArgs PortNum = new PropertyChangedEventArgs("PortNum");

		internal static readonly PropertyChangedEventArgs PortNumber = new PropertyChangedEventArgs("PortNumber");

		internal static readonly PropertyChangedEventArgs Power = new PropertyChangedEventArgs("Power");

		internal static readonly PropertyChangedEventArgs ProbeName = new PropertyChangedEventArgs("ProbeName");

		internal static readonly PropertyChangedEventArgs processDetails = new PropertyChangedEventArgs("processDetails");

		internal static readonly PropertyChangedEventArgs ProcessDetails = new PropertyChangedEventArgs("ProcessDetails");

		internal static readonly PropertyChangedEventArgs ProcessName = new PropertyChangedEventArgs("ProcessName");

		internal static readonly PropertyChangedEventArgs ProcessStatus = new PropertyChangedEventArgs("ProcessStatus");

		internal static readonly PropertyChangedEventArgs ProcessTime = new PropertyChangedEventArgs("ProcessTime");

		internal static readonly PropertyChangedEventArgs ProcessTimeMillisecond = new PropertyChangedEventArgs("ProcessTimeMillisecond");

		internal static readonly PropertyChangedEventArgs Progress = new PropertyChangedEventArgs("Progress");

		internal static readonly PropertyChangedEventArgs ProjectCycleNumber = new PropertyChangedEventArgs("ProjectCycleNumber");

		internal static readonly PropertyChangedEventArgs ProjectId = new PropertyChangedEventArgs("ProjectId");

		internal static readonly PropertyChangedEventArgs ProjectName = new PropertyChangedEventArgs("ProjectName");

		internal static readonly PropertyChangedEventArgs Property = new PropertyChangedEventArgs("Property");

		internal static readonly PropertyChangedEventArgs Protocol = new PropertyChangedEventArgs("Protocol");

		internal static readonly PropertyChangedEventArgs ProtocolCmdCode = new PropertyChangedEventArgs("ProtocolCmdCode");

		internal static readonly PropertyChangedEventArgs Re = new PropertyChangedEventArgs("Re");

		internal static readonly PropertyChangedEventArgs ReadAddress = new PropertyChangedEventArgs("ReadAddress");

		internal static readonly PropertyChangedEventArgs Real = new PropertyChangedEventArgs("Real");

		internal static readonly PropertyChangedEventArgs RealDeviceId = new PropertyChangedEventArgs("RealDeviceId");

		internal static readonly PropertyChangedEventArgs RealDisplay = new PropertyChangedEventArgs("RealDisplay");

		internal static readonly PropertyChangedEventArgs RealTime = new PropertyChangedEventArgs("RealTime");

		internal static readonly PropertyChangedEventArgs RecordCount = new PropertyChangedEventArgs("RecordCount");

		internal static readonly PropertyChangedEventArgs RecordId = new PropertyChangedEventArgs("RecordId");

		internal static readonly PropertyChangedEventArgs Records = new PropertyChangedEventArgs("Records");

		internal static readonly PropertyChangedEventArgs RecordTime = new PropertyChangedEventArgs("RecordTime");

		internal static readonly PropertyChangedEventArgs Remark = new PropertyChangedEventArgs("Remark");

		internal static readonly PropertyChangedEventArgs RemoteAddress = new PropertyChangedEventArgs("RemoteAddress");

		internal static readonly PropertyChangedEventArgs RemoteIP = new PropertyChangedEventArgs("RemoteIP");

		internal static readonly PropertyChangedEventArgs RemotePort = new PropertyChangedEventArgs("RemotePort");

		internal static readonly PropertyChangedEventArgs ReportType = new PropertyChangedEventArgs("ReportType");

		internal static readonly PropertyChangedEventArgs RequestCharge = new PropertyChangedEventArgs("RequestCharge");

		internal static readonly PropertyChangedEventArgs RequestDate = new PropertyChangedEventArgs("RequestDate");

		internal static readonly PropertyChangedEventArgs RequestDischarge = new PropertyChangedEventArgs("RequestDischarge");

		internal static readonly PropertyChangedEventArgs RequestID = new PropertyChangedEventArgs("RequestID");

		internal static readonly PropertyChangedEventArgs Reserve = new PropertyChangedEventArgs("Reserve");

		internal static readonly PropertyChangedEventArgs Reserve1 = new PropertyChangedEventArgs("Reserve1");

		internal static readonly PropertyChangedEventArgs Reserve2 = new PropertyChangedEventArgs("Reserve2");

		internal static readonly PropertyChangedEventArgs Reserve3 = new PropertyChangedEventArgs("Reserve3");

		internal static readonly PropertyChangedEventArgs Reserve4 = new PropertyChangedEventArgs("Reserve4");

		internal static readonly PropertyChangedEventArgs Reserve5 = new PropertyChangedEventArgs("Reserve5");

		internal static readonly PropertyChangedEventArgs Reserve6 = new PropertyChangedEventArgs("Reserve6");

		internal static readonly PropertyChangedEventArgs Reserve7 = new PropertyChangedEventArgs("Reserve7");

		internal static readonly PropertyChangedEventArgs Reserve8 = new PropertyChangedEventArgs("Reserve8");

		internal static readonly PropertyChangedEventArgs Reserved = new PropertyChangedEventArgs("Reserved");

		internal static readonly PropertyChangedEventArgs Resistance = new PropertyChangedEventArgs("Resistance");

		internal static readonly PropertyChangedEventArgs ResistanceLowerLimit = new PropertyChangedEventArgs("ResistanceLowerLimit");

		internal static readonly PropertyChangedEventArgs Resistances = new PropertyChangedEventArgs("Resistances");

		internal static readonly PropertyChangedEventArgs ResistanceUnit = new PropertyChangedEventArgs("ResistanceUnit");

		internal static readonly PropertyChangedEventArgs ResistanceUpperLimit = new PropertyChangedEventArgs("ResistanceUpperLimit");

		internal static readonly PropertyChangedEventArgs ResponseDate = new PropertyChangedEventArgs("ResponseDate");

		internal static readonly PropertyChangedEventArgs ResponseID = new PropertyChangedEventArgs("ResponseID");

		internal static readonly PropertyChangedEventArgs Result = new PropertyChangedEventArgs("Result");

		internal static readonly PropertyChangedEventArgs Result_Bus_Current = new PropertyChangedEventArgs("Result_Bus_Current");

		internal static readonly PropertyChangedEventArgs Result_Bus_Voltage = new PropertyChangedEventArgs("Result_Bus_Voltage");

		internal static readonly PropertyChangedEventArgs Result_ChargeCurrent = new PropertyChangedEventArgs("Result_ChargeCurrent");

		internal static readonly PropertyChangedEventArgs Result_DischargeCurrent = new PropertyChangedEventArgs("Result_DischargeCurrent");

		internal static readonly PropertyChangedEventArgs Result_IsolationMeasurement_HV_CircuitOutsideContactor_Neg = new PropertyChangedEventArgs("Result_IsolationMeasurement_HV_CircuitOutsideContactor_Neg");

		internal static readonly PropertyChangedEventArgs Result_IsolationMeasurement_HV_CircuitOutsideContactor_Pos = new PropertyChangedEventArgs("Result_IsolationMeasurement_HV_CircuitOutsideContactor_Pos");

		internal static readonly PropertyChangedEventArgs Result_IsolationMeasurement_MainPole_A = new PropertyChangedEventArgs("Result_IsolationMeasurement_MainPole_A");

		internal static readonly PropertyChangedEventArgs Result_IsolationMeasurement_MainPole_E = new PropertyChangedEventArgs("Result_IsolationMeasurement_MainPole_E");

		internal static readonly PropertyChangedEventArgs Result_IsolationMeasurement_Point_B = new PropertyChangedEventArgs("Result_IsolationMeasurement_Point_B");

		internal static readonly PropertyChangedEventArgs Result_IsolationMeasurement_Point_C = new PropertyChangedEventArgs("Result_IsolationMeasurement_Point_C");

		internal static readonly PropertyChangedEventArgs Result_IsolationMeasurement_Point_D = new PropertyChangedEventArgs("Result_IsolationMeasurement_Point_D");

		internal static readonly PropertyChangedEventArgs Result_PackVoltage_02_U_Main_Relay_HV_Neg = new PropertyChangedEventArgs("Result_PackVoltage_02_U_Main_Relay_HV_Neg");

		internal static readonly PropertyChangedEventArgs Result_PackVoltage_17_U_Main_Relay_HV_Pos = new PropertyChangedEventArgs("Result_PackVoltage_17_U_Main_Relay_HV_Pos");

		internal static readonly PropertyChangedEventArgs Result_PackVoltage_CIDD_POS_1 = new PropertyChangedEventArgs("Result_PackVoltage_CIDD_POS_1");

		internal static readonly PropertyChangedEventArgs Result_PackVoltage_DC_Charge_N1 = new PropertyChangedEventArgs("Result_PackVoltage_DC_Charge_N1");

		internal static readonly PropertyChangedEventArgs Result_PackVoltage_DC_Charge_P1 = new PropertyChangedEventArgs("Result_PackVoltage_DC_Charge_P1");

		internal static readonly PropertyChangedEventArgs Result_PackVoltage_IEM_Neg = new PropertyChangedEventArgs("Result_PackVoltage_IEM_Neg");

		internal static readonly PropertyChangedEventArgs Result_PackVoltage_MSD_02_U_Main_Relay_HV_Neg = new PropertyChangedEventArgs("Result_PackVoltage_MSD_02_U_Main_Relay_HV_Neg");

		internal static readonly PropertyChangedEventArgs Result_PackVoltage_MSD_17_U_Main_Relay_HV_Pos = new PropertyChangedEventArgs("Result_PackVoltage_MSD_17_U_Main_Relay_HV_Pos");

		internal static readonly PropertyChangedEventArgs Result_WeldCheck_Point1To2 = new PropertyChangedEventArgs("Result_WeldCheck_Point1To2");

		internal static readonly PropertyChangedEventArgs ResultInfo = new PropertyChangedEventArgs("ResultInfo");

		internal static readonly PropertyChangedEventArgs ResultOfExecution = new PropertyChangedEventArgs("ResultOfExecution");

		internal static readonly PropertyChangedEventArgs RoleIds = new PropertyChangedEventArgs("RoleIds");

		internal static readonly PropertyChangedEventArgs Roles = new PropertyChangedEventArgs("Roles");

		internal static readonly PropertyChangedEventArgs RunTime = new PropertyChangedEventArgs("RunTime");

		internal static readonly PropertyChangedEventArgs RunTimeDisplay = new PropertyChangedEventArgs("RunTimeDisplay");

		internal static readonly PropertyChangedEventArgs Rx = new PropertyChangedEventArgs("Rx");

		internal static readonly PropertyChangedEventArgs SA1 = new PropertyChangedEventArgs("SA1");

		internal static readonly PropertyChangedEventArgs SampleMode = new PropertyChangedEventArgs("SampleMode");

		internal static readonly PropertyChangedEventArgs SampleTime = new PropertyChangedEventArgs("SampleTime");

		internal static readonly PropertyChangedEventArgs SampleTimeMillisecond = new PropertyChangedEventArgs("SampleTimeMillisecond");

		internal static readonly PropertyChangedEventArgs SamplingFrequency = new PropertyChangedEventArgs("SamplingFrequency");

		internal static readonly PropertyChangedEventArgs SamplingPeriod = new PropertyChangedEventArgs("SamplingPeriod");

		internal static readonly PropertyChangedEventArgs SamplingPointDisplay = new PropertyChangedEventArgs("SamplingPointDisplay");

		internal static readonly PropertyChangedEventArgs Scheme = new PropertyChangedEventArgs("Scheme");

		internal static readonly PropertyChangedEventArgs SchemeId = new PropertyChangedEventArgs("SchemeId");

		internal static readonly PropertyChangedEventArgs SchemeName = new PropertyChangedEventArgs("SchemeName");

		internal static readonly PropertyChangedEventArgs Second = new PropertyChangedEventArgs("Second");

		internal static readonly PropertyChangedEventArgs Semaphore_RxChanged = new PropertyChangedEventArgs("Semaphore_RxChanged");

		internal static readonly PropertyChangedEventArgs SendFormat = new PropertyChangedEventArgs("SendFormat");

		internal static readonly PropertyChangedEventArgs SendFormats = new PropertyChangedEventArgs("SendFormats");

		internal static readonly PropertyChangedEventArgs SensorInstructions = new PropertyChangedEventArgs("SensorInstructions");

		internal static readonly PropertyChangedEventArgs SequenceName = new PropertyChangedEventArgs("SequenceName");

		internal static readonly PropertyChangedEventArgs SequenceNumber = new PropertyChangedEventArgs("SequenceNumber");

		internal static readonly PropertyChangedEventArgs SerialNumber = new PropertyChangedEventArgs("SerialNumber");

		internal static readonly PropertyChangedEventArgs ServiceID = new PropertyChangedEventArgs("ServiceID");

		internal static readonly PropertyChangedEventArgs ServiceID_DTO = new PropertyChangedEventArgs("ServiceID_DTO");

		internal static readonly PropertyChangedEventArgs SetpNum = new PropertyChangedEventArgs("SetpNum");

		internal static readonly PropertyChangedEventArgs SetValue = new PropertyChangedEventArgs("SetValue");

		internal static readonly PropertyChangedEventArgs SignalInfo = new PropertyChangedEventArgs("SignalInfo");

		internal static readonly PropertyChangedEventArgs SignalName = new PropertyChangedEventArgs("SignalName");

		internal static readonly PropertyChangedEventArgs Signals = new PropertyChangedEventArgs("Signals");

		internal static readonly PropertyChangedEventArgs Signed = new PropertyChangedEventArgs("Signed");

		internal static readonly PropertyChangedEventArgs Size = new PropertyChangedEventArgs("Size");

		internal static readonly PropertyChangedEventArgs sn = new PropertyChangedEventArgs("sn");

		internal static readonly PropertyChangedEventArgs Sn = new PropertyChangedEventArgs("Sn");

		internal static readonly PropertyChangedEventArgs SN = new PropertyChangedEventArgs("SN");

		internal static readonly PropertyChangedEventArgs SocCalculate = new PropertyChangedEventArgs("SocCalculate");

		internal static readonly PropertyChangedEventArgs Sort = new PropertyChangedEventArgs("Sort");

		internal static readonly PropertyChangedEventArgs SpecialStep = new PropertyChangedEventArgs("SpecialStep");

		internal static readonly PropertyChangedEventArgs Standard = new PropertyChangedEventArgs("Standard");

		internal static readonly PropertyChangedEventArgs Start_Conditions = new PropertyChangedEventArgs("Start_Conditions");

		internal static readonly PropertyChangedEventArgs StartBit = new PropertyChangedEventArgs("StartBit");

		internal static readonly PropertyChangedEventArgs StartByte = new PropertyChangedEventArgs("StartByte");

		internal static readonly PropertyChangedEventArgs StartCurrent = new PropertyChangedEventArgs("StartCurrent");

		internal static readonly PropertyChangedEventArgs StartDataSequenceNumber = new PropertyChangedEventArgs("StartDataSequenceNumber");

		internal static readonly PropertyChangedEventArgs StartExForce = new PropertyChangedEventArgs("StartExForce");

		internal static readonly PropertyChangedEventArgs StartId = new PropertyChangedEventArgs("StartId");

		internal static readonly PropertyChangedEventArgs StartID = new PropertyChangedEventArgs("StartID");

		internal static readonly PropertyChangedEventArgs StartSequenceNumber = new PropertyChangedEventArgs("StartSequenceNumber");

		internal static readonly PropertyChangedEventArgs StartStatus = new PropertyChangedEventArgs("StartStatus");

		internal static readonly PropertyChangedEventArgs StartTemps = new PropertyChangedEventArgs("StartTemps");

		internal static readonly PropertyChangedEventArgs StartTime = new PropertyChangedEventArgs("StartTime");

		internal static readonly PropertyChangedEventArgs StartTotalTimestamp = new PropertyChangedEventArgs("StartTotalTimestamp");

		internal static readonly PropertyChangedEventArgs StartVoltage = new PropertyChangedEventArgs("StartVoltage");

		internal static readonly PropertyChangedEventArgs StartVoltages = new PropertyChangedEventArgs("StartVoltages");

		internal static readonly PropertyChangedEventArgs State = new PropertyChangedEventArgs("State");

		internal static readonly PropertyChangedEventArgs StationAbnormalState = new PropertyChangedEventArgs("StationAbnormalState");

		internal static readonly PropertyChangedEventArgs StationName = new PropertyChangedEventArgs("StationName");

		internal static readonly PropertyChangedEventArgs StationRunState = new PropertyChangedEventArgs("StationRunState");

		internal static readonly PropertyChangedEventArgs Status = new PropertyChangedEventArgs("Status");

		internal static readonly PropertyChangedEventArgs StepCapacity = new PropertyChangedEventArgs("StepCapacity");

		internal static readonly PropertyChangedEventArgs StepChargeCapacity = new PropertyChangedEventArgs("StepChargeCapacity");

		internal static readonly PropertyChangedEventArgs StepChargeEnergy = new PropertyChangedEventArgs("StepChargeEnergy");

		internal static readonly PropertyChangedEventArgs StepDischargeCapacity = new PropertyChangedEventArgs("StepDischargeCapacity");

		internal static readonly PropertyChangedEventArgs StepDischargeEnergy = new PropertyChangedEventArgs("StepDischargeEnergy");

		internal static readonly PropertyChangedEventArgs StepEnergy = new PropertyChangedEventArgs("StepEnergy");

		internal static readonly PropertyChangedEventArgs StepExecuteIndex = new PropertyChangedEventArgs("StepExecuteIndex");

		internal static readonly PropertyChangedEventArgs StepId = new PropertyChangedEventArgs("StepId");

		internal static readonly PropertyChangedEventArgs StepIndex = new PropertyChangedEventArgs("StepIndex");

		internal static readonly PropertyChangedEventArgs StepIndex_FK = new PropertyChangedEventArgs("StepIndex_FK");

		internal static readonly PropertyChangedEventArgs StepModels = new PropertyChangedEventArgs("StepModels");

		internal static readonly PropertyChangedEventArgs StepName = new PropertyChangedEventArgs("StepName");

		internal static readonly PropertyChangedEventArgs StepNameDisplay = new PropertyChangedEventArgs("StepNameDisplay");

		internal static readonly PropertyChangedEventArgs StepNameType = new PropertyChangedEventArgs("StepNameType");

		internal static readonly PropertyChangedEventArgs StepNext = new PropertyChangedEventArgs("StepNext");

		internal static readonly PropertyChangedEventArgs StepNum = new PropertyChangedEventArgs("StepNum");

		internal static readonly PropertyChangedEventArgs StepNumber = new PropertyChangedEventArgs("StepNumber");

		internal static readonly PropertyChangedEventArgs StepPara = new PropertyChangedEventArgs("StepPara");

		internal static readonly PropertyChangedEventArgs StepParam = new PropertyChangedEventArgs("StepParam");

		internal static readonly PropertyChangedEventArgs StepRunTime = new PropertyChangedEventArgs("StepRunTime");

		internal static readonly PropertyChangedEventArgs StepRunTimeDisplay = new PropertyChangedEventArgs("StepRunTimeDisplay");

		internal static readonly PropertyChangedEventArgs Steps = new PropertyChangedEventArgs("Steps");

		internal static readonly PropertyChangedEventArgs StepSequenceNumber = new PropertyChangedEventArgs("StepSequenceNumber");

		internal static readonly PropertyChangedEventArgs StepState = new PropertyChangedEventArgs("StepState");

		internal static readonly PropertyChangedEventArgs StepTime = new PropertyChangedEventArgs("StepTime");

		internal static readonly PropertyChangedEventArgs StepTimeDisplay = new PropertyChangedEventArgs("StepTimeDisplay");

		internal static readonly PropertyChangedEventArgs StepType = new PropertyChangedEventArgs("StepType");

		internal static readonly PropertyChangedEventArgs StopBits = new PropertyChangedEventArgs("StopBits");

		internal static readonly PropertyChangedEventArgs StopStatus = new PropertyChangedEventArgs("StopStatus");

		internal static readonly PropertyChangedEventArgs stopwatch = new PropertyChangedEventArgs("stopwatch");

		internal static readonly PropertyChangedEventArgs Stopwatch = new PropertyChangedEventArgs("Stopwatch");

		internal static readonly PropertyChangedEventArgs Success = new PropertyChangedEventArgs("Success");

		internal static readonly PropertyChangedEventArgs SwitchContent = new PropertyChangedEventArgs("SwitchContent");

		internal static readonly PropertyChangedEventArgs Switchs = new PropertyChangedEventArgs("Switchs");

		internal static readonly PropertyChangedEventArgs SxChargeScheme = new PropertyChangedEventArgs("SxChargeScheme");

		internal static readonly PropertyChangedEventArgs SynchronizationJumpWidth = new PropertyChangedEventArgs("SynchronizationJumpWidth");

		internal static readonly PropertyChangedEventArgs SysTime = new PropertyChangedEventArgs("SysTime");

		internal static readonly PropertyChangedEventArgs Targets = new PropertyChangedEventArgs("Targets");

		internal static readonly PropertyChangedEventArgs TaskId = new PropertyChangedEventArgs("TaskId");

		internal static readonly PropertyChangedEventArgs TaskProgress = new PropertyChangedEventArgs("TaskProgress");

		internal static readonly PropertyChangedEventArgs TCP_Ver = new PropertyChangedEventArgs("TCP_Ver");

		internal static readonly PropertyChangedEventArgs Temperature = new PropertyChangedEventArgs("Temperature");

		internal static readonly PropertyChangedEventArgs TempValue = new PropertyChangedEventArgs("TempValue");

		internal static readonly PropertyChangedEventArgs TestChannel = new PropertyChangedEventArgs("TestChannel");

		internal static readonly PropertyChangedEventArgs TestDataHis = new PropertyChangedEventArgs("TestDataHis");

		internal static readonly PropertyChangedEventArgs Tester = new PropertyChangedEventArgs("Tester");

		internal static readonly PropertyChangedEventArgs TesterSource = new PropertyChangedEventArgs("TesterSource");

		internal static readonly PropertyChangedEventArgs TestName = new PropertyChangedEventArgs("TestName");

		internal static readonly PropertyChangedEventArgs TestResult = new PropertyChangedEventArgs("TestResult");

		internal static readonly PropertyChangedEventArgs TestResultSource = new PropertyChangedEventArgs("TestResultSource");

		internal static readonly PropertyChangedEventArgs TestStartTime = new PropertyChangedEventArgs("TestStartTime");

		internal static readonly PropertyChangedEventArgs TestTotalTime = new PropertyChangedEventArgs("TestTotalTime");

		internal static readonly PropertyChangedEventArgs Time = new PropertyChangedEventArgs("Time");

		internal static readonly PropertyChangedEventArgs TimeInterval = new PropertyChangedEventArgs("TimeInterval");

		internal static readonly PropertyChangedEventArgs Timeout = new PropertyChangedEventArgs("Timeout");

		internal static readonly PropertyChangedEventArgs TimeSortMode = new PropertyChangedEventArgs("TimeSortMode");

		internal static readonly PropertyChangedEventArgs Timestamp = new PropertyChangedEventArgs("Timestamp");

		internal static readonly PropertyChangedEventArgs TimeStamp = new PropertyChangedEventArgs("TimeStamp");

		internal static readonly PropertyChangedEventArgs TimeStampCals = new PropertyChangedEventArgs("TimeStampCals");

		internal static readonly PropertyChangedEventArgs Tips = new PropertyChangedEventArgs("Tips");

		internal static readonly PropertyChangedEventArgs Title = new PropertyChangedEventArgs("Title");

		internal static readonly PropertyChangedEventArgs Toggle = new PropertyChangedEventArgs("Toggle");

		internal static readonly PropertyChangedEventArgs ToggleByte = new PropertyChangedEventArgs("ToggleByte");

		internal static readonly PropertyChangedEventArgs Token = new PropertyChangedEventArgs("Token");

		internal static readonly PropertyChangedEventArgs ToolTip = new PropertyChangedEventArgs("ToolTip");

		internal static readonly PropertyChangedEventArgs Total = new PropertyChangedEventArgs("Total");

		internal static readonly PropertyChangedEventArgs TotalCapacity = new PropertyChangedEventArgs("TotalCapacity");

		internal static readonly PropertyChangedEventArgs TotalCount = new PropertyChangedEventArgs("TotalCount");

		internal static readonly PropertyChangedEventArgs TotalCurrent = new PropertyChangedEventArgs("TotalCurrent");

		internal static readonly PropertyChangedEventArgs TotalDuration = new PropertyChangedEventArgs("TotalDuration");

		internal static readonly PropertyChangedEventArgs TotalFreeSpace = new PropertyChangedEventArgs("TotalFreeSpace");

		internal static readonly PropertyChangedEventArgs TotalFreeSpaceStr = new PropertyChangedEventArgs("TotalFreeSpaceStr");

		internal static readonly PropertyChangedEventArgs TotalPageNumber = new PropertyChangedEventArgs("TotalPageNumber");

		internal static readonly PropertyChangedEventArgs TotalSize = new PropertyChangedEventArgs("TotalSize");

		internal static readonly PropertyChangedEventArgs TotalSizeStr = new PropertyChangedEventArgs("TotalSizeStr");

		internal static readonly PropertyChangedEventArgs TotalTime = new PropertyChangedEventArgs("TotalTime");

		internal static readonly PropertyChangedEventArgs TqDisplay = new PropertyChangedEventArgs("TqDisplay");

		internal static readonly PropertyChangedEventArgs TransmitData = new PropertyChangedEventArgs("TransmitData");

		internal static readonly PropertyChangedEventArgs Tx = new PropertyChangedEventArgs("Tx");

		internal static readonly PropertyChangedEventArgs TxStr = new PropertyChangedEventArgs("TxStr");

		internal static readonly PropertyChangedEventArgs TxTitleStr = new PropertyChangedEventArgs("TxTitleStr");

		internal static readonly PropertyChangedEventArgs Type = new PropertyChangedEventArgs("Type");

		internal static readonly PropertyChangedEventArgs UdpNetCan = new PropertyChangedEventArgs("UdpNetCan");

		internal static readonly PropertyChangedEventArgs UDSServer = new PropertyChangedEventArgs("UDSServer");

		internal static readonly PropertyChangedEventArgs UI_Ver = new PropertyChangedEventArgs("UI_Ver");

		internal static readonly PropertyChangedEventArgs Uint = new PropertyChangedEventArgs("Uint");

		internal static readonly PropertyChangedEventArgs Unicode = new PropertyChangedEventArgs("Unicode");

		internal static readonly PropertyChangedEventArgs Unit = new PropertyChangedEventArgs("Unit");

		internal static readonly PropertyChangedEventArgs UnitNum = new PropertyChangedEventArgs("UnitNum");

		internal static readonly PropertyChangedEventArgs UnreadNotificationCount = new PropertyChangedEventArgs("UnreadNotificationCount");

		internal static readonly PropertyChangedEventArgs UpdatedTime = new PropertyChangedEventArgs("UpdatedTime");

		internal static readonly PropertyChangedEventArgs UpdateTime = new PropertyChangedEventArgs("UpdateTime");

		internal static readonly PropertyChangedEventArgs UploadName = new PropertyChangedEventArgs("UploadName");

		internal static readonly PropertyChangedEventArgs UsbCan = new PropertyChangedEventArgs("UsbCan");

		internal static readonly PropertyChangedEventArgs UsbCanFD = new PropertyChangedEventArgs("UsbCanFD");

		internal static readonly PropertyChangedEventArgs UsedRatio = new PropertyChangedEventArgs("UsedRatio");

		internal static readonly PropertyChangedEventArgs UsedRatioStr = new PropertyChangedEventArgs("UsedRatioStr");

		internal static readonly PropertyChangedEventArgs UsedSize = new PropertyChangedEventArgs("UsedSize");

		internal static readonly PropertyChangedEventArgs UsedSizeStr = new PropertyChangedEventArgs("UsedSizeStr");

		internal static readonly PropertyChangedEventArgs User = new PropertyChangedEventArgs("User");

		internal static readonly PropertyChangedEventArgs UserId = new PropertyChangedEventArgs("UserId");

		internal static readonly PropertyChangedEventArgs UserName = new PropertyChangedEventArgs("UserName");

		internal static readonly PropertyChangedEventArgs UserSource = new PropertyChangedEventArgs("UserSource");

		internal static readonly PropertyChangedEventArgs V_LowerLimit = new PropertyChangedEventArgs("V_LowerLimit");

		internal static readonly PropertyChangedEventArgs V_UperLimit = new PropertyChangedEventArgs("V_UperLimit");

		internal static readonly PropertyChangedEventArgs Val = new PropertyChangedEventArgs("Val");

		internal static readonly PropertyChangedEventArgs Value = new PropertyChangedEventArgs("Value");

		internal static readonly PropertyChangedEventArgs Value1 = new PropertyChangedEventArgs("Value1");

		internal static readonly PropertyChangedEventArgs Value2 = new PropertyChangedEventArgs("Value2");

		internal static readonly PropertyChangedEventArgs Value3 = new PropertyChangedEventArgs("Value3");

		internal static readonly PropertyChangedEventArgs ValueDescription = new PropertyChangedEventArgs("ValueDescription");

		internal static readonly PropertyChangedEventArgs ValueStr = new PropertyChangedEventArgs("ValueStr");

		internal static readonly PropertyChangedEventArgs VariableDBCs = new PropertyChangedEventArgs("VariableDBCs");

		internal static readonly PropertyChangedEventArgs Variables = new PropertyChangedEventArgs("Variables");

		internal static readonly PropertyChangedEventArgs VarName = new PropertyChangedEventArgs("VarName");

		internal static readonly PropertyChangedEventArgs VarValue = new PropertyChangedEventArgs("VarValue");

		internal static readonly PropertyChangedEventArgs Version = new PropertyChangedEventArgs("Version");

		internal static readonly PropertyChangedEventArgs Visibility = new PropertyChangedEventArgs("Visibility");

		internal static readonly PropertyChangedEventArgs VlotageLowerLimit = new PropertyChangedEventArgs("VlotageLowerLimit");

		internal static readonly PropertyChangedEventArgs VlotageUnit = new PropertyChangedEventArgs("VlotageUnit");

		internal static readonly PropertyChangedEventArgs VlotageUpperLimit = new PropertyChangedEventArgs("VlotageUpperLimit");

		internal static readonly PropertyChangedEventArgs Volt = new PropertyChangedEventArgs("Volt");

		internal static readonly PropertyChangedEventArgs Voltage = new PropertyChangedEventArgs("Voltage");

		internal static readonly PropertyChangedEventArgs VoltageComparatorEnable = new PropertyChangedEventArgs("VoltageComparatorEnable");

		internal static readonly PropertyChangedEventArgs VoltageComparatorMonitor = new PropertyChangedEventArgs("VoltageComparatorMonitor");

		internal static readonly PropertyChangedEventArgs VoltageInterval = new PropertyChangedEventArgs("VoltageInterval");

		internal static readonly PropertyChangedEventArgs VoltageVersion = new PropertyChangedEventArgs("VoltageVersion");

		internal static readonly PropertyChangedEventArgs Volvo_OneEngine_Actions = new PropertyChangedEventArgs("Volvo_OneEngine_Actions");

		internal static readonly PropertyChangedEventArgs Volvo_OneEngine_ProtocolCommunication_RxDetails = new PropertyChangedEventArgs("Volvo_OneEngine_ProtocolCommunication_RxDetails");

		internal static readonly PropertyChangedEventArgs Volvo_OneEngine_ProtocolCommunication_TxDetails = new PropertyChangedEventArgs("Volvo_OneEngine_ProtocolCommunication_TxDetails");

		internal static readonly PropertyChangedEventArgs Volvo_OneEngine_Tx_Item = new PropertyChangedEventArgs("Volvo_OneEngine_Tx_Item");

		internal static readonly PropertyChangedEventArgs Volvo_Vcats_Rx_Item_Description = new PropertyChangedEventArgs("Volvo_Vcats_Rx_Item_Description");

		internal static readonly PropertyChangedEventArgs Volvo_Vcats_Rx_ItemID = new PropertyChangedEventArgs("Volvo_Vcats_Rx_ItemID");

		internal static readonly PropertyChangedEventArgs WeldCheck_Point1To2 = new PropertyChangedEventArgs("WeldCheck_Point1To2");

		internal static readonly PropertyChangedEventArgs WorkModel = new PropertyChangedEventArgs("WorkModel");

		internal static readonly PropertyChangedEventArgs WorkModelDisplay = new PropertyChangedEventArgs("WorkModelDisplay");

		internal static readonly PropertyChangedEventArgs WorkValue = new PropertyChangedEventArgs("WorkValue");

		internal static readonly PropertyChangedEventArgs WriteAddress = new PropertyChangedEventArgs("WriteAddress");

		internal static readonly PropertyChangedEventArgs WriteDataType = new PropertyChangedEventArgs("WriteDataType");

		internal static readonly PropertyChangedEventArgs WriteValues = new PropertyChangedEventArgs("WriteValues");

		internal static readonly PropertyChangedEventArgs X = new PropertyChangedEventArgs("X");

		internal static readonly PropertyChangedEventArgs Y = new PropertyChangedEventArgs("Y");

		internal static readonly PropertyChangedEventArgs ZCAN_DEVICE = new PropertyChangedEventArgs("ZCAN_DEVICE");

		internal static readonly PropertyChangedEventArgs ZUT = new PropertyChangedEventArgs("ZUT");

		internal static readonly PropertyChangedEventArgs ZUTMsec = new PropertyChangedEventArgs("ZUTMsec");
	}
}
internal class Entity_ProcessedByFody
{
	internal const string FodyVersion = "6.6.4.0";

	internal const string PropertyChanged = "4.1.0.0";
}
