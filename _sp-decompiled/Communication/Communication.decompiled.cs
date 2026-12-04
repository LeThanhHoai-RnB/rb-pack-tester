using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Automation.BDaq;
using Communication.CommunicationModel;
using Communication.Diagnostic;
using Communication.ExtProgram.EIS;
using Communication.SecurityAccessUDS;
using DBUnit.IDataBase;
using Entity;
using Entity.Charge;
using Entity.Charge.SX.SxChargeSchemeModel;
using Entity.Charge.SX.SxModel;
using Entity.Charge.SX.SxRealDataModel;
using Entity.Charge.SX.TypeEnum;
using Entity.ExtProgram.EIS;
using Entity.Models;
using Entity.Models.CAN;
using Entity.Models.Charge;
using Entity.Models.DashBoard;
using Entity.Models.ToolClass;
using Entity.Table;
using Entity.ViewModel;
using HslCommunication;
using HslCommunication.Core;
using HslCommunication.Profinet.Omron;
using Logger;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using S7.Net;
using libplctag;
using libplctag.DataTypes.Simple;
using vxlapi_NET;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyCompany("Haosen Runbo Intelligent Equipment Changzhou Co.,Ltd.")]
[assembly: AssemblyProduct("Battery Test Platform")]
[assembly: AssemblyCopyright("Copyright ©  2014")]
[assembly: TargetFramework(".NETCoreApp,Version=v6.0", FrameworkDisplayName = ".NET 6.0")]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
[assembly: AssemblyVersion("1.0.0.0")]
[module: UnverifiableCode]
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
namespace Communication
{
	public class DeviceManage
	{
		private protected IDbContext ctx;

		private static Dictionary<string, IDevice> Devices = new Dictionary<string, IDevice>();

		private static Dictionary<string, string> SignMap = new Dictionary<string, string>();

		private static DeviceManage dm;

		public IDbContext DbContext => ctx;

		public static DeviceManage Instances => dm;

		public DeviceManage(IDbContext ctx)
		{
			this.ctx = ctx;
			dm = this;
		}

		public IDevice GetDevice(string sign)
		{
			if (string.IsNullOrWhiteSpace(sign))
			{
				return null;
			}
			if (Devices.TryGetValue(sign, out var value))
			{
				return value;
			}
			if (CreateDevice(sign, ref value))
			{
				return value;
			}
			return null;
		}

		public void CreateAllDeviceWithoutCAN()
		{
			DbContext.Query_Expression((Device x) => x.IsEnable && !new List<CommnuicationType>
			{
				CommnuicationType.ZCAN,
				CommnuicationType.VECTOR
			}.Contains(x.CommnuicationType)).ToList().ForEach(delegate(Device cfg)
			{
				CreateDevice(cfg);
			});
		}

		public void DisposeAllDevicesWithoutCan()
		{
			List<Device> list = ctx.Query_Expression((Device m) => m.IsEnable && !new List<CommnuicationType>
			{
				CommnuicationType.ZCAN,
				CommnuicationType.VECTOR
			}.Contains(m.CommnuicationType));
			foreach (Device item in list)
			{
				DisposeDevice(item.BlockId);
			}
		}

		public void DisposeAllDevices()
		{
			ctx.Query_Expression((Device x) => true).ToList().ForEach(delegate(Device item)
			{
				DisposeDevice(item.BlockId);
			});
		}

		public bool CreateDevice(string sign, ref IDevice device)
		{
			try
			{
				Device device2 = DbContext.Query_Expression((Device m) => ((object)m._id).ToString() == sign).FirstOrDefault();
				if (device2 == null)
				{
					return false;
				}
				SignMap.TryAdd(device2.BlockId, device2.DevName);
				Type type = Type.GetType("Communication.CommunicationModel." + device2?.CommnuicationClass.ToString());
				Result result = ((Activator.CreateInstance(type) is IDevice device3) ? device3.CommnuicationCreate(device2) : null) ?? Result.SetErr(ErrCode.None, "CreateCommnuication " + device2?.CommnuicationClass.ToString() + " failed");
				if (!result.IsSuccess)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CreateCommnuication",
						Content = "CreateCommnuication fail : " + result.Msg,
						LogType = LogType.SystemWarn
					});
					return false;
				}
				device = result.Data as IDevice;
				device.OnLostConnect += OnDeviceLostConnect;
				if (!Devices.TryAdd(device.DevID, device))
				{
					Devices[sign] = device;
				}
				return true;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.CommMGT_CommnuicationCreate_Exception_SystemError, ex.ToString());
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "CreateComCreateDevicemnuication",
					Content = "CreateCommnuication err : " + ex.Message,
					LogType = LogType.SystemError
				});
				return false;
			}
		}

		private void CreateDevice(Device devCfg)
		{
			try
			{
				SignMap.TryAdd(devCfg.BlockId, devCfg.DevName);
				Type type = Type.GetType("Communication.CommunicationModel." + devCfg.CommnuicationClass);
				Result result = ((Activator.CreateInstance(type) is IDevice device) ? device.CommnuicationCreate(devCfg) : null) ?? Result.SetErr(ErrCode.None, "CreateCommnuication " + devCfg?.CommnuicationClass.ToString() + " failed");
				if (result.IsSuccess && result.Data is IDevice device2)
				{
					device2.OnLostConnect += OnDeviceLostConnect;
					if (!Devices.TryAdd(devCfg.BlockId, device2))
					{
						Devices[devCfg.BlockId] = device2;
					}
				}
			}
			catch
			{
			}
		}

		public bool DisposeDevice(string sign)
		{
			try
			{
				if (!Devices.TryGetValue(sign, out var value))
				{
					return true;
				}
				Devices.Remove(sign);
				return value.CommnuicationClose();
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.CommMGT_CommnuicationClose_Exception_SystemError, ex.ToString());
			}
			return false;
		}

		public Result Send(Command command, CancellationTokenSource token)
		{
			IDevice device = GetDevice(command.DeviceId);
			if (device == null)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "Send message",
					Content = "Device[" + MapDeviceName(command.DeviceId) + "] not found",
					LogType = LogType.SystemError
				});
				return Result.SetErr(ErrCode.CommMGT_CommnuicationClose_Commnuication_DeviceNotFound, $"Command[ {command.CommandName} ], Device[ {MapDeviceName(command.DeviceId)} ] communication abnormality", command.DeviceId);
			}
			Result result = device.Send(command, token);
			if (!result.IsSuccess)
			{
				return TrySendAgain(command, token, !new List<CommnuicationType> { CommnuicationType.ZCAN }.Contains(device.CommnuicationType));
			}
			return result;
		}

		public Result Send(Instruction instruction, CancellationTokenSource token)
		{
			Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
			foreach (Command command in instruction.Commands)
			{
				Result result = Send(command, token);
				if (!result.IsSuccess)
				{
					return result;
				}
				if (!result.HasData || !command.Variables.Any())
				{
					continue;
				}
				foreach (Variable variable in command.Variables)
				{
					if (!dictionary.TryAdd(variable.Key, (byte[])result.Data))
					{
						dictionary[variable.Key] = (byte[])result.Data;
					}
				}
			}
			return Result.SetSuccess(dictionary);
		}

		private Result TrySendAgain(Command command, CancellationTokenSource token, bool reconnect)
		{
			if (reconnect)
			{
				DisposeDevice(command.DeviceId);
			}
			Thread.Sleep(20);
			IDevice device = GetDevice(command.DeviceId);
			if (device == null)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "CreateCommnuication",
					Content = "Device[" + MapDeviceName(command.DeviceId) + "] not found",
					LogType = LogType.SystemError
				});
				return Result.SetErr(ErrCode.TrySendAgain_Commnuication_DeviceNotFound, $"Command[ {command.CommandName} ], Device[ {MapDeviceName(command.DeviceId)} ] communication abnormality", command.DeviceId);
			}
			return device.Send(command, token);
		}

		public bool TryCreateDevice(string sign, out IDevice device)
		{
			device = null;
			try
			{
				DisposeDevice(sign);
				return CreateDevice(sign, ref device);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.CommMGT_TryCommnuicationCreate_Exception_SystemError, ex.ToString());
				return false;
			}
		}

		public Dictionary<string, DeviceInfo> GetCurrentDevicesStatus()
		{
			Dictionary<string, DeviceInfo> devStatus = new Dictionary<string, DeviceInfo>();
			DbContext.Query_Expression((Device x) => x.IsEnable && !new List<CommnuicationType>
			{
				CommnuicationType.ZCAN,
				CommnuicationType.VECTOR,
				CommnuicationType.Charge
			}.Contains(x.CommnuicationType)).ToList().ForEach(delegate(Device set)
			{
				if (Devices.TryGetValue(set.BlockId, out var value))
				{
					devStatus.TryAdd(value.DevID, new DeviceInfo
					{
						DevName = value.DevName,
						IsConnect = !value.LostConnect
					});
				}
				else
				{
					devStatus.TryAdd(set.BlockId, new DeviceInfo
					{
						DevName = set.DevName,
						IsConnect = false
					});
				}
			});
			return devStatus;
		}

		public void OnDeviceLostConnect(IDevice device)
		{
			string devID = device.DevID;
			DisposeDevice(devID);
			CreateDevice(devID, ref device);
		}

		public string MapDeviceName(string sign)
		{
			if (string.IsNullOrWhiteSpace(sign))
			{
				return string.Empty;
			}
			if (SignMap.TryGetValue(sign, out var value))
			{
				return value;
			}
			return sign;
		}

		public List<string> FormatChannelName_PCAN()
		{
			List<string> list = new List<string>();
			try
			{
				if (PCanMethod.GetValue((ushort)0, TPCANParameter.PCAN_ATTACHED_CHANNELS_COUNT, out uint NumericBuffer, 4u) == TPCANStatus.PCAN_ERROR_OK)
				{
					TPCANChannelInformation[] array = new TPCANChannelInformation[NumericBuffer];
					if (PCanMethod.GetValue(0, TPCANParameter.PCAN_ATTACHED_CHANNELS, array) == TPCANStatus.PCAN_ERROR_OK)
					{
						TPCANChannelInformation[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							TPCANChannelInformation tPCANChannelInformation = array2[i];
							if ((tPCANChannelInformation.channel_condition & 1) == 1)
							{
								bool isFD = (tPCANChannelInformation.device_features & 1) == 1;
								list.Add(PCanMethod.FormatChannelName(tPCANChannelInformation.channel_handle, isFD));
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return list;
		}
	}
	public static class GlobalCanDevice
	{
		public static Dictionary<uint, IntPtr> Device_Handle_s = new Dictionary<uint, IntPtr>();

		public static Dictionary<string, IntPtr> Channel_Handle_s = new Dictionary<string, IntPtr>();
	}
}
namespace Communication.SecurityAccessUDS
{
	public interface ISecurityAccess
	{
		List<byte> GetSecurityAccess(List<byte> seeds);

		byte CheckSum(List<byte> seeds);
	}
}
namespace Communication.SecurityAccessUDS.Project
{
	public class FAW_UnlockService : ISecurityAccess
	{
		public byte CheckSum(List<byte> seeds)
		{
			throw new NotImplementedException();
		}

		public List<byte> GetSecurityAccess(List<byte> seeds)
		{
			seeds.Reverse();
			uint num = 1974028218u;
			uint num2 = BitConverter.ToUInt32(seeds.ToArray());
			for (int i = 0; i < 35; i++)
			{
				if ((num2 & 0x80000000u) != 0)
				{
					num2 <<= 1;
					num2 ^= num;
				}
				else
				{
					num2 <<= 1;
				}
			}
			return BitConverter.GetBytes(num2).Reverse().ToList();
		}
	}
	public class VF_UnlockService : ISecurityAccess
	{
		public byte[] CRC8_J1850_TABLE = new byte[256]
		{
			0, 29, 58, 39, 116, 105, 78, 83, 232, 245,
			210, 207, 156, 129, 166, 187, 205, 208, 247, 234,
			185, 164, 131, 158, 37, 56, 31, 2, 81, 76,
			107, 118, 135, 154, 189, 160, 243, 238, 201, 212,
			111, 114, 85, 72, 27, 6, 33, 60, 74, 87,
			112, 109, 62, 35, 4, 25, 162, 191, 152, 133,
			214, 203, 236, 241, 19, 14, 41, 52, 103, 122,
			93, 64, 251, 230, 193, 220, 143, 146, 181, 168,
			222, 195, 228, 249, 170, 183, 144, 141, 54, 43,
			12, 17, 66, 95, 120, 101, 148, 137, 174, 179,
			224, 253, 218, 199, 124, 97, 70, 91, 8, 21,
			50, 47, 89, 68, 99, 126, 45, 48, 23, 10,
			177, 172, 139, 150, 197, 216, 255, 226, 38, 59,
			28, 1, 82, 79, 104, 117, 206, 211, 244, 233,
			186, 167, 128, 157, 235, 246, 209, 204, 159, 130,
			165, 184, 3, 30, 57, 36, 119, 106, 77, 80,
			161, 188, 155, 134, 213, 200, 239, 242, 73, 84,
			115, 110, 61, 32, 7, 26, 108, 113, 86, 75,
			24, 5, 34, 63, 132, 153, 190, 163, 240, 237,
			202, 215, 53, 40, 15, 18, 65, 92, 123, 102,
			221, 192, 231, 250, 169, 180, 147, 142, 248, 229,
			194, 223, 140, 145, 182, 171, 16, 13, 42, 55,
			100, 121, 94, 67, 178, 175, 136, 149, 198, 219,
			252, 225, 90, 71, 96, 125, 46, 51, 20, 9,
			127, 98, 69, 88, 11, 22, 49, 44, 151, 138,
			173, 176, 227, 254, 217, 196
		};

		public byte CheckSum(List<byte> seeds)
		{
			byte b = byte.MaxValue;
			for (int i = 0; i < seeds.Count; i++)
			{
				b = CRC8_J1850_TABLE[b ^ seeds[i]];
			}
			return (byte)(b ^ 0xFFu);
		}

		public List<byte> GetSecurityAccess(List<byte> seeds)
		{
			throw new NotImplementedException();
		}
	}
}
namespace Communication.ExtProgram.EIS
{
	public class EIS01A_30Methods
	{
		private static EIS01A_30Methods instance;

		public static EIS01A_30Methods Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new EIS01A_30Methods();
				}
				return instance;
			}
		}

		private ConcurrentDictionary<string, List<EisStepData>> EisStepDatas { get; set; } = new ConcurrentDictionary<string, List<EisStepData>>();


		public event Action<string, string> DetailRecord;

		private EIS01A_30Methods()
		{
		}

		public ApiResult<EisResponseBasic<List<EisDeviceInfoRespond>>> EisDevices()
		{
			return EISHttpHelper.Instance.GetRequest<EisResponseBasic<List<EisDeviceInfoRespond>>>("http://192.168.1.200:8002/", "devices");
		}

		public ApiResult<EisResponseBasic<List<BasicInfo>>> RunDetail(List<string> ids = null)
		{
			return EISHttpHelper.Instance.PostRequest<EisResponseBasic<List<BasicInfo>>>("http://192.168.1.200:8002", "device/run_details", new
			{
				deviceIds = ((ids == null) ? new List<string>() : ids)
			});
		}

		public ApiResult<EisResponseBasic<PageRespond<ProjectDetail>>> QueryProjects(PageRequest pageRequest)
		{
			return EISHttpHelper.Instance.PostRequest<EisResponseBasic<PageRespond<ProjectDetail>>>("http://192.168.1.200:8002", "step_projects", pageRequest);
		}

		public ApiResult<EisResponseBasic<BasicInfo>> BatchBindProject(BindProjectRequest request)
		{
			return EISHttpHelper.Instance.PostRequest<EisResponseBasic<BasicInfo>>("http://192.168.1.200:8002", "channel/batch_bind_project ", request);
		}

		public ApiResult<EisResponseBasic<StartTestRespond>> StartTest(StartTestRequest request)
		{
			return EISHttpHelper.Instance.PostRequest<EisResponseBasic<StartTestRespond>>("http://192.168.1.200:8002", "channel/start", request);
		}

		public ApiResult<EisResponseBasic<BasicInfo>> PauseTest(StartTestRequest request)
		{
			return EISHttpHelper.Instance.PostRequest<EisResponseBasic<BasicInfo>>("http://192.168.1.200:8002", "channel/pause", request);
		}

		public ApiResult<EisResponseBasic<BasicInfo>> ResumeTest(StartTestRequest request)
		{
			return EISHttpHelper.Instance.PostRequest<EisResponseBasic<BasicInfo>>("http://192.168.1.200:8002", "channel/resume", request);
		}

		public ApiResult<EisResponseBasic<BasicInfo>> StopTest(StartTestRequest request)
		{
			return EISHttpHelper.Instance.PostRequest<EisResponseBasic<BasicInfo>>("http://192.168.1.200:8002", "channel/terminate", request);
		}

		public ApiResult<EisResponseBasic<StepRecordRespond>> StepRecord(StepRecordRequest request)
		{
			return EISHttpHelper.Instance.PostRequest<EisResponseBasic<StepRecordRespond>>("http://192.168.1.200:8002", "task/" + request.TaskId + "/step_records", request);
		}

		public ApiResult<EisResponseBasic<StepDataRespond>> StepDataRecord(StepDataRecordRequest request)
		{
			return EISHttpHelper.Instance.PostRequest<EisResponseBasic<StepDataRespond>>("http://192.168.1.200:8002", "task/" + request.TaskId + "/step_data", request);
		}

		public ApiResult<EisResetResponse> Reset(BasicStartTest<RequestResetDevice> request)
		{
			return EISHttpHelper.Instance.PostRequest<EisResetResponse>("http://192.168.1.200:8002", "channel/reset", request);
		}

		public EisTaskIndex QueryTaskIndex(string taskId)
		{
			ApiResult<EisResponseBasic<EisTaskIndex>> request = EISHttpHelper.Instance.GetRequest<EisResponseBasic<EisTaskIndex>>("http://192.168.1.200:8002", "sdk/task/" + taskId);
			if (request.StatusCode == HttpStatusCode.OK)
			{
				EisResponseBasic<EisTaskIndex> data = request.Data;
				if (data != null && data.Success && request.Data?.Data != null)
				{
					return request.Data.Data;
				}
			}
			return null;
		}

		public List<EisTaskIndex> QueryTasksIndex()
		{
			ApiResult<EisResponseBasic<EisPageInfo>> apiResult = EISHttpHelper.Instance.PostRequest<EisResponseBasic<EisPageInfo>>("http://192.168.1.200:8002", "sdk/tasks", new EisTaskQueryRequest());
			if (apiResult.StatusCode == HttpStatusCode.OK)
			{
				EisResponseBasic<EisPageInfo> data = apiResult.Data;
				if (data != null && data.Success && apiResult.Data?.Data != null)
				{
					return apiResult.Data.Data.Content;
				}
			}
			return null;
		}

		public Result CusMethodStart(Command cmd, bool isExt = false)
		{
			try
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
				DeviceChannel_BasicInfo deviceChannel_BasicInfo = QueryBasicInfo(eis);
				if (deviceChannel_BasicInfo == null)
				{
					return Result.SetSuccess("Device is null");
				}
				if (deviceChannel_BasicInfo.State == "WORKING")
				{
					return Result.SetSuccess("Devices is running and cannot be initialized.");
				}
				ApiResult<EisResponseBasic<PageRespond<ProjectDetail>>> apiResult = QueryProjects(new PageRequest
				{
					Name = cmd.SendFormat
				});
				if (apiResult.Data?.Data == null || apiResult.Data.Data?.Content == null || !apiResult.Data.Data.Content.Any())
				{
					return Result.SetSuccess("Projects not found");
				}
				ProjectDetail projectDetail = apiResult.Data.Data.Content.FirstOrDefault((ProjectDetail x) => x.Name == cmd.SendFormat);
				if (projectDetail == null)
				{
					return Result.SetErr(ErrCode.None, "Project " + cmd.SendFormat + " not found");
				}
				ApiResult<EisResponseBasic<BasicInfo>> apiResult2 = BatchBindProject(new BindProjectRequest
				{
					Devices = new List<BindProjectDevice>
					{
						new BindProjectDevice
						{
							Id = eis.RealDeviceId,
							Pairs = new List<Pair>
							{
								new Pair
								{
									Channel = eis.BindIndex,
									ProjectId = projectDetail.Id
								}
							}
						}
					}
				});
				if (apiResult2.StatusCode != HttpStatusCode.OK || apiResult2.Data == null || !apiResult2.Data.Success)
				{
					return Result.SetSuccess("Project " + cmd.SendFormat + " bind err " + apiResult2.Data?.ErrorMsg);
				}
				EisStepDatas.AddOrUpdate(eis.DevID, new List<EisStepData>(), (string key, List<EisStepData> val) => new List<EisStepData>());
				ApiResult<EisResponseBasic<StartTestRespond>> apiResult3 = StartTest(new StartTestRequest
				{
					BatteryCodeAutoGeneration = string.IsNullOrWhiteSpace(cmd.Content),
					Devices = new List<RequestStartTestDevice>
					{
						new RequestStartTestDevice
						{
							Id = eis.RealDeviceId,
							Channels = new List<int> { eis.BindIndex },
							BatteryCodes = (string.IsNullOrWhiteSpace(cmd.Content) ? new List<string>() : new List<string> { cmd.Content }),
							ExtendedParams = (isExt ? new List<ExtendedParam>
							{
								new ExtendedParam()
							} : null)
						}
					}
				});
				if (apiResult3.StatusCode != HttpStatusCode.OK || apiResult3.Data == null || !apiResult3.Data.Success || apiResult3.Data.Data == null)
				{
					return Result.SetSuccess("Failed to start the test. " + apiResult3.Data?.ErrorMsg);
				}
				RespondStartTestChannel respondStartTestChannel = apiResult3.Data.Data.Devices.FirstOrDefault((RespondStartTestDevice x) => x.Id == eis.RealDeviceId)?.Channels.FirstOrDefault((RespondStartTestChannel x) => x.Channel == eis.BindIndex);
				if (!respondStartTestChannel.Success)
				{
					return Result.SetSuccess("Failed to start the test. " + respondStartTestChannel?.ErrorMsg);
				}
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					LogType = LogType.SystemInfo,
					Method = "CusMethodStart",
					OperateType = OperateType.System,
					Content = respondStartTestChannel.TaskId
				});
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public Result CusMethodRunDetail(Command cmd, CancellationTokenSource token)
		{
			try
			{
				if (token == null)
				{
					token = new CancellationTokenSource();
				}
				if (string.IsNullOrWhiteSpace(cmd.DeviceId))
				{
					return Result.SetErr(ErrCode.None, "DeviceId is null");
				}
				EISComm eis = DeviceManage.Instances.GetDevice(cmd.DeviceId) as EISComm;
				if (eis == null)
				{
					return Result.SetErr(ErrCode.None, "DeviceId is null");
				}
				DeviceChannel_BasicInfo deviceChannel_BasicInfo = QueryBasicInfo(eis);
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (deviceChannel_BasicInfo?.State != "WORKING")
				{
					deviceChannel_BasicInfo = QueryBasicInfo(eis);
					if (stopwatch.ElapsedMilliseconds > cmd.Timeout)
					{
						return Result.SetSuccess(Encoding.UTF8.GetBytes("Timeout"));
					}
				}
				while ((deviceChannel_BasicInfo?.State == "WORKING" || deviceChannel_BasicInfo?.State == "PAUSE") && !token.IsCancellationRequested)
				{
					List<EisStepData> _stepDatas = QueryStepDatas(deviceChannel_BasicInfo);
					_stepDatas.Except(EisStepDatas.GetOrAdd(eis.DevID, new List<EisStepData>())).ToList().ForEach(delegate(EisStepData x)
					{
						this.DetailRecord?.Invoke(eis.DevID, $"SequenceNumber:{x.SequenceNumber}, DateTime:{x.DateTime}, Frequency:{x.Frequency}, Real:{x.Real}, Imaginary:{x.Imaginary}, Magnitude:{x.Magnitude}, Phase:{x.Phase}");
					});
					EisStepDatas.AddOrUpdate(eis.DevID, _stepDatas, (string key, List<EisStepData> val) => _stepDatas);
					deviceChannel_BasicInfo = QueryBasicInfo(eis);
					Thread.Sleep(500);
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes((deviceChannel_BasicInfo?.State != "DONE") ? (deviceChannel_BasicInfo?.State + ": " + deviceChannel_BasicInfo?.ErrorMsg) : "Completed"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public Result CusMethodQueryRealResistance(Command cmd)
		{
			if (string.IsNullOrWhiteSpace(cmd.DeviceId))
			{
				return Result.SetErr(ErrCode.None, "DeviceId is null");
			}
			if (!(DeviceManage.Instances.GetDevice(cmd.DeviceId) is EISComm eISComm))
			{
				return Result.SetErr(ErrCode.None, "DeviceId is null");
			}
			if (EisStepDatas.Count() < 1)
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes(double.NaN.ToString()));
			}
			return Result.SetSuccess(Encoding.UTF8.GetBytes(EisStepDatas.GetOrAdd(eISComm.DevID, new List<EisStepData>()).Aggregate((EisStepData min, EisStepData next) => (Math.Abs(next.Imaginary) < Math.Abs(min.Imaginary)) ? next : min)?.Real.ToString()));
		}

		public Result CusMethodQueryFrequencyResistance(Command cmd)
		{
			if (string.IsNullOrWhiteSpace(cmd.DeviceId))
			{
				return Result.SetErr(ErrCode.None, "DeviceId is null");
			}
			if (!(DeviceManage.Instances.GetDevice(cmd.DeviceId) is EISComm eISComm))
			{
				return Result.SetErr(ErrCode.None, "DeviceId is null");
			}
			EisStepData eisStepData = EisStepDatas.GetOrAdd(eISComm.DevID, new List<EisStepData>()).FirstOrDefault((EisStepData x) => x.Frequency == double.Parse(cmd.Content));
			if (eisStepData == null)
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes(double.NaN.ToString() ?? ""));
			}
			return Result.SetSuccess(Encoding.UTF8.GetBytes(eisStepData.Real.ToString()));
		}

		public Result CusMethodPause(Command cmd)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(cmd.DeviceId))
				{
					return Result.SetErr(ErrCode.None, "DeviceId is null");
				}
				if (!(DeviceManage.Instances.GetDevice(cmd.DeviceId) is EISComm eISComm))
				{
					return Result.SetSuccess("DeviceId is null");
				}
				ApiResult<EisResponseBasic<BasicInfo>> apiResult = PauseTest(new StartTestRequest
				{
					Devices = new List<RequestStartTestDevice>
					{
						new RequestStartTestDevice
						{
							Id = eISComm.RealDeviceId,
							Channels = new List<int> { eISComm.BindIndex }
						}
					}
				});
				if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data == null || !apiResult.Data.Success)
				{
					return Result.SetSuccess("Failed to pause test. " + apiResult.Data?.ErrorMsg);
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public Result CusMethodResume(Command cmd)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(cmd.DeviceId))
				{
					return Result.SetErr(ErrCode.None, "DeviceId is null");
				}
				if (!(DeviceManage.Instances.GetDevice(cmd.DeviceId) is EISComm eISComm))
				{
					return Result.SetSuccess("DeviceId is null");
				}
				ApiResult<EisResponseBasic<BasicInfo>> apiResult = ResumeTest(new StartTestRequest
				{
					Devices = new List<RequestStartTestDevice>
					{
						new RequestStartTestDevice
						{
							Id = eISComm.RealDeviceId,
							Channels = new List<int> { eISComm.BindIndex }
						}
					}
				});
				if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data == null || !apiResult.Data.Success)
				{
					return Result.SetSuccess("Failed to resume test. " + apiResult.Data?.ErrorMsg);
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public Result CusMethodStop(Command cmd)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(cmd.DeviceId))
				{
					return Result.SetErr(ErrCode.None, "DeviceId is null");
				}
				if (!(DeviceManage.Instances.GetDevice(cmd.DeviceId) is EISComm eISComm))
				{
					return Result.SetSuccess("DeviceId is null");
				}
				ApiResult<EisResponseBasic<BasicInfo>> apiResult = StopTest(new StartTestRequest
				{
					Devices = new List<RequestStartTestDevice>
					{
						new RequestStartTestDevice
						{
							Id = eISComm.RealDeviceId,
							Channels = new List<int> { eISComm.BindIndex }
						}
					}
				});
				if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data == null || !apiResult.Data.Success)
				{
					return Result.SetSuccess("Failed to stop test. " + apiResult.Data?.ErrorMsg);
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public Result CusMethodReset(Command cmd)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(cmd.DeviceId))
				{
					return Result.SetErr(ErrCode.None, "DeviceId is null");
				}
				if (!(DeviceManage.Instances.GetDevice(cmd.DeviceId) is EISComm eISComm))
				{
					return Result.SetSuccess("DeviceId is null");
				}
				ApiResult<EisResetResponse> apiResult = Reset(new BasicStartTest<RequestResetDevice>
				{
					Devices = new List<RequestResetDevice>
					{
						new RequestResetDevice
						{
							Id = eISComm.RealDeviceId,
							Channels = new List<int> { eISComm.BindIndex }
						}
					}
				});
				if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data == null || !apiResult.Data.Success)
				{
					return Result.SetSuccess("Failed to reset device.");
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		private List<EisStepData> QueryStepDatas(DeviceChannel_BasicInfo basicInfo)
		{
			try
			{
				if (basicInfo.CurrentStepIndex == -1)
				{
					return new List<EisStepData>();
				}
				ApiResult<EisResponseBasic<StepRecordRespond>> apiResult = StepRecord(new StepRecordRequest(basicInfo.TaskId)
				{
					StepSequenceNumber = basicInfo.CurrentStepIndex + 1
				});
				if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data?.Data == null || !apiResult.Data.Data.Records.Any())
				{
					return new List<EisStepData>();
				}
				StepRecord stepRecord = apiResult.Data.Data.Records[basicInfo.CurrentStepIndex];
				ApiResult<EisResponseBasic<StepDataRespond>> apiResult2 = StepDataRecord(new StepDataRecordRequest(basicInfo.TaskId)
				{
					StepSequenceNumber = stepRecord.StepSequenceNumber
				});
				if (apiResult2.Data?.Data == null || apiResult2.Data.Data?.Data == null)
				{
					return new List<EisStepData>();
				}
				return apiResult2.Data.Data.Data;
			}
			catch
			{
				return null;
			}
		}

		private DeviceChannel_BasicInfo QueryBasicInfo(EISComm eIS)
		{
			ApiResult<EisResponseBasic<List<BasicInfo>>> apiResult = RunDetail(new List<string> { eIS.RealDeviceId });
			if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data == null || !apiResult.Data.Success || apiResult.Data.Data == null)
			{
				return null;
			}
			return apiResult.Data.Data.FirstOrDefault((BasicInfo x) => x.Id == eIS.RealDeviceId)?.Channels.FirstOrDefault((DeviceChannel_BasicInfo x) => x.Channel == eIS.BindIndex);
		}
	}
	internal class EISHttpHelper
	{
		private static EISHttpHelper instance;

		private object locker = new object();

		public static EISHttpHelper Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new EISHttpHelper();
				}
				return instance;
			}
		}

		private EISHttpHelper()
		{
		}

		public ApiResult<T> GetRequest<T>(string baseAddress, string action, string userName = "", string password = "")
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
					return new ApiResult<T>
					{
						Code = -1,
						StatusCode = result.StatusCode,
						Msg = result.StatusCode.ToString()
					};
				}
				return new ApiResult<T>
				{
					StatusCode = result.StatusCode,
					Data = JsonConvert.DeserializeObject<T>(result.Content.ReadAsStringAsync().Result)
				};
			}
			catch (Exception ex)
			{
				return new ApiResult<T>
				{
					Code = -1,
					Msg = ex.StackTrace
				};
			}
		}

		public ApiResult<T> PostRequest<T>(string baseAddress, string action, object model, string userName = "", string password = "")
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
				else
				{
					httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model))));
					httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				}
				httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				HttpResponseMessage result = httpClient.PostAsync(new Uri(new Uri(baseAddress), action), httpContent).Result;
				if (!result.IsSuccessStatusCode)
				{
					return new ApiResult<T>
					{
						Code = -1,
						StatusCode = result.StatusCode,
						Msg = result.StatusCode.ToString()
					};
				}
				try
				{
					return new ApiResult<T>
					{
						StatusCode = result.StatusCode,
						Data = JsonConvert.DeserializeObject<T>(result.Content.ReadAsStringAsync().Result)
					};
				}
				catch (Exception)
				{
					return new ApiResult<T>
					{
						StatusCode = result.StatusCode,
						Msg = result.Content.ReadAsStringAsync().Result
					};
				}
			}
			catch (Exception ex2)
			{
				return new ApiResult<T>
				{
					Code = -1,
					Msg = ex2.Message
				};
			}
		}
	}
}
namespace Communication.Diagnostic
{
	public class BasicUDS<Std, FD>
	{
		private delegate void DisposeEventHandler(string devName);

		public delegate void TransferBurnInfoEventHandler(string msg);

		public class BlockSequence
		{
			public int SequenceNumber { get; set; }

			public IEnumerable<byte> Data { get; set; }
		}

		protected uint requestId = 0u;

		protected uint responseId = 0u;

		protected bool isCanFD = false;

		protected int udsTimeOut = 10000;

		protected bool InExtended = false;

		protected bool KeepActive = false;

		protected bool CanFD_Flag = false;

		private DateTime startTime;

		private string cachePath = AppDomain.CurrentDomain.BaseDirectory + "Cache\\CAN";

		private int BlockMaxLen = 1026;

		public string CacheId { get; set; } = Guid.NewGuid().ToString();


		public string DevName { get; set; }

		public ConcurrentQueue<Std> FrameCAN { get; set; } = new ConcurrentQueue<Std>();


		public ConcurrentQueue<FD> FrameCANFD { get; set; } = new ConcurrentQueue<FD>();


		public ConcurrentDictionary<string, ConcurrentQueue<FrameView>> UdsCache { get; set; } = new ConcurrentDictionary<string, ConcurrentQueue<FrameView>>();


		public ConcurrentDictionary<string, byte[]> FrameCache { get; set; } = new ConcurrentDictionary<string, byte[]>();


		public DiagnosticSession DiagnosticSession { get; set; }

		protected Timer MaintainSession { get; set; }

		protected SemaphoreSlim Semaphore { get; set; } = new SemaphoreSlim(0);


		protected BackgroundWorker BackgroundWorkerSaveFrameData { get; set; }

		protected CancellationTokenSource TokenSource { get; set; } = new CancellationTokenSource();


		private ThreadSafeList<FrameCache> logFrame { get; set; } = new ThreadSafeList<FrameCache>();


		public Dictionary<uint, List<byte>> FlashDriverBlocks { get; set; } = new Dictionary<uint, List<byte>>();


		public List<Dictionary<uint, List<byte>>> AppSoftwareBlocks { get; set; } = new List<Dictionary<uint, List<byte>>>();


		public List<Dictionary<uint, List<byte>>> CalibrationIntegrityBlocks { get; set; } = new List<Dictionary<uint, List<byte>>>();


		public ConcurrentDictionary<string, CycleFrame> CycleFrame { get; set; } = new ConcurrentDictionary<string, CycleFrame>();


		protected BackgroundWorker BackgroundWorkerCycleFrame { get; set; }

		private event DisposeEventHandler OnDisposed;

		public event TransferBurnInfoEventHandler TransferBurnInfo;

		public BasicUDS(string devName)
		{
			if (!Directory.Exists(cachePath))
			{
				Directory.CreateDirectory(cachePath);
			}
			DevName = devName;
			MaintainSession = new Timer(delegate
			{
				if (InExtended && KeepActive)
				{
					Transmit(requestId, new List<byte> { 2, 62, 128, 0, 0, 0, 0, 0 });
				}
			}, null, 0, 2000);
			BackgroundWorkerSaveFrameData = new BackgroundWorker
			{
				WorkerSupportsCancellation = true
			};
			BackgroundWorkerSaveFrameData.DoWork += delegate
			{
				try
				{
					while (HasData() || !TokenSource.IsCancellationRequested)
					{
						if (FrameCAN.TryDequeue(out var result))
						{
							FrameCache frameCache2 = new FrameCache
							{
								CacheId = CacheId,
								DeviceName = DevName,
								FrameView = BuilderFrame(result)
							};
							FrameCache.AddOrUpdate(frameCache2.FrameView.FrameId.ToString("X2"), frameCache2.FrameView.FrameData, (string key, byte[] val) => frameCache2.FrameView.FrameData);
							LogFrame(frameCache2);
						}
						if (FrameCANFD.TryDequeue(out var result2))
						{
							FrameCache frameCache = new FrameCache
							{
								CacheId = CacheId,
								DeviceName = DevName,
								FrameView = BuilderFrame(result2)
							};
							FrameCache.AddOrUpdate(frameCache.FrameView.FrameId.ToString("X2"), frameCache.FrameView.FrameData, (string key, byte[] val) => frameCache.FrameView.FrameData);
							LogFrame(frameCache);
						}
						Thread.Sleep(1);
					}
				}
				catch
				{
				}
			};
			BackgroundWorkerSaveFrameData.RunWorkerCompleted += delegate
			{
				LogFrame(null, last: true);
				this.OnDisposed?.Invoke(DevName);
			};
			startTime = DateTime.Now;
			BackgroundWorkerSaveFrameData.RunWorkerAsync();
		}

		private void LogFrame(FrameCache frameCache, bool last = false)
		{
			try
			{
				if (last)
				{
					DeviceManage.Instances.DbContext.Extend().Insert_ManyAsync(CacheId, logFrame);
					return;
				}
				logFrame.Add(frameCache);
				if (logFrame.Count > 3000)
				{
					DeviceManage.Instances.DbContext.Extend().Insert_ManyAsync(CacheId, logFrame);
					logFrame.Clear();
				}
			}
			catch
			{
			}
		}

		public Result TransmitUDS(uint requestId, uint responseId, List<byte> transmitdatas, CancellationTokenSource token = null, byte conver = 0, int dataMaxLength = 8)
		{
			try
			{
				this.responseId = responseId;
				this.requestId = requestId;
				UdsCache.Clear();
				UdsCache.GetOrAdd(responseId.ToString("x"), new ConcurrentQueue<FrameView>());
				Result result = Result.SetErr(ErrCode.None, "TransmitUDS init, data: " + string.Join(' ', transmitdatas.Select((byte x) => x.ToString("X2"))));
				List<byte> list = transmitdatas.DeepClone<List<byte>>();
				if (transmitdatas.Count <= dataMaxLength - 1)
				{
					byte item = (byte)transmitdatas.Count;
					for (int i = transmitdatas.Count; i < (isCanFD ? 63 : 7); i++)
					{
						transmitdatas.Add(conver);
					}
					transmitdatas.Insert(0, item);
					result = TransmitUDS_Single(requestId, responseId, transmitdatas, token);
				}
				else
				{
					List<List<byte>> list2 = new List<List<byte>>();
					List<byte> list3 = new List<byte>();
					byte[] bytes = BitConverter.GetBytes(transmitdatas.Count + 4096);
					byte item2 = bytes[1];
					byte item3 = bytes[0];
					transmitdatas.Insert(0, item3);
					transmitdatas.Insert(0, item2);
					list3 = transmitdatas.Take(dataMaxLength).ToList();
					transmitdatas.RemoveRange(0, dataMaxLength);
					int num = 1;
					while (transmitdatas.Count > 0)
					{
						List<byte> originalObject = transmitdatas.Take(dataMaxLength - 1).ToList();
						List<byte> list4 = originalObject.DeepClone<List<byte>>();
						transmitdatas.RemoveRange(0, list4.Count);
						list4.Insert(0, (byte)(32 + num % 16));
						list2.Add(list4);
						while (list2.Last().Count % dataMaxLength != 0)
						{
							list2.Last().Add(0);
						}
						num++;
					}
					result = TransmitUDS_Multi(requestId, responseId, list3, list2, token);
				}
				if (result.Code < 2)
				{
					return result;
				}
				return HandlePacket((byte[])result.Data, token);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ZLGCanComm_TransmitUDS_Exception_SystemError, ex.ToString());
				return Result.SetErr(ErrCode.ZLGCanComm_TransmitUDS_Exception_SystemError, "System error" + ex.Message);
			}
			finally
			{
			}
		}

		private Result TransmitUDS_Single(uint requestId, uint responseId, List<byte> transmitdatas, CancellationTokenSource token = null)
		{
			if (!Transmit(requestId, transmitdatas))
			{
				return Result.SetErr(ErrCode.ZLGCanComm_TransmitUDS_Single_Commnuication_SendMessageFailed, $"Transmit failed. FrameId: [{requestId.ToString("X2")}] Data: [{FrameDatasToHexStr(transmitdatas.ToArray())}]");
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			try
			{
				while (stopwatch.ElapsedMilliseconds <= udsTimeOut && !TokenSource.IsCancellationRequested && !(token?.IsCancellationRequested).GetValueOrDefault(false))
				{
					try
					{
						if (!Semaphore.Wait(500, TokenSource.Token))
						{
							continue;
						}
						ConcurrentQueue<FrameView> orAdd = UdsCache.GetOrAdd(responseId.ToString("x"), new ConcurrentQueue<FrameView>());
						if (!orAdd.TryDequeue(out var result))
						{
							continue;
						}
						if (result.FrameData[1] == 127)
						{
							if (result.FrameData[3] == 120)
							{
								stopwatch.Restart();
								continue;
							}
							return Result.SetSuccess(0, result.FrameData, ErrCode.Success, "Unified Diagnostic Services transmit success");
						}
						bool flag = IsMultiPacket(result.FrameData, transmitdatas[1]);
						if (flag && !Transmit(requestId, new List<byte> { 48, 0, 0, 0, 0, 0, 0, 0 }))
						{
							return Result.SetErr(ErrCode.ZLGCanComm_TransmitUDS_Single_Commnuication_SendMessageFailed, "Transmit failed. FrameId: [" + responseId.ToString("X2") + "] Data: [0x30]");
						}
						return Result.SetSuccess((!flag) ? 1 : 2, result.FrameData);
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			return Result.SetErr(ErrCode.ZLGCanComm_TransmitUDS_Single_Commnuication_DoNotReceiveResponse, "Unified Diagnostic Services did not receive a response", null, -3);
		}

		private Result TransmitUDS_Multi(uint requestId, uint responseId, List<byte> firstFrame, List<List<byte>> dataBlock, CancellationTokenSource token = null)
		{
			if (!Transmit(requestId, firstFrame))
			{
				return Result.SetErr(ErrCode.ZLGCanComm_TransmitUDS_Multi_Commnuication_SendMessageFailed, $"Transmit failed. FrameId: [{requestId.ToString("X2")}] Data: [{FrameDatasToHexStr(firstFrame.ToArray())}]");
			}
			bool flag = false;
			Stopwatch stopwatch = Stopwatch.StartNew();
			try
			{
				while (stopwatch.ElapsedMilliseconds <= udsTimeOut && !TokenSource.IsCancellationRequested && !(token?.IsCancellationRequested).GetValueOrDefault(false))
				{
					if (!Semaphore.Wait(500, TokenSource.Token))
					{
						continue;
					}
					ConcurrentQueue<FrameView> orAdd = UdsCache.GetOrAdd(responseId.ToString("x"), new ConcurrentQueue<FrameView>());
					if (!orAdd.TryDequeue(out var result))
					{
						continue;
					}
					if (result.FrameData[1] == 127)
					{
						if (result.FrameData[3] != 120)
						{
							return Result.SetSuccess(0, result.FrameData, ErrCode.Success, "Unified Diagnostic Services transmit success");
						}
						stopwatch.Restart();
					}
					else
					{
						if (result.FrameData[0] != 48)
						{
							continue;
						}
						flag = true;
						while (dataBlock.Count > 0)
						{
							if (!Transmit(requestId, dataBlock[0]))
							{
								return Result.SetErr(ErrCode.ZLGCanComm_TransmitUDS_Multi_Commnuication_SendMessageFailed, $"Transmit failed. FrameId: [{requestId.ToString("X2")}] Data: [{FrameDatasToHexStr(dataBlock[0].ToArray())}]");
							}
							dataBlock.RemoveAt(0);
						}
						break;
					}
				}
			}
			catch
			{
			}
			if (!flag)
			{
				return Result.SetErr(ErrCode.ZLGCanComm_TransmitUDS_Multi_Commnuication_NoFlowControlFrame, $"No flow control frame obtained.Elapsed:{stopwatch.ElapsedMilliseconds}", null, -3);
			}
			flag = false;
			stopwatch.Restart();
			try
			{
				while (stopwatch.ElapsedMilliseconds <= udsTimeOut && !TokenSource.IsCancellationRequested && !(token?.IsCancellationRequested).GetValueOrDefault(false))
				{
					if (!Semaphore.Wait(500, TokenSource.Token))
					{
						continue;
					}
					ConcurrentQueue<FrameView> orAdd2 = UdsCache.GetOrAdd(responseId.ToString("x"), new ConcurrentQueue<FrameView>());
					if (!orAdd2.TryDequeue(out var result2))
					{
						continue;
					}
					if (result2.FrameData[1] == 127)
					{
						if (result2.FrameData[3] == 120)
						{
							stopwatch.Restart();
							continue;
						}
						return Result.SetSuccess(0, result2.FrameData, ErrCode.Success, "Unified Diagnostic Services transmit success");
					}
					bool flag2 = IsMultiPacket(result2.FrameData, firstFrame[2]);
					if (flag2 && !Transmit(requestId, new List<byte> { 48, 0, 0, 0, 0, 0, 0, 0 }))
					{
						return Result.SetErr(ErrCode.ZLGCanComm_TransmitUDS_Single_Commnuication_SendMessageFailed, "Transmit failed. FrameId: [" + responseId.ToString("X2") + "] Data: [0x30]");
					}
					return Result.SetSuccess((!flag2) ? 1 : 2, result2.FrameData);
				}
			}
			catch
			{
			}
			return Result.SetErr(ErrCode.ZLGCanComm_TransmitUDS_Multi_Commnuication_PosRespondTimeout, "Timeout", null, -3);
		}

		public Result DiagnosticSessionControl(Command command, CancellationTokenSource token = null)
		{
			byte item = 16;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			byte conver = Convert.ToByte(command.Conver, 16);
			List<byte> list = SplitData(command.Content);
			list.Insert(0, item);
			Result result = TransmitUDS(num, num2, list, token, conver);
			byte b = list[1];
			byte b2 = b;
			if ((uint)(b2 - 1) > 1u && b2 == 3)
			{
				InExtended = true;
			}
			else
			{
				InExtended = false;
				KeepActive = false;
			}
			DiagnosticSession = (DiagnosticSession)list[1];
			return result;
		}

		public Result ECUReset(Command command, CancellationTokenSource token = null)
		{
			InExtended = false;
			DiagnosticSession = DiagnosticSession.Default;
			byte item = 17;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			byte conver = Convert.ToByte(command.Conver, 16);
			List<byte> list = SplitData(command.Content);
			list.Insert(0, item);
			return TransmitUDS(num, num2, list, token, conver);
		}

		public Result SecurityAccess(Command command, CancellationTokenSource token = null)
		{
			string[] array = command.Content.Split(';');
			byte item = 1;
			byte item2 = 2;
			if (DiagnosticSession == DiagnosticSession.Programming)
			{
				item = 3;
				item2 = 4;
			}
			string text = command.Content;
			if (array.Length > 1)
			{
				item = (byte)((!(array[0] == "3")) ? 1u : 3u);
				item2 = (byte)((array[0] == "3") ? 4u : 2u);
				text = array[1];
			}
			byte item3 = 39;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			byte conver = Convert.ToByte(command.Conver, 16);
			List<byte> transmitdatas = new List<byte> { item3, item };
			Result result = TransmitUDS(num, num2, transmitdatas, token, conver);
			if (result.IsSuccess)
			{
				byte[] bytes = (byte[])result.Data;
				if (bytes.Length > 8)
				{
					MultiPacketValidData(ref bytes);
					transmitdatas = bytes.ToList();
				}
				else
				{
					transmitdatas = bytes.Skip(3).Take(4).ToList();
				}
				Type type = Type.GetType("Communication.SecurityAccessUDS.Project." + text + "_UnlockService");
				if (!(Activator.CreateInstance(type) is ISecurityAccess securityAccess))
				{
					return Result.SetErr(ErrCode.ZLGCanComm_SecurityAccess_Condition_SecurityAccessMethodNotFound, "Method " + text + " not Found", text);
				}
				transmitdatas = securityAccess.GetSecurityAccess(transmitdatas);
				if (transmitdatas.Any())
				{
					transmitdatas.Insert(0, item2);
					transmitdatas.Insert(0, item3);
					result = TransmitUDS(num, responseId, transmitdatas, token, conver);
					if (result.IsSuccess && InExtended)
					{
						KeepActive = true;
					}
					return result;
				}
				return Result.SetErr(ErrCode.ZLGCanComm_SecurityAccess_Condition_SecurityAccessKeyCalcFailed, "GetSecurityAccess error");
			}
			return result;
		}

		public Result WriteDataByIdentifier(Command command, CancellationTokenSource token = null)
		{
			byte item = 46;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			byte conver = Convert.ToByte(command.Conver, 16);
			List<byte> list = ((command.WriteDataType == WriteDataType.DEFAULT) ? SplitData(command.Content) : Encoding.ASCII.GetBytes(command.Content).ToList());
			list.Insert(0, item);
			return TransmitUDS(num, num2, list, token, conver);
		}

		public Result ReadMemoryByAddress(Command command, CancellationTokenSource token = null)
		{
			byte item = 34;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			byte conver = Convert.ToByte(command.Conver, 16);
			List<byte> list = SplitData(command.Content);
			list.Insert(0, item);
			return TransmitUDS(num, num2, list, token, conver);
		}

		public Result RoutioneControl(Command command, CancellationTokenSource token = null)
		{
			byte item = 49;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			byte conver = Convert.ToByte(command.Conver, 16);
			List<byte> list = SplitData(command.Content);
			list.Insert(0, item);
			return TransmitUDS(num, num2, list, token, conver);
		}

		public Result ClearDiagnosticInfomation(Command command, CancellationTokenSource token = null)
		{
			byte item = 20;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			byte conver = Convert.ToByte(command.Conver, 16);
			List<byte> list = SplitData(command.Content);
			list.Insert(0, item);
			return TransmitUDS(num, num2, list, token, conver);
		}

		public Result ReadDTCInfomation(Command command, CancellationTokenSource token = null)
		{
			byte item = 25;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			byte conver = Convert.ToByte(command.Conver, 16);
			List<byte> list = SplitData(command.Content);
			list.Insert(0, item);
			return TransmitUDS(num, num2, list, token, conver);
		}

		public Result InputOutputControlByIdentifier(Command command, CancellationTokenSource token = null)
		{
			byte item = 47;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			byte conver = Convert.ToByte(command.Conver, 16);
			List<byte> list = SplitData(command.Content);
			list.Insert(0, item);
			return TransmitUDS(num, num2, list, token, conver);
		}

		public Result RequestDownload(Command command, CancellationTokenSource token = null)
		{
			string[] array = command.Content.Split(';');
			if (array.Length < 1)
			{
				return Result.SetErr(ErrCode.None, "Parameter format error");
			}
			byte b = 52;
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			try
			{
				uint value = Convert.ToUInt32(array[0], 16);
				int value2 = Convert.ToInt32(array[1]);
				byte[] bytes = BitConverter.GetBytes(value);
				byte[] bytes2 = BitConverter.GetBytes(value2);
				List<byte> transmitdatas = new List<byte>
				{
					52,
					0,
					68,
					bytes[3],
					bytes[2],
					bytes[1],
					bytes[0],
					bytes2[3],
					bytes2[2],
					bytes2[1],
					bytes2[0]
				};
				Result result = TransmitUDS(num, responseId, transmitdatas, token, 0);
				if (result.Code != 1)
				{
					return result;
				}
				if (result.Data is byte[] array2)
				{
					BlockMaxLen = Convert.ToInt32(array2?[3].ToString("X2") + array2?[4].ToString("X2"), 16);
				}
				return result;
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public Result TransferData(Command command, CancellationTokenSource token = null)
		{
			uint num = Convert.ToUInt32(command.RequestID, 16);
			uint num2 = Convert.ToUInt32(command.ResponseID, 16);
			string text = command.Content;
			bool eraseMemory = false;
			string[] array = command.Content.Split(';');
			if (array.Length > 1)
			{
				text = array[0];
				eraseMemory = array[1] == "1";
			}
			switch (text)
			{
			case "Flash":
				return TransferFlash(token) ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			case "AppSoftware":
				return TransferAppSoftware(eraseMemory, token) ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			case "CalibrationIntegrity":
			case "CLB":
				return TransferCalibrationIntegrity(eraseMemory, token) ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
			default:
			{
				byte item = 54;
				byte conver = Convert.ToByte(command.Conver, 16);
				List<byte> list = SplitData(command.Content);
				list.Insert(0, item);
				return TransmitUDS(num, responseId, list, token, conver);
			}
			}
		}

		public Result ParseFiles(Command command, CancellationTokenSource token = null)
		{
			return ParseFiles(command.Content);
		}

		private string FrameDatasToHexStr(byte[] datas)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < datas.Length; i++)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder2);
				handler.AppendFormatted(datas[i].ToString("X2"));
				handler.AppendLiteral(" ");
				stringBuilder2.Append(ref handler);
			}
			return stringBuilder.ToString().TrimEnd(' ');
		}

		private bool IsMultiPacket(byte[] frameData, byte service)
		{
			return frameData[0].ToString("X2").Substring(0, 1) == "1" && frameData[2] == service + 64;
		}

		private void MultiPacketValidData(ref byte[] bytes)
		{
			if (!(bytes[0].ToString("X2").Substring(0, 1) == "1"))
			{
				return;
			}
			ushort num = (ushort)(Convert.ToUInt16((bytes[0].ToString("X2") + bytes[1].ToString("X2")).Substring(1, 3), 16) - 2);
			List<byte> list = new List<byte>();
			for (int i = 0; i < bytes.Length / 8; i++)
			{
				if (i != 0)
				{
					list.AddRange(bytes.Skip(i * 8 + 1).Take((num < 7) ? num : 7));
					num -= 7;
				}
				else
				{
					list.AddRange(bytes.Skip(i * 8 + 4).Take(4));
					num -= 4;
				}
			}
			bytes = list.ToArray();
		}

		private Result HandlePacket(byte[] frameData, CancellationTokenSource token = null)
		{
			if (MultiPacketInfo(frameData, out var _, out var blockCount))
			{
				List<FrameView> list = new List<FrameView>();
				Stopwatch stopwatch = Stopwatch.StartNew();
				int num = 0;
				try
				{
					while (num < blockCount - 1 && !TokenSource.IsCancellationRequested && stopwatch.ElapsedMilliseconds <= udsTimeOut && !(token?.IsCancellationRequested).GetValueOrDefault(false))
					{
						if (!Semaphore.Wait(500, TokenSource.Token))
						{
							continue;
						}
						ConcurrentQueue<FrameView> orAdd = UdsCache.GetOrAdd(responseId.ToString("x"), new ConcurrentQueue<FrameView>());
						if (orAdd.TryDequeue(out var result))
						{
							stopwatch.Restart();
							if ((result.FrameData[1] == 127 && result.FrameData[3] == 120) || result.FrameData[0] == 48)
							{
								continue;
							}
							list.Add(result);
						}
						num = list.Count;
					}
				}
				catch
				{
				}
				if (list.Any() && list.Count == blockCount)
				{
					return Result.SetSuccess(1, frameData.MergeArray(list.OrderBy((FrameView m) => m.TimeStamp).SelectMany((FrameView m) => m.FrameData).ToArray()), ErrCode.Success, "Unified Diagnostic Services transmit success");
				}
				return Result.SetErr(ErrCode.ZLGCanComm_HandlePosData_Commnuication_WaittingForMultiPackTimeout, "Multi pack timeout");
			}
			return Result.SetSuccess(frameData);
		}

		private bool MultiPacketInfo(byte[] frameData, out ushort multiCount, out int blockCount)
		{
			multiCount = 0;
			blockCount = 1;
			try
			{
				string value = (frameData[0].ToString("X2") + frameData[1].ToString("X2")).Substring(1, 3);
				multiCount = Convert.ToUInt16(value, 16);
				blockCount = (int)(Math.Ceiling((double)(multiCount - 6) / 7.0) + 1.0);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public List<byte> SplitData(string data)
		{
			List<byte> list = new List<byte>();
			if (string.IsNullOrWhiteSpace(data))
			{
				return list;
			}
			string[] array = data.Split(' ');
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(Convert.ToByte(array[i].Substring(0, 2), 16));
			}
			return list;
		}

		private bool HasData()
		{
			try
			{
				return FrameCAN.Count > 0 || FrameCANFD.Count > 0;
			}
			catch
			{
				return false;
			}
		}

		protected uint MakeCanId(uint id, int eff, int rtr, int err)
		{
			uint num = (Convert.ToBoolean(eff) ? 1u : 0u);
			uint num2 = (Convert.ToBoolean(rtr) ? 1u : 0u);
			uint num3 = (Convert.ToBoolean(err) ? 1u : 0u);
			return id | (num << 31) | (num2 << 30) | (num3 << 29);
		}

		public virtual FrameView BuilderFrame(Std data)
		{
			throw new NotImplementedException();
		}

		public virtual FrameView BuilderFrame(FD data)
		{
			throw new NotImplementedException();
		}

		public virtual bool Transmit(uint frameId, List<byte> datas)
		{
			return false;
		}

		public virtual uint GetId(uint id)
		{
			return id & 0x1FFFFFFFu;
		}

		public virtual string Cancel()
		{
			try
			{
				MaintainSession.DisposeAsync();
			}
			catch
			{
			}
			try
			{
				TokenSource.Cancel();
			}
			catch
			{
			}
			try
			{
				BackgroundWorkerSaveFrameData.CancelAsync();
			}
			catch
			{
			}
			return CacheId;
		}

		public virtual void SetCanFD_Flag(bool b)
		{
			CanFD_Flag = b;
		}

		public virtual Result QueryFrameData(string frameID, int timeout)
		{
			responseId = Convert.ToUInt32(frameID, 16);
			Stopwatch stopwatch = Stopwatch.StartNew();
			FrameView result = new FrameView();
			while (stopwatch.ElapsedMilliseconds < timeout)
			{
				try
				{
					if (!Semaphore.Wait(500, TokenSource.Token))
					{
						continue;
					}
					ConcurrentQueue<FrameView> orAdd = UdsCache.GetOrAdd(responseId.ToString("x"), new ConcurrentQueue<FrameView>());
					if (orAdd.TryDequeue(out result))
					{
						return Result.SetSuccess(Encoding.ASCII.GetBytes(string.Join(' ', result.FrameData.Select((byte m) => m.ToString("X2")))));
					}
				}
				catch
				{
				}
			}
			return Result.SetSuccess(Encoding.ASCII.GetBytes("None"));
		}

		public virtual void PeriodicMessage()
		{
		}

		public virtual void CacheFrameCAN(Std data)
		{
			FrameCAN.Enqueue(data);
		}

		public virtual void CacheFrameCAN(FD data)
		{
			FrameCANFD.Enqueue(data);
		}

		public virtual void CacheFrameUDS(FrameView data)
		{
			ConcurrentQueue<FrameView> orAdd = UdsCache.GetOrAdd(data.FrameId.ToString("x"), new ConcurrentQueue<FrameView>());
			orAdd.Enqueue(data);
			Semaphore.Release();
			File.AppendAllText(cachePath + "\\" + CacheId + ".ca", JsonConvert.SerializeObject(new FrameCache
			{
				CacheId = CacheId,
				DeviceName = DevName,
				IsUds = true,
				FrameView = data
			}) + "\r\n");
		}

		public virtual string GetTimeSpan(ulong? timeSpan)
		{
			string result = (DateTime.Now - startTime).TotalSeconds.ToString("0.000000");
			if (timeSpan.HasValue)
			{
				result = ((double)timeSpan.Value * 1E-06).ToString("0.000000");
			}
			return result;
		}

		public bool IsEFF(uint id)
		{
			return Convert.ToBoolean(id & 0x80000000u);
		}

		public bool IsRTR(uint id)
		{
			return Convert.ToBoolean(id & 0x40000000u);
		}

		protected virtual bool TransferFlash(CancellationTokenSource token = null)
		{
			this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Begin transfer flash====");
			uint address = FlashDriverBlocks.Keys.First();
			int num = (int)(FlashDriverBlocks.Keys.Last() - FlashDriverBlocks.Keys.First() + FlashDriverBlocks.Values.Last().Count());
			this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Flash request download, data length {num}");
			if (!RequestDownload(address, num, ref BlockMaxLen, token))
			{
				return false;
			}
			List<BlockSequence> list = AssembleBlockSequence(FlashDriverBlocks.Values.SelectMany((List<byte> x) => x).ToList());
			this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Total of {list.Count} data packets");
			int num2 = 0;
			int count = list.Count;
			try
			{
				while (list.Count > 0 && !(token?.IsCancellationRequested).GetValueOrDefault(false))
				{
					num2++;
					List<byte> list2 = list.First().Data.ToList();
					list2.Insert(0, (byte)list.First().SequenceNumber);
					list2.Insert(0, 54);
					Result result = TransmitUDS(requestId, responseId, list2, token, 0);
					if (result.Code != 1)
					{
						if (!result.IsSuccess)
						{
							this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:Flash download failed, msg: " + result.Msg);
						}
						else
						{
							this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:Flash download failed, msg: " + string.Join(' ', (result.Data as byte[])?.Select((byte x) => x.ToString("X2"))));
						}
						return false;
					}
					this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Data package {num2}/{count}, download completed");
					list.RemoveAt(0);
				}
			}
			catch (Exception ex)
			{
				this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:" + ex.Message);
				return false;
			}
			this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Transfer flash completed====");
			return true;
		}

		protected virtual bool TransferAppSoftware(bool eraseMemory = false, CancellationTokenSource token = null)
		{
			this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Begin transfer app software====");
			this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Total of {AppSoftwareBlocks.Count} data blocks");
			int num = 0;
			foreach (Dictionary<uint, List<byte>> appSoftwareBlock in AppSoftwareBlocks)
			{
				num++;
				uint address = appSoftwareBlock.Keys.First();
				int num2 = (int)(appSoftwareBlock.Keys.Last() - appSoftwareBlock.Keys.First() + appSoftwareBlock.Values.Last().Count());
				if (eraseMemory && !EraseMemory(address, num2, token))
				{
					return false;
				}
				this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: App software request download, data length {num2}");
				if (!RequestDownload(address, num2, ref BlockMaxLen, token))
				{
					return false;
				}
				List<BlockSequence> list = AssembleBlockSequence(appSoftwareBlock.Values.SelectMany((List<byte> x) => x).ToList());
				this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Block {num}/{AppSoftwareBlocks.Count}, total of {list.Count} data packets");
				int value = 0;
				int count = list.Count;
				try
				{
					while (list.Count > 0 && !(token?.IsCancellationRequested).GetValueOrDefault(false))
					{
						List<byte> list2 = list.First().Data.ToList();
						list2.Insert(0, (byte)list.First().SequenceNumber);
						list2.Insert(0, 54);
						Result result = TransmitUDS(requestId, responseId, list2, token, 0);
						if (result.Code != 1)
						{
							if (!result.IsSuccess)
							{
								this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: App software download failed, msg: " + result.Msg);
							}
							else
							{
								this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: App software failed, msg: " + string.Join(' ', (result.Data as byte[])?.Select((byte x) => x.ToString("X2"))));
							}
							return false;
						}
						this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Block {num}/{count}, data package {value}/{count}, download completed");
						list.RemoveAt(0);
					}
				}
				catch (Exception ex)
				{
					this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex.Message);
					return false;
				}
			}
			this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Transfer app software completed====");
			return true;
		}

		protected virtual bool TransferCalibrationIntegrity(bool eraseMemory = false, CancellationTokenSource token = null)
		{
			this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Begin transfer calibration integrity====");
			this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Total of {CalibrationIntegrityBlocks.Count} data blocks");
			int num = 0;
			foreach (Dictionary<uint, List<byte>> calibrationIntegrityBlock in CalibrationIntegrityBlocks)
			{
				num++;
				uint address = calibrationIntegrityBlock.Keys.First();
				int num2 = (int)(calibrationIntegrityBlock.Keys.Last() - calibrationIntegrityBlock.Keys.First() + calibrationIntegrityBlock.Values.Last().Count());
				if (eraseMemory && !EraseMemory(address, num2, token))
				{
					return false;
				}
				this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Calibration integrity request download, data length {num2}");
				if (!RequestDownload(address, num2, ref BlockMaxLen, token))
				{
					return false;
				}
				List<BlockSequence> list = AssembleBlockSequence(calibrationIntegrityBlock.Values.SelectMany((List<byte> x) => x).ToList());
				this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Block {num}/{CalibrationIntegrityBlocks.Count}, total of {list.Count} data packets");
				int value = 0;
				int count = list.Count;
				try
				{
					while (list.Count > 0 && !(token?.IsCancellationRequested).GetValueOrDefault(false))
					{
						List<byte> list2 = list.First().Data.ToList();
						list2.Insert(0, (byte)list.First().SequenceNumber);
						list2.Insert(0, 54);
						Result result = TransmitUDS(requestId, responseId, list2, token, 0);
						if (result.Code != 1)
						{
							if (!result.IsSuccess)
							{
								this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Calibration integrity download failed, msg: " + result.Msg);
							}
							else
							{
								this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Calibration integrity failed, msg: " + string.Join(' ', (result.Data as byte[])?.Select((byte x) => x.ToString("X2"))));
							}
							return false;
						}
						this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Block {num}/{count}, data package {value}/{count}, download completed");
						list.RemoveAt(0);
					}
				}
				catch (Exception ex)
				{
					this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex.Message);
					return false;
				}
			}
			this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]:====Transfer calibration integrity completed====");
			return true;
		}

		protected virtual bool RequestDownload(uint address, int len, ref int amount, CancellationTokenSource token = null)
		{
			byte[] bytes = BitConverter.GetBytes(address);
			byte[] bytes2 = BitConverter.GetBytes(len);
			List<byte> transmitdatas = new List<byte>
			{
				52,
				0,
				68,
				bytes[3],
				bytes[2],
				bytes[1],
				bytes[0],
				bytes2[3],
				bytes2[2],
				bytes2[1],
				bytes2[0]
			};
			Result result = TransmitUDS(requestId, responseId, transmitdatas, token, 0);
			if (result.Code != 1)
			{
				if (!result.IsSuccess)
				{
					this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Request download failed, msg: " + result.Msg);
				}
				else
				{
					this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Request download failed, msg: " + string.Join(' ', (result.Data as byte[])?.Select((byte x) => x.ToString("X2"))));
				}
				return false;
			}
			if (result.Data is byte[] array)
			{
				amount = Convert.ToInt32(array?[3].ToString("X2") + array?[4].ToString("X2"), 16);
				this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Request download Successfully");
				return true;
			}
			this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Request download failed, msg: data is null");
			return false;
		}

		protected virtual bool EraseMemory(uint address, int len, CancellationTokenSource token = null)
		{
			List<byte> transmitdatas = new List<byte>
			{
				49,
				1,
				byte.MaxValue,
				0,
				68,
				(byte)(address >> 24),
				(byte)(address >> 16),
				(byte)(address >> 8),
				(byte)address,
				(byte)(len >> 24),
				(byte)(len >> 16),
				(byte)(len >> 8),
				(byte)len
			};
			this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Erase memory");
			Result result = TransmitUDS(requestId, responseId, transmitdatas, token, 0);
			if (result.Code != 1)
			{
				if (!result.IsSuccess)
				{
					this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Erase memory failed, msg: " + result.Msg);
				}
				else
				{
					this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Erase memory failed, msg: " + string.Join(' ', (result.Data as byte[])?.Select((byte x) => x.ToString("X2"))));
				}
				return false;
			}
			this.TransferBurnInfo?.Invoke("[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: Erase memory Successfully");
			return true;
		}

		protected virtual Result ParseFiles(string fileName)
		{
			BurnRobot burnRobot = DeviceManage.Instances.DbContext.Query_SingleExpression((BurnRobot x) => x.Name == fileName);
			if (burnRobot == null)
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes("Assembly [" + fileName + "] not found"));
			}
			bool flag = true;
			flag &= ParseHex(burnRobot.DriverFilePath, FlashDriverBlocks);
			if (!flag)
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes("Failed to parse Flash file [" + Path.GetFileNameWithoutExtension(burnRobot.DriverFilePath) + "]"));
			}
			this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Successfully to parse Flash file [{Path.GetFileNameWithoutExtension(burnRobot.DriverFilePath)}]");
			foreach (FilePath item in burnRobot.AppsFilePath)
			{
				Dictionary<uint, List<byte>> dictionary = new Dictionary<uint, List<byte>>();
				flag &= ParseHex(item.Path, dictionary);
				if (!flag)
				{
					return Result.SetSuccess(Encoding.UTF8.GetBytes("Failed to parse AppSoftware file [" + Path.GetFileNameWithoutExtension(item.Path) + "]"));
				}
				AppSoftwareBlocks.Add(dictionary);
				this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Successfully to parse AppSoftware file [{Path.GetFileNameWithoutExtension(item.Path)}]");
			}
			foreach (FilePath item2 in burnRobot.CalibrationsFliePath)
			{
				Dictionary<uint, List<byte>> dictionary2 = new Dictionary<uint, List<byte>>();
				flag &= ParseHex(item2.Path, dictionary2);
				if (!flag)
				{
					return Result.SetSuccess(Encoding.UTF8.GetBytes("Failed to parse Calibration file [" + Path.GetFileNameWithoutExtension(item2.Path) + "]"));
				}
				CalibrationIntegrityBlocks.Add(dictionary2);
				this.TransferBurnInfo?.Invoke($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: Successfully to parse Calibration file [{Path.GetFileNameWithoutExtension(item2.Path)}]");
			}
			try
			{
				requestId = Convert.ToUInt32(burnRobot.StartId, 16);
				responseId = Convert.ToUInt32(burnRobot.EndId, 16);
			}
			catch
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes("Address resolution failed"));
			}
			return Result.SetSuccess(1, Encoding.UTF8.GetBytes("OK"));
		}

		protected virtual bool ParseHex(string filePath, Dictionary<uint, List<byte>> dataBlock)
		{
			try
			{
				using (StreamReader streamReader = new StreamReader(filePath))
				{
					uint result = 0u;
					uint result2 = 0u;
					uint result3 = 0u;
					byte result4 = 0;
					bool flag = false;
					string text;
					while ((text = streamReader.ReadLine()) != null)
					{
						if (text.Length < 11 || !text.StartsWith(":") || !CheckSum_Hex(text))
						{
							return false;
						}
						bool flag2 = false;
						flag2 |= !uint.TryParse(text.Substring(1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2);
						flag2 |= !uint.TryParse(text.Substring(3, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result3);
						flag2 |= !byte.TryParse(text.Substring(7, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result4);
						if (flag2)
						{
							return false;
						}
						switch (result4)
						{
						case 4:
						{
							flag = true;
							if (flag2 | !uint.TryParse(text.Substring(9, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
							{
								return false;
							}
							result <<= 16;
							string text2 = result.ToString("X2");
							break;
						}
						case 0:
						{
							byte[] array = HexStringToBytes(text.Substring(1));
							if (flag)
							{
								flag = false;
								if (flag2 | !uint.TryParse(text.Substring(3, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result5))
								{
									return false;
								}
								result += result5;
								if (!dataBlock.TryAdd(result, new List<byte>()))
								{
									return false;
								}
							}
							for (int i = 4; i < array.Length - 1; i++)
							{
								dataBlock[result].Add(array[i]);
							}
							break;
						}
						}
					}
				}
				return true;
			}
			catch
			{
			}
			return false;
		}

		protected virtual bool CheckSum_Hex(string hexLine)
		{
			bool flag = false;
			byte b = 0;
			byte result = 0;
			for (int i = 1; i < hexLine.Length - 2; i += 2)
			{
				flag |= !byte.TryParse(hexLine.Substring(i, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result);
				b += result;
			}
			flag |= !byte.TryParse(hexLine.Substring(hexLine.Length - 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result);
			return (byte)(256 - b) == result && !flag;
		}

		protected byte[] HexStringToBytes(string hex)
		{
			byte[] array = new byte[hex.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
			}
			return array;
		}

		protected List<BlockSequence> AssembleBlockSequence(List<byte> bytes)
		{
			int blockSequenceAmount = GetBlockSequenceAmount(bytes.Count);
			List<BlockSequence> list = new List<BlockSequence>();
			int num = 0;
			for (int i = 0; i < blockSequenceAmount; i++)
			{
				int num2 = ((bytes.Count - num < BlockMaxLen - 2) ? (bytes.Count - num) : (BlockMaxLen - 2));
				BlockSequence item = new BlockSequence
				{
					SequenceNumber = (i + 1) % 256,
					Data = bytes.Skip(num).Take(num2)
				};
				num += num2;
				list.Add(item);
			}
			return list;
		}

		protected int GetBlockSequenceAmount(int iCount)
		{
			if (iCount % (BlockMaxLen - 2) == 0)
			{
				return iCount / (BlockMaxLen - 2);
			}
			return iCount / (BlockMaxLen - 2) + 1;
		}

		public Result AppendCycleMessage(Command cmd)
		{
			try
			{
				DBC dBC = DeviceManage.Instances.DbContext.Query_SingleExpression((DBC x) => ((object)x._id).ToString() == cmd.Content);
				if (dBC == null)
				{
					return Result.SetErr(ErrCode.None, "DBC file not found");
				}
				List<FrameContent> list = dBC.FrameContents.Where((FrameContent x) => x.FrameId == cmd.RequestID && x.FrameType.Contains("Cycle")).ToList();
				if (list.Count > 1)
				{
					FrameContent frameContent = list.FirstOrDefault((FrameContent x) => x.FrameType == "CycleOff");
					if (frameContent != null)
					{
						AssemblyFrames(frameContent, 0, isOn: false, cmd.Description);
					}
					FrameContent frameContent2 = list.FirstOrDefault((FrameContent x) => x.FrameType == "CycleOn");
					if (frameContent2 != null)
					{
						AssemblyFrames(frameContent2, 0, isOn: true, cmd.Description);
					}
				}
				else
				{
					AssemblyFrames(list.FirstOrDefault(), 0, isOn: false, cmd.Description);
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public Result RemoveCycleMessage(Command cmd)
		{
			if (string.IsNullOrWhiteSpace(cmd.Content) && string.IsNullOrWhiteSpace(cmd.RequestID))
			{
				return Result.SetErr(ErrCode.None, "Frame id not found");
			}
			string text = (string.IsNullOrWhiteSpace(cmd.Content) ? cmd.RequestID : cmd.Content);
			if (CycleFrame.Remove(text, out var _))
			{
				return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
			}
			return Result.SetSuccess(Encoding.UTF8.GetBytes("Frame id " + text + " not found"));
		}

		private void AssemblyFrames(FrameContent frameContent, int counter = 0, bool isOn = false, string cust = "")
		{
			if (frameContent == null || !frameContent.FrameDetails.Any())
			{
				return;
			}
			if (isOn && counter < 15)
			{
				counter += 16;
			}
			CycleFrame orAdd = CycleFrame.GetOrAdd(frameContent.FrameId, new CycleFrame
			{
				Period = frameContent.Period
			});
			orAdd.Frames.Add(new List<byte>());
			bool flag = false;
			foreach (FrameDetail item in frameContent.FrameDetails.OrderBy((FrameDetail x) => x.StartBit))
			{
				if (item.Name.ToLower() == "checksum")
				{
					flag = item.StartBit == 0;
				}
				else if (item.Name.ToLower() == "counter")
				{
					orAdd.Frames[counter].Add((byte)(Convert.ToByte(item.Content, 16) + counter % 16));
				}
				else
				{
					orAdd.Frames[counter].Add(Convert.ToByte(item.Content, 16));
				}
			}
			FrameDetail frameDetail = frameContent.FrameDetails.FirstOrDefault((FrameDetail x) => x.Name.ToLower() == "checksum");
			if (frameDetail != null)
			{
				if (flag)
				{
					orAdd.Frames[counter].Insert(0, CheckSum(orAdd.Frames[counter], cust));
				}
				else
				{
					orAdd.Frames[counter].Add(CheckSum(orAdd.Frames[counter], cust));
				}
			}
			if (frameContent.FrameDetails.Any((FrameDetail x) => x.Name.ToLower() == "counter") && counter < (isOn ? 31 : 15))
			{
				AssemblyFrames(frameContent, counter + 1, isOn, cust);
			}
		}

		protected virtual byte CheckSum(List<byte> bytes, string cust = "")
		{
			if (string.IsNullOrWhiteSpace(cust))
			{
				return 0;
			}
			Type type = Type.GetType("Communication.SecurityAccessUDS.Project." + cust + "_UnlockService");
			return (byte)((Activator.CreateInstance(type) is ISecurityAccess securityAccess) ? securityAccess.CheckSum(bytes) : 0);
		}

		public Result StartCycleMessage()
		{
			if (BackgroundWorkerCycleFrame == null)
			{
				BackgroundWorkerCycleFrame = new BackgroundWorker
				{
					WorkerSupportsCancellation = true
				};
				BackgroundWorkerCycleFrame.DoWork += delegate
				{
					while (!TokenSource.IsCancellationRequested && !BackgroundWorkerCycleFrame.CancellationPending)
					{
						try
						{
							foreach (KeyValuePair<string, CycleFrame> item in CycleFrame)
							{
								item.Value.TransmitFrame(delegate(List<byte> frame)
								{
									File.AppendAllText(AppDomain.CurrentDomain.BaseDirectory + "CanDebug\\Debug_" + CacheId + ".log", $"[{DateTime.Now.ToString("HH:mm:ss:fff")}]: Id: {item.Key}, {frame.Count}, {string.Join(", ", frame.Select((byte x) => x.ToString("X2")))}\r\n");
									if (!Transmit(Convert.ToUInt32(item.Key, 16), frame))
									{
										File.AppendAllText(AppDomain.CurrentDomain.BaseDirectory + "Debug.log", $"[{DateTime.Now.ToString("HH:mm:ss:fff")}]: Id: {item.Key}, 发送失败。\r\n");
										return false;
									}
									return true;
								});
							}
						}
						catch (Exception ex)
						{
							File.AppendAllText(AppDomain.CurrentDomain.BaseDirectory + "Debug.log", ex.ToString() + "\r\n");
						}
					}
				};
			}
			if (!BackgroundWorkerCycleFrame.IsBusy)
			{
				BackgroundWorkerCycleFrame.RunWorkerAsync();
			}
			return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
		}

		public Result StopCycleMessage()
		{
			BackgroundWorkerCycleFrame?.CancelAsync();
			return (BackgroundWorkerCycleFrame?.CancellationPending).GetValueOrDefault(true) ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"));
		}

		public Result ControlCycleMessage(Command cmd)
		{
			CycleFrame orAdd = CycleFrame.GetOrAdd(cmd.RequestID, new CycleFrame());
			return (!(cmd.Content.ToLower() == "on")) ? (orAdd.SetOff() ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK"))) : (orAdd.SetOn() ? Result.SetSuccess(Encoding.UTF8.GetBytes("OK")) : Result.SetSuccess(Encoding.UTF8.GetBytes("NOK")));
		}
	}
	public class UDS_PCAN : BasicUDS<PCAN_Receive_Data, PCAN_ReceiveFD_Data>
	{
		private ushort DevicePtr;

		private bool IsCanFd = false;

		public UDS_PCAN(string deviceName, bool isCanFd, ushort handle)
			: base(deviceName)
		{
			IsCanFd = isCanFd;
			DevicePtr = handle;
		}

		public override FrameView BuilderFrame(PCAN_Receive_Data data)
		{
			return new FrameView
			{
				FrameId = data.DataDetail.ID,
				IsReceive = (data.DataDetail.ID == requestId),
				TimeStamp = (ulong)(data.TPCANTimestamp.micros + 1000L * (long)data.TPCANTimestamp.millis + 4294967296000L * data.TPCANTimestamp.millis_overflow),
				Dir = ((data.DataDetail.ID == requestId) ? "Tx" : "Rx"),
				Dlc = data.DataDetail.LEN,
				IsRemoteFrame = (data.DataDetail.MSGTYPE == TPCANMessageType.PCAN_MESSAGE_RTR),
				IsExtendedFrame = (data.DataDetail.MSGTYPE == TPCANMessageType.PCAN_MESSAGE_EXTENDED),
				FrameData = data.DataDetail.DATA,
				IsCanFD = false
			};
		}

		public override FrameView BuilderFrame(PCAN_ReceiveFD_Data data)
		{
			return new FrameView
			{
				FrameId = data.DataDetail.ID,
				IsReceive = (data.DataDetail.ID == requestId),
				TimeStamp = data.TPCANTimestampFD,
				Dir = ((data.DataDetail.ID == requestId) ? "Tx" : "Rx"),
				Dlc = data.DataDetail.DLC,
				IsRemoteFrame = (data.DataDetail.MSGTYPE == TPCANMessageType.PCAN_MESSAGE_RTR),
				IsExtendedFrame = (data.DataDetail.MSGTYPE == TPCANMessageType.PCAN_MESSAGE_EXTENDED),
				FrameData = data.DataDetail.DATA,
				IsCanFD = true
			};
		}

		public override bool Transmit(uint frameId, List<byte> datas)
		{
			TPCANStatus tPCANStatus;
			if (datas.Count > 8)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>
				{
					{ 8, 8 },
					{ 12, 9 },
					{ 16, 10 },
					{ 20, 11 },
					{ 24, 12 },
					{ 32, 13 },
					{ 48, 14 },
					{ 64, 15 }
				};
				TPCANMsgFD tPCANMsgFD = default(TPCANMsgFD);
				tPCANMsgFD.ID = frameId;
				tPCANMsgFD.DATA = datas.ToArray();
				tPCANMsgFD.DLC = (byte)dictionary[datas.Count];
				tPCANMsgFD.MSGTYPE = TPCANMessageType.PCAN_MESSAGE_FD;
				TPCANMsgFD MessageBuffer = tPCANMsgFD;
				tPCANStatus = PCanMethod.WriteFD(DevicePtr, ref MessageBuffer);
			}
			else
			{
				TPCANMsg tPCANMsg = default(TPCANMsg);
				tPCANMsg.ID = frameId;
				tPCANMsg.DATA = datas.ToArray();
				tPCANMsg.LEN = 8;
				tPCANMsg.MSGTYPE = (IsEFF(frameId) ? TPCANMessageType.PCAN_MESSAGE_EXTENDED : TPCANMessageType.PCAN_MESSAGE_STANDARD);
				TPCANMsg MessageBuffer2 = tPCANMsg;
				tPCANStatus = PCanMethod.Write(DevicePtr, ref MessageBuffer2);
			}
			return tPCANStatus == TPCANStatus.PCAN_ERROR_OK;
		}

		public void CacheFrameOrUDS(TPCANMsg data, TPCANTimestamp timestamp)
		{
			if (data.ID == responseId || data.ID == requestId)
			{
				try
				{
					FrameView data2 = BuilderFrame(new PCAN_Receive_Data
					{
						DataDetail = data,
						TPCANTimestamp = timestamp
					});
					CacheFrameUDS(data2);
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			CacheFrameCAN(new PCAN_Receive_Data
			{
				DataDetail = data,
				TPCANTimestamp = timestamp
			});
		}

		public void CacheFrameOrUDS(TPCANMsgFD data, ulong timestampFD)
		{
			if (data.ID == responseId || data.ID == requestId)
			{
				try
				{
					FrameView data2 = BuilderFrame(new PCAN_ReceiveFD_Data
					{
						DataDetail = data,
						TPCANTimestampFD = timestampFD
					});
					CacheFrameUDS(data2);
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			CacheFrameCAN(new PCAN_ReceiveFD_Data
			{
				DataDetail = data,
				TPCANTimestampFD = timestampFD
			});
		}
	}
	public class PCAN_Receive_Data
	{
		public TPCANMsg DataDetail { get; set; }

		public TPCANTimestamp TPCANTimestamp { get; set; }
	}
	public class PCAN_ReceiveFD_Data
	{
		public TPCANMsgFD DataDetail { get; set; }

		public ulong TPCANTimestampFD { get; set; }
	}
	public class UDS_Vector : BasicUDS<XLClass.XLcanRxEvent, XLClass.XL_CAN_TAG_DATA>
	{
		public UDS_Vector(string devName)
			: base(devName)
		{
		}

		public override FrameView BuilderFrame(XLClass.XLcanRxEvent data)
		{
			ushort dlc = (ushort)data.tagData.canRxOkMsg.dlc;
			FrameView frameView = new FrameView();
			frameView.FrameId = GetId(data.tagData.canRxOkMsg.canId);
			frameView.IsReceive = true;
			frameView.TimeStamp = data.timeStamp;
			frameView.TimeStampCals = GetTimeSpan(data.timeStamp);
			frameView.Dir = ((GetId(data.tagData.canRxOkMsg.canId) == requestId) ? "Tx" : "Rx");
			frameView.Dlc = dlc;
			frameView.IsExtendedFrame = IsExtendedFrame(data.tagData.canRxOkMsg.canId);
			frameView.FrameData = new byte[dlc];
			frameView.IsCanFD = dlc > 8;
			FrameView frameView2 = frameView;
			for (uint num = 0u; num < dlc; num++)
			{
				frameView2.FrameData[num] = data.tagData.canRxOkMsg.data[num];
			}
			return frameView2;
		}

		public override uint GetId(uint id)
		{
			if ((id & 0x80000000u) != 0)
			{
				id &= 0x7FFFFFFFu;
			}
			return id;
		}

		public void CacheFrameOrUDS(XLClass.XLcanRxEvent data)
		{
			uint id = GetId(data.tagData.canRxOkMsg.canId);
			if (id == requestId || id == responseId)
			{
				FrameView data2 = BuilderFrame(data);
				CacheFrameUDS(data2);
			}
			else
			{
				CacheFrameCAN(data);
			}
		}

		public bool IsExtendedFrame(uint id)
		{
			return (id & 0x80000000u) != 0;
		}
	}
	public class UDS_ZCAN : BasicUDS<ZCAN_Receive_Data, ZCAN_ReceiveFD_Data>
	{
		private IntPtr DevicePtr;

		public UDS_ZCAN(string devName, IntPtr intPtr)
			: base(devName)
		{
			DevicePtr = intPtr;
		}

		public override FrameView BuilderFrame(ZCAN_Receive_Data data)
		{
			FrameView frameView = new FrameView();
			frameView.FrameId = GetId(data.frame.can_id);
			frameView.IsReceive = true;
			frameView.TimeStamp = data.timestamp;
			frameView.TimeStampCals = GetTimeSpan(data.timestamp);
			frameView.Dir = ((GetId(data.frame.can_id) == requestId) ? "Tx" : "Rx");
			frameView.Dlc = data.frame.can_dlc;
			frameView.IsRemoteFrame = IsRTR(data.frame.can_id);
			frameView.IsExtendedFrame = IsEFF(data.frame.can_id);
			frameView.FrameData = new byte[data.frame.data.Length];
			frameView.IsCanFD = false;
			FrameView frameView2 = frameView;
			for (uint num = 0u; num < data.frame.can_dlc && num < 8; num++)
			{
				frameView2.FrameData[num] = data.frame.data[num];
			}
			return frameView2;
		}

		public override FrameView BuilderFrame(ZCAN_ReceiveFD_Data data)
		{
			FrameView frameView = new FrameView();
			frameView.FrameId = GetId(data.frame.can_id);
			frameView.IsReceive = true;
			frameView.TimeStampCals = GetTimeSpan(data.timestamp);
			frameView.Dir = ((GetId(data.frame.can_id) == requestId) ? "Tx" : "Rx");
			frameView.Dlc = data.frame.len;
			frameView.IsRemoteFrame = IsRTR(data.frame.can_id);
			frameView.IsExtendedFrame = IsEFF(data.frame.can_id);
			frameView.FrameData = new byte[data.frame.data.Length];
			frameView.IsCanFD = true;
			FrameView frameView2 = frameView;
			for (uint num = 0u; num < data.frame.len && num < 64; num++)
			{
				frameView2.FrameData[num] = data.frame.data[num];
			}
			return frameView2;
		}

		public override bool Transmit(uint frameId, List<byte> datas)
		{
			requestId = frameId;
			bool flag = IsEFF(frameId);
			uint num;
			if (datas.Count > 8)
			{
				ZCAN_TransmitFD_Data structure = default(ZCAN_TransmitFD_Data);
				structure.frame.can_id = MakeCanId(frameId, flag ? 1 : 0, 0, 0);
				structure.frame.data = datas.ToArray();
				structure.frame.len = (byte)datas.Count;
				structure.transmit_type = 0u;
				structure.frame.flags = (byte)(CanFD_Flag ? 1u : 0u);
				IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
				Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
				num = Method.ZCAN_TransmitFD(DevicePtr, intPtr, 1u);
				Marshal.FreeHGlobal(intPtr);
			}
			else
			{
				ZCAN_Transmit_Data structure2 = default(ZCAN_Transmit_Data);
				structure2.frame.can_id = MakeCanId(frameId, flag ? 1 : 0, 0, 0);
				structure2.frame.data = datas.ToArray();
				structure2.frame.can_dlc = (byte)datas.Count;
				structure2.transmit_type = 0u;
				IntPtr intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(structure2));
				Marshal.StructureToPtr(structure2, intPtr2, fDeleteOld: true);
				num = Method.ZCAN_Transmit(DevicePtr, intPtr2, 1u);
				Marshal.FreeHGlobal(intPtr2);
			}
			return num == 1;
		}

		public void CacheFrameOrUDS(ZCAN_Receive_Data data)
		{
			uint id = GetId(data.frame.can_id);
			if (id == responseId || id == requestId)
			{
				try
				{
					FrameView data2 = BuilderFrame(data);
					CacheFrameUDS(data2);
					return;
				}
				catch
				{
					return;
				}
			}
			CacheFrameCAN(data);
		}

		public void CacheFrameOrUDS(ZCAN_ReceiveFD_Data data)
		{
			uint id = GetId(data.frame.can_id);
			if (id == responseId || id == requestId)
			{
				try
				{
					FrameView data2 = BuilderFrame(data);
					CacheFrameUDS(data2);
					return;
				}
				catch
				{
					return;
				}
			}
			CacheFrameCAN(data);
		}
	}
}
namespace Communication.CommunicationModel
{
	public class AllenBradleyPLCComm : PLC
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <Path>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private PlcType <PlcType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Protocol <Protocol>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private ConcurrentDictionary<string, object> <Tags>k__BackingField;

		private string Gateway => base.IP;

		private string Path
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
		} = "1,0";


		private PlcType PlcType
		{
			[CompilerGenerated]
			get
			{
				return <PlcType>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<PlcType>k__BackingField != value)
				{
					<PlcType>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.PlcType);
				}
			}
		} = PlcType.ControlLogix;


		private Protocol Protocol
		{
			[CompilerGenerated]
			get
			{
				return <Protocol>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<Protocol>k__BackingField != value)
				{
					<Protocol>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Protocol);
				}
			}
		} = Protocol.ab_eip;


		private ConcurrentDictionary<string, object> Tags
		{
			[CompilerGenerated]
			get
			{
				return <Tags>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!object.Equals(<Tags>k__BackingField, value))
				{
					<Tags>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.Tags);
				}
			}
		} = new ConcurrentDictionary<string, object>();


		public override bool CommnuicationClose()
		{
			lock (_locker)
			{
				return base.CommnuicationClose();
			}
		}

		public override Result CommnuicationCreate(Device cfg)
		{
			lock (_locker)
			{
				return base.CommnuicationCreate(cfg);
			}
		}

		public override bool CommnuicationOpen()
		{
			lock (_locker)
			{
				return base.CommnuicationOpen();
			}
		}

		public override Result Send(Command command, CancellationTokenSource token = null)
		{
			return base.Send(command, token);
		}

		public override string Read(string address, string dateType = "")
		{
			try
			{
				switch (dateType.ToLower())
				{
				case "bool":
					lock (_locker)
					{
						TagBool tagBool = Tags.GetOrAdd(address, new TagBool
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagBool;
						return tagBool.Read() ? "1" : "0";
					}
				case "byte":
					lock (_locker)
					{
						TagSint tagSint2 = Tags.GetOrAdd(address, new TagSint
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagSint;
						return ((byte)tagSint2.Read()).ToString();
					}
				case "char":
					lock (_locker)
					{
						TagSint tagSint = Tags.GetOrAdd(address, new TagSint
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagSint;
						return Encoding.ASCII.GetString(new byte[1] { (byte)tagSint.Read() });
					}
				case "float":
				case "real":
					lock (_locker)
					{
						TagReal tagReal = Tags.GetOrAdd(address, new TagReal
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagReal;
						return tagReal.Read().ToString();
					}
				case "uint":
				case "dint":
					lock (_locker)
					{
						TagDint tagDint = Tags.GetOrAdd(address, new TagDint
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagDint;
						return tagDint.Read().ToString();
					}
				case "short":
				case "int":
					lock (_locker)
					{
						TagInt tagInt = Tags.GetOrAdd(address, new TagInt
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagInt;
						return tagInt.Read().ToString();
					}
				case "string":
					lock (_locker)
					{
						TagString tagString = Tags.GetOrAdd(address, new TagString
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagString;
						return tagString.Read();
					}
				default:
					return "Unknown data type";
				}
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
		}

		public override Result Send<T>(string address, T val)
		{
			try
			{
				Type typeFromHandle = typeof(T);
				if (typeFromHandle == typeof(bool))
				{
					lock (_locker)
					{
						TagBool tagBool = Tags.GetOrAdd(address, new TagBool
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagBool;
						tagBool.Write(Convert.ToBoolean(val));
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(byte))
				{
					lock (_locker)
					{
						TagSint tagSint = Tags.GetOrAdd(address, new TagSint
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagSint;
						tagSint.Write(Convert.ToSByte(Convert.ToByte(val)));
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(sbyte) || typeFromHandle == typeof(char))
				{
					lock (_locker)
					{
						TagSint tagSint2 = Tags.GetOrAdd(address, new TagSint
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagSint;
						tagSint2.Write(Convert.ToSByte(Convert.ToSByte(val)));
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(ushort))
				{
					lock (_locker)
					{
						TagInt tagInt = Tags.GetOrAdd(address, new TagInt
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagInt;
						ushort num = Convert.ToUInt16(val);
						tagInt.Write((short)num);
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(short))
				{
					lock (_locker)
					{
						TagInt tagInt2 = Tags.GetOrAdd(address, new TagInt
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagInt;
						tagInt2.Write(Convert.ToInt16(val));
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(uint))
				{
					lock (_locker)
					{
						TagDint tagDint = Tags.GetOrAdd(address, new TagDint
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagDint;
						uint value = Convert.ToUInt32(val);
						tagDint.Write((int)value);
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(int))
				{
					lock (_locker)
					{
						TagDint tagDint2 = Tags.GetOrAdd(address, new TagDint
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagDint;
						tagDint2.Write(Convert.ToInt32(val));
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(float))
				{
					lock (_locker)
					{
						TagReal tagReal = Tags.GetOrAdd(address, new TagReal
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagReal;
						tagReal.Write(Convert.ToSingle(val));
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(long))
				{
					lock (_locker)
					{
						TagReal tagReal2 = Tags.GetOrAdd(address, new TagLint
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagReal;
						tagReal2.Write(Convert.ToInt64(val));
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(double))
				{
					lock (_locker)
					{
						TagLreal tagLreal = Tags.GetOrAdd(address, new TagLreal
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagLreal;
						tagLreal.Write(Convert.ToDouble(val));
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				if (typeFromHandle == typeof(string))
				{
					lock (_locker)
					{
						TagString tagString = Tags.GetOrAdd(address, new TagString
						{
							Gateway = Gateway,
							Path = Path,
							PlcType = PlcType,
							Protocol = Protocol,
							Timeout = TimeSpan.FromMilliseconds(1000.0),
							Name = address
						}) as TagString;
						tagString.Write(Convert.ToString(val));
						return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
					}
				}
				return Result.SetErr(ErrCode.None, "Unknown data type");
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Rbool(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagBool tagBool = Tags.GetOrAdd(command.Db_Address, new TagBool
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagBool;
					return Result.SetSuccess(Encoding.UTF8.GetBytes(tagBool.Read() ? "1" : "0"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Wbool(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagBool tagBool = Tags.GetOrAdd(command.Db_Address, new TagBool
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagBool;
					tagBool.Write(command.Content == "1");
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Rbyte(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagSint tagSint = Tags.GetOrAdd(command.Db_Address, new TagSint
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagSint;
					return Result.SetSuccess((byte)tagSint.Read());
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Wbyte(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagSint tagSint = Tags.GetOrAdd(command.Db_Address, new TagSint
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagSint;
					tagSint.Write(Convert.ToSByte(Convert.ToByte(command.Content)));
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Rchar(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagSint tagSint = Tags.GetOrAdd(command.Db_Address, new TagSint
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagSint;
					return Result.SetSuccess(tagSint.Read());
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Wchar(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagSint tagSint = Tags.GetOrAdd(command.Db_Address, new TagSint
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagSint;
					tagSint.Write(Convert.ToSByte(command.Content));
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Rfloat(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagReal tagReal = Tags.GetOrAdd(command.Db_Address, new TagReal
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagReal;
					return Result.SetSuccess(Encoding.UTF8.GetBytes(tagReal.Read().ToString()));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Wfloat(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagReal tagReal = Tags.GetOrAdd(command.Db_Address, new TagReal
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagReal;
					tagReal.Write(Convert.ToSingle(command.Content));
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Rint(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagDint tagDint = Tags.GetOrAdd(command.Db_Address, new TagDint
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagDint;
					return Result.SetSuccess(Encoding.UTF8.GetBytes(tagDint.Read().ToString()));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Wint(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagDint tagDint = Tags.GetOrAdd(command.Db_Address, new TagDint
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagDint;
					tagDint.Write(Convert.ToInt32(command.Content));
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Rshort(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagInt tagInt = Tags.GetOrAdd(command.Db_Address, new TagInt
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagInt;
					return Result.SetSuccess(Encoding.UTF8.GetBytes(tagInt.Read().ToString()));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Wshort(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagInt tagInt = Tags.GetOrAdd(command.Db_Address, new TagInt
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagInt;
					tagInt.Write(Convert.ToInt16(command.Content));
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Rstring(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagString tagString = Tags.GetOrAdd(command.Db_Address, new TagString
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagString;
					return Result.SetSuccess(Encoding.UTF8.GetBytes(tagString.Read().ToString()));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		protected override Result Wstring(Command command)
		{
			try
			{
				lock (_locker)
				{
					TagString tagString = Tags.GetOrAdd(command.Db_Address, new TagString
					{
						Gateway = Gateway,
						Path = Path,
						PlcType = PlcType,
						Protocol = Protocol,
						Timeout = TimeSpan.FromMilliseconds(1000.0),
						Name = command.Db_Address
					}) as TagString;
					tagString.Write(command.Content);
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}
	}
	public class SXChargeComm : IChargeDevice, IDevice
	{
		private static Dictionary<string, SXChargeTcpClient> ChargeServices = new Dictionary<string, SXChargeTcpClient>();

		private static Dictionary<string, CancellationTokenSource> ChargeMonitorTokens = new Dictionary<string, CancellationTokenSource>();

		private static Dictionary<string, string> ClientIndex = new Dictionary<string, string>();

		private bool isOpen = false;

		private object _locker = new object();

		public string DevID { get; set; }

		public string DevName { get; set; }

		public int BindIndex { get; set; }

		public string DevDescription { get; set; }

		public CommnuicationType CommnuicationType { get; set; }

		public string MasterIp { get; set; }

		public int Port { get; set; }

		public string Address { get; set; }

		public string MappingId { get; set; }

		public string Channel { get; set; }

		public bool IsOpen { get; }

		public bool LostConnect { get; set; }

		public event IDevice.DataReceivedEventHandler DataReceived;

		event IDevice.DataReceivedEventHandler IDevice.DataReceived
		{
			add
			{
				DataReceived += value;
			}
			remove
			{
				DataReceived -= value;
			}
		}

		public event IDevice.LostConnectEventHandler OnLostConnect;

		event IDevice.LostConnectEventHandler IDevice.OnLostConnect
		{
			add
			{
				OnLostConnect += value;
			}
			remove
			{
				OnLostConnect -= value;
			}
		}

		public event EventHandler<ChargeArgs<ChargeTransmitDataModel>> OnDeviceInfo;

		public event EventHandler<ChargeArgs<ChargeTransmitDataModel>> OnChargeStepInfo;

		public event EventHandler<ChargeArgs<ChargeTransmitDataModel>> OnResultOfExecution;

		public event EventHandler<ChargeArgs<SxRealTimeData>> OnSxRealTimeData;

		public event EventHandler<ChargeArgs<SxDcirRealData>> OnDcirRealData;

		public event EventHandler<ChargeArgs<ChargeTransmitDataModel>> OnWran;

		public bool CommnuicationClose()
		{
			lock (_locker)
			{
				try
				{
					ClientIndex.Remove(DevID);
					bool flag = false;
					foreach (KeyValuePair<string, string> item in ClientIndex)
					{
						if (item.Value == MasterIp)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						ChargeServices[MasterIp].DisConnect();
						ChargeServices.Remove(MasterIp);
						isOpen = false;
					}
					else
					{
						isOpen = false;
					}
					return IsOpen;
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SXChargeComm_CommnuicationClose_Exception_SystemException, ex.Message);
					return false;
				}
			}
		}

		public Result CommnuicationCreate(Device dev)
		{
			lock (_locker)
			{
				try
				{
					DevID = dev.BlockId;
					DevName = dev.DevName;
					DevDescription = dev.DevDescription;
					CommnuicationType = dev.CommnuicationType;
					MasterIp = dev.RemoteIP;
					Port = dev.Port.GetValueOrDefault(10020);
					Address = dev.RemoteAddress;
					Channel = dev.ChIndex.ToString();
					MappingId = $"{MasterIp}_{Address}_{Channel}";
					if (!ClientIndex.ContainsKey(DevID))
					{
						ClientIndex.Add(DevID, MasterIp);
					}
					if (!ChargeServices.TryGetValue(ClientIndex[DevID], out var value))
					{
						value = new SXChargeTcpClient();
						if (!value.Connect(MasterIp, Port, ref value))
						{
							return Result.SetErr(ErrCode.SXChargeComm_CommnuicationCreate_Commnuication_ChargeServiceConnectErr, "Charge equipment connect error");
						}
						ChargeServices.Add(ClientIndex[DevID], value);
					}
					value.OnDeviceInfo += delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
					{
						if (!(e.MappingId != MappingId))
						{
							this.OnDeviceInfo?.Invoke(this, e);
						}
					};
					value.OnChargeStepInfo += delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
					{
						if (!(e.MappingId != MappingId))
						{
							this.OnChargeStepInfo?.Invoke(this, e);
						}
					};
					value.OnWran += delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
					{
						this.OnWran?.Invoke(this, e);
					};
					value.OnDcirRealData += delegate(object? s, ChargeArgs<SxDcirRealData> e)
					{
						if (!(e.MappingId != MappingId))
						{
							this.OnDcirRealData?.Invoke(this, e);
						}
					};
					value.OnResultOfExecution += delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
					{
						if (!(e.MappingId != MappingId))
						{
							this.OnResultOfExecution?.Invoke(this, e);
						}
					};
					value.OnSxRealTimeData += delegate(object? s, ChargeArgs<SxRealTimeData> e)
					{
						if (!(e.MappingId != MappingId))
						{
							this.OnSxRealTimeData?.Invoke(this, e);
						}
					};
					value.OnLostConnect += delegate
					{
						CommnuicationClose();
						DevLostConnect();
					};
					isOpen = true;
					return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
				}
				catch (Exception ex)
				{
					return Result.SetErr(ErrCode.SXChargeComm_CommnuicationCreate_Exception_SystemException, ex.Message);
				}
			}
		}

		public bool CommnuicationOpen()
		{
			lock (_locker)
			{
				try
				{
					if (!ClientIndex.ContainsKey(DevID))
					{
						ClientIndex.Add(DevID, MasterIp);
					}
					if (!ChargeServices.TryGetValue(ClientIndex[DevID], out var value))
					{
						value = new SXChargeTcpClient();
						value.OnDeviceInfo += delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
						{
							if (!(e.MappingId != MappingId))
							{
								this.OnDeviceInfo?.Invoke(this, e);
							}
						};
						value.OnChargeStepInfo += delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
						{
							if (!(e.MappingId != MappingId))
							{
								this.OnChargeStepInfo?.Invoke(this, e);
							}
						};
						value.OnWran += delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
						{
							this.OnWran?.Invoke(this, e);
						};
						value.OnDcirRealData += delegate(object? s, ChargeArgs<SxDcirRealData> e)
						{
							if (!(e.MappingId != MappingId))
							{
								this.OnDcirRealData?.Invoke(this, e);
							}
						};
						value.OnResultOfExecution += delegate(object? s, ChargeArgs<ChargeTransmitDataModel> e)
						{
							if (!(e.MappingId != MappingId))
							{
								this.OnResultOfExecution?.Invoke(this, e);
							}
						};
						value.OnSxRealTimeData += delegate(object? s, ChargeArgs<SxRealTimeData> e)
						{
							if (!(e.MappingId != MappingId))
							{
								this.OnSxRealTimeData?.Invoke(this, e);
							}
						};
						value.OnLostConnect += delegate
						{
							CommnuicationClose();
							DevLostConnect();
						};
						if (!value.Connect(MasterIp, Port, ref value))
						{
							return isOpen;
						}
						ChargeServices.Add(ClientIndex[DevID], value);
					}
					value.OnDataReceived += delegate(byte[] x)
					{
						this.DataReceived?.Invoke(this, x);
					};
					isOpen = true;
					return isOpen;
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SXChargeComm_CommnuicationOpen_Exception_SystemException, ex.Message);
					return isOpen;
				}
			}
		}

		public void DevLostConnect()
		{
			this.OnLostConnect?.Invoke(this);
		}

		public Result Send(Command command, CancellationTokenSource token)
		{
			lock (_locker)
			{
				if (!isOpen && !CommnuicationOpen())
				{
					return Result.SetErr(ErrCode.SXChargeComm_Send_Commnuication_CommnuicationOpenFailed);
				}
				return command.ChargeMethod switch
				{
					ChargeMethod.EquipmentInfo => GetDeviceInfo(command), 
					ChargeMethod.StepInfo => GetStepInfo(command), 
					ChargeMethod.StartProcess => Result.SetErr(ErrCode.None, "Due to the need for safety control during the charging and discharging process, it is not possible to debug the process"), 
					ChargeMethod.StopProcess => StopProcess(command), 
					ChargeMethod.PauseProcess => PauseProcess(command), 
					ChargeMethod.ContinueProcess => ContinueProcess(command), 
					ChargeMethod.JumpStep => JumpStep(command), 
					ChargeMethod.Reset => ResetDevice(command), 
					_ => Result.SetErr(ErrCode.SXChargeComm_Send_Condition_ChargeMethodNotFound, "Charge method [" + command.ChargeMethod.ToString() + "] not found"), 
				};
			}
		}

		private Result GetDeviceInfo(Command command)
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0300"
			});
		}

		public Result GetDeviceInfo()
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0300"
			});
		}

		private Result GetStepInfo(Command command)
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0402",
				Jstring = JsonConvert.SerializeObject(new SxDeviceInfo
				{
					MasterIp = MasterIp,
					Addr = Address,
					Chanel = Channel
				})
			});
		}

		public Result GetStepInfo()
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0402",
				Jstring = JsonConvert.SerializeObject(new SxDeviceInfo
				{
					MasterIp = MasterIp,
					Addr = Address,
					Chanel = Channel
				})
			});
		}

		public Result StartProcess(Command command, string barcode = "")
		{
			try
			{
				if (string.IsNullOrWhiteSpace(command.Content))
				{
					return Result.SetErr(ErrCode.None, "Content is null");
				}
				if (!File.Exists(command.Content))
				{
					return Result.SetErr(ErrCode.None, "Process " + Path.GetFileName(command.Content) + " does not exist");
				}
				SxDeviceInfo item = new SxDeviceInfo
				{
					MasterIp = MasterIp,
					Addr = Address,
					Chanel = Channel,
					StepFilePath = command.Content,
					BarCode = barcode,
					Operator = string.Empty,
					Remark = string.Empty,
					StartStep = 1
				};
				return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
				{
					Cmd = "0301",
					Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo> { item })
				});
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.SXChargeComm_StartProcess_Exception_SystemException, ex.Message);
			}
		}

		public Result StartProcess(SxChargeScheme chargeScheme)
		{
			ObservableCollection<SxGlobalCondition> globalCondition = new ObservableCollection<SxGlobalCondition>
			{
				new SxGlobalCondition
				{
					ConditionName = GloProName.电压上限,
					Sign = CutSignType.小于,
					GloProGoto = GloProGoto.保护,
					Values = new List<string> { chargeScheme.GlobalCondition.GlobalConditionItems.FirstOrDefault((GlobalCondition.GlobalConditionItem x) => x.Key == "Volt_UpperLimit")?.Value }
				},
				new SxGlobalCondition
				{
					ConditionName = GloProName.电压下限,
					Sign = CutSignType.大于,
					GloProGoto = GloProGoto.保护,
					Values = new List<string> { chargeScheme.GlobalCondition.GlobalConditionItems.FirstOrDefault((GlobalCondition.GlobalConditionItem x) => x.Key == "Volt_LowerLimit")?.Value }
				},
				new SxGlobalCondition
				{
					ConditionName = GloProName.电流上限,
					Sign = CutSignType.小于,
					GloProGoto = GloProGoto.保护,
					Values = new List<string> { chargeScheme.GlobalCondition.GlobalConditionItems.FirstOrDefault((GlobalCondition.GlobalConditionItem x) => x.Key == "Curr_UpperLimit")?.Value }
				},
				new SxGlobalCondition
				{
					ConditionName = GloProName.电流下限,
					Sign = CutSignType.大于,
					GloProGoto = GloProGoto.保护,
					Values = new List<string> { chargeScheme.GlobalCondition.GlobalConditionItems.FirstOrDefault((GlobalCondition.GlobalConditionItem x) => x.Key == "Curr_LowerLimit")?.Value }
				},
				new SxGlobalCondition
				{
					ConditionName = GloProName.功率上限,
					Sign = CutSignType.小于,
					GloProGoto = GloProGoto.保护,
					Values = new List<string> { chargeScheme.GlobalCondition.GlobalConditionItems.FirstOrDefault((GlobalCondition.GlobalConditionItem x) => x.Key == "Power_UpperLimit")?.Value }
				},
				new SxGlobalCondition
				{
					ConditionName = GloProName.功率下限,
					Sign = CutSignType.大于,
					GloProGoto = GloProGoto.保护,
					Values = new List<string> { chargeScheme.GlobalCondition.GlobalConditionItems.FirstOrDefault((GlobalCondition.GlobalConditionItem x) => x.Key == "Power_LowerLimit")?.Value }
				}
			};
			SxDeviceInfo item = new SxDeviceInfo
			{
				MasterIp = MasterIp,
				Addr = Address,
				Chanel = Channel,
				LstepInfo = chargeScheme.Steps,
				GlobalCondition = globalCondition,
				BarCode = chargeScheme.Barcode,
				Operator = string.Empty,
				Remark = string.Empty,
				StartStep = 1
			};
			string text = JsonConvert.SerializeObject(new List<SxDeviceInfo> { item });
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0301",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo> { item })
			});
		}

		private Result StopProcess(Command command)
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0302",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel
					}
				})
			});
		}

		public Result StopProcess()
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0302",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel
					}
				})
			});
		}

		private Result PauseProcess(Command command)
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0303",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel
					}
				})
			});
		}

		public Result PauseProcess()
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0303",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel
					}
				})
			});
		}

		private Result ContinueProcess(Command command)
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0304",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel
					}
				})
			});
		}

		public Result ContinueProcess()
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0304",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel
					}
				})
			});
		}

		private Result JumpStep(Command command)
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0305",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel,
						StartStep = command.ChargeStepAbstract.StepIndex
					}
				})
			});
		}

		public Result JumpStep(int stepIndex)
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0305",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel,
						StartStep = stepIndex
					}
				})
			});
		}

		private Result ResetDevice(Command command)
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0306",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel
					}
				})
			});
		}

		public Result ResetDevice()
		{
			return ChargeServices[MasterIp].SendMessage(new SxChargeDataExchange
			{
				Cmd = "0306",
				Jstring = JsonConvert.SerializeObject(new List<SxDeviceInfo>
				{
					new SxDeviceInfo
					{
						MasterIp = MasterIp,
						Addr = Address,
						Chanel = Channel
					}
				})
			});
		}

		public Result StatusMonitor(Func<bool> method, int timeout = 500)
		{
			try
			{
				if (ChargeMonitorTokens.ContainsKey(ClientIndex[DevID]))
				{
					return Result.SetSuccess();
				}
				ChargeMonitorTokens.Add(ClientIndex[DevID], new CancellationTokenSource());
				Task.Run(async delegate
				{
					try
					{
						while (!ChargeMonitorTokens[ClientIndex[DevID]].IsCancellationRequested)
						{
							method();
							await Task.Delay(timeout);
						}
					}
					catch (Exception)
					{
					}
				});
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.SXChargeTcpClient_StatusMonitor_Exception_SystemException, ex.Message);
			}
		}

		public Result StatusUnmonitor()
		{
			try
			{
				if (ChargeMonitorTokens.ContainsKey(ClientIndex[DevID]))
				{
					ChargeMonitorTokens[ClientIndex[DevID]].Cancel();
				}
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.SXChargeTcpClient_StatusUnmonitor_Exception_SystemException, ex.Message);
			}
		}
	}
	public class SXChargeTcpClient
	{
		public delegate void TcpClientReceiveDataEventHandler(byte[] msg);

		public delegate void LostConnectEventHandler(string masterIp);

		private TcpClient client;

		private CancellationTokenSource token;

		private string masterIp = string.Empty;

		private int port = 0;

		private BackgroundWorker DataReceive_BgWork;

		private object _locker = new object();

		private Stopwatch receiveSW = new Stopwatch();

		public event TcpClientReceiveDataEventHandler OnDataReceived;

		public event LostConnectEventHandler OnLostConnect;

		public event EventHandler<ChargeArgs<ChargeTransmitDataModel>> OnResultOfExecution;

		public event EventHandler<ChargeArgs<SxRealTimeData>> OnSxRealTimeData;

		public event EventHandler<ChargeArgs<SxDcirRealData>> OnDcirRealData;

		public event EventHandler<ChargeArgs<ChargeTransmitDataModel>> OnChargeStepInfo;

		public event EventHandler<ChargeArgs<ChargeTransmitDataModel>> OnDeviceInfo;

		public event EventHandler<ChargeArgs<ChargeTransmitDataModel>> OnWran;

		public bool Connect(string masterIp, int port, ref SXChargeTcpClient sXChargeTcpClient)
		{
			lock (_locker)
			{
				try
				{
					this.masterIp = masterIp;
					this.port = port;
					client = new TcpClient();
					client.SendTimeout = 1000;
					client.ReceiveTimeout = 500;
					IAsyncResult asyncResult = client.BeginConnect(masterIp, port, null, null);
					asyncResult.AsyncWaitHandle.WaitOne(2000, exitContext: true);
					if (asyncResult.IsCompleted)
					{
						token = new CancellationTokenSource();
						receiveSW.Restart();
						DataReceive_BgWork = new BackgroundWorker
						{
							WorkerSupportsCancellation = true
						};
						DataReceive_BgWork.DoWork += async delegate
						{
							try
							{
								List<byte> rec = new List<byte>();
								while (!token.IsCancellationRequested && !DataReceive_BgWork.CancellationPending)
								{
									if (receiveSW.ElapsedMilliseconds > 30000)
									{
										this.OnLostConnect?.Invoke(masterIp);
										break;
									}
									try
									{
										while (client.Available > 0)
										{
											byte[] buffer = new byte[102400];
											int len = client.Client.Receive(buffer, SocketFlags.None);
											if (len > 0)
											{
												byte[] add = new byte[len];
												Array.Copy(buffer, 0, add, 0, len);
												rec.AddRange(add);
											}
										}
										if (rec.Count > 0)
										{
											receiveSW.Restart();
											DataConvert(rec.ToArray());
											rec.Clear();
										}
										Thread.Sleep(1);
									}
									catch (Exception)
									{
										this.OnLostConnect?.Invoke(masterIp);
										DisConnect();
									}
								}
							}
							catch
							{
							}
						};
						DataReceive_BgWork.RunWorkerAsync();
						sXChargeTcpClient = this;
						return true;
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SXChargeTcpClient_Connect_Exception_SystemException, ex.ToString());
				}
				DataTools.SaveDebugModeToDisk(ErrCode.SXChargeTcpClient_Connect_Condition_ConnectHasError, "SX_Charge connect err");
				return false;
			}
		}

		public bool ReConnect()
		{
			lock (_locker)
			{
				try
				{
					masterIp = masterIp;
					client = new TcpClient();
					client.SendTimeout = 1000;
					client.ReceiveTimeout = 10;
					IAsyncResult asyncResult = client.BeginConnect(masterIp, port, null, null);
					asyncResult.AsyncWaitHandle.WaitOne(2000, exitContext: true);
					if (asyncResult.IsCompleted)
					{
						token = new CancellationTokenSource();
						DataReceive_BgWork = new BackgroundWorker
						{
							WorkerSupportsCancellation = true
						};
						DataReceive_BgWork.DoWork += delegate
						{
							try
							{
								while (!token.IsCancellationRequested && !DataReceive_BgWork.CancellationPending)
								{
									List<byte> list = new List<byte>();
									try
									{
										if (client.Available < 0)
										{
											if (list.Count > 0)
											{
												this.OnDataReceived?.Invoke(list.ToArray());
												list.Clear();
											}
										}
										else
										{
											while (true)
											{
												byte[] array = new byte[1024];
												int num = client.Client.Receive(array, SocketFlags.None);
												if (num <= 0)
												{
													break;
												}
												byte[] array2 = new byte[num];
												Array.Copy(array, 0, array2, 0, num);
												list.AddRange(array2);
											}
										}
									}
									catch
									{
										this.OnLostConnect?.Invoke(masterIp);
										DisConnect();
									}
								}
							}
							catch
							{
							}
						};
						DataReceive_BgWork.RunWorkerAsync();
						return true;
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SXChargeTcpClient_Connect_Exception_SystemException, ex.ToString());
				}
				DataTools.SaveDebugModeToDisk(ErrCode.SXChargeTcpClient_Connect_Condition_ConnectHasError, "SX_Charge reconnect err");
				return false;
			}
		}

		private void DataConvert(byte[] data)
		{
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
							if (sxResultOfExecution != null)
							{
								string text = string.Empty;
								empty = $"{sxResultOfExecution.MasterIp}_{sxResultOfExecution.Adrr}_{sxResultOfExecution.Channel}";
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
								sxResultOfExecution.CMD = text;
								this.OnResultOfExecution?.Invoke(this, new ChargeArgs<ChargeTransmitDataModel>
								{
									MappingId = empty,
									Args = new ChargeTransmitDataModel
									{
										DataType = ChargeTransmitDataType.ResultOfExecution,
										ResultOfExecution = new ResultOfExecution
										{
											ExecutionCommand = text,
											IsSuccessfully = sxResultOfExecution.IsOK,
											Message = sxResultOfExecution.Message
										},
										Msg = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff")}]: C&D, {text}: {(sxResultOfExecution.IsOK ? "successfuly" : sxResultOfExecution.Message)}",
										JsonData = JsonConvert.SerializeObject(sxResultOfExecution)
									}
								});
							}
						}
						catch (Exception ex5)
						{
							this.OnWran?.Invoke(this, new ChargeArgs<ChargeTransmitDataModel>
							{
								MappingId = string.Empty,
								Args = new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.WarnInfo,
									Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex5.Message
								}
							});
						}
						break;
					case "0101":
						try
						{
							sxBasicRealData = JsonConvert.DeserializeObject<SxBasicRealData>(sxChargeDataExchange.Jstring);
							if (sxBasicRealData != null && sxChargeDataExchange.Cmd == "0101")
							{
								sxBasicRealData.ConvertToRealTimeDatas(masterIp).ForEach(delegate(SxRealTimeData data)
								{
									this.OnSxRealTimeData?.Invoke(this, new ChargeArgs<SxRealTimeData>
									{
										MappingId = $"{data.masterIp}_{data.Adrr}_{data.Channel}",
										Args = data
									});
								});
							}
						}
						catch (Exception ex4)
						{
							this.OnWran?.Invoke(this, new ChargeArgs<ChargeTransmitDataModel>
							{
								MappingId = string.Empty,
								Args = new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.WarnInfo,
									Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex4.Message
								}
							});
						}
						break;
					case "0401":
						try
						{
							SxDcirRealData sxDcirRealData = JsonConvert.DeserializeObject<SxDcirRealData>(sxChargeDataExchange.Jstring);
							if (sxDcirRealData != null)
							{
								this.OnDcirRealData?.Invoke(this, new ChargeArgs<SxDcirRealData>
								{
									MappingId = $"{sxDcirRealData.masterIp}_{sxDcirRealData.adrr}_{sxDcirRealData.channel}",
									Args = sxDcirRealData
								});
							}
						}
						catch (Exception ex3)
						{
							this.OnWran?.Invoke(this, new ChargeArgs<ChargeTransmitDataModel>
							{
								MappingId = string.Empty,
								Args = new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.WarnInfo,
									Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex3.Message
								}
							});
						}
						break;
					case "0402":
						try
						{
							SxChargeStepInfo sxChargeStepInfo = JsonConvert.DeserializeObject<SxChargeStepInfo>(sxChargeDataExchange.Jstring);
							if (sxChargeStepInfo != null)
							{
								this.OnChargeStepInfo?.Invoke(this, new ChargeArgs<ChargeTransmitDataModel>
								{
									MappingId = $"{masterIp}_{sxChargeStepInfo.Addr}_{sxChargeStepInfo.Channel}",
									Args = new ChargeTransmitDataModel
									{
										DataType = ChargeTransmitDataType.SxChargeStepInfo,
										TransmitData = sxChargeStepInfo.Steps.Select((ChargeStepType x, int idx) => new
										{
											Index = idx.ToString(),
											Value = x.ToString()
										}).ToDictionary(item => item.Index, item => item.Value),
										JsonData = JsonConvert.SerializeObject(sxChargeStepInfo)
									}
								});
							}
						}
						catch (Exception ex2)
						{
							this.OnWran?.Invoke(this, new ChargeArgs<ChargeTransmitDataModel>
							{
								MappingId = string.Empty,
								Args = new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.WarnInfo,
									Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex2.Message
								}
							});
						}
						break;
					case "0300":
						try
						{
							SxDeviceInfo sxDeviceInfo = JsonConvert.DeserializeObject<SxDeviceInfo>(sxChargeDataExchange.Jstring);
							if (sxDeviceInfo != null)
							{
								this.OnDeviceInfo?.Invoke(this, new ChargeArgs<ChargeTransmitDataModel>
								{
									MappingId = $"{sxDeviceInfo.MasterIp}_{sxDeviceInfo.Addr}_{sxDeviceInfo.Chanel}",
									Args = new ChargeTransmitDataModel
									{
										DataType = ChargeTransmitDataType.SxDeviceInfo,
										JsonData = JsonConvert.SerializeObject(sxDeviceInfo)
									}
								});
							}
						}
						catch (Exception ex)
						{
							this.OnWran?.Invoke(this, new ChargeArgs<ChargeTransmitDataModel>
							{
								MappingId = string.Empty,
								Args = new ChargeTransmitDataModel
								{
									DataType = ChargeTransmitDataType.WarnInfo,
									Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex.Message
								}
							});
						}
						break;
					}
				}
				catch (Exception ex6)
				{
					this.OnWran?.Invoke(this, new ChargeArgs<ChargeTransmitDataModel>
					{
						MappingId = string.Empty,
						Args = new ChargeTransmitDataModel
						{
							DataType = ChargeTransmitDataType.WarnInfo,
							Msg = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "]: " + ex6.Message
						}
					});
				}
			}
		}

		public bool DisConnect()
		{
			lock (_locker)
			{
				try
				{
					DataReceive_BgWork.CancelAsync();
					token?.Cancel();
					client.Close();
					client.Dispose();
					return true;
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SXChargeTcpClient_DisConnect_Exception_SystemException, ex.ToString());
				}
				DataTools.SaveDebugModeToDisk(ErrCode.SXChargeTcpClient_DisConnect_Condition_ConnectHasError, "SX_Charge disconnect err");
				return false;
			}
		}

		public Result SendMessage(SxChargeDataExchange sxChargeData)
		{
			if ((token?.IsCancellationRequested).GetValueOrDefault(true) && !ReConnect())
			{
				return Result.SetErr(ErrCode.SXChargeTcpClient_Connect_Condition_ConnectHasError, "SX_Charge connect err");
			}
			lock (_locker)
			{
				try
				{
					if (client.Client.Send(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(sxChargeData) + "end")) > 0)
					{
						return Result.SetSuccess();
					}
					string empty = string.Empty;
					return Result.SetErr(ErrCode.SXChargeTcpClient_SendMessage_Condition_CommandSendError, "Charge command [" + sxChargeData.Cmd switch
					{
						"0300" => "EquipmentInfo", 
						"0402" => "StepInfo", 
						"0301" => "StartProcess", 
						"0302" => "StopProcess", 
						"0303" => "PauseProcess", 
						"0304" => "ContinueProcess", 
						"0305" => "JumpStep", 
						"0306" => "Reset", 
						_ => "Not found", 
					} + "] send error");
				}
				catch (Exception ex)
				{
					if (ex is SocketException { ErrorCode: 10054 })
					{
						return TryAgain(sxChargeData);
					}
					return Result.SetErr(ErrCode.SXChargeTcpClient_SendMessage_Exception_SystemException, ex.Message);
				}
			}
		}

		private Result TryAgain(SxChargeDataExchange sxChargeData)
		{
			if (DisConnect())
			{
				return SendMessage(sxChargeData);
			}
			return Result.SetErr(ErrCode.None, "Reset connection exception");
		}
	}
	public class EISComm : IDevice
	{
		private bool isOpen = false;

		public string DevID { get; set; }

		public string DevName { get; set; }

		public int BindIndex { get; set; }

		public string DevDescription { get; set; }

		public CommnuicationType CommnuicationType { get; set; }

		public bool IsOpen => isOpen;

		public bool LostConnect { get; set; }

		public string RealDeviceId { get; set; }

		public string IP { get; set; }

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		public bool CommnuicationClose()
		{
			isOpen = false;
			return !IsOpen;
		}

		public Result CommnuicationCreate(Device cfg)
		{
			try
			{
				DevID = cfg.BlockId;
				IP = cfg.IP;
				BindIndex = (int)cfg.ChIndex.GetValueOrDefault(0u);
				if (!CommnuicationOpen())
				{
					return Result.SetErr(ErrCode.None, "Device[" + DevName + "] is connect failed");
				}
				return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		public bool CommnuicationOpen()
		{
			try
			{
				ApiResult<EisResponseBasic<List<EisDeviceInfoRespond>>> apiResult = EIS01A_30Methods.Instance.EisDevices();
				if (apiResult.StatusCode != HttpStatusCode.OK || apiResult.Data == null || apiResult.Data.Data == null || !apiResult.Data.Data.Any())
				{
				}
				RealDeviceId = apiResult.Data.Data.FirstOrDefault((EisDeviceInfoRespond x) => x.Ip == IP)?.Id;
				isOpen = apiResult.Data.Data.Any((EisDeviceInfoRespond x) => x.Ip == IP && x.Channels.Any((BaseEisDeviceChannel y) => y.Channel == BindIndex));
				return IsOpen;
			}
			catch (Exception)
			{
				return IsOpen;
			}
		}

		public void DevLostConnect()
		{
		}

		public Result Send(Command command, CancellationTokenSource token = null)
		{
			return Result.SetSuccess("Debugging function not open");
		}
	}
	public class HttpComm : IDevice, INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BindIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevDescription>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommnuicationType <CommnuicationType>k__BackingField;

		private bool isOpen;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <LostConnect>k__BackingField;

		public string DevID
		{
			[CompilerGenerated]
			get
			{
				return <DevID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DevID>k__BackingField, value, StringComparison.Ordinal))
				{
					<DevID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DevID);
				}
			}
		}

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

		public int BindIndex
		{
			[CompilerGenerated]
			get
			{
				return <BindIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BindIndex>k__BackingField != value)
				{
					<BindIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BindIndex);
				}
			}
		}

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
		} = CommnuicationType.HTTP;


		public bool IsOpen => isOpen;

		public bool LostConnect
		{
			[CompilerGenerated]
			get
			{
				return <LostConnect>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<LostConnect>k__BackingField != value)
				{
					<LostConnect>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LostConnect);
				}
			}
		}

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public bool CommnuicationClose()
		{
			return true;
		}

		public Result CommnuicationCreate(Device cfg)
		{
			DevID = cfg.BlockId;
			DevName = cfg.DevName;
			return Result.SetSuccess(this);
		}

		public bool CommnuicationOpen()
		{
			return true;
		}

		public void DevLostConnect()
		{
		}

		public Result Send(Command command, CancellationTokenSource token = null)
		{
			string text = command.SendFormat.ToLower();
			string text2 = text;
			if (!(text2 == "httpget"))
			{
				if (!(text2 == "httppost"))
				{
				}
				return Result.SetErr(ErrCode.None, "Type " + command.SendFormat + " not found");
			}
			return Result.SetSuccess(Encoding.UTF8.GetBytes(GetRequest(command.Content)));
		}

		public string GetRequest(string url, string userName = "", string password = "")
		{
			try
			{
				HttpClientHandler handler = new HttpClientHandler
				{
					Credentials = new NetworkCredential(userName, password)
				};
				HttpClient httpClient = new HttpClient(handler);
				httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				HttpResponseMessage result = httpClient.GetAsync(url).Result;
				if (!result.IsSuccessStatusCode)
				{
					return result.StatusCode.ToString();
				}
				return result.Content.ReadAsStringAsync().Result;
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
		}

		public string PostRequest(string url, object model, string userName = "", string password = "")
		{
			try
			{
				HttpClientHandler handler = new HttpClientHandler
				{
					Credentials = new NetworkCredential(userName, password)
				};
				HttpClient httpClient = new HttpClient(handler);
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
				else
				{
					httpContent = new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model))));
					httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				}
				httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				HttpResponseMessage result = httpClient.PostAsync(url, httpContent).Result;
				if (!result.IsSuccessStatusCode)
				{
					return result.StatusCode.ToString();
				}
				return result.Content.ReadAsStringAsync().Result;
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public interface IChargeDevice : IDevice
	{
		string MasterIp { get; set; }

		string Address { get; set; }

		string Channel { get; set; }

		string MappingId { get; set; }

		Result GetDeviceInfo();

		Result GetStepInfo();

		Result StartProcess(SxChargeScheme chargeScheme);

		Result StopProcess();

		Result PauseProcess();

		Result ContinueProcess();

		Result JumpStep(int stepIndex);

		Result ResetDevice();
	}
	public interface IDevice
	{
		public delegate void DataReceivedEventHandler(object sender, byte[] data);

		public delegate void LostConnectEventHandler(IDevice dev);

		[Entity.Models.Description("设备ID")]
		string DevID { get; set; }

		[Entity.Models.Description("通讯设备名称")]
		string DevName { get; set; }

		[Entity.Models.Description("绑定测试通道")]
		int BindIndex { get; set; }

		[Entity.Models.Description("设备描述")]
		string DevDescription { get; set; }

		CommnuicationType CommnuicationType { get; set; }

		bool IsOpen { get; }

		bool LostConnect { get; set; }

		event DataReceivedEventHandler DataReceived;

		event LostConnectEventHandler OnLostConnect;

		Result CommnuicationCreate(Device cfg);

		bool CommnuicationOpen();

		bool CommnuicationClose();

		Result Send(Command command, CancellationTokenSource token = null);

		void DevLostConnect();
	}
	public class IPS_BTC1BComm : IDevice
	{
		private SerialPort sp;

		private object _locker = new object();

		private BackgroundWorker Background = new BackgroundWorker
		{
			WorkerSupportsCancellation = true
		};

		private SemaphoreSlim ResultSlim = new SemaphoreSlim(1);

		private bool Positive = false;

		private bool WaitResult = false;

		private Dictionary<string, string> DataCache = new Dictionary<string, string>();

		public string DevID { get; set; }

		public string DevName { get; set; }

		public int BindIndex { get; set; }

		public string DevDescription { get; set; }

		public bool IsOpen => (sp?.IsOpen).GetValueOrDefault(false);

		public CommnuicationType CommnuicationType { get; set; }

		public bool LostConnect { get; set; }

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		public event EventHandler<string> ProcessDataReceive;

		public bool CommnuicationClose()
		{
			lock (_locker)
			{
				sp?.Close();
				return !IsOpen;
			}
		}

		public Result CommnuicationCreate(Device dev)
		{
			lock (_locker)
			{
				try
				{
					DevID = dev.BlockId;
					DevName = dev.DevName;
					DevDescription = dev.DevDescription;
					CommnuicationType = dev.CommnuicationType;
					sp = new SerialPort(dev.PortName);
					sp.BaudRate = dev.BaudRate.GetValueOrDefault();
					sp.DataBits = dev.DataBits.GetValueOrDefault();
					switch (dev.Parity)
					{
					case "E":
						sp.Parity = Parity.Even;
						break;
					case "M":
						sp.Parity = Parity.Mark;
						break;
					case "O":
						sp.Parity = Parity.Odd;
						break;
					case "S":
						sp.Parity = Parity.Space;
						break;
					default:
						sp.Parity = Parity.None;
						break;
					}
					switch (dev.StopBits)
					{
					case "0":
						sp.StopBits = StopBits.None;
						break;
					case "1":
						sp.StopBits = StopBits.One;
						break;
					case "2":
						sp.StopBits = StopBits.Two;
						break;
					case "1.5":
						sp.StopBits = StopBits.OnePointFive;
						break;
					}
					sp.Open();
					Background.DoWork += delegate
					{
						while (IsOpen)
						{
							try
							{
								DataConvert(sp.ReadLine().Replace("\u0002", string.Empty).Replace("\u0003", string.Empty)
									.Replace("\r", string.Empty)
									.Replace("\n", string.Empty));
							}
							catch
							{
							}
							Thread.Sleep(1);
						}
					};
					Background.RunWorkerAsync();
					return Result.SetSuccess(this, ErrCode.Success, "Device[ " + DevName + " ] is created successfully");
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.None, "Device[ " + DevName + " ] create failed\r\n" + ex.ToString());
					LostConnect = true;
					return Result.SetErr(ErrCode.None, "Device[ " + DevName + " ] create failed\r\n" + ex.Message);
				}
			}
		}

		public bool CommnuicationOpen()
		{
			lock (_locker)
			{
				try
				{
					sp.Open();
					return IsOpen;
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.None, "Device[ " + DevName + " ] open failed\r\n" + ex.ToString());
					return false;
				}
			}
		}

		public void DevLostConnect()
		{
			throw new NotImplementedException();
		}

		public Result Send(Command command, CancellationTokenSource token = null)
		{
			lock (_locker)
			{
				if (!IsOpen && !CommnuicationOpen())
				{
					return Result.SetErr(ErrCode.None, "Device[ " + DevName + " ] open failed");
				}
				try
				{
					if (command.Variables.Count > 0)
					{
						WaitResult = true;
					}
					Positive = false;
					DataCache.Clear();
					Result result = SendProtocol(command.Content);
					if (!result.IsSuccess)
					{
						return result;
					}
					return Waitting(command, token);
				}
				catch (Exception ex)
				{
					return Result.SetErr(ErrCode.None, ex.Message);
				}
			}
		}

		public Result SendProtocol(string cmd)
		{
			try
			{
				if (!IsOpen && !CommnuicationOpen())
				{
					return Result.SetErr(ErrCode.None, "Device[ " + DevName + " ] open failed");
				}
				List<byte> list = new List<byte>();
				list.AddRange(Encoding.ASCII.GetBytes(cmd));
				list.Insert(0, 2);
				list.Add(13);
				list.Add(10);
				list.Add(3);
				sp.Write(list.ToArray(), 0, list.Count);
				return Result.SetSuccess();
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
		}

		private Result Waitting(Command command, CancellationTokenSource token = null)
		{
			try
			{
				if (!WaitResult)
				{
					return Result.SetSuccess();
				}
				if (command.Content == "@RM99")
				{
					return Result.SetSuccess(Encoding.UTF8.GetBytes("OK"));
				}
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (!Positive && stopwatch.ElapsedMilliseconds <= command.Timeout && !(token?.IsCancellationRequested).GetValueOrDefault(false))
				{
					Thread.Sleep(1);
				}
				if (!Positive)
				{
					return Result.SetErr(ErrCode.None, "No positive response");
				}
				bool flag = true;
				while (stopwatch.ElapsedMilliseconds < command.Timeout && !(token?.IsCancellationRequested).GetValueOrDefault(false))
				{
					if ((from x in command.Variables
						select x.Key into x
						orderby x
						select x).SequenceEqual(DataCache.Keys.OrderBy((string x) => x)))
					{
						flag = false;
						break;
					}
					Thread.Sleep(10);
				}
				if (flag)
				{
					return Result.SetErr(ErrCode.None, "Timeout");
				}
				string text = string.Empty;
				foreach (Variable variable in command.Variables)
				{
					text = text + DataCache[variable.Key] + ",";
				}
				return Result.SetSuccess(Encoding.UTF8.GetBytes(text.TrimEnd(',')));
			}
			catch (Exception ex)
			{
				return Result.SetErr(ErrCode.None, ex.Message);
			}
			finally
			{
				WaitResult = false;
			}
		}

		private void DataConvert(string msg)
		{
			this.ProcessDataReceive?.Invoke(this, msg);
			if (msg == "@$ M!")
			{
				if (!DataCache.TryAdd("Result", "OK"))
				{
					DataCache["Result"] = "OK";
				}
				Positive = true;
			}
			if (!WaitResult || (!msg.StartsWith("@$ D0") && !msg.StartsWith("@0")))
			{
				return;
			}
			string[] array = msg.Split(',');
			if (array.Length < 2)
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
				if (!DataCache.TryAdd("DeviceType", array[1]))
				{
					DataCache["DeviceType"] = array[1];
				}
				Dictionary<string, string> dataCache = DataCache;
				string[] array2 = array[2].Split(':');
				if (!dataCache.TryAdd("Voltage", (array2 != null) ? array2[1].Trim() : null))
				{
					Dictionary<string, string> dataCache2 = DataCache;
					string[] array3 = array[2].Split(':');
					dataCache2["Voltage"] = ((array3 != null) ? array3[1].Trim() : null);
				}
				Dictionary<string, string> dataCache3 = DataCache;
				string[] array4 = array[3].Split(':');
				if (!dataCache3.TryAdd("OverloadVoltage", (array4 != null) ? array4[1].Trim() : null))
				{
					Dictionary<string, string> dataCache4 = DataCache;
					string[] array5 = array[3].Split(':');
					dataCache4["OverloadVoltage"] = ((array5 != null) ? array5[1].Trim() : null);
				}
				Dictionary<string, string> dataCache5 = DataCache;
				string[] array6 = array[4].Split(':');
				if (!dataCache5.TryAdd("Auxiliary", (array6 != null) ? array6[1].Trim() : null))
				{
					Dictionary<string, string> dataCache6 = DataCache;
					string[] array7 = array[4].Split(':');
					dataCache6["Auxiliary"] = ((array7 != null) ? array7[1].Trim() : null);
				}
				if (!DataCache.TryAdd("OverloadAuxiliary", dictionary[array[5].Split(':')[1].Trim()]))
				{
					DataCache["OverloadAuxiliary"] = dictionary[array[5].Split(':')[1].Trim()];
				}
				Dictionary<string, string> dataCache7 = DataCache;
				string[] array8 = array[6].Split(':');
				if (!dataCache7.TryAdd("VoltageComparatorEnable", (((array8 != null) ? array8[1].Trim() : null) == "1") ? "Enable" : "Disenable"))
				{
					Dictionary<string, string> dataCache8 = DataCache;
					string[] array9 = array[6].Split(':');
					dataCache8["VoltageComparatorEnable"] = ((array9 != null) ? array9[1].Trim() : null);
				}
				Dictionary<string, string> dataCache9 = DataCache;
				string[] array10 = array[7].Split(':');
				if (!dataCache9.TryAdd("VoltageComparatorMonitor", (((array10 != null) ? array10[1].Trim() : null) == "1") ? "Has triggered" : "Has not triggered"))
				{
					Dictionary<string, string> dataCache10 = DataCache;
					string[] array11 = array[7].Split(':');
					dataCache10["VoltageComparatorMonitor"] = ((array11 != null) ? array11[1].Trim() : null);
				}
				Dictionary<string, string> dataCache11 = DataCache;
				string[] array12 = array[8].Split(':');
				if (!dataCache11.TryAdd("OverDriven", dictionary2[(array12 != null) ? array12[1].Trim() : null]))
				{
					Dictionary<string, string> dataCache12 = DataCache;
					string[] array13 = array[8].Split(':');
					dataCache12["OverDriven"] = dictionary2[(array13 != null) ? array13[1].Trim() : null];
				}
			}
			if (array[0].StartsWith("@0"))
			{
				Dictionary<string, string> dataCache13 = DataCache;
				string[] array14 = array[0].Split(":");
				if (!dataCache13.TryAdd("Re", (array14 != null) ? array14[1].Trim() : null))
				{
					Dictionary<string, string> dataCache14 = DataCache;
					string[] array15 = array[0].Split(":");
					dataCache14["Re"] = ((array15 != null) ? array15[1].Trim() : null);
				}
				Dictionary<string, string> dataCache15 = DataCache;
				string[] array16 = array[1].Split(":");
				if (!dataCache15.TryAdd("Im", (array16 != null) ? array16[1].Trim() : null))
				{
					Dictionary<string, string> dataCache16 = DataCache;
					string[] array17 = array[1].Split(":");
					dataCache16["Im"] = ((array17 != null) ? array17[1].Trim() : null);
				}
				Dictionary<string, string> dataCache17 = DataCache;
				string[] array18 = array[2].Split(":");
				if (!dataCache17.TryAdd("Be", (array18 != null) ? array18[1].Trim() : null))
				{
					Dictionary<string, string> dataCache18 = DataCache;
					string[] array19 = array[2].Split(":");
					dataCache18["Be"] = ((array19 != null) ? array19[1].Trim() : null);
				}
				Dictionary<string, string> dataCache19 = DataCache;
				string[] array20 = array[3].Split(":");
				if (!dataCache19.TryAdd("Ph", (array20 != null) ? array20[1].Trim() : null))
				{
					Dictionary<string, string> dataCache20 = DataCache;
					string[] array21 = array[3].Split(":");
					dataCache20["Ph"] = ((array21 != null) ? array21[1].Trim() : null);
				}
			}
		}
	}
	public class IsoSPIComm : IDevice
	{
		public string DevID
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

		public string DevName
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

		public int BindIndex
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

		public string DevDescription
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

		public CommnuicationType CommnuicationType { get; set; }

		public bool IsOpen
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public bool LostConnect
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

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		public bool CommnuicationClose()
		{
			throw new NotImplementedException();
		}

		public Result CommnuicationCreate(Device dev)
		{
			throw new NotImplementedException();
		}

		public bool CommnuicationOpen()
		{
			throw new NotImplementedException();
		}

		public void DevLostConnect()
		{
			throw new NotImplementedException();
		}

		public Result Send(Command command, CancellationTokenSource token = null)
		{
			throw new NotImplementedException();
		}
	}
	public class Modbus : IDevice
	{
		private bool isOpen = false;

		public string DevID { get; set; }

		public string DevName { get; set; }

		public int BindIndex { get; set; }

		public string DevDescription { get; set; }

		public CommnuicationType CommnuicationType { get; set; }

		public bool IsOpen => isOpen;

		public bool LostConnect { get; set; }

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		public virtual bool CommnuicationClose()
		{
			throw new NotImplementedException();
		}

		public virtual Result CommnuicationCreate(Device cfg)
		{
			throw new NotImplementedException();
		}

		public virtual bool CommnuicationOpen()
		{
			throw new NotImplementedException();
		}

		public virtual void DevLostConnect()
		{
			throw new NotImplementedException();
		}

		public virtual Result Send(Command command, CancellationTokenSource token = null)
		{
			throw new NotImplementedException();
		}
	}
	public class ModbusTcpComm : IDevice
	{
		private TcpClient client;

		private string ip;

		private int port = 502;

		private bool isOpen = false;

		private object _locker = new object();

		public string DevID { get; set; }

		public string DevName { get; set; }

		public int BindIndex { get; set; }

		public string DevDescription { get; set; }

		public CommnuicationType CommnuicationType { get; set; }

		public bool IsOpen => isOpen;

		public bool LostConnect { get; set; }

		private int TransactionId { get; set; }

		private int ProtocolId { get; set; }

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		event IDevice.LostConnectEventHandler IDevice.OnLostConnect
		{
			add
			{
				OnLostConnect += value;
			}
			remove
			{
				OnLostConnect -= value;
			}
		}

		public virtual bool CommnuicationClose()
		{
			lock (_locker)
			{
				try
				{
					if (IsOpen)
					{
						client.Close();
					}
					isOpen = client.Connected;
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.TcpClientComm_CommnuicationClose_Commnuication_CloseDeviceException, "Device[" + DevName + "] close failed\r\n" + ex.ToString());
				}
				return !IsOpen;
			}
		}

		public virtual Result CommnuicationCreate(Device dev)
		{
			lock (_locker)
			{
				try
				{
					DevID = dev.BlockId;
					DevName = dev.DevName;
					DevDescription = dev.DevDescription;
					CommnuicationType = dev.CommnuicationType;
					client = new TcpClient();
					client.SendTimeout = 1000;
					client.ReceiveTimeout = 100;
					ip = dev.IP;
					port = dev.Port.GetValueOrDefault();
					IAsyncResult asyncResult = client.BeginConnect(dev.IP, dev.Port.GetValueOrDefault(), null, null);
					asyncResult.AsyncWaitHandle.WaitOne(2000, exitContext: true);
					if (!asyncResult.IsCompleted)
					{
						return Result.SetErr(ErrCode.TcpClientComm_CommnuicationCreate_Commnuication_CreateDeviceException, "Device[" + DevName + "] is connect failed");
					}
					isOpen = client.Connected;
					return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.TcpClientComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + DevName + "] create failed\r\n" + ex.ToString());
					return Result.SetErr(ErrCode.TcpClientComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + DevName + "] create failed\r\n" + ex.Message);
				}
			}
		}

		public virtual bool CommnuicationOpen()
		{
			lock (_locker)
			{
				if (!isOpen)
				{
					client = new TcpClient();
					client.SendTimeout = 1000;
					client.ReceiveTimeout = 10;
					IAsyncResult asyncResult = client.BeginConnect(ip, port, null, null);
					asyncResult.AsyncWaitHandle.WaitOne(2000, exitContext: true);
					if (!asyncResult.IsCompleted)
					{
						return false;
					}
					isOpen = client.Connected;
				}
				return isOpen;
			}
		}

		public virtual void DevLostConnect()
		{
			this.OnLostConnect?.Invoke(this);
		}

		public virtual Result Send(Command command, CancellationTokenSource token = null)
		{
			lock (_locker)
			{
				try
				{
					(string, byte[]) tuple = BuilderRequest(command);
					if (!string.IsNullOrWhiteSpace(tuple.Item1))
					{
						return Result.SetErr(ErrCode.None, tuple.Item1);
					}
					if (!client.Client.Connected)
					{
						isOpen = false;
						if (!CommnuicationOpen())
						{
							return Result.SetErr(ErrCode.TcpClientComm_CommnuicationCreate_Commnuication_CreateDeviceException, $"Command[ {command.CommandName} ], device[ {DevName} ] is connect failed");
						}
					}
					if (client.Available > 0)
					{
						client.Client.Receive(new byte[1024], SocketFlags.None);
					}
					if (client.Client.Send(tuple.Item2) > 0)
					{
						if (command.Variables.Any())
						{
							Result result = Received(command, command.Timeout);
							if (!result.IsSuccess)
							{
								return Result.SetErr(result.ErrCode, $"Command[ {command.CommandName} ], Device[ {DevName} ] receive data failed, command detail[ {command.Content} ]\r\n{result.Msg}");
							}
							return result;
						}
						return Result.SetSuccess();
					}
					return Result.SetErr(ErrCode.TcpClientComm_Send_Commnuication_SendMessageFailed, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed");
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.TcpClientComm_Send_Exception_SendMessageException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex.ToString()}");
					LostConnect = true;
					return Result.SetErr(ErrCode.TcpClientComm_CommnuicationCreate_Exception_CreateDeviceException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex.Message}");
				}
				finally
				{
					TransactionId++;
					if (TransactionId > 65535)
					{
						TransactionId = 0;
					}
				}
			}
		}

		private (string, byte[]) BuilderRequest(Command cmd)
		{
			try
			{
				byte b = Convert.ToByte(cmd.SendFormat.Split('-')[0], 16);
				List<byte> list = new List<byte>();
				list.Add((byte)(TransactionId >> 8));
				list.Add((byte)((uint)TransactionId & 0xFFu));
				list.Add((byte)(ProtocolId >> 8));
				list.Add((byte)((uint)ProtocolId & 0xFFu));
				int num = ((b <= 6) ? 6 : (6 + cmd.Content.Split(' ').Length));
				list.Add((byte)(num >> 8));
				list.Add((byte)((uint)num & 0xFFu));
				list.Add((byte)cmd.Db_Number);
				list.Add(b);
				list.AddRange(BitConverter.GetBytes(Convert.ToUInt16(cmd.Db_Address, 16)).Reverse());
				if (b <= 4)
				{
					list.Add((byte)(cmd.Db_Length >> 8).Value);
					list.Add((byte)(cmd.Db_Length & 0xFF).Value);
				}
				if (!string.IsNullOrWhiteSpace(cmd.Content))
				{
					string[] array = cmd.Content.Split(' ');
					for (int i = 0; i < array.Length; i++)
					{
						list.Add(Convert.ToByte(array[i], 16));
					}
				}
				return (string.Empty, list.ToArray());
			}
			catch (Exception ex)
			{
				return (ex.Message, null);
			}
		}

		public virtual Result Received(Command cmd, int timeout = 1000)
		{
			List<byte> list = new List<byte>();
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Restart();
			while (stopwatch.ElapsedMilliseconds <= timeout)
			{
				if (client.Available <= 0)
				{
					if (list.Count > 0)
					{
						break;
					}
					continue;
				}
				try
				{
					while (true)
					{
						byte[] array = new byte[1024];
						int num = client.Client.Receive(array, SocketFlags.None);
						if (num <= 0)
						{
							break;
						}
						byte[] array2 = new byte[num];
						Array.Copy(array, 0, array2, 0, num);
						list.AddRange(array2);
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.TcpClientComm_Received_Exception_ReceiveException, ex.ToString());
				}
			}
			try
			{
				if (list.Count > 0)
				{
					if (TransactionId != BitConverter.ToUInt16(list.Take(2).Reverse().ToArray()))
					{
						return Result.SetErr(ErrCode.None, "Transaction id err");
					}
					if (cmd.Db_Number != list.Skip(6).Take(1).First())
					{
						return Result.SetErr(ErrCode.None, "Uint id err");
					}
					int? num2 = list.Skip(7).Take(1).FirstOrDefault();
					if (!num2.HasValue)
					{
						return Result.SetErr(ErrCode.None, "PDU err");
					}
					if (((uint)num2.Value & 0x80u) != 0)
					{
						return Result.SetSuccess(Encoding.UTF8.GetBytes("Exception, code: 0x" + list.Skip(8).Take(1).FirstOrDefault()
							.ToString("X2")));
					}
					if (num2.Value <= 4)
					{
						int? num3 = list.Skip(8).Take(1).FirstOrDefault();
						if (!num3.HasValue)
						{
							return Result.SetErr(ErrCode.None, "byte length err");
						}
						return Result.SetSuccess(list.Skip(9).Take(num3.Value).ToArray());
					}
					if (Convert.ToUInt16(cmd.Db_Address, 16) != BitConverter.ToUInt16(list.Skip(8).Take(2).Reverse()
						.ToArray()))
					{
						return Result.SetErr(ErrCode.None, "Address err");
					}
					if (num2.Value <= 6)
					{
						if (Convert.ToUInt16(cmd.Content.Replace(" ", string.Empty), 16) != BitConverter.ToUInt16(list.Skip(10).Take(2).Reverse()
							.ToArray()))
						{
							return Result.SetErr(ErrCode.None, "Address err");
						}
						return Result.SetSuccess(list.Skip(10).Take(2).ToArray());
					}
					if (Convert.ToUInt16(string.Join(string.Empty, cmd.Content.Split(' ').Take(2)), 16) != BitConverter.ToUInt16(list.Skip(10).Take(2).Reverse()
						.ToArray()))
					{
						return Result.SetErr(ErrCode.None, "Write number err");
					}
					return Result.SetSuccess(list.Skip(10).Take(2).ToArray());
				}
				return Result.SetErr(ErrCode.TcpClientComm_Received_Commnuication_ReceiveTimeout, "Timeout");
			}
			catch (Exception ex2)
			{
				return Result.SetErr(ErrCode.None, ex2.Message);
			}
		}

		public void OnDataReceived(byte[] data)
		{
			if (this.DataReceived != null)
			{
				this.DataReceived(this, data);
			}
		}

		private void OnLostConnectChanged()
		{
			DevLostConnect();
		}
	}
	public class OmromPLCComm : PLC
	{
		private OmronFinsNet finsNet;

		private byte sa1;

		private byte da2;

		private DataFormat dataFormat;

		public override bool CommnuicationClose()
		{
			try
			{
				lock (_locker)
				{
					if (!base.IsOpen)
					{
						return !base.IsOpen;
					}
					base.isOpen = !finsNet.ConnectClose().IsSuccess;
					return !base.IsOpen;
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_CommnuicationClose_Commnuication_CloseDeviceException, "Device[ " + base.DevName + " ] close failed\r\n" + ex.ToString());
				return false;
			}
		}

		public override Result CommnuicationCreate(Device dev)
		{
			lock (_locker)
			{
				try
				{
					base.CommnuicationCreate(dev);
					sa1 = (byte)dev.SA1.Value;
					da2 = (byte)dev.DA2.Value;
					dataFormat = Enum.Parse<DataFormat>(dev.DataFormat);
					finsNet = new OmronFinsNet
					{
						IpAddress = base.IP,
						Port = base.Port.GetValueOrDefault(9600),
						SA1 = (byte)dev.SA1.Value,
						DA2 = (byte)dev.DA2.Value,
						ByteTransform = new ReverseWordTransform
						{
							DataFormat = Enum.Parse<DataFormat>(dev.DataFormat)
						}
					};
					if (!finsNet.ConnectServer().IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_CommnuicationCreate_Commnuication_ConnectFailed, "Device[" + base.DevName + "] is connect failed");
					}
					base.isOpen = true;
					return Result.SetSuccess(this, ErrCode.Success, "Device[" + base.DevName + "] is created successfully");
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + base.DevName + "] create failed\r\n" + ex.ToString());
					base.LostConnect = true;
					return Result.SetErr(ErrCode.OmromPLCComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + base.DevName + "] create failed\r\n" + ex.Message);
				}
			}
		}

		public override bool CommnuicationOpen()
		{
			lock (_locker)
			{
				if (!base.isOpen)
				{
					try
					{
						finsNet = new OmronFinsNet
						{
							IpAddress = base.IP,
							Port = base.Port.GetValueOrDefault(9600),
							SA1 = sa1,
							DA2 = da2,
							ByteTransform = new ReverseWordTransform
							{
								DataFormat = dataFormat
							}
						};
						base.isOpen = finsNet.ConnectServer().IsSuccess;
					}
					catch (Exception ex)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_CommnuicationOpen_Commnuication_ConnectFailed, "Device[" + base.DevName + "] is connect failed\r\n" + ex.ToString());
					}
				}
				return base.IsOpen;
			}
		}

		public void Receive()
		{
			throw new NotImplementedException();
		}

		public override Result Send(Command command, CancellationTokenSource token = null)
		{
			if (!base.IsOpen && !CommnuicationOpen())
			{
				return Result.SetErr(ErrCode.OmromPLCComm_SendStandard_Commnuication_ConnectFailed, $"Command:{command.CommandName}, device[{base.DevName}] is connect failed", base.DevName);
			}
			return base.Send(command, token);
		}

		public override string Read(string address, string dateType = "")
		{
			throw new NotImplementedException();
		}

		public override Result Send<T>(string address, T val)
		{
			throw new NotImplementedException();
		}

		protected override Result Rbool(Command command)
		{
			try
			{
				lock (_locker)
				{
					OperateResult<bool> operateResult = finsNet.ReadBool(command.Db_Address);
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes(operateResult.Content ? "1" : "0"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.Message);
			}
		}

		protected override Result Wbool(Command command)
		{
			try
			{
				lock (_locker)
				{
					OperateResult operateResult = finsNet.Write(command.Db_Address, command.Content == "1");
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.Message);
			}
		}

		protected override Result Rbyte(Command command)
		{
			try
			{
				lock (_locker)
				{
					OperateResult<byte[]> operateResult = finsNet.Read(command.Db_Address, (ushort)command.Db_Length.GetValueOrDefault(1));
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes(operateResult.Content.ByteToHexString()));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.Message);
			}
		}

		protected override Result Wbyte(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Content.Split(',');
					byte[] array2 = new byte[array.Length];
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i] = Convert.ToByte(array[i]);
					}
					OperateResult operateResult = finsNet.Write(command.Db_Address, array2);
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.Message);
			}
		}

		protected override Result Rshort(Command command)
		{
			try
			{
				lock (_locker)
				{
					OperateResult<short[]> operateResult = finsNet.ReadInt16(command.Db_Address, (ushort)command.Db_Length.GetValueOrDefault(1));
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < operateResult.Content.Length; i += 2)
					{
						stringBuilder.Append($"{operateResult.Content[i]},");
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes(stringBuilder.ToString().TrimEnd(',')));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.Message);
			}
		}

		protected override Result Wshort(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Content.Split(',');
					List<byte> list = new List<byte>();
					for (int i = 0; i < array.Length; i++)
					{
						byte[] bytes = BitConverter.GetBytes(Convert.ToUInt16(array[i]));
						Array.Reverse(bytes);
						list.AddRange(bytes);
					}
					OperateResult operateResult = finsNet.Write(command.Db_Address, list.ToArray());
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.Message);
			}
		}

		protected override Result Rint(Command command)
		{
			try
			{
				lock (_locker)
				{
					OperateResult<int[]> operateResult = finsNet.ReadInt32(command.Db_Address, (ushort)command.Db_Length.GetValueOrDefault(1));
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < operateResult.Content.Length; i += 2)
					{
						stringBuilder.Append($"{operateResult.Content[i]},");
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes(stringBuilder.ToString().TrimEnd(',')));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.Message);
			}
		}

		protected override Result Wint(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Content.Split(',');
					List<byte> list = new List<byte>();
					for (int i = 0; i < array.Length; i++)
					{
						byte[] bytes = BitConverter.GetBytes(Convert.ToUInt32(array[i]));
						Array.Reverse(bytes);
						list.AddRange(bytes);
					}
					OperateResult operateResult = finsNet.Write(command.Db_Address, list.ToArray());
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.Message);
			}
		}

		protected override Result Rfloat(Command command)
		{
			try
			{
				lock (_locker)
				{
					OperateResult<float[]> operateResult = finsNet.ReadFloat(command.Db_Address, (ushort)command.Db_Length.GetValueOrDefault(1));
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < operateResult.Content.Length; i += 2)
					{
						stringBuilder.Append($"{operateResult.Content[i]},");
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes(stringBuilder.ToString().TrimEnd(',')));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.Message);
			}
		}

		protected override Result Wfloat(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Content.Split(',');
					List<byte> list = new List<byte>();
					for (int i = 0; i < array.Length; i++)
					{
						byte[] bytes = BitConverter.GetBytes(float.Parse(array[i]));
						Array.Reverse(bytes);
						list.AddRange(bytes);
					}
					OperateResult operateResult = finsNet.Write(command.Db_Address, list.ToArray());
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.Message);
			}
		}

		protected override Result Rchar(Command command)
		{
			try
			{
				lock (_locker)
				{
					OperateResult<byte[]> operateResult = finsNet.Read(command.Db_Address, (ushort)command.Db_Length.GetValueOrDefault(1));
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(operateResult.Content);
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.Message);
			}
		}

		protected override Result Wchar(Command command)
		{
			try
			{
				lock (_locker)
				{
					byte[] bytes = Encoding.ASCII.GetBytes(command.Content);
					OperateResult operateResult = finsNet.Write(command.Db_Address, bytes.ToArray());
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.Message);
			}
		}

		protected override Result Rstring(Command command)
		{
			try
			{
				lock (_locker)
				{
					OperateResult<string> operateResult = finsNet.ReadString(command.Db_Address, (ushort)command.Db_Length.GetValueOrDefault(1));
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes(operateResult.Content));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, ex.Message);
			}
		}

		protected override Result Wstring(Command command)
		{
			try
			{
				lock (_locker)
				{
					OperateResult operateResult = finsNet.WriteUnicodeString(command.Db_Address, command.Content);
					if (!operateResult.IsSuccess)
					{
						return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_ReadFailed, operateResult.Message);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.ToString());
				return Result.SetErr(ErrCode.OmromPLCComm_Send_Commnuication_SendFailed, ex.Message);
			}
		}
	}
	public class PCanComm : IDevice
	{
		private ushort m_PcanHandle;

		private bool isOpen = false;

		protected BackgroundWorker BackgroundWorkerReceive = new BackgroundWorker
		{
			WorkerSupportsCancellation = true
		};

		public string DevID { get; set; }

		public string DevName { get; set; }

		public int BindIndex { get; set; }

		public string DevDescription { get; set; }

		public bool IsCanFd { get; set; }

		public CommnuicationType CommnuicationType { get; set; }

		public bool IsOpen => isOpen;

		public bool LostConnect { get; set; }

		public UDS_PCAN UDSService { get; set; }

		public string CacheId => UDSService?.CacheId;

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		public bool CommnuicationClose()
		{
			return PCanMethod.Uninitialize(m_PcanHandle) == TPCANStatus.PCAN_ERROR_OK;
		}

		public Result CommnuicationCreate(Device cfg)
		{
			DevID = cfg.BlockId;
			DevName = cfg.DevName;
			DevDescription = cfg.DevDescription;
			CommnuicationType = cfg.CommnuicationType;
			m_PcanHandle = Convert.ToUInt16(cfg.Hardware.Substring(cfg.Hardware.IndexOf('(') + 1, 3).Replace("h", string.Empty).Trim(' '), 16);
			IsCanFd = true;
			TPCANStatus tPCANStatus = PCanMethod.InitializeFD(m_PcanHandle, $"f_clock_mhz={cfg.AdBaud.Clock}, nom_brp={cfg.AdBaud.BaudRatePrescaler}, nom_tseg1={cfg.AdBaud.Phase_Seg1}, nom_tseg2={cfg.AdBaud.Phase_Seg2}, nom_sjw={cfg.AdBaud.SynchronizationJumpWidth}, data_brp={cfg.DbBaud.BaudRatePrescaler}, data_tseg1={cfg.DbBaud.Phase_Seg1}, data_tseg2={cfg.DbBaud.Phase_Seg2}, data_sjw={cfg.DbBaud.SynchronizationJumpWidth}");
			switch (tPCANStatus)
			{
			default:
				return Result.SetErr(ErrCode.None, PCanMethod.GetFormatedError(tPCANStatus));
			case TPCANStatus.PCAN_ERROR_CAUTION:
				tPCANStatus = TPCANStatus.PCAN_ERROR_OK;
				break;
			case TPCANStatus.PCAN_ERROR_OK:
				ConfigureTraceFile();
				break;
			}
			if (tPCANStatus != 0)
			{
				return Result.SetErr(ErrCode.None, PCanMethod.GetFormatedError(tPCANStatus));
			}
			UDSService = new UDS_PCAN(DevName, IsCanFd, m_PcanHandle);
			if (!BackgroundWorkerReceive.IsBusy)
			{
				BackgroundWorkerReceive.DoWork += Receive;
				BackgroundWorkerReceive.RunWorkerCompleted += BackgroundWorkerReceive_Completed;
				BackgroundWorkerReceive.RunWorkerAsync();
			}
			isOpen = true;
			return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
		}

		public virtual void Receive(object sender, DoWorkEventArgs e)
		{
			try
			{
				while (!BackgroundWorkerReceive.CancellationPending)
				{
					if (TPCANStatus.PCAN_ERROR_QRCVEMPTY != PCanMethod.ReadFD(m_PcanHandle, out var MessageBuffer, out var TimestampBuffer))
					{
						UDSService.CacheFrameOrUDS(MessageBuffer, TimestampBuffer);
					}
					if (TPCANStatus.PCAN_ERROR_QRCVEMPTY != PCanMethod.Read(m_PcanHandle, out var MessageBuffer2, out var TimestampBuffer2))
					{
						UDSService.CacheFrameOrUDS(MessageBuffer2, TimestampBuffer2);
					}
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.None, ex.ToString());
			}
		}

		private void BackgroundWorkerReceive_Completed(object sender, RunWorkerCompletedEventArgs e)
		{
		}

		private Result ConfigureTraceFile()
		{
			string text = string.Empty;
			uint NumericBuffer = 5u;
			TPCANStatus tPCANStatus = PCanMethod.SetValue(m_PcanHandle, TPCANParameter.PCAN_TRACE_SIZE, ref NumericBuffer, 4u);
			if (tPCANStatus != 0)
			{
				text = text + PCanMethod.GetFormatedError(tPCANStatus) + "\r\n";
			}
			NumericBuffer = 128u;
			tPCANStatus = PCanMethod.SetValue(m_PcanHandle, TPCANParameter.PCAN_TRACE_CONFIGURE, ref NumericBuffer, 4u);
			if (tPCANStatus != 0)
			{
				text = text + PCanMethod.GetFormatedError(tPCANStatus) + "\r\n";
			}
			return (tPCANStatus == TPCANStatus.PCAN_ERROR_OK) ? Result.SetSuccess(null, ErrCode.Success, text) : Result.SetErr(ErrCode.None, text);
		}

		public bool CommnuicationOpen()
		{
			throw new NotImplementedException();
		}

		public void DevLostConnect()
		{
			this.OnLostConnect?.Invoke(this);
		}

		public Result Send(Command command, CancellationTokenSource token = null)
		{
			uint frameId = Convert.ToUInt32(command.RequestID, 16);
			if (!command.IsUDS)
			{
				return UDSService.Transmit(frameId, UDSService.SplitData(command.Content)) ? Result.SetSuccess() : Result.SetErr(ErrCode.None, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed");
			}
			Result result = new Result();
			switch (command.UDSServer)
			{
			case UDS.SERVER10:
				result = UDSService.DiagnosticSessionControl(command, token);
				break;
			case UDS.SERVER11:
				result = UDSService.ECUReset(command, token);
				break;
			case UDS.SERVER14:
				result = UDSService.ClearDiagnosticInfomation(command, token);
				break;
			case UDS.SERVER19:
				result = UDSService.ReadDTCInfomation(command, token);
				break;
			case UDS.SERVER22:
				result = UDSService.ReadMemoryByAddress(command, token);
				break;
			case UDS.SERVER27:
				result = UDSService.SecurityAccess(command, token);
				break;
			case UDS.SERVER2E:
				result = UDSService.WriteDataByIdentifier(command, token);
				break;
			case UDS.SERVER2F:
				result = UDSService.InputOutputControlByIdentifier(command, token);
				break;
			case UDS.SERVER31:
				result = UDSService.RoutioneControl(command, token);
				break;
			case UDS.SERVER34:
				result = UDSService.RequestDownload(command, token);
				break;
			case UDS.SERVER36:
				result = UDSService.TransferData(command, token);
				break;
			case UDS.PARSEFILES:
				result = UDSService.ParseFiles(command, token);
				break;
			default:
				return Result.SetErr(ErrCode.None, $"Command[ {command.CommandName} ], Device[ {DevName} ] service {command.UDSServer.ToString()} not found");
			}
			if (!result.IsSuccess)
			{
				return Result.SetErr(result.ErrCode, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{result.Msg}");
			}
			return result;
		}

		public byte[] Recentvalue(string key)
		{
			return UDSService.FrameCache.GetOrAdd(key, new byte[1]);
		}

		public List<byte[]> Recentvalues(List<string> keys)
		{
			return keys.Select((string x) => UDSService.FrameCache.GetOrAdd(x, new byte[1])).ToList();
		}
	}
	[Flags]
	public enum TPCANStatus : uint
	{
		PCAN_ERROR_OK = 0u,
		PCAN_ERROR_XMTFULL = 1u,
		PCAN_ERROR_OVERRUN = 2u,
		PCAN_ERROR_BUSLIGHT = 4u,
		PCAN_ERROR_BUSHEAVY = 8u,
		PCAN_ERROR_BUSWARNING = 8u,
		PCAN_ERROR_BUSPASSIVE = 0x40000u,
		PCAN_ERROR_BUSOFF = 0x10u,
		PCAN_ERROR_ANYBUSERR = 0x4001Cu,
		PCAN_ERROR_QRCVEMPTY = 0x20u,
		PCAN_ERROR_QOVERRUN = 0x40u,
		PCAN_ERROR_QXMTFULL = 0x80u,
		PCAN_ERROR_REGTEST = 0x100u,
		PCAN_ERROR_NODRIVER = 0x200u,
		PCAN_ERROR_HWINUSE = 0x400u,
		PCAN_ERROR_NETINUSE = 0x800u,
		PCAN_ERROR_ILLHW = 0x1400u,
		PCAN_ERROR_ILLNET = 0x1800u,
		PCAN_ERROR_ILLCLIENT = 0x1C00u,
		PCAN_ERROR_ILLHANDLE = 0x1C00u,
		PCAN_ERROR_RESOURCE = 0x2000u,
		PCAN_ERROR_ILLPARAMTYPE = 0x4000u,
		PCAN_ERROR_ILLPARAMVAL = 0x8000u,
		PCAN_ERROR_UNKNOWN = 0x10000u,
		PCAN_ERROR_ILLDATA = 0x20000u,
		PCAN_ERROR_ILLMODE = 0x80000u,
		PCAN_ERROR_CAUTION = 0x2000000u,
		PCAN_ERROR_INITIALIZE = 0x4000000u,
		PCAN_ERROR_ILLOPERATION = 0x8000000u
	}
	public enum TPCANDevice : byte
	{
		PCAN_NONE,
		PCAN_PEAKCAN,
		PCAN_ISA,
		PCAN_DNG,
		PCAN_PCI,
		PCAN_USB,
		PCAN_PCC,
		PCAN_VIRTUAL,
		PCAN_LAN
	}
	public enum TPCANParameter : byte
	{
		PCAN_DEVICE_ID = 1,
		[Obsolete]
		PCAN_DEVICE_NUMBER = 1,
		PCAN_5VOLTS_POWER = 2,
		PCAN_RECEIVE_EVENT = 3,
		PCAN_MESSAGE_FILTER = 4,
		PCAN_API_VERSION = 5,
		PCAN_CHANNEL_VERSION = 6,
		PCAN_BUSOFF_AUTORESET = 7,
		PCAN_LISTEN_ONLY = 8,
		PCAN_LOG_LOCATION = 9,
		PCAN_LOG_STATUS = 10,
		PCAN_LOG_CONFIGURE = 11,
		PCAN_LOG_TEXT = 12,
		PCAN_CHANNEL_CONDITION = 13,
		PCAN_HARDWARE_NAME = 14,
		PCAN_RECEIVE_STATUS = 15,
		PCAN_CONTROLLER_NUMBER = 16,
		PCAN_TRACE_LOCATION = 17,
		PCAN_TRACE_STATUS = 18,
		PCAN_TRACE_SIZE = 19,
		PCAN_TRACE_CONFIGURE = 20,
		PCAN_CHANNEL_IDENTIFYING = 21,
		PCAN_CHANNEL_FEATURES = 22,
		PCAN_BITRATE_ADAPTING = 23,
		PCAN_BITRATE_INFO = 24,
		PCAN_BITRATE_INFO_FD = 25,
		PCAN_BUSSPEED_NOMINAL = 26,
		PCAN_BUSSPEED_DATA = 27,
		PCAN_IP_ADDRESS = 28,
		PCAN_LAN_SERVICE_STATUS = 29,
		PCAN_ALLOW_STATUS_FRAMES = 30,
		PCAN_ALLOW_RTR_FRAMES = 31,
		PCAN_ALLOW_ERROR_FRAMES = 32,
		PCAN_INTERFRAME_DELAY = 33,
		PCAN_ACCEPTANCE_FILTER_11BIT = 34,
		PCAN_ACCEPTANCE_FILTER_29BIT = 35,
		PCAN_IO_DIGITAL_CONFIGURATION = 36,
		PCAN_IO_DIGITAL_VALUE = 37,
		PCAN_IO_DIGITAL_SET = 38,
		PCAN_IO_DIGITAL_CLEAR = 39,
		PCAN_IO_ANALOG_VALUE = 40,
		PCAN_FIRMWARE_VERSION = 41,
		PCAN_ATTACHED_CHANNELS_COUNT = 42,
		PCAN_ATTACHED_CHANNELS = 43,
		PCAN_ALLOW_ECHO_FRAMES = 44,
		PCAN_DEVICE_PART_NUMBER = 45,
		PCAN_HARD_RESET_STATUS = 46,
		PCAN_LAN_CHANNEL_DIRECTION = 47,
		PCAN_DEVICE_GUID = 48
	}
	[Flags]
	public enum TPCANMessageType : byte
	{
		PCAN_MESSAGE_STANDARD = 0,
		PCAN_MESSAGE_RTR = 1,
		PCAN_MESSAGE_EXTENDED = 2,
		PCAN_MESSAGE_FD = 4,
		PCAN_MESSAGE_BRS = 8,
		PCAN_MESSAGE_ESI = 0x10,
		PCAN_MESSAGE_ECHO = 0x20,
		PCAN_MESSAGE_ERRFRAME = 0x40,
		PCAN_MESSAGE_STATUS = 0x80
	}
	public enum TPCANMode : byte
	{
		PCAN_MODE_STANDARD = 0,
		PCAN_MODE_EXTENDED = 2
	}
	public enum TPCANBaudrate : ushort
	{
		PCAN_BAUD_1M = 20,
		PCAN_BAUD_800K = 22,
		PCAN_BAUD_500K = 28,
		PCAN_BAUD_250K = 284,
		PCAN_BAUD_125K = 796,
		PCAN_BAUD_100K = 17199,
		PCAN_BAUD_95K = 49998,
		PCAN_BAUD_83K = 34091,
		PCAN_BAUD_50K = 18223,
		PCAN_BAUD_47K = 5140,
		PCAN_BAUD_33K = 35631,
		PCAN_BAUD_20K = 21295,
		PCAN_BAUD_10K = 26415,
		PCAN_BAUD_5K = 32639
	}
	public enum TPCANType : byte
	{
		PCAN_TYPE_ISA = 1,
		PCAN_TYPE_ISA_SJA = 9,
		PCAN_TYPE_ISA_PHYTEC = 4,
		PCAN_TYPE_DNG = 2,
		PCAN_TYPE_DNG_EPP = 3,
		PCAN_TYPE_DNG_SJA = 5,
		PCAN_TYPE_DNG_SJA_EPP = 6
	}
	public struct TPCANMsg
	{
		public uint ID;

		[MarshalAs(UnmanagedType.U1)]
		public TPCANMessageType MSGTYPE;

		public byte LEN;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] DATA;
	}
	public struct TPCANTimestamp
	{
		public uint millis;

		public ushort millis_overflow;

		public ushort micros;
	}
	public struct TPCANMsgFD
	{
		public uint ID;

		[MarshalAs(UnmanagedType.U1)]
		public TPCANMessageType MSGTYPE;

		public byte DLC;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] DATA;
	}
	public struct TPCANChannelInformation
	{
		[MarshalAs(UnmanagedType.U2)]
		public ushort channel_handle;

		[MarshalAs(UnmanagedType.U1)]
		public TPCANDevice device_type;

		public byte controller_number;

		public uint device_features;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
		public string device_name;

		public uint device_id;

		public uint channel_condition;
	}
	public class PCanMethod
	{
		public static ushort[] NonPnPHandles = new ushort[9] { 33, 34, 35, 36, 37, 38, 39, 40, 49 };

		public const ushort PCAN_NONEBUS = 0;

		public const ushort PCAN_ISABUS1 = 33;

		public const ushort PCAN_ISABUS2 = 34;

		public const ushort PCAN_ISABUS3 = 35;

		public const ushort PCAN_ISABUS4 = 36;

		public const ushort PCAN_ISABUS5 = 37;

		public const ushort PCAN_ISABUS6 = 38;

		public const ushort PCAN_ISABUS7 = 39;

		public const ushort PCAN_ISABUS8 = 40;

		public const ushort PCAN_DNGBUS1 = 49;

		public const ushort PCAN_PCIBUS1 = 65;

		public const ushort PCAN_PCIBUS2 = 66;

		public const ushort PCAN_PCIBUS3 = 67;

		public const ushort PCAN_PCIBUS4 = 68;

		public const ushort PCAN_PCIBUS5 = 69;

		public const ushort PCAN_PCIBUS6 = 70;

		public const ushort PCAN_PCIBUS7 = 71;

		public const ushort PCAN_PCIBUS8 = 72;

		public const ushort PCAN_PCIBUS9 = 1033;

		public const ushort PCAN_PCIBUS10 = 1034;

		public const ushort PCAN_PCIBUS11 = 1035;

		public const ushort PCAN_PCIBUS12 = 1036;

		public const ushort PCAN_PCIBUS13 = 1037;

		public const ushort PCAN_PCIBUS14 = 1038;

		public const ushort PCAN_PCIBUS15 = 1039;

		public const ushort PCAN_PCIBUS16 = 1040;

		public const ushort PCAN_USBBUS1 = 81;

		public const ushort PCAN_USBBUS2 = 82;

		public const ushort PCAN_USBBUS3 = 83;

		public const ushort PCAN_USBBUS4 = 84;

		public const ushort PCAN_USBBUS5 = 85;

		public const ushort PCAN_USBBUS6 = 86;

		public const ushort PCAN_USBBUS7 = 87;

		public const ushort PCAN_USBBUS8 = 88;

		public const ushort PCAN_USBBUS9 = 1289;

		public const ushort PCAN_USBBUS10 = 1290;

		public const ushort PCAN_USBBUS11 = 1291;

		public const ushort PCAN_USBBUS12 = 1292;

		public const ushort PCAN_USBBUS13 = 1293;

		public const ushort PCAN_USBBUS14 = 1294;

		public const ushort PCAN_USBBUS15 = 1295;

		public const ushort PCAN_USBBUS16 = 1296;

		public const ushort PCAN_PCCBUS1 = 97;

		public const ushort PCAN_PCCBUS2 = 98;

		public const ushort PCAN_LANBUS1 = 2049;

		public const ushort PCAN_LANBUS2 = 2050;

		public const ushort PCAN_LANBUS3 = 2051;

		public const ushort PCAN_LANBUS4 = 2052;

		public const ushort PCAN_LANBUS5 = 2053;

		public const ushort PCAN_LANBUS6 = 2054;

		public const ushort PCAN_LANBUS7 = 2055;

		public const ushort PCAN_LANBUS8 = 2056;

		public const ushort PCAN_LANBUS9 = 2057;

		public const ushort PCAN_LANBUS10 = 2058;

		public const ushort PCAN_LANBUS11 = 2059;

		public const ushort PCAN_LANBUS12 = 2060;

		public const ushort PCAN_LANBUS13 = 2061;

		public const ushort PCAN_LANBUS14 = 2062;

		public const ushort PCAN_LANBUS15 = 2063;

		public const ushort PCAN_LANBUS16 = 2064;

		public const string PCAN_BR_CLOCK = "f_clock";

		public const string PCAN_BR_CLOCK_MHZ = "f_clock_mhz";

		public const string PCAN_BR_NOM_BRP = "nom_brp";

		public const string PCAN_BR_NOM_TSEG1 = "nom_tseg1";

		public const string PCAN_BR_NOM_TSEG2 = "nom_tseg2";

		public const string PCAN_BR_NOM_SJW = "nom_sjw";

		public const string PCAN_BR_NOM_SAMPLE = "nom_sam";

		public const string PCAN_BR_DATA_BRP = "data_brp";

		public const string PCAN_BR_DATA_TSEG1 = "data_tseg1";

		public const string PCAN_BR_DATA_TSEG2 = "data_tseg2";

		public const string PCAN_BR_DATA_SJW = "data_sjw";

		public const string PCAN_BR_DATA_SAMPLE = "data_ssp_offset";

		public const int PCAN_PARAMETER_OFF = 0;

		public const int PCAN_PARAMETER_ON = 1;

		public const int PCAN_FILTER_CLOSE = 0;

		public const int PCAN_FILTER_OPEN = 1;

		public const int PCAN_FILTER_CUSTOM = 2;

		public const int PCAN_CHANNEL_UNAVAILABLE = 0;

		public const int PCAN_CHANNEL_AVAILABLE = 1;

		public const int PCAN_CHANNEL_OCCUPIED = 2;

		public const int PCAN_CHANNEL_PCANVIEW = 3;

		public const int LOG_FUNCTION_DEFAULT = 0;

		public const int LOG_FUNCTION_ENTRY = 1;

		public const int LOG_FUNCTION_PARAMETERS = 2;

		public const int LOG_FUNCTION_LEAVE = 4;

		public const int LOG_FUNCTION_WRITE = 8;

		public const int LOG_FUNCTION_READ = 16;

		public const int LOG_FUNCTION_ALL = 65535;

		public const int TRACE_FILE_SINGLE = 0;

		public const int TRACE_FILE_SEGMENTED = 1;

		public const int TRACE_FILE_DATE = 2;

		public const int TRACE_FILE_TIME = 4;

		public const int TRACE_FILE_OVERWRITE = 128;

		public const int TRACE_FILE_DATA_LENGTH = 256;

		public const int FEATURE_FD_CAPABLE = 1;

		public const int FEATURE_DELAY_CAPABLE = 2;

		public const int FEATURE_IO_CAPABLE = 4;

		public const int SERVICE_STATUS_STOPPED = 1;

		public const int SERVICE_STATUS_RUNNING = 4;

		public const int LAN_DIRECTION_READ = 1;

		public const int LAN_DIRECTION_WRITE = 2;

		public const int LAN_DIRECTION_READ_WRITE = 3;

		public const string LOOKUP_DEVICE_TYPE = "devicetype";

		public const string LOOKUP_DEVICE_ID = "deviceid";

		public const string LOOKUP_CONTROLLER_NUMBER = "controllernumber";

		public const string LOOKUP_IP_ADDRESS = "ipaddress";

		public const string LOOKUP_DEVICE_GUID = "deviceguid";

		public const int MAX_LENGTH_HARDWARE_NAME = 33;

		public const int MAX_LENGTH_VERSION_STRING = 256;

		public static IEnumerable<string> Hardwares()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < NonPnPHandles.Length; i++)
			{
				list.Add(FormatChannelName(NonPnPHandles[i], isFD: false));
			}
			if (GetValue((ushort)0, TPCANParameter.PCAN_ATTACHED_CHANNELS_COUNT, out uint NumericBuffer, 4u) == TPCANStatus.PCAN_ERROR_OK)
			{
				TPCANChannelInformation[] array = new TPCANChannelInformation[NumericBuffer];
				if (GetValue(0, TPCANParameter.PCAN_ATTACHED_CHANNELS, array) == TPCANStatus.PCAN_ERROR_OK)
				{
					TPCANChannelInformation[] array2 = array;
					for (int j = 0; j < array2.Length; j++)
					{
						TPCANChannelInformation tPCANChannelInformation = array2[j];
						if ((tPCANChannelInformation.channel_condition & 1) == 1)
						{
							bool isFD = (tPCANChannelInformation.device_features & 1) == 1;
							list.Add(FormatChannelName(tPCANChannelInformation.channel_handle, isFD));
						}
					}
					return list;
				}
			}
			return new List<string>();
		}

		public static string FormatChannelName(ushort handle, bool isFD)
		{
			TPCANDevice tPCANDevice;
			byte b;
			if (handle < 256)
			{
				tPCANDevice = (TPCANDevice)(handle >> 4);
				b = (byte)(handle & 0xFu);
			}
			else
			{
				tPCANDevice = (TPCANDevice)(handle >> 8);
				b = (byte)(handle & 0xFFu);
			}
			if (isFD)
			{
				return $"{tPCANDevice}:FD {b} ({handle:X2}h)";
			}
			return $"{tPCANDevice} {b} ({handle:X2}h)";
		}

		public static string GetFormatedError(TPCANStatus error)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			if (GetErrorText(error, 0, stringBuilder) != 0)
			{
				return $"An error occurred. Error-code's text (0x{error:X}) couldn't be retrieved";
			}
			return stringBuilder.ToString();
		}

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_Initialize")]
		public static extern TPCANStatus Initialize([MarshalAs(UnmanagedType.U2)] ushort Channel, [MarshalAs(UnmanagedType.U2)] TPCANBaudrate Btr0Btr1, [MarshalAs(UnmanagedType.U1)] TPCANType HwType, uint IOPort, ushort Interrupt);

		public static TPCANStatus Initialize(ushort Channel, TPCANBaudrate Btr0Btr1)
		{
			return Initialize(Channel, Btr0Btr1, (TPCANType)0, 0u, 0);
		}

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_InitializeFD")]
		public static extern TPCANStatus InitializeFD([MarshalAs(UnmanagedType.U2)] ushort Channel, string BitrateFD);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_Uninitialize")]
		public static extern TPCANStatus Uninitialize([MarshalAs(UnmanagedType.U2)] ushort Channel);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_Reset")]
		public static extern TPCANStatus Reset([MarshalAs(UnmanagedType.U2)] ushort Channel);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_GetStatus")]
		public static extern TPCANStatus GetStatus([MarshalAs(UnmanagedType.U2)] ushort Channel);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_Read")]
		public static extern TPCANStatus Read([MarshalAs(UnmanagedType.U2)] ushort Channel, out TPCANMsg MessageBuffer, out TPCANTimestamp TimestampBuffer);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_Read")]
		private static extern TPCANStatus Read([MarshalAs(UnmanagedType.U2)] ushort Channel, out TPCANMsg MessageBuffer, IntPtr bufferPointer);

		public static TPCANStatus Read(ushort Channel, out TPCANMsg MessageBuffer)
		{
			return Read(Channel, out MessageBuffer, IntPtr.Zero);
		}

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_ReadFD")]
		public static extern TPCANStatus ReadFD([MarshalAs(UnmanagedType.U2)] ushort Channel, out TPCANMsgFD MessageBuffer, out ulong TimestampBuffer);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_ReadFD")]
		private static extern TPCANStatus ReadFD([MarshalAs(UnmanagedType.U2)] ushort Channel, out TPCANMsgFD MessageBuffer, IntPtr TimestampBuffer);

		public static TPCANStatus ReadFD(ushort Channel, out TPCANMsgFD MessageBuffer)
		{
			return ReadFD(Channel, out MessageBuffer, IntPtr.Zero);
		}

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_Write")]
		public static extern TPCANStatus Write([MarshalAs(UnmanagedType.U2)] ushort Channel, ref TPCANMsg MessageBuffer);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_WriteFD")]
		public static extern TPCANStatus WriteFD([MarshalAs(UnmanagedType.U2)] ushort Channel, ref TPCANMsgFD MessageBuffer);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_FilterMessages")]
		public static extern TPCANStatus FilterMessages([MarshalAs(UnmanagedType.U2)] ushort Channel, uint FromID, uint ToID, [MarshalAs(UnmanagedType.U1)] TPCANMode Mode);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_GetValue")]
		public static extern TPCANStatus GetValue([MarshalAs(UnmanagedType.U2)] ushort Channel, [MarshalAs(UnmanagedType.U1)] TPCANParameter Parameter, StringBuilder StringBuffer, uint BufferLength);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_GetValue")]
		public static extern TPCANStatus GetValue([MarshalAs(UnmanagedType.U2)] ushort Channel, [MarshalAs(UnmanagedType.U1)] TPCANParameter Parameter, out uint NumericBuffer, uint BufferLength);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_GetValue")]
		public static extern TPCANStatus GetValue([MarshalAs(UnmanagedType.U2)] ushort Channel, [MarshalAs(UnmanagedType.U1)] TPCANParameter Parameter, out ulong NumericBuffer, uint BufferLength);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_GetValue")]
		private static extern TPCANStatus GetValue([MarshalAs(UnmanagedType.U2)] ushort Channel, [MarshalAs(UnmanagedType.U1)] TPCANParameter Parameter, [In][Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] TPCANChannelInformation[] ChannelsBuffer, uint BufferLength);

		public static TPCANStatus GetValue(ushort Channel, TPCANParameter Parameter, TPCANChannelInformation[] ChannelsBuffer)
		{
			if (ChannelsBuffer == null)
			{
				return TPCANStatus.PCAN_ERROR_ILLPARAMVAL;
			}
			return GetValue(Channel, Parameter, ChannelsBuffer, (uint)(ChannelsBuffer.Length * Marshal.SizeOf(typeof(TPCANChannelInformation))));
		}

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_SetValue")]
		public static extern TPCANStatus SetValue([MarshalAs(UnmanagedType.U2)] ushort Channel, [MarshalAs(UnmanagedType.U1)] TPCANParameter Parameter, ref uint NumericBuffer, uint BufferLength);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_SetValue")]
		public static extern TPCANStatus SetValue([MarshalAs(UnmanagedType.U2)] ushort Channel, [MarshalAs(UnmanagedType.U1)] TPCANParameter Parameter, ref ulong NumericBuffer, uint BufferLength);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_SetValue")]
		public static extern TPCANStatus SetValue([MarshalAs(UnmanagedType.U2)] ushort Channel, [MarshalAs(UnmanagedType.U1)] TPCANParameter Parameter, [MarshalAs(UnmanagedType.LPStr)] string StringBuffer, uint BufferLength);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_GetErrorText")]
		public static extern TPCANStatus GetErrorText([MarshalAs(UnmanagedType.U4)] TPCANStatus Error, ushort Language, StringBuilder StringBuffer);

		[DllImport("PCANBasic.dll", EntryPoint = "CAN_LookUpChannel")]
		public static extern TPCANStatus LookUpChannel(string Parameters, out ushort FoundChannel);
	}
	public class PciComm : IDevice
	{
		public struct DoBitInformation
		{
			private int m_bitValue;

			private int m_portNum;

			private int m_bitNum;

			private string m_portHex;

			public int BitValue
			{
				get
				{
					return m_bitValue;
				}
				set
				{
					m_bitValue = value & 1;
				}
			}

			public int PortNum
			{
				get
				{
					return m_portNum;
				}
				set
				{
					if (value >= 0 && value <= 3)
					{
						m_portNum = value;
					}
				}
			}

			public int BitNum
			{
				get
				{
					return m_bitNum;
				}
				set
				{
					if (value >= 0 && value <= 7)
					{
						m_bitNum = value;
					}
				}
			}

			public string PortHex
			{
				get
				{
					return m_portHex;
				}
				set
				{
					m_portHex = value;
				}
			}

			public bool IsOpen { get; set; }

			public DoBitInformation(int bitvalue, int portNum, int bitNum, string portHex, bool isOpen)
			{
				m_bitValue = bitvalue;
				m_portNum = portNum;
				m_bitNum = bitNum;
				m_portHex = portHex;
				IsOpen = isOpen;
			}
		}

		public static class ConstVal
		{
			public const int StartPort = 0;

			public const int PortCountShow = 4;
		}

		private bool isOpen = false;

		private static object _locker = new object();

		private InstantDoCtrl instantDo;

		private InstantDiCtrl instantDi;

		public string DevID { get; set; }

		public string DevName { get; set; }

		public int BindIndex { get; set; }

		public string DevDescription { get; set; }

		public CommnuicationType CommnuicationType { get; set; }

		public bool IsOpen => isOpen;

		private int portNumber { get; set; }

		public bool LostConnect { get; set; }

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		event IDevice.LostConnectEventHandler IDevice.OnLostConnect
		{
			add
			{
				OnLostConnect += value;
			}
			remove
			{
				OnLostConnect -= value;
			}
		}

		public bool CommnuicationClose()
		{
			lock (_locker)
			{
				try
				{
					instantDo.Dispose();
					isOpen = false;
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.PciComm_CommnuicationClose_Commnuication_CloseDeviceException, "Device[ " + DevName + " ] close failed\r\n" + ex.ToString());
				}
				return !isOpen;
			}
		}

		public Result CommnuicationCreate(Device dev)
		{
			lock (_locker)
			{
				DevID = dev.BlockId;
				DevName = dev.DevName;
				DevDescription = dev.DevDescription;
				CommnuicationType = dev.CommnuicationType;
				portNumber = dev.PortNum.GetValueOrDefault(0);
				try
				{
					instantDo = new InstantDoCtrl
					{
						SelectedDevice = new DeviceInformation(dev.DevDescription)
					};
					try
					{
						instantDi = new InstantDiCtrl
						{
							SelectedDevice = new DeviceInformation(dev.DevDescription)
						};
					}
					catch (Exception ex)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.PciComm_CommnuicationCreate_Commnuication_CreateDeviceDiException, "Device[ " + DevName + " ] create failed\r\n" + ex.ToString());
					}
					return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
				}
				catch (Exception ex2)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.PciComm_CommnuicationCreate_Commnuication_CreateDeviceException, "Device[ " + DevName + " ] create failed\r\n" + ex2.ToString());
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationCreate",
						Content = ex2.Message,
						LogType = LogType.SystemError
					});
					return Result.SetErr(ErrCode.PciComm_CommnuicationCreate_Commnuication_CreateDeviceException, "Device[ " + DevName + " ] create failed\r\n" + ex2.Message);
				}
			}
		}

		public bool CommnuicationOpen()
		{
			lock (_locker)
			{
				try
				{
					if (!instantDo.Initialized)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.PciComm_CommnuicationOpen_Commnuication_NotDeviceSelectedOrOpenFailed, "Device[ " + DevName + " ] no device be selected or device is connect failed!");
						return false;
					}
					isOpen = true;
					return isOpen;
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.PciComm_CommnuicationOpen_Exception_OpenDeviceException, "Device[ " + DevName + " ]\r\n" + ex.ToString());
					return false;
				}
			}
		}

		public Result Send(Command command, CancellationTokenSource token = null)
		{
			if (!isOpen && !CommnuicationOpen())
			{
				return Result.SetErr(ErrCode.PciComm_Send_Commnuication_TryOpenDeviceFailed, $"Command[ {command.CommandName} ],Device[ {DevName} ] is connect failed");
			}
			string sendFormat = command.SendFormat;
			string text = sendFormat;
			if (!(text == "Write"))
			{
				if (text == "Read")
				{
					return ReadDi(command);
				}
				return WriteDo(command);
			}
			return WriteDo(command);
		}

		public Result ReadDi(Command command)
		{
			try
			{
				lock (_locker)
				{
					int port = command.PortNumber.GetValueOrDefault(0) - 1 + Convert.ToInt32((command.PointNumber.GetValueOrDefault(0) - 1) / 8);
					Automation.BDaq.ErrorCode errorCode = Automation.BDaq.ErrorCode.ErrorUndefined;
					byte data = 0;
					try
					{
						errorCode = instantDi.Read(port, out data);
					}
					catch (Exception ex)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.PciComm_ReadDi_Exception_SystemException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex.ToString()}");
						LostConnect = true;
						return Result.SetErr(ErrCode.PciComm_ReadDi_Exception_SystemException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex.Message}");
					}
					if (errorCode != 0)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.PciComm_ReadDi_Commnuication_ReadDiFailed, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{errorCode.ToString()}");
						return Result.SetErr(ErrCode.PciComm_ReadDi_Commnuication_ReadDiFailed, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{errorCode.ToString()}");
					}
					int num = (data >> command.PointNumber.GetValueOrDefault(0) - 1) & 1;
					byte[] data2 = new byte[1] { (byte)num };
					return Result.SetSuccess(data2);
				}
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.PciComm_ReadDi_Exception_SystemException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex2.ToString()}");
				return Result.SetErr(ErrCode.PciComm_ReadDi_Exception_SystemException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex2.Message}");
			}
		}

		public Result ReadDi(int portNumber, int pointNumber)
		{
			try
			{
				lock (_locker)
				{
					int port = portNumber - 1 + Convert.ToInt32((pointNumber - 1) / 8);
					Automation.BDaq.ErrorCode errorCode = Automation.BDaq.ErrorCode.ErrorUndefined;
					byte data = 0;
					try
					{
						errorCode = instantDi.Read(port, out data);
					}
					catch (Exception ex)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.PciComm_ReadDi_Exception_SystemException, ex.ToString());
						LostConnect = true;
						return Result.SetErr(ErrCode.PciComm_ReadDi_Exception_SystemException, ex.Message);
					}
					if (errorCode != 0)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.PciComm_ReadDi_Commnuication_ReadDiFailed, errorCode.ToString());
						return Result.SetErr(ErrCode.PciComm_ReadDi_Commnuication_ReadDiFailed, errorCode.ToString());
					}
					int num = (data >> pointNumber - 1) & 1;
					return Result.SetSuccess(num, ErrCode.Success, "Successfully");
				}
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.PciComm_ReadDi_Exception_SystemException, ex2.ToString());
				return Result.SetErr(ErrCode.PciComm_ReadDi_Exception_SystemException, ex2.Message);
			}
		}

		public Result WriteDo(Command command)
		{
			lock (_locker)
			{
				if (command.PointNumber.GetValueOrDefault(0) >= 1)
				{
					int port = command.PortNumber.GetValueOrDefault(1) - 1 + Convert.ToInt32((command.PointNumber.GetValueOrDefault(1) - 1) / 8);
					Result result = InitializePortState(port, (command.PointNumber.GetValueOrDefault(0) - 1) % 8, command.IsPointOpen.GetValueOrDefault(false));
					if (result.IsSuccess)
					{
						result = WriteDo((DoBitInformation)result.Data);
						if (result.IsSuccess)
						{
							return result;
						}
					}
					return Result.SetErr(result.ErrCode, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{result.Msg}");
				}
				return Result.SetErr(ErrCode.PciComm_WriteDo_Condition_PararmeterError, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed, parameter err, Point number must be greater than 1");
			}
		}

		public Result InitializePortState(int port, int num, bool isOpen)
		{
			try
			{
				byte data = 0;
				byte b = byte.MaxValue;
				Automation.BDaq.ErrorCode errorCode = Automation.BDaq.ErrorCode.ErrorUndefined;
				byte[] doDataMask = instantDo.Features.DoDataMask;
				try
				{
					errorCode = instantDo.Read(port, out data);
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.PciComm_InitializePortState_Exception_ReadException, ex.ToString());
					LostConnect = true;
					return Result.SetErr(ErrCode.PciComm_InitializePortState_Exception_ReadException, ex.Message);
				}
				if (errorCode != 0)
				{
					return Result.SetErr(ErrCode.PciComm_InitializePortState_Commnuication_ReadStatusFailed, errorCode.ToString());
				}
				string portHex = data.ToString("X2");
				if (instantDo.Ports != null)
				{
					b = instantDo.Ports[port].DirectionMask;
				}
				if (((b >> num) & 1) == 0 || ((doDataMask[port] >> num) & 1) == 0)
				{
					return new Result
					{
						Code = -1,
						Msg = "Bit direction is input"
					};
				}
				return new Result
				{
					Msg = "InitializePortState finish",
					Data = new DoBitInformation((data >> num) & 1, port, num, portHex, isOpen)
				};
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.PciComm_InitializePortState_Exception_SystemException, ex2.ToString());
				return Result.SetErr(ErrCode.PciComm_InitializePortState_Exception_SystemException, ex2.Message);
			}
		}

		public Result WriteDo(DoBitInformation doBit)
		{
			try
			{
				if (doBit.IsOpen == IntToBoolean(doBit.BitValue))
				{
					return new Result
					{
						Data = Encoding.ASCII.GetBytes(string.Format("Bit {0} is {1}", doBit.BitNum, doBit.IsOpen ? "open" : "close"))
					};
				}
				Automation.BDaq.ErrorCode errorCode = Automation.BDaq.ErrorCode.ErrorUndefined;
				doBit.BitValue = ~doBit.BitValue & 1;
				int num = int.Parse(doBit.PortHex, NumberStyles.AllowHexSpecifier);
				num &= ~(1 << doBit.BitNum);
				num |= doBit.BitValue << doBit.BitNum;
				try
				{
					errorCode = instantDo.Write(doBit.PortNum, (byte)num);
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.PciComm_WriteDo_Exception_WriteException, ex.ToString());
					LostConnect = true;
					return Result.SetErr(ErrCode.PciComm_WriteDo_Exception_WriteException, ex.Message);
				}
				if (errorCode != 0)
				{
					return Result.SetErr(ErrCode.PciComm_WriteDo_Commnuication_WriteFailed, "Write failed");
				}
				return new Result
				{
					Msg = $"{doBit.PortNum},{(byte)num}",
					Data = Encoding.ASCII.GetBytes("Write success")
				};
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.PciComm_WriteDo_Exception_SystemException, ex2.ToString());
				return new Result
				{
					Code = -1,
					Msg = ex2.Message
				};
			}
		}

		public Result WriteAllDo(int startPort, int portNum, byte data)
		{
			try
			{
				lock (_locker)
				{
					Automation.BDaq.ErrorCode errorCode = Automation.BDaq.ErrorCode.ErrorUndefined;
					try
					{
						for (int i = startPort; i < portNum; i++)
						{
							errorCode = instantDo.Write(i, data);
							if (errorCode != 0)
							{
								return Result.SetErr(ErrCode.PciComm_WriteAllDo_Commnuication_WriteFailed, errorCode.ToString());
							}
							Thread.Sleep(2);
						}
						return Result.SetSuccess();
					}
					catch (Exception ex)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.PciComm_WriteAllDo_Exception_WriteException, ex.ToString());
						LostConnect = true;
						return Result.SetErr(ErrCode.PciComm_WriteAllDo_Exception_WriteException, ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.PciComm_WriteAllDo_Exception_SystemException, ex2.ToString());
				return Result.SetErr(ErrCode.PciComm_WriteAllDo_Exception_SystemException, ex2.Message);
			}
		}

		private bool IntToBoolean(int val)
		{
			try
			{
				return Convert.ToBoolean(val);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.PciComm_IntToBoolean_Exception_SystemException, ex.ToString());
				return false;
			}
		}

		public void DevLostConnect()
		{
			this.OnLostConnect?.Invoke(this);
		}

		private void OnLostConnectChanged()
		{
			DevLostConnect();
		}
	}
	public abstract class PLC : IDevice, INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevID>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BindIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevDescription>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommnuicationType <CommnuicationType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <isOpen>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <LostConnect>k__BackingField;

		protected object _locker = new object();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <IP>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int? <Port>k__BackingField;

		public string DevID
		{
			[CompilerGenerated]
			get
			{
				return <DevID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DevID>k__BackingField, value, StringComparison.Ordinal))
				{
					<DevID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DevID);
				}
			}
		}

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

		public int BindIndex
		{
			[CompilerGenerated]
			get
			{
				return <BindIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BindIndex>k__BackingField != value)
				{
					<BindIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BindIndex);
				}
			}
		}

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

		protected bool isOpen
		{
			[CompilerGenerated]
			get
			{
				return <isOpen>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<isOpen>k__BackingField != value)
				{
					<isOpen>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.IsOpen);
					<>OnPropertyChanged(<>PropertyChangedEventArgs.isOpen);
				}
			}
		}

		public bool IsOpen => isOpen;

		public bool LostConnect
		{
			[CompilerGenerated]
			get
			{
				return <LostConnect>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<LostConnect>k__BackingField != value)
				{
					<LostConnect>k__BackingField = value;
					OnLostConnectChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LostConnect);
				}
			}
		}

		protected string IP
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

		protected int? Port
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

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		event IDevice.LostConnectEventHandler IDevice.OnLostConnect
		{
			add
			{
				OnLostConnect += value;
			}
			remove
			{
				OnLostConnect -= value;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public virtual Result CommnuicationCreate(Device cfg)
		{
			lock (_locker)
			{
				DevID = cfg.BlockId;
				DevName = cfg.DevName;
				DevDescription = cfg.DevDescription;
				CommnuicationType = cfg.CommnuicationType;
				IP = cfg.IP;
				Port = cfg.Port;
				return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
			}
		}

		public virtual bool CommnuicationOpen()
		{
			lock (_locker)
			{
				isOpen = true;
				return IsOpen;
			}
		}

		public virtual bool CommnuicationClose()
		{
			lock (_locker)
			{
				isOpen = false;
				return !IsOpen;
			}
		}

		public virtual Result Send(Command command, CancellationTokenSource token = null)
		{
			Result result = new Result();
			switch (command.SendFormat)
			{
			case "Rbool":
				result = Rbool(command);
				break;
			case "Wbool":
				result = Wbool(command);
				break;
			case "Rbyte":
				result = Rbyte(command);
				break;
			case "Wbyte":
				result = Wbyte(command);
				break;
			case "Rshort":
				result = Rshort(command);
				break;
			case "Wshort":
				result = Wshort(command);
				break;
			case "Rint":
				result = Rint(command);
				break;
			case "Wint":
				result = Wint(command);
				break;
			case "Rfloat":
				result = Rfloat(command);
				break;
			case "Wfloat":
				result = Wfloat(command);
				break;
			case "Rchar":
				result = Rchar(command);
				break;
			case "Wchar":
				result = Wchar(command);
				break;
			case "Rstring":
				result = Rstring(command);
				break;
			case "Wstring":
				result = Wstring(command);
				break;
			default:
				return Result.SetErr(ErrCode.SiemensPLCComm_SendStandard_Condition_SendTypeNotFound, $"Command[ {command.CommandName} ], {command.SendFormat} not found");
			}
			if (!result.IsSuccess)
			{
				return Result.SetErr(result.ErrCode, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{result.Msg}");
			}
			return result;
		}

		public virtual void DevLostConnect()
		{
			this.OnLostConnect?.Invoke(this);
		}

		private void OnLostConnectChanged()
		{
			DevLostConnect();
		}

		protected abstract Result Rbool(Command command);

		protected abstract Result Wbool(Command command);

		protected abstract Result Rbyte(Command command);

		protected abstract Result Wbyte(Command command);

		protected abstract Result Rshort(Command command);

		protected abstract Result Wshort(Command command);

		protected abstract Result Rint(Command command);

		protected abstract Result Wint(Command command);

		protected abstract Result Rfloat(Command command);

		protected abstract Result Wfloat(Command command);

		protected abstract Result Rchar(Command command);

		protected abstract Result Wchar(Command command);

		protected abstract Result Rstring(Command command);

		protected abstract Result Wstring(Command command);

		public abstract string Read(string address, string dataType = "");

		public abstract Result Send<T>(string address, T val);

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	[Entity.Models.Description("COM")]
	public class SerialPortComm : IDevice, INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevID>k__BackingField;

		private SerialPort sp;

		private int _timeOut = 100;

		private object locker = new object();

		private object _locker = new object();

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BindIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevDescription>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommnuicationType <CommnuicationType>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <LostConnect>k__BackingField;

		public string DevID
		{
			[CompilerGenerated]
			get
			{
				return <DevID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DevID>k__BackingField, value, StringComparison.Ordinal))
				{
					<DevID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DevID);
				}
			}
		}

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

		[Entity.Models.Description("绑定测试通道")]
		public int BindIndex
		{
			[CompilerGenerated]
			get
			{
				return <BindIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BindIndex>k__BackingField != value)
				{
					<BindIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BindIndex);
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

		[Entity.Models.Description("是否打开")]
		public bool IsOpen => (sp?.IsOpen).GetValueOrDefault(false);

		public bool LostConnect
		{
			[CompilerGenerated]
			get
			{
				return <LostConnect>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<LostConnect>k__BackingField != value)
				{
					<LostConnect>k__BackingField = value;
					OnLostConnectChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LostConnect);
				}
			}
		}

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		event IDevice.LostConnectEventHandler IDevice.OnLostConnect
		{
			add
			{
				OnLostConnect += value;
			}
			remove
			{
				OnLostConnect -= value;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public virtual Result CommnuicationCreate(Device dev)
		{
			try
			{
				DevID = dev.BlockId;
				DevName = dev.DevName;
				DevDescription = dev.DevDescription;
				CommnuicationType = dev.CommnuicationType;
				sp = new SerialPort(dev.PortName);
				sp.BaudRate = dev.BaudRate.GetValueOrDefault();
				sp.DataBits = dev.DataBits.GetValueOrDefault();
				switch (dev.Parity)
				{
				case "E":
					sp.Parity = Parity.Even;
					break;
				case "M":
					sp.Parity = Parity.Mark;
					break;
				case "O":
					sp.Parity = Parity.Odd;
					break;
				case "S":
					sp.Parity = Parity.Space;
					break;
				default:
					sp.Parity = Parity.None;
					break;
				}
				switch (dev.StopBits)
				{
				case "0":
					sp.StopBits = StopBits.None;
					break;
				case "1":
					sp.StopBits = StopBits.One;
					break;
				case "2":
					sp.StopBits = StopBits.Two;
					break;
				case "1.5":
					sp.StopBits = StopBits.OnePointFive;
					break;
				}
				sp.Open();
				return Result.SetSuccess(this, ErrCode.Success, "Device[ " + DevName + " ] is created successfully");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SerialPortComm_CommnuicationCreate_Commnuication_CreateException, "Device[ " + DevName + " ] create failed\r\n" + ex.ToString());
				LostConnect = true;
				return Result.SetErr(ErrCode.SerialPortComm_CommnuicationCreate_Commnuication_CreateException, "Device[ " + DevName + " ] create failed\r\n" + ex.Message);
			}
		}

		public virtual bool CommnuicationOpen()
		{
			lock (_locker)
			{
				try
				{
					sp.Open();
					return IsOpen;
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SerialPortComm_CommnuicationOpen_Commnuication_OpenSerialPortException, "Device[ " + DevName + " ] open failed\r\n" + ex.ToString());
					return false;
				}
			}
		}

		public virtual bool CommnuicationClose()
		{
			try
			{
				lock (_locker)
				{
					if (IsOpen)
					{
						sp.Close();
					}
					return true;
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SerialPortComm_CommnuicationOpen_Commnuication_OpenSerialPortException, "Device[ " + DevName + " ] close failed\r\n" + ex.ToString());
			}
			return false;
		}

		public virtual Result Send(Command command, CancellationTokenSource token = null)
		{
			try
			{
				lock (_locker)
				{
					if (!IsOpen)
					{
						CommnuicationOpen();
					}
					sp.DiscardOutBuffer();
					sp.DiscardInBuffer();
					string text = command.SendFormat.ToUpper();
					string text2 = text;
					if (!(text2 == "STRING"))
					{
						if (text2 == "BYTE")
						{
							byte[] array = FormatQualifier_Byte(command);
							sp.Write(array, 0, array.Length);
						}
					}
					else
					{
						sp.Write(FormatQualifier_String(command));
					}
					if (command.Variables.Count > 0)
					{
						Result result = Received(command.Timeout);
						if (!result.IsSuccess)
						{
							return Result.SetErr(result.ErrCode, $"Commnad[ {command.CommandName} ], Device[ {DevName} ] receive data failed, command detail[ {command.Content} ]\r\n{result.Msg}");
						}
						return result;
					}
					return new Result();
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SerialPortComm_Send_Exception_SendMessageException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex.ToString()}");
				LostConnect = true;
				return Result.SetErr(ErrCode.SerialPortComm_Send_Exception_SendMessageException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex.Message}");
			}
		}

		private string FormatQualifier_String(Command cmd)
		{
			return cmd.AppendQualifier switch
			{
				AppendQualifier.LF => cmd.Content + "\n", 
				AppendQualifier.CR => cmd.Content + "\r", 
				AppendQualifier.CR_LF => cmd.Content + "\r\n", 
				_ => cmd.Content, 
			};
		}

		private byte[] FormatQualifier_Byte(Command cmd)
		{
			switch (cmd.AppendQualifier)
			{
			case AppendQualifier.CRC16LH:
			{
				byte[] array = DataTools.HexStringToByteArray(cmd.Content);
				array = BitConverter.GetBytes(ByteBufferCheck.CRC16(array));
				Array.Reverse(array);
				return array;
			}
			case AppendQualifier.CRC16HL:
			{
				byte[] array = DataTools.HexStringToByteArray(cmd.Content);
				return BitConverter.GetBytes(ByteBufferCheck.CRC16(array));
			}
			case AppendQualifier.CRC16XMODEM:
			{
				byte[] array = DataTools.HexStringToByteArray(cmd.Content);
				Crc crc = new Crc(CrcAlgorithms.Crc16Xmodem);
				return crc.ComputeCrc(array);
			}
			case AppendQualifier.CHECKSUM:
			{
				byte[] array = DataTools.HexStringToByteArray(cmd.Content);
				Array.Resize(ref array, array.Length + 1);
				array[^1] = ByteBufferCheck.checkSum(array);
				return array;
			}
			case AppendQualifier.SUMCRC:
			{
				byte[] array = DataTools.HexStringToByteArray(cmd.Content);
				byte item = ByteBufferCheck.checkSum(array);
				List<byte> list = new List<byte>(array);
				list.Add(item);
				byte[] source2 = array.ToArray();
				List<byte> list2 = source2.ToList();
				list2.RemoveAt(0);
				MatchCollection matchCollection = Regex.Matches(ByteBufferCheck.CRC16Calc(list2.ToArray(), byte.Parse(list2.ToArray().Length.ToString())).ToString("X4"), "(?i)[\\da-f]{2}");
				foreach (Match item2 in matchCollection)
				{
					list.Add(byte.Parse(item2.Value, NumberStyles.HexNumber));
				}
				return list.ToArray();
			}
			case AppendQualifier.CHECKSUM256:
			{
				int count = 0;
				byte[] array = DataTools.HexStringToByteArray(cmd.Content);
				IEnumerable<byte> source = array.Skip(count);
				byte value = ByteBufferCheck.checkSum(source.ToArray());
				int value2 = 256 - Convert.ToInt32(value);
				value = Convert.ToByte(value2);
				Array.Resize(ref array, array.Length + 1);
				array[^1] = value;
				return array;
			}
			case AppendQualifier.CR:
			{
				byte[] array = DataTools.HexStringToByteArray(cmd.Content);
				Array.Resize(ref array, array.Length + 1);
				array[^1] = 13;
				return array;
			}
			case AppendQualifier.CR_LF:
			{
				byte[] array = DataTools.HexStringToByteArray(cmd.Content);
				Array.Resize(ref array, array.Length + 2);
				array[^2] = 13;
				array[^2] = 10;
				return array;
			}
			default:
				return DataTools.HexStringToByteArray(cmd.Content);
			}
		}

		public virtual Result Received(int timeout)
		{
			byte[] array = new byte[1024];
			List<byte> list = new List<byte>();
			DateTime now = DateTime.Now;
			while (true)
			{
				Thread.Sleep(20);
				try
				{
					if (sp.BytesToRead < 1)
					{
						if ((DateTime.Now - now).TotalMilliseconds > (double)timeout)
						{
							return Result.SetErr(ErrCode.SerialPortComm_Received_Commnuication_ReceiveTimeout, "Timeout");
						}
						if (list.Count > 0)
						{
							break;
						}
					}
					else
					{
						int num = sp.Read(array, 0, array.Length);
						byte[] array2 = new byte[num];
						Array.Copy(array, 0, array2, 0, num);
						list.AddRange(array2);
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SerialPortComm_Received_Exception_ReceiveException, ex.ToString());
					return Result.SetErr(ErrCode.SerialPortComm_Received_Exception_ReceiveException, ex.Message);
				}
			}
			return Result.SetSuccess(list.ToArray());
		}

		public virtual void Receive()
		{
			throw new NotImplementedException();
		}

		public void DevLostConnect()
		{
			this.OnLostConnect?.Invoke(this);
		}

		private void OnLostConnectChanged()
		{
			DevLostConnect();
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class SiemensPLCComm : PLC
	{
		private Plc plc;

		public override bool CommnuicationClose()
		{
			try
			{
				lock (_locker)
				{
					if (!base.isOpen)
					{
						return true;
					}
					plc.Close();
					base.isOpen = false;
					return !base.isOpen;
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.OmromPLCComm_CommnuicationClose_Exception_CloseDeviceException, "Device[ " + base.DevName + " ] close failed\r\n" + ex.ToString());
				return false;
			}
		}

		public override Result CommnuicationCreate(Device dev)
		{
			lock (_locker)
			{
				try
				{
					base.CommnuicationCreate(dev);
					plc = new Plc(CpuType.S71500, base.IP, 0, 1);
					try
					{
						plc.OpenAsync().Wait(1000);
						if (!plc.IsConnected)
						{
							return Result.SetErr(ErrCode.SiemensPLCComm_CommnuicationCreate_Commnuication_ConnectFailed, "Device[" + base.DevName + "] is connect failed");
						}
						base.isOpen = plc.IsConnected;
						plc.WriteTimeout = 200;
						plc.ReadTimeout = 200;
						return Result.SetSuccess(this, ErrCode.Success, "Device[" + base.DevName + "] is created successfully");
					}
					catch (PlcException ex)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + base.DevName + "] create failed\r\n" + ex.ToString());
						base.LostConnect = true;
						return Result.SetErr(ErrCode.SiemensPLCComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + base.DevName + "] create failed\r\n" + ex.ErrorCode);
					}
				}
				catch (Exception ex2)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + base.DevName + "] create failed\r\n" + ex2.ToString());
					return Result.SetErr(ErrCode.SiemensPLCComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + base.DevName + "] create failed\r\n" + ex2.Message);
				}
			}
		}

		public override bool CommnuicationOpen()
		{
			lock (_locker)
			{
				if (!base.isOpen)
				{
					try
					{
						plc = new Plc(CpuType.S7200, base.IP, 0, 1);
						plc.OpenAsync().Wait(1000);
						base.isOpen = plc.IsConnected;
					}
					catch (Exception ex)
					{
						DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_CommnuicationOpen_Commnuication_ConnectFailed, "Device[" + base.DevName + "] is connect failed\r\n" + ex.ToString());
					}
				}
				return base.isOpen;
			}
		}

		public void Receive()
		{
			throw new NotImplementedException();
		}

		public Result Read<T>(string address)
		{
			try
			{
				lock (_locker)
				{
					if (typeof(T) == typeof(string))
					{
						byte[] array = new byte[2];
						Regex regex = new Regex("[0-9]+");
						MatchCollection matchCollection = regex.Matches(address);
						if (matchCollection.Count < 2)
						{
							return Result.SetErr(ErrCode.SiemensPLCComm_Read_Condition_DBAddressError, "Data Address error");
						}
						int db = int.Parse(matchCollection[0].Groups[0].Value);
						int num = int.Parse(matchCollection[1].Groups[0].Value);
						array = plc.ReadBytes(DataType.DataBlock, db, num, array.Length);
						if (array[0] == 0 || array[0] == byte.MaxValue)
						{
							return Result.SetErr(ErrCode.SiemensPLCComm_Read_Condition_DataTypeError, "Value in plc is not string type");
						}
						byte[] array2 = new byte[array[1]];
						array2 = plc.ReadBytes(DataType.DataBlock, db, num + 2, array2.Length);
						return Result.SetSuccess(array2);
					}
					return Result.SetSuccess((T)plc.Read(address));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Read_Exception_SystemError, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Read_Exception_SystemError, ex.Message);
			}
		}

		public override string Read(string address, string dateType = "")
		{
			try
			{
				lock (_locker)
				{
					if (address.Contains("STRING"))
					{
						byte[] array = new byte[2];
						Regex regex = new Regex("[0-9]+");
						MatchCollection matchCollection = regex.Matches(address);
						if (matchCollection.Count < 2)
						{
							return "Data Address error";
						}
						int db = int.Parse(matchCollection[0].Groups[0].Value);
						int num = int.Parse(matchCollection[1].Groups[0].Value);
						array = plc.ReadBytes(DataType.DataBlock, db, num, array.Length);
						if (array[0] == 0 || array[0] == byte.MaxValue)
						{
							return "Value in plc is not string type";
						}
						byte[] array2 = new byte[array[1]];
						array2 = plc.ReadBytes(DataType.DataBlock, db, num + 2, array2.Length);
						return Encoding.UTF8.GetString(array2);
					}
					object obj = plc.Read(address);
					if (obj == null)
					{
						return null;
					}
					if (address.Contains("DBX") || address.Contains("I") || address.Contains("Q"))
					{
						return ((bool)obj) ? "1" : "0";
					}
					if (address.Contains("DBB"))
					{
						return ((byte)obj).ToString();
					}
					if (address.Contains("DBW"))
					{
						return ((ushort)obj).ToString();
					}
					if (address.Contains("DBD"))
					{
						if (obj is uint input)
						{
							return input.ConvertToFloat().ToString();
						}
						return ((float)obj).ToString();
					}
					return "Unknown data type";
				}
			}
			catch (PlcException ex)
			{
				return ex.Message;
			}
		}

		public override Result Send<T>(string address, T val)
		{
			try
			{
				lock (_locker)
				{
					if (typeof(T) == typeof(string))
					{
						Regex regex = new Regex("[0-9]+");
						MatchCollection matchCollection = regex.Matches(address);
						if (matchCollection.Count < 2)
						{
							return Result.SetErr(ErrCode.SiemensPLCComm_Send_Condition_DBAddressError, "Address error");
						}
						int db = int.Parse(matchCollection[0].Groups[0].Value);
						int startByteAdr = int.Parse(matchCollection[1].Groups[0].Value);
						List<byte> list = Encoding.ASCII.GetBytes(Convert.ToString(val)).ToList();
						if (list.Count > 254)
						{
							return Result.SetErr(ErrCode.SiemensPLCComm_Send_Condition_StringLengthError, "String length is too long than plc defined");
						}
						int count = list.Count;
						list.Insert(0, (byte)count);
						list.Insert(0, 254);
						plc.WriteBytes(DataType.DataBlock, db, startByteAdr, list.ToArray());
					}
					else
					{
						plc.Write(address, val);
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Send_Exception_SystemError, ex.ToString());
				if (ex.ErrorCode == S7.Net.ErrorCode.ConnectionError)
				{
					base.LostConnect = true;
				}
				return Result.SetErr(ErrCode.SiemensPLCComm_Send_Exception_SystemError, ex.Message);
			}
		}

		public override Result Send(Command command, CancellationTokenSource token = null)
		{
			if (!base.isOpen && !CommnuicationOpen())
			{
				return Result.SetErr(ErrCode.SiemensPLCComm_SendStandard_Commnuication_ConnectException, $"Command:{command.CommandName}, device[{base.DevName}] is connect failed", base.DevName);
			}
			return base.Send(command, token);
		}

		protected override Result Rbool(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Db_Address.Split('.');
					string s = (((bool)plc.Read((DataType)command.Area, command.Db_Number, int.Parse(array[0]), VarType.Bit, 1, (byte)int.Parse(array[1]))) ? "1" : "0");
					return Result.SetSuccess(Encoding.UTF8.GetBytes(s));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Rbool_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Rbool_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Wbool(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Db_Address.Split('.');
					byte[] array2 = new byte[1];
					if (command.Content.Trim() == "1" || command.Content.Trim().ToLower() == "true")
					{
						array2[0] = 1;
					}
					else
					{
						array2[0] = 0;
					}
					plc.Write((DataType)command.Area, command.Db_Number, int.Parse(array[0]), int.Parse(command.Content), int.Parse(array[1]));
					return Result.SetSuccess(0, Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Wbool_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Wbool_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Rbyte(Command command)
		{
			try
			{
				lock (_locker)
				{
					return Result.SetSuccess(Encoding.UTF8.GetBytes(plc.ReadBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), command.Db_Length.GetValueOrDefault(1)).ByteToHexString()));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Rbyte_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Rbyte_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Wbyte(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Content.Split(',');
					byte[] array2 = new byte[array.Length];
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i] = Convert.ToByte(array[i]);
					}
					plc.WriteBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), array2);
					return Result.SetSuccess(0, Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Wbyte_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Wbyte_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Rshort(Command command)
		{
			try
			{
				lock (_locker)
				{
					byte[] array = new byte[command.DataLength.GetValueOrDefault(1) * 2];
					array = plc.ReadBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), array.Length);
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < array.Length; i += 2)
					{
						byte[] array2 = new byte[2];
						Array.Copy(array, i, array2, 0, 2);
						Array.Reverse(array2);
						stringBuilder.Append($"{BitConverter.ToUInt16(array2, 0)},");
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes(stringBuilder.ToString().TrimEnd(',')));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Rshort_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Rshort_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Wshort(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Content.Split(',');
					List<byte> list = new List<byte>();
					for (int i = 0; i < array.Length; i++)
					{
						byte[] bytes = BitConverter.GetBytes(Convert.ToUInt16(array[i]));
						Array.Reverse(bytes);
						list.AddRange(bytes);
					}
					plc.WriteBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), list.ToArray());
					return Result.SetSuccess(0, Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Wshort_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Wshort_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Rint(Command command)
		{
			try
			{
				lock (_locker)
				{
					byte[] array = new byte[command.DataLength.GetValueOrDefault(1) * 4];
					array = plc.ReadBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), array.Length);
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < array.Length; i += 4)
					{
						byte[] array2 = new byte[4];
						Array.Copy(array, i, array2, 0, 4);
						Array.Reverse(array2);
						stringBuilder.Append($"{BitConverter.ToUInt32(array2, 0)},");
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes(stringBuilder.ToString().TrimEnd(',')));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Rint_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Rint_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Wint(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Content.Split(',');
					List<byte> list = new List<byte>();
					for (int i = 0; i < array.Length; i++)
					{
						byte[] bytes = BitConverter.GetBytes(Convert.ToUInt32(array[i]));
						Array.Reverse(bytes);
						list.AddRange(bytes);
					}
					plc.WriteBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), list.ToArray());
					return Result.SetSuccess(0, Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Wint_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Wint_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Rfloat(Command command)
		{
			try
			{
				lock (_locker)
				{
					byte[] array = new byte[command.DataLength.GetValueOrDefault(1) * 8];
					array = plc.ReadBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), array.Length);
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < array.Length; i += 8)
					{
						byte[] array2 = new byte[8];
						Array.Copy(array, i, array2, 0, 8);
						Array.Reverse(array2);
						stringBuilder.Append($"{BitConverter.ToDouble(array2, 0)},");
					}
					return Result.SetSuccess(Encoding.UTF8.GetBytes(stringBuilder.ToString().TrimEnd(',')));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Rfloat_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Rfloat_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Wfloat(Command command)
		{
			try
			{
				lock (_locker)
				{
					string[] array = command.Content.Split(',');
					List<byte> list = new List<byte>();
					for (int i = 0; i < array.Length; i++)
					{
						byte[] bytes = BitConverter.GetBytes(Convert.ToDouble(array[i]));
						Array.Reverse(bytes);
						list.AddRange(bytes);
					}
					plc.WriteBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), list.ToArray());
					return Result.SetSuccess(0, Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Wfloat_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Wfloat_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Rchar(Command command)
		{
			try
			{
				lock (_locker)
				{
					byte[] array = new byte[command.DataLength.GetValueOrDefault(1)];
					array = plc.ReadBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), array.Length);
					return Result.SetSuccess(array);
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Rchar_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Rchar_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Wchar(Command command)
		{
			try
			{
				lock (_locker)
				{
					byte[] bytes = Encoding.ASCII.GetBytes(command.Content);
					plc.WriteBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), bytes);
					return Result.SetSuccess(0, Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Wchar_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Wchar_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Rstring(Command command)
		{
			try
			{
				lock (_locker)
				{
					byte[] array = new byte[2];
					array = plc.ReadBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), array.Length);
					if (array[0] == 0 || array[0] == byte.MaxValue)
					{
						return Result.SetErr(ErrCode.SiemensPLCComm_Rstring_Condition_PLCDataTypeIsNotString, "Value in plc is not string type");
					}
					byte[] array2 = new byte[array[1]];
					array2 = plc.ReadBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address) + 2, array2.Length);
					return Result.SetSuccess(array2);
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Rstring_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Rstring_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		protected override Result Wstring(Command command)
		{
			try
			{
				lock (_locker)
				{
					List<byte> list = Encoding.ASCII.GetBytes(command.Content).ToList();
					if (list.Count > 254)
					{
						return Result.SetErr(ErrCode.SiemensPLCComm_Wstring_Condition_StringsLengthLongerThanPLCStringType, "String length is too long than plc defined");
					}
					int count = list.Count;
					list.Insert(0, (byte)count);
					list.Insert(0, 254);
					plc.WriteBytes((DataType)command.Area, command.Db_Number, int.Parse(command.Db_Address), list.ToArray());
					return Result.SetSuccess(0, Encoding.UTF8.GetBytes("1"));
				}
			}
			catch (PlcException ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.SiemensPLCComm_Wstring_Exception_SystemException, ex.ToString());
				base.LostConnect = true;
				return Result.SetErr(ErrCode.SiemensPLCComm_Wstring_Exception_SystemException, ex.ErrorCode.ToString());
			}
		}

		private byte[] GetPLCStringByteArray(string str)
		{
			byte[] bytes = Encoding.Default.GetBytes(str);
			return new byte[2]
			{
				Convert.ToByte(254),
				Convert.ToByte(str.Length)
			}.Concat(bytes).ToArray();
		}
	}
	public class TcpClientComm : IDevice, INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevID>k__BackingField;

		private TcpClient client;

		private string ip;

		private int port;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BindIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevDescription>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommnuicationType <CommnuicationType>k__BackingField;

		private bool isOpen = false;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <LostConnect>k__BackingField;

		private object _locker = new object();

		public string DevID
		{
			[CompilerGenerated]
			get
			{
				return <DevID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DevID>k__BackingField, value, StringComparison.Ordinal))
				{
					<DevID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DevID);
				}
			}
		}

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

		public int BindIndex
		{
			[CompilerGenerated]
			get
			{
				return <BindIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BindIndex>k__BackingField != value)
				{
					<BindIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BindIndex);
				}
			}
		}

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

		public bool IsOpen => isOpen;

		public bool LostConnect
		{
			[CompilerGenerated]
			get
			{
				return <LostConnect>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<LostConnect>k__BackingField != value)
				{
					<LostConnect>k__BackingField = value;
					OnLostConnectChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LostConnect);
				}
			}
		}

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		event IDevice.LostConnectEventHandler IDevice.OnLostConnect
		{
			add
			{
				OnLostConnect += value;
			}
			remove
			{
				OnLostConnect -= value;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public virtual bool CommnuicationOpen()
		{
			lock (_locker)
			{
				if (!isOpen)
				{
					client = new TcpClient();
					client.SendTimeout = 1000;
					client.ReceiveTimeout = 10;
					IAsyncResult asyncResult = client.BeginConnect(ip, port, null, null);
					asyncResult.AsyncWaitHandle.WaitOne(2000, exitContext: true);
					if (!asyncResult.IsCompleted)
					{
						return false;
					}
					isOpen = client.Connected;
				}
				return isOpen;
			}
		}

		public virtual bool CommnuicationClose()
		{
			lock (_locker)
			{
				try
				{
					if (isOpen)
					{
						client.Close();
					}
					isOpen = client.Connected;
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.TcpClientComm_CommnuicationClose_Commnuication_CloseDeviceException, "Device[" + DevName + "] close failed\r\n" + ex.ToString());
				}
				return !isOpen;
			}
		}

		public virtual Result CommnuicationCreate(Device dev)
		{
			lock (_locker)
			{
				try
				{
					DevID = dev.BlockId;
					DevName = dev.DevName;
					DevDescription = dev.DevDescription;
					CommnuicationType = dev.CommnuicationType;
					client = new TcpClient();
					client.SendTimeout = 1000;
					client.ReceiveTimeout = 10;
					ip = dev.IP;
					port = dev.Port.GetValueOrDefault();
					IAsyncResult asyncResult = client.BeginConnect(dev.IP, dev.Port.GetValueOrDefault(), null, null);
					asyncResult.AsyncWaitHandle.WaitOne(2000, exitContext: true);
					if (!asyncResult.IsCompleted)
					{
						return Result.SetErr(ErrCode.TcpClientComm_CommnuicationCreate_Commnuication_CreateDeviceException, "Device[" + DevName + "] is connect failed");
					}
					isOpen = client.Connected;
					return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.TcpClientComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + DevName + "] create failed\r\n" + ex.ToString());
					return Result.SetErr(ErrCode.TcpClientComm_CommnuicationCreate_Exception_CreateDeviceException, "Device[" + DevName + "] create failed\r\n" + ex.Message);
				}
			}
		}

		public virtual Result Send(Command command, CancellationTokenSource token = null)
		{
			lock (_locker)
			{
				try
				{
					if (!client.Client.Connected)
					{
						isOpen = false;
						if (!CommnuicationOpen())
						{
							return Result.SetErr(ErrCode.TcpClientComm_CommnuicationCreate_Commnuication_CreateDeviceException, $"Command[ {command.CommandName} ], device[ {DevName} ] is connect failed");
						}
					}
					string text = FormatQualifier(command);
					if (client.Available > 0)
					{
						client.Client.Receive(new byte[1024], SocketFlags.None);
					}
					string text2 = command.SendFormat.ToUpper();
					string text3 = text2;
					int num;
					if (!(text3 == "BYTE"))
					{
						if (!(text3 == "STRING"))
						{
						}
						num = client.Client.Send(Encoding.ASCII.GetBytes(text));
					}
					else
					{
						num = client.Client.Send(DataTools.HexStringToByteArray(text));
					}
					if (num > 0)
					{
						if (command.Variables.Count > 0)
						{
							Result result = Received(command.Timeout);
							if (!result.IsSuccess)
							{
								return Result.SetErr(result.ErrCode, $"Command[ {command.CommandName} ], Device[ {DevName} ] receive data failed, command detail[ {command.Content} ]\r\n{result.Msg}");
							}
							return result;
						}
						return Result.SetSuccess();
					}
					return Result.SetErr(ErrCode.TcpClientComm_Send_Commnuication_SendMessageFailed, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed");
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.TcpClientComm_Send_Exception_SendMessageException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex.ToString()}");
					LostConnect = true;
					return Result.SetErr(ErrCode.TcpClientComm_CommnuicationCreate_Exception_CreateDeviceException, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{ex.Message}");
				}
			}
		}

		public virtual Result Received(int timeout = 1000)
		{
			List<byte> list = new List<byte>();
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Restart();
			while (stopwatch.ElapsedMilliseconds <= timeout)
			{
				if (client.Available <= 0)
				{
					if (list.Count > 0)
					{
						break;
					}
					continue;
				}
				try
				{
					while (true)
					{
						byte[] array = new byte[1024];
						int num = client.Client.Receive(array, SocketFlags.None);
						if (num <= 0)
						{
							break;
						}
						byte[] array2 = new byte[num];
						Array.Copy(array, 0, array2, 0, num);
						list.AddRange(array2);
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.TcpClientComm_Received_Exception_ReceiveException, ex.ToString());
				}
			}
			if (list.Count > 0)
			{
				return Result.SetSuccess(list.ToArray());
			}
			return Result.SetErr(ErrCode.TcpClientComm_Received_Commnuication_ReceiveTimeout, "Timeout");
		}

		public virtual void Receive()
		{
			List<byte> list = new List<byte>();
			while (client.Available > 0 && isOpen)
			{
				try
				{
					while (true)
					{
						byte[] array = new byte[1024];
						int num = client.Client.Receive(array, SocketFlags.None);
						if (num <= 0)
						{
							break;
						}
						byte[] array2 = new byte[num];
						Array.Copy(array, 0, array2, 0, num);
						list.AddRange(array2);
					}
				}
				catch (Exception ex)
				{
					DataTools.SaveDebugModeToDisk(ErrCode.TcpClientComm_Received_Exception_ReceiveException, ex.ToString());
				}
			}
			if (list.Count > 0)
			{
				OnDataReceived(list.ToArray());
				list.Clear();
			}
		}

		public void OnDataReceived(byte[] data)
		{
			if (this.DataReceived != null)
			{
				this.DataReceived(this, data);
			}
		}

		private string FormatQualifier(Command cmd)
		{
			return cmd.AppendQualifier switch
			{
				AppendQualifier.LF => cmd.Content + "\n", 
				AppendQualifier.CR_LF => cmd.Content + "\r\n", 
				_ => cmd.Content, 
			};
		}

		public void DevLostConnect()
		{
			this.OnLostConnect?.Invoke(this);
		}

		private void OnLostConnectChanged()
		{
			DevLostConnect();
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class UdpClientComm : IDevice, INotifyPropertyChanged
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevID>k__BackingField;

		private Socket client;

		private string remoteIP;

		private int port;

		private EndPoint remoteEndPoint;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevName>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int <BindIndex>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string <DevDescription>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private CommnuicationType <CommnuicationType>k__BackingField;

		private bool isOpen = false;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool <LostConnect>k__BackingField;

		public string DevID
		{
			[CompilerGenerated]
			get
			{
				return <DevID>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (!string.Equals(<DevID>k__BackingField, value, StringComparison.Ordinal))
				{
					<DevID>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.DevID);
				}
			}
		}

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

		public int BindIndex
		{
			[CompilerGenerated]
			get
			{
				return <BindIndex>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<BindIndex>k__BackingField != value)
				{
					<BindIndex>k__BackingField = value;
					<>OnPropertyChanged(<>PropertyChangedEventArgs.BindIndex);
				}
			}
		}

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

		public bool IsOpen => isOpen;

		public bool LostConnect
		{
			[CompilerGenerated]
			get
			{
				return <LostConnect>k__BackingField;
			}
			[CompilerGenerated]
			set
			{
				if (<LostConnect>k__BackingField != value)
				{
					<LostConnect>k__BackingField = value;
					OnLostConnectChanged();
					<>OnPropertyChanged(<>PropertyChangedEventArgs.LostConnect);
				}
			}
		}

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		event IDevice.LostConnectEventHandler IDevice.OnLostConnect
		{
			add
			{
				OnLostConnect += value;
			}
			remove
			{
				OnLostConnect -= value;
			}
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[field: NonSerialized]
		public event PropertyChangedEventHandler PropertyChanged;

		public bool CommnuicationClose()
		{
			try
			{
				if (isOpen)
				{
					client.Close();
				}
				isOpen = false;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.UdpClientComm_CommnuicationClose_Commnuication_CloseDeviceException, ex.ToString());
			}
			return !isOpen;
		}

		public Result CommnuicationCreate(Device dev)
		{
			try
			{
				DevID = dev.BlockId;
				DevName = dev.DevName;
				DevDescription = dev.DevDescription;
				CommnuicationType = dev.CommnuicationType;
				remoteIP = dev.RemoteIP;
				port = dev.Port.GetValueOrDefault();
				client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
				remoteEndPoint = new IPEndPoint(IPAddress.Parse(remoteIP), port);
				return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.UdpClientComm_CommnuicationCreate_Commnuication_CreateDeviceException, "Device[" + DevName + "] create failed\r\n" + ex.ToString());
				return Result.SetErr(ErrCode.UdpClientComm_CommnuicationCreate_Commnuication_CreateDeviceException, "Device[" + DevName + "] create failed\r\n" + ex.Message);
			}
		}

		public bool CommnuicationOpen()
		{
			isOpen = true;
			remoteEndPoint = new IPEndPoint(IPAddress.Parse(remoteIP), port);
			return isOpen;
		}

		public void Receive()
		{
			throw new NotImplementedException();
		}

		public Result Send(Command command, CancellationTokenSource token = null)
		{
			try
			{
				string sendFormat = command.SendFormat;
				string text = sendFormat;
				int num;
				if (!(text == "BYTE"))
				{
					if (!(text == "STRING"))
					{
					}
					num = client.SendTo(Encoding.ASCII.GetBytes(command.Content), remoteEndPoint);
				}
				else
				{
					num = client.SendTo(DataTools.HexStringToByteArray(command.Content), remoteEndPoint);
				}
				if (num > 0)
				{
					if (command.Variables.Count > 0)
					{
						return Received(command.Timeout);
					}
					return Result.SetSuccess();
				}
				return Result.SetErr(ErrCode.UdpClientComm_Send_Commnuication_SendMessageFailed, "Send message[" + command.Content + "] failed", command.Content);
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.UdpClientComm_Send_Exception_SendMessageException, ex.ToString());
				return Result.SetErr(ErrCode.UdpClientComm_Send_Exception_SendMessageException, ex.Message);
			}
		}

		public virtual Result Received(int timeout)
		{
			List<byte> list = new List<byte>();
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Restart();
			while (client.Available > 0 || stopwatch.ElapsedMilliseconds <= timeout)
			{
				try
				{
					EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
					byte[] array = new byte[1024];
					Thread.Sleep(10);
					int num = client.ReceiveFrom(array, ref remoteEP);
					byte[] array2 = new byte[num];
					Array.Copy(array, 0, array2, 0, num);
					list.AddRange(array2);
				}
				catch
				{
				}
			}
			if (list.Count > 0)
			{
				return Result.SetSuccess(list.ToArray());
			}
			return Result.SetErr(ErrCode.UdpClientComm_Received_Commnuication_ReceiveTimeout, "Timeout");
		}

		public void DevLostConnect()
		{
			this.OnLostConnect?.Invoke(this);
		}

		private void OnLostConnectChanged()
		{
			DevLostConnect();
		}

		[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
		[DebuggerNonUserCode]
		protected void <>OnPropertyChanged(PropertyChangedEventArgs eventArgs)
		{
			this.PropertyChanged?.Invoke(this, eventArgs);
		}
	}
	public class VectorCanComm : IDevice
	{
		private bool isOpen = false;

		private object _locker = new object();

		private CancellationTokenSource cancellationToken;

		private XLDefine.XL_HardwareType hwType;

		private XLDriver xlDriver = new XLDriver();

		private uint hwIndex = 0u;

		private uint hwChanel = 0u;

		private int portHandle = -1;

		private int eventHandle = -1;

		private ulong accessMask;

		private ulong permissionMask;

		private uint baudRate;

		private CancellationTokenSource tokenSource;

		public string DevID { get; set; }

		public string DevName { get; set; }

		public int BindIndex { get; set; }

		public string DevDescription { get; set; }

		public CommnuicationType CommnuicationType { get; set; }

		public bool IsOpen => isOpen;

		public bool LostConnect { get; set; }

		public UDS_Vector UDSService { get; set; }

		public event IDevice.DataReceivedEventHandler DataReceived;

		public event IDevice.LostConnectEventHandler OnLostConnect;

		event IDevice.LostConnectEventHandler IDevice.OnLostConnect
		{
			add
			{
				OnLostConnect += value;
			}
			remove
			{
				OnLostConnect -= value;
			}
		}

		public bool CommnuicationClose()
		{
			if (IsOpen)
			{
				try
				{
					if (xlDriver.XL_ClosePort(portHandle) != 0)
					{
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "CommnuicationClose",
							Content = "XL_ClosePort failed",
							LogType = LogType.SystemError
						});
						return false;
					}
					cancellationToken.Cancel();
					isOpen = false;
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationClose",
						Content = DevName + " Close successfully",
						LogType = LogType.SystemInfo
					});
				}
				catch (Exception ex)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationClose",
						Content = ex.ToString(),
						LogType = LogType.SystemError
					});
				}
			}
			return !isOpen;
		}

		public Result CommnuicationCreate(Device cfg)
		{
			try
			{
				DevID = cfg.BlockId;
				DevName = cfg.DevName;
				DevDescription = cfg.DevDescription;
				CommnuicationType = cfg.CommnuicationType;
				baudRate = Convert.ToUInt32(cfg.BaudRate);
				tokenSource = new CancellationTokenSource();
				return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "CommnuicationCreate",
					Content = ex.ToString(),
					LogType = LogType.SystemError
				});
				return Result.SetErr(ErrCode.VectorCanComm_CommnuicationCreate_Commnuication_CreateException, ex.ToString());
			}
		}

		public bool CommnuicationOpen()
		{
			try
			{
				if (xlDriver.XL_OpenDriver() != 0)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationOpen",
						Content = "XL_OpenDriver failed",
						LogType = LogType.SystemError
					});
					return false;
				}
				string friendlyName = AppDomain.CurrentDomain.FriendlyName;
				uint appChannel = hwChanel;
				uint hwChannel = hwChanel;
				uint num = hwIndex;
				if (xlDriver.XL_GetApplConfig(friendlyName, appChannel, ref hwType, ref num, ref hwChannel, XLDefine.XL_BusTypes.XL_BUS_TYPE_CAN) != 0)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationOpen",
						Content = "XL_GetApplConfig failed",
						LogType = LogType.SystemInfo
					});
					return false;
				}
				if (hwType == XLDefine.XL_HardwareType.XL_HWTYPE_NONE)
				{
					if (xlDriver.XL_SetApplConfig(friendlyName, appChannel, hwType, hwIndex, hwChanel, XLDefine.XL_BusTypes.XL_BUS_TYPE_CAN) != 0)
					{
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "CommnuicationOpen",
							Content = "XL_SetApplConfig 1st failed",
							LogType = LogType.SystemError
						});
						return false;
					}
					if (xlDriver.XL_GetApplConfig(friendlyName, appChannel, ref hwType, ref num, ref hwChannel, XLDefine.XL_BusTypes.XL_BUS_TYPE_CAN) != 0)
					{
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "CommnuicationOpen",
							Content = "XL_GetApplConfig 2nd failed",
							LogType = LogType.SystemError
						});
						return false;
					}
					if (hwType == XLDefine.XL_HardwareType.XL_HWTYPE_NONE)
					{
						LoggerAsync.Instances.InsertLogQueue(new LogInfo
						{
							Method = "CommnuicationOpen",
							Content = "XL_SetApplConfig 2nd failed",
							LogType = LogType.SystemError
						});
						return false;
					}
				}
				accessMask = xlDriver.XL_GetChannelMask(hwType, (int)hwIndex, (int)hwChanel);
				permissionMask = accessMask;
				if (xlDriver.XL_OpenPort(ref portHandle, friendlyName, accessMask, ref permissionMask, 1024u, XLDefine.XL_InterfaceVersion.XL_INTERFACE_VERSION_V3, XLDefine.XL_BusTypes.XL_BUS_TYPE_CAN) != 0)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationOpen",
						Content = "XL_OpenPort failed",
						LogType = LogType.SystemError
					});
					return false;
				}
				if (xlDriver.XL_CanRequestChipState(portHandle, accessMask) != 0)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationOpen",
						Content = "XL_CanRequestChipState failed",
						LogType = LogType.SystemError
					});
					return false;
				}
				if (xlDriver.XL_CanSetChannelBitrate(portHandle, accessMask, baudRate) != 0)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationOpen",
						Content = "XL_CanSetChannelBitrate failed",
						LogType = LogType.SystemError
					});
					return false;
				}
				if (xlDriver.XL_SetNotification(portHandle, ref eventHandle, 1) != 0)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationOpen",
						Content = "XL_SetNotification failed",
						LogType = LogType.SystemError
					});
					return false;
				}
				if (xlDriver.XL_FlushReceiveQueue(portHandle) != 0)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationOpen",
						Content = "XL_FlushReceiveQueue failed",
						LogType = LogType.SystemError
					});
					return false;
				}
				if (xlDriver.XL_ResetClock(portHandle) != 0)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationOpen",
						Content = "XL_ResetClock failed",
						LogType = LogType.SystemError
					});
					return false;
				}
				if (xlDriver.XL_ActivateChannel(portHandle, accessMask, XLDefine.XL_BusTypes.XL_BUS_TYPE_CAN, XLDefine.XL_AC_Flags.XL_ACTIVATE_NONE) != 0)
				{
					LoggerAsync.Instances.InsertLogQueue(new LogInfo
					{
						Method = "CommnuicationOpen",
						Content = "XL_ActivateChannel failed",
						LogType = LogType.SystemError
					});
					return false;
				}
				isOpen = true;
				cancellationToken = new CancellationTokenSource();
				UDSService = new UDS_Vector(DevName);
				Task.Factory.StartNew(Receive, cancellationToken.Token);
				return isOpen;
			}
			catch (Exception ex)
			{
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "CommnuicationOpen",
					Content = ex.ToString(),
					LogType = LogType.SystemError
				});
				return isOpen;
			}
		}

		public void Receive()
		{
			XLClass.XLcanRxEvent canRxEvent = new XLClass.XLcanRxEvent();
			XLDefine.WaitResults waitResults = XLDefine.WaitResults.WAIT_OBJECT_0;
			while (isOpen && !tokenSource.IsCancellationRequested)
			{
				waitResults = (XLDefine.WaitResults)WaitForSingleObject(eventHandle, 300);
				if (waitResults != XLDefine.WaitResults.WAIT_TIMEOUT && xlDriver.XL_CanReceive(portHandle, ref canRxEvent) == XLDefine.XL_Status.XL_SUCCESS && canRxEvent.tag == XLDefine.XL_CANFD_RX_EventTags.XL_CAN_EV_TAG_RX_OK && (int)canRxEvent.tagData.canRxOkMsg.dlc > 0)
				{
				}
			}
		}

		public Result Send(Command command, CancellationTokenSource token = null)
		{
			lock (_locker)
			{
				XLClass.xl_event xl_event = new XLClass.xl_event();
				try
				{
					xl_event.tagData.can_Msg.id = Convert.ToUInt32(command.RequestID, 16);
				}
				catch
				{
					return Result.SetErr(ErrCode.VectorCanComm_Send_Commnuication_ConvertFrameIdFailed, "CANID : [" + command.RequestID + "] error");
				}
				if (xl_event.tagData.can_Msg.id > 2047)
				{
					xl_event.tagData.can_Msg.id |= 2147483648u;
				}
				if (command.Content.Split(" ").Length < 8)
				{
					for (int i = 0; i < 8 - command.Content.Split(" ").Length; i++)
					{
						command.Content = command.Content + " " + command.Conver;
					}
				}
				List<byte> list = new List<byte>();
				MatchCollection matchCollection = Regex.Matches(command.Content, "(?i)[\\da-f]{2}");
				foreach (Match item in matchCollection)
				{
					list.Add(byte.Parse(item.Value, NumberStyles.HexNumber));
				}
				byte[] array = list.ToArray();
				xl_event.tagData.can_Msg.dlc = (byte)array.Length;
				for (int j = 0; j < array.Length; j++)
				{
					xl_event.tagData.can_Msg.data[j] = array[j];
				}
				xl_event.tag = XLDefine.XL_EventTags.XL_TRANSMIT_MSG;
				if (xlDriver.XL_CanTransmit(portHandle, accessMask, xl_event) != 0)
				{
					return Result.SetErr(ErrCode.VectorCanComm_Send_Commnuication_SendMessageFailed, "Send command: " + command.Content + " error");
				}
				return Result.SetSuccess(null, ErrCode.Success, "Send command: " + command.Content);
			}
		}

		public void DevLostConnect()
		{
			this.OnLostConnect?.Invoke(this);
		}

		public byte[] Recentvalue(string key)
		{
			return UDSService.FrameCache.GetOrAdd(key, new byte[1]);
		}

		public List<byte[]> Recentvalues(List<string> keys)
		{
			return keys.Select((string x) => UDSService.FrameCache.GetOrAdd(x, new byte[1])).ToList();
		}

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern int WaitForSingleObject(int handle, int timeOut);
	}
	public class ZLGCanComm : IDevice
	{
		public delegate void CanFrameReceivedEeventHandler(ZCAN_Receive_Data frame);

		public delegate void CanFDFrameReceivedEeventHandler(ZCAN_ReceiveFD_Data frame);

		public delegate void UnifiedDiagnosticServicesEventHandler(FrameView view);

		private const int STATUS_OK = 1;

		private bool isOpen = false;

		private ZCAN_DEVICE zCAN_DEVICE;

		public uint device_index_ = 0u;

		private uint channel_index_ = 0u;

		private bool isNetCan = false;

		private bool isPcieCanfd = false;

		private bool isUsbCanfd = false;

		private bool isCanFd = false;

		private Device _cfg = null;

		protected BackgroundWorker BackgroundWorkerReceive = new BackgroundWorker
		{
			WorkerSupportsCancellation = true
		};

		public string DevID { get; set; }

		public string DevName { get; set; }

		public int BindIndex { get; set; }

		public string DevDescription { get; set; }

		public CommnuicationType CommnuicationType { get; set; }

		public bool IsOpen => isOpen;

		public bool LostConnect { get; set; }

		public UDS_ZCAN UDSService { get; set; }

		public string CacheId => UDSService?.CacheId;

		public event IDevice.DataReceivedEventHandler DataReceived;

		event IDevice.DataReceivedEventHandler IDevice.DataReceived
		{
			add
			{
				DataReceived += value;
			}
			remove
			{
				DataReceived -= value;
			}
		}

		public event IDevice.LostConnectEventHandler OnLostConnect;

		event IDevice.LostConnectEventHandler IDevice.OnLostConnect
		{
			add
			{
				OnLostConnect += value;
			}
			remove
			{
				OnLostConnect -= value;
			}
		}

		public event CanFrameReceivedEeventHandler OnCanFrameReceived;

		public event CanFDFrameReceivedEeventHandler OnCanFDFrameReceived;

		public event UnifiedDiagnosticServicesEventHandler OnUnifiedDiagnosticServices;

		public virtual bool CommnuicationOpen()
		{
			try
			{
				Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], "0/set_device_tx_echo", Encoding.ASCII.GetBytes("1"));
				if (!BackgroundWorkerReceive.IsBusy)
				{
					if (Method.ZCAN_StartCAN(GlobalCanDevice.Channel_Handle_s[DevID]) != 1)
					{
						return false;
					}
					BackgroundWorkerReceive.DoWork += Receive;
					BackgroundWorkerReceive.RunWorkerCompleted += BackgroundWorkerReceive_Completed;
					UDSService = new UDS_ZCAN(DevName, GlobalCanDevice.Channel_Handle_s[DevID]);
					BackgroundWorkerReceive.RunWorkerAsync();
				}
				isOpen = true;
				return IsOpen;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ZLGCanComm_CommnuicationOpen_Commnuication_StartDeviceException, "Device[" + DevName + "] is connect failed\r\n" + ex.ToString());
				return false;
			}
		}

		public virtual bool CommnuicationClose()
		{
			try
			{
				try
				{
					UDSService.Cancel();
				}
				catch
				{
				}
				try
				{
					BackgroundWorkerReceive.CancelAsync();
				}
				catch
				{
				}
				isOpen = false;
				Method.ZCAN_ResetCAN(GlobalCanDevice.Channel_Handle_s[DevID]);
				try
				{
					Marshal.FreeHGlobal(GlobalCanDevice.Channel_Handle_s[DevID]);
				}
				catch
				{
				}
				GlobalCanDevice.Channel_Handle_s.Remove(DevID);
				if (isNetCan)
				{
					GlobalCanDevice.Device_Handle_s.Remove(device_index_);
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ZLGCanComm_CommnuicationClose_Commnuication_CloseDeviceException, "Device[ " + DevName + " ] close failed\r\n" + ex.ToString());
			}
			return !isOpen;
		}

		public virtual Result CommnuicationCreate(Device cfg)
		{
			DevID = cfg.BlockId;
			DevName = cfg.DevName;
			DevDescription = cfg.DevDescription;
			CommnuicationType = cfg.CommnuicationType;
			zCAN_DEVICE = cfg.ZCAN_DEVICE.GetValueOrDefault();
			device_index_ = cfg.DvIndex.GetValueOrDefault(0u);
			if (!GlobalCanDevice.Device_Handle_s.ContainsKey(device_index_))
			{
				IntPtr intPtr = Method.ZCAN_OpenDevice((uint)zCAN_DEVICE, cfg.DvIndex.Value, 0u);
				if (intPtr == IntPtr.Zero)
				{
					return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_OpenDeviceException, "Device[ " + DevName + " ] create failed, please check config parameter.", DevName);
				}
				GlobalCanDevice.Device_Handle_s.Add(device_index_, intPtr);
			}
			channel_index_ = cfg.ChIndex.Value;
			_cfg = cfg;
			isNetCan = new List<ZCAN_DEVICE>
			{
				ZCAN_DEVICE.ZCAN_CANETTCP,
				ZCAN_DEVICE.ZCAN_WIFICAN_TCP,
				ZCAN_DEVICE.ZCAN_CANFDNET_TCP,
				ZCAN_DEVICE.ZCAN_CANFDWIFI_TCP,
				ZCAN_DEVICE.ZCAN_CANFDNET_400U_TCP,
				ZCAN_DEVICE.ZCAN_CANFDNET_100U_TCP,
				ZCAN_DEVICE.ZCAN_CANFDNET_TCP,
				ZCAN_DEVICE.ZCAN_CANFDNET_800U_TCP,
				ZCAN_DEVICE.ZCAN_CANETE,
				ZCAN_DEVICE.ZCAN_WIFICAN_UDP,
				ZCAN_DEVICE.ZCAN_CANFDNET_200U_UDP,
				ZCAN_DEVICE.ZCAN_CANFDWIFI_UDP,
				ZCAN_DEVICE.ZCAN_CANFDNET_400U_UDP,
				ZCAN_DEVICE.ZCAN_CANFDNET_100U_UDP,
				ZCAN_DEVICE.ZCAN_CANFDNET_200U_UDP,
				ZCAN_DEVICE.ZCAN_CANFDNET_800U_UDP
			}.Contains(zCAN_DEVICE);
			isPcieCanfd = new List<ZCAN_DEVICE>
			{
				ZCAN_DEVICE.ZCAN_PCIE_CANFD_100U,
				ZCAN_DEVICE.ZCAN_PCIE_CANFD_200U,
				ZCAN_DEVICE.ZCAN_PCIE_CANFD_400U,
				ZCAN_DEVICE.ZCAN_PCIE_CANFD_200U_EX
			}.Contains(zCAN_DEVICE);
			isUsbCanfd = new List<ZCAN_DEVICE>
			{
				ZCAN_DEVICE.ZCAN_USBCANFD_200U,
				ZCAN_DEVICE.ZCAN_USBCANFD_100U,
				ZCAN_DEVICE.ZCAN_USBCANFD_MINI
			}.Contains(zCAN_DEVICE);
			if (isNetCan)
			{
				if (new List<ZCAN_DEVICE>
				{
					ZCAN_DEVICE.ZCAN_CANETTCP,
					ZCAN_DEVICE.ZCAN_WIFICAN_TCP,
					ZCAN_DEVICE.ZCAN_CANFDNET_TCP,
					ZCAN_DEVICE.ZCAN_CANFDWIFI_TCP,
					ZCAN_DEVICE.ZCAN_CANFDNET_400U_TCP,
					ZCAN_DEVICE.ZCAN_CANFDNET_100U_TCP,
					ZCAN_DEVICE.ZCAN_CANFDNET_TCP,
					ZCAN_DEVICE.ZCAN_CANFDNET_800U_TCP
				}.Contains(zCAN_DEVICE))
				{
					int num = Convert.ToInt32(NETMODE.TCP_CLIENT);
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/work_mode", Encoding.ASCII.GetBytes(num.ToString())) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetWorkModelException, "Device[ " + DevName + " ] failed to set the work mode");
					}
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/ip", Encoding.ASCII.GetBytes(_cfg.RemoteAddress)) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetRemoteAddressException, "Device[ " + DevName + " ] failed to set the remote address");
					}
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/work_port", Encoding.ASCII.GetBytes(_cfg.RemotePort)) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetRemotePortException, "Device[ " + DevName + " ] failed to set the remote port");
					}
				}
				else
				{
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/local_port", Encoding.ASCII.GetBytes(_cfg.LocalPort)) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetLocalAddressException, "Device[ " + DevName + " ] failed to set the local port");
					}
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/ip", Encoding.ASCII.GetBytes(_cfg.RemoteAddress)) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetRemoteAddressException, "Device[ " + DevName + " ] failed to set the remote address");
					}
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/work_port", Encoding.ASCII.GetBytes(_cfg.RemotePort)) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetRemotePortException, "Device[ " + DevName + " ] failed to set the remote port");
					}
				}
			}
			else
			{
				if (isUsbCanfd && Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/canfd_standard", Encoding.ASCII.GetBytes(((int)_cfg.Standard.GetValueOrDefault(STANDARD.CANFD_ISO)).ToString())) != 1)
				{
					return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetCANFDStandardException, "Device[ " + DevName + " ] failed to set the canfd_standard");
				}
				if (!isCanFd)
				{
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/baud_rate", Encoding.ASCII.GetBytes(_cfg.BaudRate?.ToString())) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetBaudRateException, "Device[ " + DevName + " ] failed to set the baud_rate");
					}
				}
				else
				{
					if (new List<ZCAN_DEVICE>
					{
						ZCAN_DEVICE.ZCAN_USBCANFD_200U,
						ZCAN_DEVICE.ZCAN_PCIE_CANFD_400U,
						ZCAN_DEVICE.ZCAN_PCIE_CANFD_200U_EX
					}.Contains(zCAN_DEVICE) && Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/set_device_recv_merge", Encoding.ASCII.GetBytes("0")) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetRecvMergeException, "Device[ " + DevName + " ] failed to set the device_recv_merge, " + zCAN_DEVICE);
					}
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/canfd_abit_baud_rate", Encoding.ASCII.GetBytes(_cfg.AdBaudrate)) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetAbitBaudRateException, "Device[ " + DevName + " ] failed to set the canfd_abit_baud_rate");
					}
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/canfd_dbit_baud_rate", Encoding.ASCII.GetBytes(_cfg.DdBaudrate)) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_SetDbitBaudRateException, "Device[ " + DevName + " ] failed to set the canfd_dbit_baud_rate");
					}
				}
			}
			ZCAN_CHANNEL_INIT_CONFIG structure = default(ZCAN_CHANNEL_INIT_CONFIG);
			if (!isNetCan)
			{
				structure.canfd.mode = 0;
				if (isCanFd)
				{
					structure.can_type = 1u;
					if (isPcieCanfd)
					{
						structure.can.filter = 0;
						structure.can.acc_code = 0u;
						structure.can.acc_mask = uint.MaxValue;
						structure.can.mode = 0;
					}
				}
				else
				{
					structure.can_type = 0u;
					structure.can.filter = 0;
					structure.can.acc_code = 0u;
					structure.can.acc_mask = uint.MaxValue;
					structure.can.mode = 0;
				}
			}
			IntPtr intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			Marshal.StructureToPtr(structure, intPtr2, fDeleteOld: true);
			IntPtr intPtr3 = Method.ZCAN_InitCAN(GlobalCanDevice.Device_Handle_s[device_index_], channel_index_, intPtr2);
			Marshal.FreeHGlobal(intPtr2);
			if (intPtr3 == IntPtr.Zero)
			{
				return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_InitCANException, "Device[ " + DevName + " ] failed to init the device");
			}
			GlobalCanDevice.Channel_Handle_s.Add(DevID, intPtr3);
			if (isUsbCanfd)
			{
				if (_cfg.Resistance.GetValueOrDefault() == RESISTANCE.ENABLE && Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/initenal_resistance", Encoding.ASCII.GetBytes("1")) != 1)
				{
					return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_InitenalResistanceException, "Device[ " + DevName + " ] failed to set the initenal_resistance");
				}
				if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/filter_clear", Encoding.ASCII.GetBytes("0")) != 1)
				{
					return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_FilterClearException, "Device[ " + DevName + " ] failed to set the filter_clear");
				}
				if (_cfg.Filter.GetValueOrDefault(FILTERING.FORBIDDEN_ENERGY) != FILTERING.FORBIDDEN_ENERGY)
				{
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/filter_mode", Encoding.ASCII.GetBytes(((int)_cfg.Filter.GetValueOrDefault()).ToString())) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_FilterModeException, "Device[ " + DevName + " ] failed to set the filter_mode");
					}
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/filter_start", Encoding.ASCII.GetBytes(_cfg.StartID)) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_FilterStartException, "Device[ " + DevName + " ] failed to set the filter_start");
					}
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/filter_end", Encoding.ASCII.GetBytes(_cfg.EndID)) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_FilterEndException, "Device[ " + DevName + " ] failed to set the filter_end");
					}
					if (Method.ZCAN_SetValue(GlobalCanDevice.Device_Handle_s[device_index_], $"{channel_index_}/filter_ack", Encoding.ASCII.GetBytes("0")) != 1)
					{
						return Result.SetErr(ErrCode.ZLGCanComm_CommnuicationCreate_Commnuication_FilterAskException, "Device[ " + DevName + " ] failed to set the filter_ack");
					}
				}
			}
			CommnuicationOpen();
			return Result.SetSuccess(this, ErrCode.Success, "Device[" + DevName + "] is created successfully");
		}

		public virtual void Receive(object sender, DoWorkEventArgs e)
		{
			try
			{
				while (isOpen && !BackgroundWorkerReceive.CancellationPending)
				{
					uint num = 0u;
					num = Method.ZCAN_GetReceiveNum(GlobalCanDevice.Channel_Handle_s[DevID], 1);
					if (num != 0)
					{
						int num2 = Marshal.SizeOf(typeof(ZCAN_ReceiveFD_Data));
						IntPtr intPtr = Marshal.AllocHGlobal((int)num * num2);
						num = Method.ZCAN_ReceiveFD(GlobalCanDevice.Channel_Handle_s[DevID], intPtr, num, 50);
						for (int i = 0; i < num; i++)
						{
							ZCAN_ReceiveFD_Data zCAN_ReceiveFD_Data = (ZCAN_ReceiveFD_Data)Marshal.PtrToStructure((IntPtr)((long)intPtr + i * num2), typeof(ZCAN_ReceiveFD_Data));
							UDSService.CacheFrameOrUDS(zCAN_ReceiveFD_Data);
							this.OnCanFDFrameReceived?.Invoke(zCAN_ReceiveFD_Data);
						}
						Marshal.FreeHGlobal(intPtr);
					}
					num = Method.ZCAN_GetReceiveNum(GlobalCanDevice.Channel_Handle_s[DevID], 0);
					if (num != 0)
					{
						int num3 = Marshal.SizeOf(typeof(ZCAN_Receive_Data));
						IntPtr intPtr2 = Marshal.AllocHGlobal((int)num * num3);
						num = Method.ZCAN_Receive(GlobalCanDevice.Channel_Handle_s[DevID], intPtr2, num, 50);
						for (int j = 0; j < num; j++)
						{
							ZCAN_Receive_Data zCAN_Receive_Data = (ZCAN_Receive_Data)Marshal.PtrToStructure((IntPtr)((long)intPtr2 + j * num3), typeof(ZCAN_Receive_Data));
							UDSService.CacheFrameOrUDS(zCAN_Receive_Data);
							this.OnCanFrameReceived?.Invoke(zCAN_Receive_Data);
						}
						Marshal.FreeHGlobal(intPtr2);
					}
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.ZLGCanComm_Receive_Commnuication_ReceiveException, ex.ToString());
			}
		}

		private void BackgroundWorkerReceive_Completed(object sender, RunWorkerCompletedEventArgs e)
		{
		}

		public virtual Result Send(Command command, CancellationTokenSource token = null)
		{
			uint frameId = Convert.ToUInt32(command.RequestID, 16);
			if (!command.IsUDS)
			{
				return UDSService.Transmit(frameId, UDSService.SplitData(command.Content)) ? Result.SetSuccess() : Result.SetErr(ErrCode.ZLGCanComm_Send_Commnuication_SendMessageFailed, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed");
			}
			Result result = new Result();
			switch (command.UDSServer)
			{
			case UDS.SERVER10:
				result = UDSService.DiagnosticSessionControl(command, token);
				break;
			case UDS.SERVER11:
				result = UDSService.ECUReset(command, token);
				break;
			case UDS.SERVER14:
				result = UDSService.ClearDiagnosticInfomation(command, token);
				break;
			case UDS.SERVER19:
				result = UDSService.ReadDTCInfomation(command, token);
				break;
			case UDS.SERVER22:
				result = UDSService.ReadMemoryByAddress(command, token);
				break;
			case UDS.SERVER27:
				result = UDSService.SecurityAccess(command, token);
				break;
			case UDS.SERVER2E:
				result = UDSService.WriteDataByIdentifier(command, token);
				break;
			case UDS.SERVER2F:
				result = UDSService.InputOutputControlByIdentifier(command, token);
				break;
			case UDS.SERVER31:
				result = UDSService.RoutioneControl(command, token);
				break;
			case UDS.SERVER34:
				result = UDSService.RequestDownload(command, token);
				break;
			case UDS.SERVER36:
				result = UDSService.TransferData(command, token);
				break;
			case UDS.PARSEFILES:
				result = UDSService.ParseFiles(command, token);
				break;
			default:
				return Result.SetErr(ErrCode.ZLGCanComm_Send_Condition_ServiceNotFound, $"Command[ {command.CommandName} ], Device[ {DevName} ] service {command.UDSServer.ToString()} not found");
			}
			if (!result.IsSuccess)
			{
				return Result.SetErr(result.ErrCode, $"Command[ {command.CommandName} ], Device[ {DevName} ] send message[ {command.Content} ] failed\r\n{result.Msg}");
			}
			return result;
		}

		public virtual Result QueryFrameData(string frameID, int timeout)
		{
			return UDSService.QueryFrameData(frameID, timeout);
		}

		public FrameView BuilderFrame(ZCAN_Receive_Data data)
		{
			return UDSService.BuilderFrame(data);
		}

		public FrameView BuilderFrame(ZCAN_ReceiveFD_Data data)
		{
			return UDSService.BuilderFrame(data);
		}

		public byte[] Recentvalue(string key)
		{
			return UDSService.FrameCache.GetOrAdd(key, new byte[1]);
		}

		public List<string> Recentvalues(List<string> keys)
		{
			return keys.Select((string x) => UDSService.FrameCache.GetOrAdd(x, new byte[1]).BytesToBytesStr()).ToList();
		}

		public void DevLostConnect()
		{
		}
	}
	public struct CANFD
	{
		public uint acc_code;

		public uint acc_mask;

		public uint abit_timing;

		public uint dbit_timing;

		public uint brp;

		public byte filter;

		public byte mode;

		public ushort pad;

		public uint reserved;
	}
	public struct ZCAN
	{
		public uint acc_code;

		public uint acc_mask;

		public uint reserved;

		public byte filter;

		public byte timing0;

		public byte timing1;

		public byte mode;
	}
	[StructLayout(LayoutKind.Explicit)]
	public struct ZCAN_CHANNEL_INIT_CONFIG
	{
		[FieldOffset(0)]
		public uint can_type;

		[FieldOffset(4)]
		public ZCAN can;

		[FieldOffset(4)]
		public CANFD canfd;
	}
	public struct ZCAN_Receive_Data
	{
		public can_frame frame;

		public ulong timestamp;
	}
	public struct ZCAN_ReceiveFD_Data
	{
		public canfd_frame frame;

		public ulong timestamp;
	}
	public struct can_frame
	{
		public uint can_id;

		public byte can_dlc;

		public byte __pad;

		public byte __res0;

		public byte __res1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public byte[] data;
	}
	public struct canfd_frame
	{
		public uint can_id;

		public byte len;

		public byte flags;

		public byte __res0;

		public byte __res1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] data;
	}
	public struct ZCAN_Transmit_Data
	{
		public can_frame frame;

		public uint transmit_type;
	}
	public struct ZCAN_TransmitFD_Data
	{
		public canfd_frame frame;

		public uint transmit_type;
	}
	public class Method
	{
		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern IntPtr ZCAN_OpenDevice(uint device_type, uint device_index, uint reserved);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_CloseDevice(IntPtr device_handle);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern IntPtr ZCAN_InitCAN(IntPtr device_handle, uint can_index, IntPtr pInitConfig);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_SetValue(IntPtr device_handle, string path, byte[] value);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_SetValue(IntPtr device_handle, string path, IntPtr value);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_StartCAN(IntPtr channel_handle);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_ResetCAN(IntPtr channel_handle);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_Transmit(IntPtr channel_handle, IntPtr pTransmit, uint len);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_TransmitFD(IntPtr channel_handle, IntPtr pTransmit, uint len);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_GetReceiveNum(IntPtr channel_handle, byte type);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_Receive(IntPtr channel_handle, IntPtr data, uint len, int wait_time = -1);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_ReceiveFD(IntPtr channel_handle, IntPtr data, uint len, int wait_time = -1);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCAN_ReadChannelErrInfo(IntPtr channel_handle, IntPtr pErrInfo);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern IntPtr GetIProperty(IntPtr device_handle);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern bool ZCLOUD_IsConnected();

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern void ZCLOUD_SetServerInfo(string httpAddr, ushort httpPort, string mqttAddr, ushort mqttPort);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCLOUD_ConnectServer(string username, string password);

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern uint ZCLOUD_DisconnectServer();

		[DllImport("zlgcan.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern IntPtr ZCLOUD_GetUserData();
	}
}
namespace Communication
{
	[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
	[GeneratedCode("PropertyChanged.Fody", "4.1.0.0")]
	[DebuggerNonUserCode]
	internal static class <>PropertyChangedEventArgs
	{
		internal static readonly PropertyChangedEventArgs BindIndex = new PropertyChangedEventArgs("BindIndex");

		internal static readonly PropertyChangedEventArgs CommnuicationType = new PropertyChangedEventArgs("CommnuicationType");

		internal static readonly PropertyChangedEventArgs DevDescription = new PropertyChangedEventArgs("DevDescription");

		internal static readonly PropertyChangedEventArgs DevID = new PropertyChangedEventArgs("DevID");

		internal static readonly PropertyChangedEventArgs DevName = new PropertyChangedEventArgs("DevName");

		internal static readonly PropertyChangedEventArgs IP = new PropertyChangedEventArgs("IP");

		internal static readonly PropertyChangedEventArgs isOpen = new PropertyChangedEventArgs("isOpen");

		internal static readonly PropertyChangedEventArgs IsOpen = new PropertyChangedEventArgs("IsOpen");

		internal static readonly PropertyChangedEventArgs LostConnect = new PropertyChangedEventArgs("LostConnect");

		internal static readonly PropertyChangedEventArgs Path = new PropertyChangedEventArgs("Path");

		internal static readonly PropertyChangedEventArgs PlcType = new PropertyChangedEventArgs("PlcType");

		internal static readonly PropertyChangedEventArgs Port = new PropertyChangedEventArgs("Port");

		internal static readonly PropertyChangedEventArgs Protocol = new PropertyChangedEventArgs("Protocol");

		internal static readonly PropertyChangedEventArgs Tags = new PropertyChangedEventArgs("Tags");
	}
}
internal class Communication_ProcessedByFody
{
	internal const string FodyVersion = "6.6.4.0";

	internal const string PropertyChanged = "4.1.0.0";
}
