using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using SystemPlatform.IServices;
using SystemPlatform.Services;
using SystemServices;
using SystemServices.ExtProgram.EIS;
using SystemServices.ExtServices;
using SystemServices.IServices;
using SystemServices.ProcessMethod;
using SystemServices.Services;
using Communication;
using Communication.CommunicationModel;
using DBUnit.DataBase;
using DBUnit.IDataBase;
using Entity;
using Entity.Config;
using Entity.ExtProgram.EIS;
using Entity.Models;
using Entity.Models.API;
using Entity.Models.API.DPCharge;
using Entity.Models.AttributeEntity;
using Entity.Models.BatteryTest;
using Entity.Models.Charge;
using Entity.Models.CustomModels.VF;
using Entity.Models.CustomModels.Volvo;
using Entity.Models.DataUpload;
using Entity.Models.HMI;
using Entity.Models.QueryCondition;
using Entity.Models.RequestModels;
using Entity.Models.TempModels;
using Entity.Table;
using Entity.TableExt.ComparisonTableExt;
using Logger;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.SignalR;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations | DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints | DebuggableAttribute.DebuggingModes.EnableEditAndContinue)]
[assembly: AssemblyCompany("Haosen Runbo Intelligent Equipment Changzhou Co.,Ltd.")]
[assembly: AssemblyProduct("Battery Test Platform")]
[assembly: AssemblyCopyright("Copyright ©  2014")]
[assembly: TargetFramework(".NETCoreApp,Version=v6.0", FrameworkDisplayName = ".NET 6.0")]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
[assembly: AssemblyVersion("1.0.0.247")]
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
namespace SystemPlatform
{
	public class Program
	{
		private static int HostPort { get; set; }

		private static bool UseHttps { get; set; }

		private static string PersonalInformationExchangeSyntax { get; set; }

		private static string Password { get; set; }

		public static void Main(string[] args)
		{
			IConfigurationRoot configurationRoot = new ConfigurationBuilder().Add(new JsonConfigurationSource
			{
				Path = "appsettings.json",
				ReloadOnChange = true
			}).Build();
			HostPort = configurationRoot.GetSection("LocalAddress").Get<LocalAddress>().Port;
			UseHttps = configurationRoot.GetSection("UseHttps").Get<bool>();
			if (UseHttps)
			{
				PersonalInformationExchangeSyntax = configurationRoot.GetSection("PersonalInformationExchangeSyntax").Get<string>();
				Password = configurationRoot.GetSection("Password").Get<string>();
			}
			DataTools.SetDefaultCulture(CultureInfo.InvariantCulture);
			CreateHostBuilder(args).Build().Run();
		}

		public static IHostBuilder CreateHostBuilder(string[] args)
		{
			return Host.CreateDefaultBuilder(args).UseWindowsService().ConfigureWebHostDefaults(delegate(IWebHostBuilder webBuilder)
			{
				webBuilder.UseStartup<Startup>();
				if (UseHttps)
				{
					webBuilder.ConfigureKestrel(delegate(WebHostBuilderContext context, KestrelServerOptions options)
					{
						options.ListenAnyIP(HostPort, delegate(ListenOptions listenOptions)
						{
							listenOptions.UseHttps(AppDomain.CurrentDomain.BaseDirectory + "\\" + PersonalInformationExchangeSyntax + ".pfx", Password ?? "");
						});
					});
				}
				else
				{
					webBuilder.UseUrls($"http://*:{HostPort}");
				}
			});
		}
	}
	public class Startup
	{
		public IConfiguration Configuration { get; }

		public Startup(IConfiguration configuration)
		{
			Configuration = configuration;
		}

		public void ConfigureServices(IServiceCollection services)
		{
			services.AddCors(delegate(CorsOptions options)
			{
				options.AddPolicy("CorsPolicy", delegate(CorsPolicyBuilder builder)
				{
					builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
				});
			});
			services.AddControllers();
			services.AddSingleton(services);
			services.RegisterSystemServices(Configuration);
			services.RegisterJWT(Configuration);
		}

		public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
		{
			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
			}
			else
			{
				app.UseExceptionHandler(delegate(IApplicationBuilder errors)
				{
					errors.Run(async delegate(HttpContext context)
					{
						Exception error = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;
						if (error != null)
						{
							DataTools.SaveDebugModeToDiskUnconditional(ErrCode.GlobalException, error.ToString());
							LoggerAsync.Instances.InsertLogQueue(new LogInfo
							{
								Method = "UseException",
								LogType = LogType.SystemError,
								Content = error.ToString()
							});
						}
					});
				});
			}
			app.UseRouting();
			app.UseCors();
			app.UseAuthentication();
			app.UseWebSockets(new WebSocketOptions
			{
				KeepAliveInterval = TimeSpan.FromSeconds(86400.0),
				ReceiveBufferSize = 10240
			});
			app.UseMiddleware<WebSocketService>(Array.Empty<object>());
			app.LoggerMiddleware();
			app.UseAuthorization();
			app.UseEndpoints(delegate(IEndpointRouteBuilder endpoints)
			{
				endpoints.MapControllers();
			});
			app.RunServices();
		}
	}
	public static class ServicesExtensions
	{
		public static IServiceCollection RegisterServices(this IServiceCollection services, List<SystemRegisterInfo> registers)
		{
			registers.ForEach(delegate(SystemRegisterInfo register)
			{
				Type type = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + register.Assembliy).GetType(register.FullName);
				if (type != null)
				{
					switch (register.LifeCycle)
					{
					case LifeCycle.Transient:
						services.AddTransient(type, (IServiceProvider t) => Activator.CreateInstance(type));
						break;
					case LifeCycle.Scoped:
						services.AddScoped(type, (IServiceProvider t) => Activator.CreateInstance(type));
						break;
					case LifeCycle.Singleton:
						services.AddSingleton(type, (IServiceProvider t) => Activator.CreateInstance(type));
						break;
					default:
						services.AddTransient(type, (IServiceProvider t) => Activator.CreateInstance(type));
						break;
					}
				}
			});
			return services;
		}

		public static IServiceCollection RegisterSystemServices(this IServiceCollection services, IConfiguration configuration)
		{
			ConstValue.ChargeSeries = configuration.GetSection("SysConfig").Get<SysConfig>().ChargeSeries;
			AppSettings.ChargeServiceAddress = configuration.GetSection("ChargeServiceAddress").Get<ChargeServiceAddress>();
			DbContext_MongoDB db = new DbContext_MongoDB(configuration.GetSection("Database").Get<DbConfig>().EolConnectionString);
			return services.AddSingleton<IDbContext, DbContext_MongoDB>((IServiceProvider m) => db).AddSingleton((IServiceProvider x) => new Temp_MySql(configuration.GetSection("Database").Get<DbConfig>().ChargeConnectionString)).AddSingleton(new LoggerAsync(db))
				.AddSingleton(new DeviceManage(db))
				.AddSingleton<IChannelService, ChannelService>()
				.AddSingleton<IBatteryTestService, BatteryTestService>()
				.AddSingleton<IBatteryChargeService, BatteryChargeService>()
				.AddSingleton<IHMIService, HMIService>()
				.AddSingleton<IGuidingProcessService, GuidingProcessService>()
				.AddSingleton<EIS01A_30TestService>()
				.AddScoped<IChannelService, ChannelService>()
				.AddScoped<ISystemCongfigService, SystemConfigService>()
				.AddScoped<ISystemLogService, SystemLogService>()
				.AddScoped<ISchemeService, SchemeService>()
				.AddScoped<IDataUploadService, DataUploadService>()
				.AddScoped<IUserService, UserService>()
				.AddScoped<IRoleService, RoleService>()
				.AddScoped<IDataReportService, DataReportService>()
				.AddScoped((IServiceProvider m) => configuration.GetSection("JwtConfig").Get<JwtConfig>())
				.AddScoped<IJwtService, JwtService>()
				.AddScoped<IExtProtocolService, OneEngineProtocolService>()
				.AddTransient<ICanService, CanService>()
				.AddTransient<IDebugService, DebugService>()
				.AddTransient<IDashBoardService, DashBoardService>();
		}

		public static void RunServices(this IApplicationBuilder app)
		{
			IDbContext db = app.ApplicationServices.GetService<IDbContext>();
			if (db == null)
			{
				return;
			}
			try
			{
				AppSettings.SetDatabase(db);
				List<SystemConfig> list = db.Query_Expression((SystemConfig m) => true).ToList();
				AppSettings.SetValue(list);
				GlobalParameter.InDebug = list.FirstOrDefault((SystemConfig m) => m.ConfigurationItem == "InDebug")?.SetValue == "1";
				AppSettings.CusMethods = (from m in typeof(CusMethod).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public)
					where !new List<string> { "DoMethod_Cus", "Wait_Just" }.Contains(m.Name)
					select m.Name).ToList();
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.PreRunTimeError, ex.ToString());
			}
			Task.Run(delegate
			{
				string text = db.Query_SingleExpression((SystemConfig m) => m.ConfigurationItem == "CurrentGuidingProcess")?.SetValue;
				if (!string.IsNullOrWhiteSpace(text))
				{
					app.ApplicationServices.GetService<IGuidingProcessService>().GuidingProcessRun(text);
				}
				app.ApplicationServices.GetService<IHMIService>().Monitor_AlarmSignal();
			});
		}

		public static void RegisterJWT(this IServiceCollection services, IConfiguration configuration)
		{
			JwtConfig jwt = configuration.GetSection("JwtConfig").Get<JwtConfig>();
			services.AddAuthentication(delegate(AuthenticationOptions m)
			{
				m.DefaultAuthenticateScheme = "Bearer";
				m.DefaultChallengeScheme = "Bearer";
			}).AddJwtBearer(delegate(JwtBearerOptions m)
			{
				m.RequireHttpsMetadata = false;
				m.SaveToken = true;
				m.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuerSigningKey = true,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
					ValidIssuer = jwt.Issuer,
					ValidAudience = jwt.Audience,
					ValidateIssuer = false,
					ValidateAudience = false
				};
			});
		}
	}
	public class WeatherForecast
	{
		public DateTime Date { get; set; }

		public int TemperatureC { get; set; }

		public int TemperatureF => 32 + (int)((double)TemperatureC / 0.5556);

		public string Summary { get; set; }
	}
}
namespace SystemPlatform.Services
{
	public class JwtService : IJwtService
	{
		private readonly IUserService userService;

		private readonly JwtConfig jwtConfig;

		public JwtService(IUserService userService, JwtConfig jwtConfig)
		{
			this.userService = userService;
			this.jwtConfig = jwtConfig;
		}

		public bool IsAuthenticated(Login login, out string token)
		{
			token = string.Empty;
			User userByUserId = userService.GetUserByUserId(login.UserId);
			if (userByUserId == null)
			{
				return false;
			}
			if (login.Password != userByUserId.Password)
			{
				return false;
			}
			try
			{
				AppSettings.OnlineUser = userByUserId.UserName;
				Claim[] claims = new Claim[2]
				{
					new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", userByUserId.UserId),
					new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", userByUserId.UserName)
				};
				SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Secret));
				SigningCredentials signingCredentials = new SigningCredentials(key, "HS256");
				string issuer = jwtConfig.Issuer;
				string audience = jwtConfig.Audience;
				DateTime? expires = DateTime.Now.AddMinutes(jwtConfig.AccessExpiration);
				SigningCredentials signingCredentials2 = signingCredentials;
				JwtSecurityToken token2 = new JwtSecurityToken(issuer, audience, claims, null, expires, signingCredentials2);
				token = new JwtSecurityTokenHandler().WriteToken(token2);
				return true;
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.IsAuthenticatedException, ex.ToString());
				return false;
			}
		}

		public bool IsAuthenticatedTest(Login login, out string token)
		{
			token = string.Empty;
			try
			{
				Claim[] claims = new Claim[3]
				{
					new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier", "admin"),
					new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", "管理员"),
					new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "所有权限")
				};
				SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Secret));
				SigningCredentials signingCredentials = new SigningCredentials(key, "HS256");
				string issuer = jwtConfig.Issuer;
				string audience = jwtConfig.Audience;
				DateTime? expires = DateTime.Now.AddYears(100);
				SigningCredentials signingCredentials2 = signingCredentials;
				JwtSecurityToken token2 = new JwtSecurityToken(issuer, audience, claims, null, expires, signingCredentials2);
				token = new JwtSecurityTokenHandler().WriteToken(token2);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		private string GetMD5Password(string password)
		{
			string text = string.Empty;
			MD5 mD = MD5.Create();
			byte[] array = mD.ComputeHash(Encoding.ASCII.GetBytes(password));
			for (int i = 0; i < array.Length; i++)
			{
				text += array[i].ToString("x");
			}
			return text;
		}
	}
	public class LoggerMiddleware
	{
		private readonly RequestDelegate _next;

		public LoggerMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext context)
		{
			Stopwatch sw = Stopwatch.StartNew();
			context.Request.EnableBuffering();
			LogAttribute actionLogAttribute = context.GetEndpoint()?.Metadata.GetMetadata<LogAttribute>();
			if (actionLogAttribute != null)
			{
				string jsRq = string.Empty;
				_ = string.Empty;
				string oriModel = string.Empty;
				string curModel = string.Empty;
				string operateUser = string.Empty;
				Result result = new Result();
				HttpRequest request = context.Request;
				if (request.Method.ToLower().Equals("post"))
				{
					request.EnableBuffering();
					_ = request.Body;
					request.Body.Position = 0L;
					StreamReader sr = new StreamReader(request.Body);
					jsRq = await sr.ReadToEndAsync();
					request.Body.Position = 0L;
				}
				else if (request.Method.ToLower().Equals("get"))
				{
					jsRq = request.QueryString.Value;
				}
				Stream originalBodyStream = context.Response.Body;
				using (MemoryStream responseBody = new MemoryStream())
				{
					context.Response.Body = responseBody;
					await _next(context);
					result = JsonConvert.DeserializeObject<Result>(await GetResponse(context.Response));
					if (context.Response.HttpContext.Items.TryGetValue("oriModel", out object _oriModel))
					{
						oriModel = Convert.ToString(_oriModel);
						context.Response.HttpContext.Items.Remove("oriModel");
					}
					if (context.Response.HttpContext.Items.TryGetValue("curModel", out object _curModel))
					{
						curModel = Convert.ToString(_curModel);
						context.Response.HttpContext.Items.Remove("curModel");
					}
					await responseBody.CopyToAsync(originalBodyStream);
				}
				context.Response.OnCompleted(delegate
				{
					sw.Stop();
					ClaimsPrincipal user = context.Response.HttpContext.User;
					if (user.Claims.Any())
					{
						operateUser = user.Claims.First((Claim m) => m.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value;
					}
					LogInfo logInfo = new LogInfo
					{
						Method = actionLogAttribute.MethodName,
						ElapsedTime = sw.ElapsedMilliseconds,
						LogType = actionLogAttribute.LogType,
						OperateType = actionLogAttribute.OperateType,
						OriData = oriModel,
						CurData = curModel,
						OperateUser = operateUser,
						Parameter = jsRq,
						Content = result?.Msg
					};
					if (!(result?.IsSuccess).GetValueOrDefault(false) && logInfo.OperateType != OperateType.Login)
					{
						logInfo.LogType = LogType.SystemWarn;
					}
					if (logInfo.OperateType == OperateType.Login)
					{
						try
						{
							Login login = JsonConvert.DeserializeObject<Login>(logInfo.Parameter);
							login.Password = "*******************";
							logInfo.Parameter = JsonConvert.SerializeObject(login);
						}
						catch
						{
						}
					}
					if (actionLogAttribute.LogType == LogType.SystemInfo)
					{
						return Task.CompletedTask;
					}
					LoggerAsync.Instances.InsertLogQueue(logInfo);
					return Task.CompletedTask;
				});
			}
			else
			{
				sw.Stop();
				await _next(context);
			}
		}

		public async Task<string> GetResponse(HttpResponse response)
		{
			response.Body.Seek(0L, SeekOrigin.Begin);
			string text = await new StreamReader(response.Body).ReadToEndAsync();
			response.Body.Seek(0L, SeekOrigin.Begin);
			return text;
		}
	}
	public static class LoggerMiddlewareExtensions
	{
		public static IApplicationBuilder LoggerMiddleware(this IApplicationBuilder app)
		{
			return app.UseMiddleware<LoggerMiddleware>(Array.Empty<object>());
		}
	}
}
namespace SystemPlatform.IServices
{
	public interface IHeartCheck
	{
		bool HeartCheck();
	}
	public interface IJwtService
	{
		bool IsAuthenticated(Login login, out string token);

		bool IsAuthenticatedTest(Login login, out string token);
	}
}
namespace SystemPlatform.IHubs
{
	public interface IServerHub
	{
		Task OnConnectedAsync();
	}
}
namespace SystemPlatform.Hubs
{
	public class ServerHub : Hub
	{
		public static List<OnlineUser> OnlineUsers = new List<OnlineUser>();

		private readonly IHttpContextAccessor accessor;

		public override Task OnConnectedAsync()
		{
			string connectionId = base.Context.ConnectionId;
			StringValues stringValues = accessor.HttpContext.Request.Query["token"];
			OnlineUser onlineUser = new OnlineUser
			{
				ConnectionId = connectionId,
				UserId = "",
				UserName = ""
			};
			OnlineUsers.Add(onlineUser);
			base.Clients.Client(connectionId).SendAsync("ConnectResponse", new Result
			{
				Data = onlineUser,
				Msg = onlineUser.UserName + " Connected"
			});
			return base.OnConnectedAsync();
		}

		public override Task OnDisconnectedAsync(Exception exception)
		{
			string id = base.Context.ConnectionId;
			OnlineUser onlineUser = OnlineUsers.Find((OnlineUser m) => m.ConnectionId == id);
			int num = OnlineUsers.RemoveAll((OnlineUser m) => m.ConnectionId == id);
			if (onlineUser != null)
			{
				base.Clients.Client(id).SendAsync("DisconnectResponse", new Result
				{
					Msg = onlineUser.UserName + " DisConnected"
				});
			}
			return base.OnDisconnectedAsync(exception);
		}
	}
}
namespace SystemPlatform.Controllers
{
	[Route("[controller]")]
	[ApiController]
	public class ApiController : BaseController
	{
		private protected readonly IBatteryTestService batteryTestService;

		public ApiController(IBatteryTestService batteryTestService)
		{
			this.batteryTestService = batteryTestService;
		}

		[HttpPost]
		[Route("StatusReport")]
		[AllowAnonymous]
		public JsonResult StatusReport(ReqStatusReport status)
		{
			LoggerAsync.Instances.InsertLogQueue(new LogInfo
			{
				Content = "StatusReport 调用",
				LogType = LogType.SystemInfo
			});
			return Json(batteryTestService.ChargeComplete(status.Status, status.Channel));
		}

		[HttpPost]
		[Route("ChargeDataReport")]
		[AllowAnonymous]
		public JsonResult ChargeDataReport(ReqDataReport data)
		{
			LoggerAsync.Instances.InsertLogQueue(new LogInfo
			{
				Content = "ChargeDataReport 调用",
				LogType = LogType.SystemInfo
			});
			return Json(batteryTestService.ChargeDataReport(data.Channel, data.Datas));
		}

		[HttpPost]
		[Route("EolRemoteStart")]
		[AllowAnonymous]
		public JsonResult EolRemoteStart(RemotePara para)
		{
			try
			{
				if (AppSettings.Others.TryGetValue("Project", out JToken value) && value.Value<string>() == "VF")
				{
					para.Channel = StationInfo.VF_Index_Channel[para.Channel];
				}
				LoggerAsync.Instances.InsertLogQueue(new LogInfo
				{
					Method = "Api/EolRemoteStart",
					Parameter = JsonConvert.SerializeObject(para),
					LogType = LogType.OperateInfo,
					OperateType = OperateType.Execute,
					Content = "external call"
				});
				if (para.Channel <= 0)
				{
					return Json(Result.SetErr(ErrCode.None, "NOK: channel number err, the channel number must be greater than 0"));
				}
				if (AppSettings.EolIsTesting[para.Channel])
				{
					return Json(Result.SetErr(ErrCode.None, $"NOK: channel{para.Channel} is in testing process"));
				}
				if (string.IsNullOrWhiteSpace(para.Barcode) && string.IsNullOrWhiteSpace(para.RackNumber))
				{
					return Json(Result.SetErr(ErrCode.None, "Barcode is empty"));
				}
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.SETBARCODE,
					BindChannel = para.Channel,
					Msg = para.Barcode
				});
				if (!string.IsNullOrWhiteSpace(para.Pn))
				{
					if (AppSettings.GetDatabaseData_Single((SystemConfig m) => m.ConfigurationItem == "StartWithPN")?.SetValue != "True")
					{
						return Json(Result.SetErr(ErrCode.None, "NOK: PN filtering test sequence not enabled"));
					}
					string msg = (string.IsNullOrWhiteSpace(para.Pn) ? string.Empty : AppSettings.GetDatabaseData_Single((PN_CodeFilter m) => m.PN == para.Pn && m.IsEnable)?.Scheme);
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.EOLPN,
						BindChannel = para.Channel,
						Msg = msg
					});
				}
				if (para.BeginTest)
				{
					WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
					{
						MessageType = MessageType.EOLSTART,
						BindChannel = para.Channel,
						Msg = "Remote boot"
					});
				}
				return Json(Result.SetSuccess("OK"));
			}
			catch (Exception ex)
			{
				return Json(Result.SetErr(ErrCode.None, ex.Message));
			}
		}

		[HttpPost]
		[Route("Barcode")]
		[AllowAnonymous]
		public JsonResult Barcode(RemotePara para)
		{
			LoggerAsync.Instances.InsertLogQueue(new LogInfo
			{
				Method = "Api/Barcode",
				Parameter = JsonConvert.SerializeObject(para),
				LogType = LogType.OperateInfo,
				OperateType = OperateType.Execute,
				Content = "external call"
			});
			if (para.Channel <= 0)
			{
				return Json(Result.SetErr(ErrCode.None, "NOK: channel number err, the channel number must be greater than 0"));
			}
			if (AppSettings.EolIsTesting[para.Channel])
			{
				return Json(Result.SetErr(ErrCode.None, $"NOK: channel{para.Channel} is in testing process"));
			}
			if (string.IsNullOrWhiteSpace(para.PackNumber))
			{
				return Json(Result.SetErr(ErrCode.None, "PackNumber is empty"));
			}
			WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
			{
				MessageType = MessageType.SETBARCODE,
				BindChannel = para.Channel,
				Msg = para.Barcode
			});
			if (!string.IsNullOrWhiteSpace(para.Pn))
			{
				if (AppSettings.GetDatabaseData_Single((SystemConfig m) => m.ConfigurationItem == "StartWithPN")?.SetValue != "True")
				{
					return Json(Result.SetErr(ErrCode.None, "NOK: PN filtering test sequence not enabled"));
				}
				string msg = (string.IsNullOrWhiteSpace(para.Pn) ? string.Empty : AppSettings.GetDatabaseData_Single((PN_CodeFilter m) => m.PN == para.Pn && m.IsEnable)?.Scheme);
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.EOLPN,
					BindChannel = para.Channel,
					Msg = msg
				});
			}
			if (para.BeginTest)
			{
				WebSocketClientCollection.Client("Test").MessageSend(new SocketMessage
				{
					MessageType = MessageType.EOLSTART,
					BindChannel = para.Channel,
					Msg = "Remote boot"
				});
			}
			return Json(Result.SetSuccess());
		}

		[HttpGet]
		[Route("KeepAlive")]
		[AllowAnonymous]
		public JsonResult KeepAlive()
		{
			return Json("OK");
		}
	}
	[Authorize]
	public class BaseController : Controller
	{
	}
	[Route("[controller]")]
	[ApiController]
	public class BatteryChargeController : BaseController
	{
		private protected readonly IBatteryChargeService chargeService;

		public BatteryChargeController(IBatteryChargeService chargeService)
		{
			this.chargeService = chargeService;
		}

		[HttpPost]
		[Route("RegisterChargeChannel")]
		[Log("RegChargeChannel", LogType.SystemInfo)]
		public Result RegisterChargeChannel(ChargeDeviceMapping mapping)
		{
			return chargeService.RegisterChargeChannel(mapping);
		}

		[HttpPost]
		[Route("InitProcess")]
		[Log("InitProcess", LogType.SystemInfo)]
		public Result InitProcess(ChargeBeginTest beginTest)
		{
			return chargeService.InitProcess(beginTest);
		}

		[HttpPost]
		[Route("StartProcess")]
		[Log("StartProcess", LogType.OperateInfo, OperateType.Execute)]
		public Result StartProcess(ChargeBeginTest beginTest)
		{
			return chargeService.StartProcess(beginTest);
		}

		[HttpPost]
		[Route("PauseProcess")]
		[Log("PauseProcess", LogType.OperateInfo, OperateType.Execute)]
		public Result PauseProcess(ChargeBeginTest beginTest)
		{
			return chargeService.PauseProcess(beginTest);
		}

		[HttpPost]
		[Route("ContinueProcess")]
		[Log("ContinueProcess", LogType.OperateInfo, OperateType.Execute)]
		public Result ContinueProcess(ChargeBeginTest beginTest)
		{
			return chargeService.ContinueProcess(beginTest);
		}

		[HttpPost]
		[Route("JumpStep")]
		[Log("JumpStep", LogType.OperateInfo, OperateType.Execute)]
		public Result JumpStep(ChargeBeginTest beginTest)
		{
			return chargeService.JumpStep(beginTest);
		}

		[HttpPost]
		[Route("StopProcess")]
		[Log("StopProcess", LogType.OperateInfo, OperateType.Execute)]
		public Result StopProcess(ChargeBeginTest beginTest)
		{
			return chargeService.StopProcess(beginTest);
		}

		[HttpPost]
		[Route("ResetChargeDevice")]
		[Log("ResetChargeDevice", LogType.OperateInfo, OperateType.Execute)]
		public Result ResetChargeDevice(ChargeBeginTest beginTest)
		{
			return chargeService.ResetChargeDevice(beginTest);
		}

		[HttpPost]
		[Route("SetChargeDeviceMapping")]
		[Log("SetChargeDeviceMapping", LogType.OperateInfo, OperateType.Edit)]
		public Result SetChargeDeviceMapping(IEnumerable<ChargeDeviceMapping> maps)
		{
			return chargeService.SetChargeDeviceMapping(maps);
		}

		[HttpGet]
		[Route("GetChargeDeviceMappings")]
		[Log("GetChargeDeviceMappings", LogType.SystemInfo)]
		public Result GetChargeDeviceMappings()
		{
			return Result.SetSuccess(chargeService.GetChargeDeviceMappings());
		}
	}
	[Route("[controller]")]
	[ApiController]
	public class BatteryTestController : BaseController
	{
		private protected readonly IBatteryTestService batteryTestService;

		public BatteryTestController(IBatteryTestService batteryTestService)
		{
			this.batteryTestService = batteryTestService;
		}

		[HttpPost]
		[Route("InitTest")]
		[Log("InitTest", LogType.SystemInfo)]
		public Result InitTest(BeginTestModel begin)
		{
			begin.HttpContext = base.HttpContext;
			return batteryTestService.InitTest(begin);
		}

		[HttpPost]
		[Route("BeginTest")]
		[Log("BeginTest", LogType.OperateInfo, OperateType.Execute)]
		public Result BeginTest(BeginTestModel begin)
		{
			return batteryTestService.BeginTest(begin);
		}

		[HttpPost]
		[Route("ProStop")]
		[Log("ProStop", LogType.OperateInfo, OperateType.Execute)]
		public Result ProStop(BeginTestModel begin)
		{
			return batteryTestService.ProStop(begin);
		}

		[HttpPost]
		[Route("ProPause")]
		[Log("ProPause", LogType.OperateInfo, OperateType.Execute)]
		public Result ProPause(BeginTestModel begin)
		{
			return batteryTestService.ProPause(begin);
		}

		[HttpPost]
		[Route("ProContinue")]
		[Log("ProContinue", LogType.OperateInfo, OperateType.Execute)]
		public Result ProContinue(BeginTestModel begin)
		{
			return batteryTestService.ProContinue(begin);
		}

		[HttpPost]
		[Route("ConfirmMessagebox")]
		[Log("ConfirmMessagebox", LogType.OperateInfo, OperateType.Execute)]
		public Result ConfirmMessagebox(BeginTestModel begin)
		{
			return batteryTestService.ConfirmMessagebox(begin);
		}

		[HttpPost]
		[Route("UpsertVariableCache")]
		[Log("UpsertVariableCache", LogType.OperateInfo, OperateType.Execute)]
		public Result UpsertVariableCache(UpsertVariableModel model)
		{
			return batteryTestService.UpsertVariableCache(model);
		}
	}
	[Route("[controller]")]
	[ApiController]
	public class CanController : BaseController
	{
		private protected readonly ICanService canService;

		public CanController(ICanService canService)
		{
			this.canService = canService;
		}

		[HttpPost]
		[Route("DBCFileImport")]
		[Log("DBCFileImport", LogType.OperateInfo, OperateType.Import)]
		public Result DBCFileImport([FromForm] string filePath)
		{
			return canService.AnalyzeDBC(filePath);
		}

		[HttpGet]
		[Route("GetDBCs")]
		[Log("GetDBCs", LogType.SystemInfo)]
		public Result GetDBCs()
		{
			return Result.SetSuccess(canService.GetAllDBC());
		}

		[HttpPost]
		[Route("QuerySingleDBC")]
		[Log("QuerySingleDBC", LogType.OperateInfo, OperateType.Query)]
		public Result QuerySingleDBC([FromForm] string filename)
		{
			return Result.SetSuccess(canService.QuerySingleDBC(filename));
		}

		[HttpPost]
		[Route("DeleteSingleDBC")]
		[Log("DeleteSingleDBC", LogType.OperateInfo, OperateType.Del)]
		public Result DeleteSingleDBC([FromForm] string id)
		{
			DBC value = canService.QuerySingleDBCById(id);
			if (canService.DeleteSingleDBC(id))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.CanService_DeleteSingleDBC_Condition_Fail);
		}

		[HttpPost]
		[Route("ClearDBC")]
		[Log("ClearDBC", LogType.OperateInfo, OperateType.Del)]
		public Result ClearDBC()
		{
			IEnumerable<DBC> allDBC = canService.GetAllDBC();
			if (canService.ClearDBC())
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(allDBC));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.CanService_ClearDBC_Condition_Fail);
		}

		[HttpPost]
		[Route("SetSingleDBC")]
		[Log("SetSingleDBC", LogType.OperateInfo, OperateType.Edit)]
		public Result SetSingleDBC(DBC dBC)
		{
			DBC value = canService.QuerySingleDBC(dBC.Name);
			if (canService.SetSingleDBC(dBC))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(dBC));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.CanService_SetSingleDBC_Condition_Fail);
		}

		[HttpPost]
		[Route("SetAllDBC")]
		[Log("SetAllDBC", LogType.OperateInfo, OperateType.Edit)]
		public Result SetAllDBC(List<DBC> list)
		{
			IEnumerable<DBC> allDBC = canService.GetAllDBC();
			if (canService.SetAllDBC(list))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(allDBC));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(list));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.CanService_SetAllDBC_Condition_Fail);
		}

		[HttpPost]
		[Route("GetDBCVariable")]
		[Log("GetDBCVariable", LogType.SystemInfo)]
		public Result GetDBCVariable(List<string> ids)
		{
			return Result.SetSuccess(canService.GetDBCVariable(ids));
		}

		[HttpGet]
		[Route("MonitorCan")]
		[Log("MonitorCan", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result MonitorCan(string devId, string dbcId)
		{
			return canService.MonitorCan(devId, dbcId).Convert("Fail");
		}

		[HttpGet]
		[Route("UnMonitorCan")]
		[Log("UnMonitorCan", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result UnMonitorCan(string devId)
		{
			return canService.UnMonitorCan(devId).Convert("Fail");
		}
	}
	[Route("[controller]")]
	[ApiController]
	public class DashBoardController : ControllerBase
	{
		private readonly IDashBoardService dashBoardService;

		public DashBoardController(IDashBoardService dashBoardService)
		{
			this.dashBoardService = dashBoardService;
		}

		[HttpGet]
		[Route("GetDiskInfo")]
		[Log("GetDiskInfo", LogType.SystemInfo)]
		public Result GetDiskInfo()
		{
			return dashBoardService.GetDiskInfo();
		}

		[HttpGet]
		[Route("GetCurrentDevicesStatus")]
		[Log("GetCurrentDevicesStatus", LogType.SystemInfo)]
		public Result GetCurrentDevicesStatus()
		{
			return dashBoardService.GetCurrentDevicesStatus();
		}

		[HttpPost]
		[Route("DeviceConnect")]
		[Log("DeviceConnect", LogType.OperateInfo, OperateType.Execute)]
		public Result DeviceConnect([FromBody] string devName)
		{
			return dashBoardService.DeviceConnect(devName);
		}

		[HttpPost]
		[Route("DeviceDisconnect")]
		[Log("DeviceDisconnect", LogType.OperateInfo, OperateType.Execute)]
		public Result DeviceDisconnect([FromBody] string devName)
		{
			return dashBoardService.DeviceDisconnect(devName);
		}
	}
	[Route("[controller]")]
	[ApiController]
	public class DataReportController : BaseController
	{
		private protected readonly IDataReportService dataReportService;

		public DataReportController(IDataReportService dataReportService)
		{
			this.dataReportService = dataReportService;
		}

		[HttpGet]
		[Route("GetEolDataList")]
		[Log("GetEolDataList", LogType.OperateInfo, OperateType.Query)]
		public Result GetEolDataList()
		{
			return Result.SetSuccess(dataReportService.GetEolDataList());
		}

		[HttpPost]
		[Route("GetEolDataWithCondition")]
		[Log("GetEolDataWithCondition", LogType.OperateInfo, OperateType.Query)]
		public Result GetEolDataWithCondition(DataQueryCondition<EolDataReport> condition)
		{
			return Result.SetSuccess(dataReportService.GetEolDataWithCondition(condition));
		}

		[HttpPost]
		[Route("DeleteEolData")]
		[Log("DeleteEolData", LogType.OperateInfo, OperateType.Del)]
		public Result DeleteEolData(List<string> ids)
		{
			IEnumerable<EolDataReport> value = dataReportService.QueryEolDataReportsById(ids);
			ErrInfo<bool> errInfo = dataReportService.DeleteEolData(ids);
			if (!errInfo.HasErr)
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
			}
			return errInfo.Convert();
		}

		[HttpPost]
		[Route("RecoverEolData")]
		[Log("RecoverEolData", LogType.OperateInfo, OperateType.Edit)]
		public Result RecoverEolData(List<string> ids)
		{
			ErrInfo<IEnumerable<EolDataReport>> errInfo = dataReportService.RecoverEolData(ids);
			if (!errInfo.HasErr)
			{
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(errInfo.Value));
			}
			return errInfo.Convert("", errInfo.Value.Count());
		}

		[HttpPost]
		[Route("QueryEolTestInfoLog")]
		[Log("QueryEolTestInfoLog", LogType.OperateInfo, OperateType.Query)]
		public Result QueryEolTestInfoLog([FromBody] string fk)
		{
			return Result.SetSuccess(dataReportService.QueryEolTestInfoLog(fk));
		}

		[HttpGet]
		[Route("GetReport")]
		[AllowAnonymous]
		[EnableCors("CorsPolicy")]
		public Result GetReport(string id)
		{
			return dataReportService.GetReport(id);
		}

		[HttpPost]
		[Route("ExistCanFrame")]
		public Result ExistCanFrame([FromBody] string fk)
		{
			return dataReportService.ExistCanFrame(fk);
		}

		[HttpPost]
		[Route("ExportCanFrame")]
		[Log("ExistCanFrame", LogType.OperateInfo, OperateType.Export)]
		public Result ExportCanFrame(ExportCanRequest request)
		{
			return dataReportService.ExportCanFrame(request);
		}

		[HttpGet]
		[Route("GetCoordinates")]
		[Log("GetCoordinates", LogType.SystemInfo)]
		public Result GetCoordinates()
		{
			return Result.SetSuccess(dataReportService.GetCoordinates());
		}

		[HttpPost]
		[Route("SetCoordinate")]
		[Log("SetCoordinate", LogType.OperateInfo, OperateType.Edit)]
		public Result SetCoordinate(CoordinateModel coord)
		{
			return dataReportService.SetCoordinate(coord) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}

		[HttpPost]
		[Route("DeleteCoordinate")]
		[Log("DeleteCoordinate", LogType.OperateInfo, OperateType.Del)]
		public Result DeleteCoordinate([FromBody] string id)
		{
			return dataReportService.DeleteCoordinate(id) ? Result.SetSuccess() : Result.SetErr(ErrCode.None);
		}

		[HttpPost]
		[Route("QueryChargeReport")]
		[Log("QueryChargeReport", LogType.OperateInfo, OperateType.Query)]
		public Result QueryChargeReport(DataQueryCondition<ChargeDataReport> condition)
		{
			return Result.SetSuccess(dataReportService.QueryChargeReport(condition));
		}

		[HttpPost]
		[Route("QueryChargeReportDetail")]
		[Log("QueryChargeReportDetail", LogType.OperateInfo, OperateType.Query)]
		public Result QueryChargeReportDetail([FromBody] string fk)
		{
			return Result.SetSuccess(dataReportService.QueryChargeReportDetail(fk));
		}
	}
	[Route("[controller]")]
	[ApiController]
	public class DataUploadController : BaseController
	{
		private readonly IDataUploadService uploadService;

		public DataUploadController(IDataUploadService uploadService)
		{
			this.uploadService = uploadService;
		}

		[HttpPost]
		[Route("GetFailedUploadDatas")]
		[Log("GetFailedUploadDatas", LogType.SystemInfo)]
		public Result GetFailedUploadDatas(FailedUploadDataQuery dataQuery)
		{
			return Result.SetSuccess(uploadService.GetFailedUploadDatas(dataQuery));
		}

		[HttpPost]
		[Route("PostFailedUploadData")]
		[Log("PostFailedUploadData", LogType.SystemInfo)]
		public Result PostFailedUploadData(FailedUploadData uploadData)
		{
			return uploadService.PostFailedUploadData(uploadData);
		}

		[HttpPost]
		[Route("DelSingleFailedUploadData")]
		[Log("DelSingleFailedUploadData", LogType.SystemInfo)]
		public Result DelSingleFailedUploadData([FromBody] string id)
		{
			return uploadService.DelSingleFailedUploadData(id).Convert();
		}
	}
	[ApiController]
	[Route("[controller]")]
	public class DebugToolController : BaseController
	{
		private readonly IDebugService debug;

		public DebugToolController(IDebugService debug)
		{
			this.debug = debug;
		}

		[HttpPost]
		[Route("SingleStepDebug")]
		[Log("SingleStepDebug", LogType.OperateInfo, OperateType.Execute)]
		public Result SingleStepDebug(Instruction instruction)
		{
			return debug.SingleStepDebug(instruction);
		}

		[HttpPost]
		[Route("TCPConnectionTest")]
		[Log("TCPConnectionTest", LogType.OperateInfo, OperateType.Execute)]
		public Result TCPConnectionTest([FromForm] string testIP)
		{
			return debug.PingIPAdress(testIP);
		}

		[HttpGet]
		[Route("GetTemperatureHumidity")]
		[AllowAnonymous]
		[EnableCors("CorsPolicy")]
		public Result GetTemperatureHumidity()
		{
			try
			{
				Result temperatureHumidity = debug.GetTemperatureHumidity();
				if (temperatureHumidity.IsSuccess)
				{
					ConcurrentDictionary<string, string> concurrentDictionary = (ConcurrentDictionary<string, string>)temperatureHumidity.Data;
					string s = "-10";
					string s2 = "-10";
					foreach (KeyValuePair<string, string> item in concurrentDictionary)
					{
						if (item.Key.ToLower().Contains("temp") || item.Key.Contains("温度"))
						{
							s = item.Value;
						}
						if (item.Key.ToLower().Contains("humi") || item.Key.Contains("湿度"))
						{
							s2 = item.Value;
						}
					}
					double result;
					double result2;
					return Result.SetSuccess(new Dictionary<string, double>
					{
						{
							"Temperature",
							double.TryParse(s, out result) ? result : (-10.0)
						},
						{
							"Humidity",
							double.TryParse(s2, out result2) ? result2 : (-10.0)
						}
					});
				}
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.DebugService_GetTemperatureHumidity_Exception_ControllerError, ex.ToString());
			}
			return Result.SetErr(ErrCode.DebugService_GetTemperatureHumidity_Exception_ControllerError, "", new Dictionary<string, double>
			{
				{ "Temperature", -10.0 },
				{ "Humidity", -10.0 }
			});
		}
	}
	[Route("[controller]")]
	[ApiController]
	public class DeviceController : BaseController
	{
		[HttpPost]
		[Route("CreateDevice")]
		[AllowAnonymous]
		public Result CreateDevice(DeviceDataRequestBasic request)
		{
			return (DeviceManage.Instances.GetDevice(request.DeviceId) == null) ? Result.SetErr(ErrCode.None, "Device " + request.DeviceId + " not found") : Result.SetSuccess();
		}

		[HttpPost]
		[Route("DisposeDevice")]
		[AllowAnonymous]
		public Result DisposeDevice(DeviceDataRequestBasic request)
		{
			return DeviceManage.Instances.DisposeDevice(request.DeviceId) ? Result.SetSuccess() : Result.SetErr(ErrCode.None, "Device " + request.DeviceId + " dispose failed");
		}

		[HttpPost]
		[Route("TriggerMeasure")]
		[AllowAnonymous]
		public Result TriggerMeasure(TriggerMeasureRequest request)
		{
			List<VariableDetail> list = new List<VariableDetail>();
			foreach (Instruction instruction in request.Instructions)
			{
				Result result = instruction.DoMethod_SimpleSend_Instruction_HasUnit();
				if (!result.IsSuccess)
				{
					return result;
				}
				if (result.Data is List<VariableDetail> list2 && list2.Any())
				{
					list.AddRange(list2);
				}
			}
			return Result.SetSuccess(list);
		}

		[HttpPost]
		[Route("Recentvalues")]
		[AllowAnonymous]
		public Result Recentvalues(RecentvalueRequest request)
		{
			IDevice device = DeviceManage.Instances.GetDevice(request.DeviceId);
			if (device == null)
			{
				return Result.SetErr(ErrCode.None, "Device [" + request.DeviceId + "] not found");
			}
			return device.CommnuicationType switch
			{
				CommnuicationType.ZCAN => Result.SetSuccess((device as ZLGCanComm)?.Recentvalues(request.Keys)), 
				CommnuicationType.PCAN => Result.SetSuccess((device as PCanComm)?.Recentvalues(request.Keys)), 
				CommnuicationType.VECTOR => Result.SetSuccess((device as VectorCanComm)?.Recentvalues(request.Keys)), 
				_ => Result.SetErr(ErrCode.None, $"{device.CommnuicationType} not the expected type"), 
			};
		}
	}
	[Route("[controller]")]
	[ApiController]
	public class ExtProtocolController : BaseController
	{
		private IExtProtocolService protocolService;

		public ExtProtocolController(IExtProtocolService protocolService)
		{
			this.protocolService = protocolService;
		}

		[HttpGet]
		[Route("GetProtocol")]
		[Log("GetProtocol", LogType.SystemInfo)]
		public Result GetProtocol()
		{
			return protocolService.GetProtocol();
		}

		[HttpGet]
		[Route("GetProtocolRx")]
		[Log("GetProtocolRx", LogType.SystemInfo)]
		public Result GetProtocolRx()
		{
			return protocolService.GetProtocolRx();
		}

		[HttpGet]
		[Route("GetProtocolTx")]
		[Log("GetProtocolTx", LogType.SystemInfo)]
		public Result GetProtocolTx()
		{
			return protocolService.GetProtocolTx();
		}

		[HttpPost]
		[Route("SetProtocol")]
		[Log("SetProtocol", LogType.OperateInfo, OperateType.Edit)]
		public Result SetProtocol([FromForm] string jsonStr)
		{
			Result protocol = protocolService.GetProtocol();
			if (protocol.IsSuccess)
			{
				base.Response.HttpContext.Items.Add("oriModel", Convert.ToString(protocol.Data));
			}
			protocol = protocolService.SetProtocol(jsonStr);
			if (protocol.IsSuccess)
			{
				base.Response.HttpContext.Items.Add("curModel", jsonStr);
			}
			return protocol;
		}

		[HttpPost]
		[Route("SetProtocolRx")]
		[Log("SetProtocolRx", LogType.OperateInfo, OperateType.Edit)]
		public Result SetProtocolRx([FromForm] string jsonStr)
		{
			Result protocolRx = protocolService.GetProtocolRx();
			if (protocolRx.IsSuccess)
			{
				base.Response.HttpContext.Items.Add("oriModel", Convert.ToString(protocolRx.Data));
			}
			protocolRx = protocolService.SetProtocolRx(jsonStr);
			if (protocolRx.IsSuccess)
			{
				base.Response.HttpContext.Items.Add("curModel", jsonStr);
			}
			return protocolRx;
		}

		[HttpPost]
		[Route("SetProtocolTx")]
		[Log("SetProtocolTx", LogType.OperateInfo, OperateType.Edit)]
		public Result SetProtocolTx([FromForm] string jsonStr)
		{
			Result protocolTx = protocolService.GetProtocolTx();
			if (protocolTx.IsSuccess)
			{
				base.Response.HttpContext.Items.Add("oriModel", Convert.ToString(protocolTx.Data));
			}
			protocolTx = protocolService.SetProtocolTx(jsonStr);
			if (protocolTx.IsSuccess)
			{
				base.Response.HttpContext.Items.Add("curModel", jsonStr);
			}
			return protocolTx;
		}

		[HttpPost]
		[Route("DelProtocol")]
		[Log("DelProtocol", LogType.OperateInfo, OperateType.Del)]
		public Result DelProtocol([FromForm] string id)
		{
			base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(protocolService.QueryProtocolById(id)));
			return protocolService.DelProtocol(id);
		}

		[HttpPost]
		[Route("DelProtocolRx")]
		[Log("DelProtocolRx", LogType.OperateInfo, OperateType.Del)]
		public Result DelProtocolRx([FromForm] string id)
		{
			base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(protocolService.QueryProtocolRxById(id)));
			return protocolService.DelProtocolRx(id);
		}

		[HttpPost]
		[Route("DelProtocolTx")]
		[Log("DelProtocolTx", LogType.OperateInfo, OperateType.Del)]
		public Result DelProtocolTx([FromForm] string id)
		{
			base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(protocolService.QueryProtocolTxById(id)));
			return protocolService.DelProtocolTx(id);
		}

		[HttpPost]
		[Route("ClearProtocolRx")]
		[Log("ClearProtocolRx", LogType.OperateInfo, OperateType.Del)]
		public Result ClearProtocolRx()
		{
			Result protocolRx = protocolService.GetProtocolRx();
			if (protocolRx.IsSuccess)
			{
				base.Response.HttpContext.Items.Add("oriModel", Convert.ToString(protocolRx.Data));
			}
			return protocolService.ClearProtocolRx();
		}

		[HttpPost]
		[Route("ClearProtocolTx")]
		[Log("ClearProtocolTx", LogType.OperateInfo, OperateType.Del)]
		public Result ClearProtocolTx()
		{
			Result protocolTx = protocolService.GetProtocolTx();
			if (protocolTx.IsSuccess)
			{
				base.Response.HttpContext.Items.Add("oriModel", Convert.ToString(protocolTx.Data));
			}
			return protocolService.ClearProtocolTx();
		}

		[HttpPost]
		[Route("ClearProtocol")]
		[Log("ClearProtocol", LogType.OperateInfo, OperateType.Del)]
		public Result ClearProtocol()
		{
			Result protocol = protocolService.GetProtocol();
			if (protocol.IsSuccess)
			{
				base.Response.HttpContext.Items.Add("oriModel", Convert.ToString(protocol.Data));
			}
			return protocolService.ClearProtocol();
		}

		[HttpPost]
		[Route("CreateEolDataReport")]
		[Log("CreateEolDataReport", LogType.SystemInfo)]
		public Result CreateEolDataReport([FromBody] string fk)
		{
			return protocolService.CreateEolDataReport(fk);
		}

		[HttpPost]
		[Route("QueryOneEngineLog")]
		[Log("QueryOneEngineLog", LogType.OperateInfo, OperateType.Query)]
		public Result QueryOneEngineLog([FromBody] string fk)
		{
			return protocolService.QueryOneEngineLog(fk);
		}
	}
	[Route("[controller]")]
	[ApiController]
	public class GuidingProcessController : BaseController
	{
		private readonly IGuidingProcessService guiding;

		public GuidingProcessController(IGuidingProcessService guiding)
		{
			this.guiding = guiding;
		}

		[HttpGet]
		[Route("GetGuidingProcessStatus")]
		[Log("GetGuidingProcessStatus", LogType.SystemInfo)]
		[AllowAnonymous]
		public Result GetGuidingProcessStatus()
		{
			return Result.SetSuccess(guiding.GetGuidingProcessStatus());
		}

		[HttpPost]
		[Route("InitGuidingProcess")]
		[Log("InitGuidingProcess", LogType.OperateInfo, OperateType.Execute)]
		public Result InitGuidingProcess([FromBody] string id)
		{
			guiding.InitGuidingProcess(id);
			return Result.SetSuccess();
		}

		[HttpPost]
		[Route("GuidingProcessRun")]
		[Log("GuidingProcessRun", LogType.SystemInfo)]
		public Result GuidingProcessRun([FromBody] string id)
		{
			guiding.GuidingProcessRun(id);
			return Result.SetSuccess();
		}

		[HttpGet]
		[Route("GuidingProcessStop")]
		[Log("GuidingProcessStop", LogType.SystemInfo)]
		public Result GuidingProcessStop()
		{
			return guiding.GuidingProcessStop().Convert();
		}

		[HttpGet]
		[Route("GetGuidingProcesses")]
		[Log("GetGuidingProcesses", LogType.SystemInfo)]
		public Result GetGuidingProcesses()
		{
			return Result.SetSuccess(guiding.GetGuidingProcesses());
		}

		[HttpPost]
		[Route("SetGuidingProcess")]
		[Log("SetGuidingProcess", LogType.OperateInfo, OperateType.Edit)]
		public Result SetGuidingProcess(GuidingProcess guiding)
		{
			return this.guiding.SetGuidingProcess(guiding).Convert();
		}

		[HttpPost]
		[Route("DelGuidingProcess")]
		[Log("DelGuidingProcess", LogType.OperateInfo, OperateType.Del)]
		public Result DelGuidingProcess([FromBody] string id)
		{
			return guiding.DelGuidingProcess(id).Convert();
		}

		[HttpPost]
		[Route("ImportGuidingProcesses")]
		[Log("ImportGuidingProcesses", LogType.OperateInfo, OperateType.Import)]
		public Result ImportGuidingProcesses(List<GuidingProcess> guidingProcesses)
		{
			return guiding.ImportGuidingProcesses(guidingProcesses).Convert();
		}
	}
	[Route("[controller]")]
	[ApiController]
	public class HMIController : BaseController
	{
		private protected readonly IHMIService hMIService;

		public HMIController(IHMIService hMIService)
		{
			this.hMIService = hMIService;
		}

		[HttpGet]
		[Route("GetHMIs")]
		[Log("GetHMIs", LogType.SystemInfo)]
		public Result GetHMIs()
		{
			return Result.SetSuccess(hMIService.GetHMIs());
		}

		[HttpPost]
		[Route("AppendHMI")]
		[Log("AppendHMI", LogType.OperateInfo, OperateType.Add)]
		public Result AppendHMI([FromForm] string id)
		{
			return hMIService.AppendHMI(id).Convert();
		}

		[HttpPost]
		[Route("Monitor")]
		[Log("Monitor", LogType.OperateInfo, OperateType.Execute)]
		public Result Monitor(List<string> ids)
		{
			return hMIService.Monitor(ids).Convert();
		}

		[HttpPost]
		[Route("TriggerMonitorValue")]
		[Log("TriggerMonitorValues", LogType.OperateInfo, OperateType.Execute)]
		public Result TriggerMonitorValue(Entity.Table.MonitorValue monitor)
		{
			return hMIService.Trigger_MonitorValue(monitor);
		}

		[HttpPost]
		[Route("TriggerButton")]
		[Log("TriggerButton", LogType.OperateInfo, OperateType.Execute)]
		public Result TriggerButton(Entity.Table.Switch @switch)
		{
			return hMIService.Trigger_Button(@switch).Convert();
		}

		[HttpGet]
		[Route("Unmonitor")]
		[Log("Unmonitor", LogType.OperateInfo, OperateType.Execute)]
		public Result Unmonitor()
		{
			hMIService.Unmonitor();
			return Result.SetSuccess();
		}

		[HttpPost]
		[Route("SignalMonitor_PLC")]
		[Log("SignalMonitor_PLC", LogType.OperateInfo, OperateType.Execute)]
		public Result SignalMonitor_PLC(RequestSignalMonitor model)
		{
			return hMIService.SignalMonitor_PLC(model).Convert();
		}

		[HttpGet]
		[Route("SignalUnmonitor_PLC")]
		[Log("SignalUnmonitor_PLC", LogType.OperateInfo, OperateType.Execute)]
		public Result SignalUnmonitor_PLC()
		{
			hMIService.SignalUnmonitor_PLC();
			return Result.SetSuccess();
		}

		[HttpPost]
		[Route("SendBooleanSignal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<bool> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendByteSignal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<byte> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendSByteSignal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<sbyte> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendUInt16Signal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<ushort> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendInt16Signal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<short> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendUInt32Signal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<uint> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendInt32Signal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<int> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendSingleSignal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<float> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendInt64Signal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<long> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendDoubleSignal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<double> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("SendStringSignal")]
		[Log("SendSignal", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result SendSignal(Button_Trigger<string> trigger)
		{
			return hMIService.WriteMonitorPLC(trigger).Convert();
		}

		[HttpPost]
		[Route("ReadMonitorPLC")]
		[Log("ReadMonitorPLC", LogType.OperateInfo, OperateType.Execute)]
		[AllowAnonymous]
		public Result ReadMonitorPLC(Signal_Detail detail)
		{
			return Result.SetSuccess(hMIService.ReadMonitorPLC(detail));
		}

		[HttpPost]
		[Route("SetSignal")]
		[Log("SetSignal", LogType.OperateInfo, OperateType.Import)]
		public Result SetSignal(Signal_PLC signal)
		{
			return hMIService.SetSignal(signal).Convert();
		}

		[HttpPost]
		[Route("SetSignals")]
		[Log("SetSignals", LogType.OperateInfo, OperateType.Import)]
		public Result SetSignals(List<Signal_PLC> signals)
		{
			return hMIService.SetSignals(signals).Convert();
		}

		[HttpGet]
		[Route("GetSignals")]
		[Log("GetSignals", LogType.SystemInfo)]
		public Result GetSignals()
		{
			return Result.SetSuccess(hMIService.GetSignals());
		}

		[HttpPost]
		[Route("DeleteSignal")]
		[Log("DeleteSignal", LogType.OperateInfo, OperateType.Del)]
		public Result DeleteSignal([FromBody] string id)
		{
			return hMIService.DeleteSignal(id).Convert();
		}

		[HttpGet]
		[Route("SignalMonitor_PLC_Pause")]
		[Log("SignalMonitor_PLC_Pause", LogType.SystemInfo)]
		public Result SignalMonitor_PLC_Pause()
		{
			hMIService.SignalMonitor_PLC_Pause();
			return Result.SetSuccess();
		}

		[HttpGet]
		[Route("SignalMonitor_PLC_Continue")]
		[Log("SignalMonitor_PLC_Continue", LogType.SystemInfo)]
		public Result SignalMonitor_PLC_Continue()
		{
			hMIService.SignalMonitor_PLC_Continue();
			return Result.SetSuccess();
		}

		[HttpGet]
		[Route("GetAlarmSignal")]
		[Log("GetAlarmSignal", LogType.SystemInfo, OperateType.System)]
		public Result GetAlarmSignal()
		{
			return Result.SetSuccess(hMIService.GetAlarmSignal());
		}

		[HttpGet]
		[Route("Monitor_AlarmSignal")]
		[Log("Monitor_AlarmSignal", LogType.OperateInfo, OperateType.Execute)]
		public Result Monitor_AlarmSignal()
		{
			return hMIService.Monitor_AlarmSignal().Convert();
		}

		[HttpGet]
		[Route("UnMonitor_AlarmSignal")]
		[Log("UnMonitor_AlarmSignal", LogType.OperateInfo, OperateType.Execute)]
		public Result UnMonitor_AlarmSignal()
		{
			return hMIService.UnMonitor_AlarmSignal().Convert();
		}

		[HttpPost]
		[Route("ImportAlarmSignal")]
		[Log("ImportAlarmSignal", LogType.OperateInfo, OperateType.Import)]
		public Result ImportAlarmSignal(AlarmSignal alarm)
		{
			return hMIService.ImportAlarmSignal(alarm).Convert();
		}

		[HttpGet]
		[Route("GetMonitorAlarmSignalStatus")]
		[Log("GetMonitorAlarmSignalStatus", LogType.SystemInfo, OperateType.System)]
		public Result GetMonitorAlarmSignalStatus()
		{
			return Result.SetSuccess(hMIService.Monitor_AlarmSignalStatus());
		}

		[HttpGet]
		[Route("ClearAlarmSignal")]
		[Log("ClearAlarmSignal", LogType.OperateInfo, OperateType.Del)]
		public Result ClearAlarmSignal()
		{
			hMIService.ClearAlarmSignal();
			return Result.SetSuccess();
		}

		[HttpPost]
		[Route("QueryPLCAlarmWithCondition")]
		[Log("QueryPLCAlarmWithCondition", LogType.OperateInfo, OperateType.Query)]
		public Result QueryPLCAlarmWithCondition(DataQueryCondition<PLCAlarm> condition)
		{
			return Result.SetSuccess(hMIService.QueryPLCAlarmWithCondition(condition));
		}
	}
	[ApiController]
	[Route("[controller]")]
	public class RoleController : BaseController
	{
		private readonly IRoleService roleService;

		public RoleController(IRoleService roleService)
		{
			this.roleService = roleService;
		}

		[HttpGet]
		[Route("GetRoleList")]
		[Log("GetRoleList", LogType.SystemInfo)]
		public Result GetRoleList()
		{
			return Result.SetSuccess(roleService.GetRoleList());
		}

		[HttpPost]
		[Route("QueryPermissionsList")]
		public Result QueryPermissionsList(List<string> roles)
		{
			Expression<Func<Role, bool>> expression = (Role m) => true;
			if (roles != null && roles.Count > 0)
			{
				expression = expression.And((Role t) => roles.Contains(t.Name));
			}
			return Result.SetSuccess(roleService.QueryPermissionsList(expression));
		}

		[HttpGet]
		[Route("GetAllPageConfig")]
		[Log("GetAllPageConfig", LogType.SystemInfo)]
		public Result GetAllPageConfig()
		{
			return Result.SetSuccess(roleService.GetAllPageConfig());
		}

		[HttpGet]
		[Route("GetAllActionEntity")]
		[Log("GetAllActionEntity", LogType.SystemInfo)]
		public Result GetAllActionEntity()
		{
			return Result.SetSuccess(roleService.GetAllActionEntity());
		}

		[HttpPost]
		[Route("AddOneRole")]
		[Log("AddOneRole", LogType.OperateInfo, OperateType.Add)]
		public Result AddOneRole(Role role)
		{
			roleService.AddOneRole(role);
			base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(role));
			return Result.SetSuccess();
		}

		[HttpPost]
		[Route("DeleteRoles")]
		[Log("DeleteRoles", LogType.OperateInfo, OperateType.Del)]
		public Result DeleteRoles(List<string> ids)
		{
			IEnumerable<Role> value = roleService.QueryRolesById(ids);
			if (roleService.DeleteRoles(ids))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.RoleService_DeleteRoles_Condition_DeleteFail, "Deleting failed.");
		}

		[HttpPost]
		[Route("ReplaceOneRole")]
		[Log("ReplaceOneRole", LogType.OperateInfo, OperateType.Edit)]
		public Result ReplaceOneRole(Role role)
		{
			Role oneRoleByName = roleService.GetOneRoleByName(role);
			if (roleService.ReplaceOneRole(role))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(oneRoleByName));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(role));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.RoleService_ReplaceOneRole_Condition_UpdateFail, "Setting failed. 0 data was updated this time.", role);
		}
	}
	[ApiController]
	[Route("[controller]")]
	public class SchemeController : BaseController
	{
		private ISchemeService schemeService;

		public SchemeController(ISchemeService schemeService)
		{
			this.schemeService = schemeService;
		}

		[HttpGet]
		[Route("GetSchemeNames")]
		[Log("GetSchemeNames", LogType.SystemInfo)]
		public Result GetSchemeNames()
		{
			return Result.SetSuccess(schemeService.GetSchemeNames());
		}

		[HttpGet]
		[Route("GetFunctionalMethods")]
		public Result GetFunctionalMethods()
		{
			return Result.SetSuccess(schemeService.GetFunctionalMethods());
		}

		[HttpGet]
		[Route("GetSchemeList")]
		[Log("GetSchemeList", LogType.SystemInfo)]
		public Result GetSchemeList()
		{
			return Result.SetSuccess(schemeService.GetSchemeList());
		}

		[HttpPost]
		[Route("QueryScheme")]
		[Log("QueryScheme", LogType.OperateInfo, OperateType.Query)]
		public Result QueryScheme(string schemeName)
		{
			return Result.SetSuccess(schemeService.GetSingleSchemeByName(schemeName));
		}

		[HttpPost]
		[Route("SetSingleScheme")]
		[Log("SetSingleScheme", LogType.OperateInfo, OperateType.Edit)]
		public Result SetSingleScheme(Scheme scheme)
		{
			Scheme singleSchemeByName = schemeService.GetSingleSchemeByName(scheme.SchemeName);
			base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(singleSchemeByName));
			if (schemeService.SetSingleScheme(scheme))
			{
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(scheme));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_SetSingleScheme_Condition_SetSingleSchemeFailed, "Setting failed.");
		}

		[HttpPost]
		[Route("DelSingleScheme")]
		[Log("DelSingleScheme", LogType.OperateInfo, OperateType.Del)]
		public Result DelSingleScheme(Scheme scheme)
		{
			if (schemeService.DelSingleScheme(scheme))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(scheme));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_DelSingleScheme_Condition_DeleteSingleSchemeFailed, "Deleting failed.");
		}

		[HttpPost]
		[Route("SetManyScheme")]
		[Log("SetManyScheme", LogType.OperateInfo, OperateType.Edit)]
		public Result SetManyScheme(List<Scheme> schemes)
		{
			IEnumerable<Scheme> value = schemeService.QuerySchemeList((Scheme m) => schemes.Select((Scheme n) => n._id).Contains(m._id));
			if (schemeService.SetSchemeCategory(schemes))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(schemes));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_SetManyScheme_Condition_SetManySchemeFailed, "Setting failed.");
		}

		[HttpPost]
		[Route("DelManySchemeByCategory")]
		[Log("DelManySchemeByCategory", LogType.OperateInfo, OperateType.Del)]
		public Result DelManySchemeByCategory([FromForm] string category)
		{
			IEnumerable<Scheme> value = schemeService.QuerySchemeList((Scheme m) => m.Category == category);
			if (schemeService.DelManySchemeByCategory(category))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_DelManySchemeByCategory_Condition_DelManySchemeByCategoryFailed, "Deleting failed.");
		}

		[HttpGet]
		[Route("GetChargeSchemeNames")]
		[Log("GetChargeSchemeNames", LogType.SystemInfo)]
		public Result GetChargeSchemeNames()
		{
			return Result.SetSuccess(schemeService.GetChargeSchemeNames());
		}

		[HttpGet]
		[Route("GetChargeSchemeList")]
		[Log("GetChargeSchemeList", LogType.SystemInfo)]
		public Result GetChargeSchemeList()
		{
			return Result.SetSuccess(schemeService.GetChargeSchemeList());
		}

		[HttpPost]
		[Route("QueryChargeScheme")]
		[Log("QueryChargeScheme", LogType.OperateInfo, OperateType.Query)]
		public Result QueryChargeScheme(string schemeName)
		{
			return Result.SetSuccess(schemeService.GetSingleChargeSchemeByName(schemeName));
		}

		[HttpPost]
		[Route("SetSingleChargeScheme")]
		[Log("SetSingleChargeScheme", LogType.OperateInfo, OperateType.Edit)]
		public Result SetSingleChargeScheme(ChargeScheme scheme)
		{
			ChargeScheme singleChargeSchemeByName = schemeService.GetSingleChargeSchemeByName(scheme.SchemeName);
			base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(singleChargeSchemeByName));
			if (schemeService.SetSingleChargeScheme(scheme))
			{
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(scheme));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_SetSingleScheme_Condition_SetSingleSchemeFailed, "Setting failed.");
		}

		[HttpPost]
		[Route("DelSingleChargeScheme")]
		[Log("DelSingleChargeScheme", LogType.OperateInfo, OperateType.Del)]
		public Result DelSingleChargeScheme(ChargeScheme scheme)
		{
			if (schemeService.DelSingleChargeScheme(scheme))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(scheme));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_DelSingleScheme_Condition_DeleteSingleSchemeFailed, "Deleting failed.");
		}

		[HttpPost]
		[Route("SetManyChargeScheme")]
		[Log("SetManyChargeScheme", LogType.OperateInfo, OperateType.Edit)]
		public Result SetManyChargeScheme(List<ChargeScheme> schemes)
		{
			IEnumerable<ChargeScheme> value = schemeService.QueryChargeSchemeList((ChargeScheme m) => schemes.Select((ChargeScheme n) => n._id).Contains(m._id));
			if (schemeService.SetChargeSchemeCategory(schemes))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(schemes));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_SetManyScheme_Condition_SetManySchemeFailed, "Setting failed.");
		}

		[HttpPost]
		[Route("DelManyChargeSchemeByCategory")]
		[Log("DelManyChargeSchemeByCategory", LogType.OperateInfo, OperateType.Del)]
		public Result DelManyChargeSchemeByCategory([FromForm] string category)
		{
			IEnumerable<ChargeScheme> value = schemeService.QueryChargeSchemeList((ChargeScheme m) => m.Category == category);
			if (schemeService.DelManyChargeSchemeByCategory(category))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_DelManySchemeByCategory_Condition_DelManySchemeByCategoryFailed, "Deleting failed.");
		}

		[AllowAnonymous]
		[HttpGet]
		[Route("GetAllEnableDevices")]
		[Log("GetAllEnableDevices", LogType.SystemInfo)]
		public Result GetAllEnableDevices()
		{
			return Result.SetSuccess(schemeService.GetAllEnableDevices());
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("GetSingleInstructionById")]
		[Log("GetSingleInstructionById", LogType.SystemInfo)]
		public Result GetSingleInstructionById([FromForm] string id)
		{
			Instruction singleInstructionById = schemeService.GetSingleInstructionById(id);
			if (singleInstructionById != null)
			{
				return Result.SetSuccess(singleInstructionById);
			}
			return Result.SetErr(ErrCode.SchemeService_GetSingleInstructionById_Condition_GetSingleInstructionByIdFailed);
		}

		[AllowAnonymous]
		[HttpGet]
		[Route("GetInstructions")]
		[Log("GetInstructions", LogType.SystemInfo)]
		public Result GetInstructions()
		{
			return Result.SetSuccess(schemeService.GetInstructions());
		}

		[AllowAnonymous]
		[HttpGet]
		[Route("GetAnalyzeMethods")]
		[Log("GetAnalyzeMethods", LogType.SystemInfo)]
		public Result GetAnalyzeMethods()
		{
			return Result.SetSuccess(schemeService.GetAnalyzeMethods());
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("SetInstruction")]
		[Log("SetInstruction", LogType.OperateInfo, OperateType.Edit)]
		public Result SetInstruction(Instruction instruction)
		{
			Instruction value = schemeService.QueryInstructions((Instruction m) => m._id == instruction._id).FirstOrDefault();
			if (schemeService.SetInstruction(instruction))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(instruction));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_SetInstruction_Condition_SetInstructionFailed, "Setting failed.");
		}

		[HttpPost]
		[Route("SetInstructions")]
		[Log("SetInstructions", LogType.OperateInfo, OperateType.Edit)]
		public Result SetInstructions(List<Instruction> instructions)
		{
			IEnumerable<Instruction> instructions2 = schemeService.GetInstructions();
			if (schemeService.SetInstructions(instructions))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(instructions2));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(instructions));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_SetInstructions_Condition_SetInstructionsFailed, "Setting failed.");
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("DelInstruction")]
		[Log("DelInstruction", LogType.OperateInfo, OperateType.Del)]
		public Result DelInstruction(Instruction instruction)
		{
			Instruction value = schemeService.QueryInstructions((Instruction m) => m._id == instruction._id).FirstOrDefault();
			if (schemeService.DelInstruction(instruction))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_DelInstruction_Condition_DelInstructionFailed, "Deleting failed.");
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("ReNameInstructionCategory")]
		[Log("ReNameInstructionCategory", LogType.OperateInfo, OperateType.Edit)]
		public Result ReNameInstructionCategory(List<Instruction> instructions)
		{
			IEnumerable<Instruction> value = schemeService.QueryInstructions((Instruction m) => instructions.Select((Instruction n) => n._id).Contains(m._id));
			if (schemeService.ReNameInstructionCategory(instructions))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(instructions));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_ReNameInstructionCategory_Condition_ReNameInstructionCategoryFailed, "Setting failed.");
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("DelInstructionCategory")]
		[Log("DelInstructionCategory", LogType.OperateInfo, OperateType.Del)]
		public Result DelInstructionCategory(List<Instruction> instructions)
		{
			IEnumerable<Instruction> value = schemeService.QueryInstructions((Instruction m) => instructions.Select((Instruction n) => n._id).Contains(m._id));
			if (schemeService.DelInstructionCategory(instructions))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_DelInstructionCategory_Condition_DelInstructionCategoryFailed, "Deleting failed.");
		}

		[HttpPost]
		[Route("ExportInstruction")]
		[Log("ExportInstruction", LogType.OperateInfo, OperateType.Export)]
		public Result ExportInstruction(List<string> categorys)
		{
			IEnumerable<Instruction> enumerable = schemeService.QueryInstructions((Instruction m) => categorys.Contains(m.Category));
			base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(enumerable));
			return Result.SetSuccess(enumerable);
		}

		[HttpPost]
		[Route("ImportInstruction")]
		[Log("ImportInstruction", LogType.OperateInfo, OperateType.Import)]
		public Result ImportInstruction(List<Instruction> instructions)
		{
			base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(instructions));
			if (schemeService.SetInstructions(instructions))
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SchemeService_ImportInstruction_Condition_ImportInstructionFailed);
		}
	}
	[ApiController]
	[Route("[controller]")]
	public class SystemConfigController : BaseController
	{
		private protected readonly ISystemCongfigService configService;

		private protected readonly IChannelService channelService;

		public SystemConfigController(ISystemCongfigService configService, IChannelService channelService)
		{
			this.configService = configService;
			this.channelService = channelService;
		}

		[HttpGet]
		[Route("GetSystemConfig")]
		[Log("GetSystemConfig", LogType.SystemInfo)]
		[AllowAnonymous]
		public Result GetSystemConfig()
		{
			return Result.SetSuccess(configService.GetConfig());
		}

		[HttpPost]
		[Route("SetSystemConfig")]
		[Log("SetSystemConfig", LogType.OperateInfo, OperateType.Edit)]
		public Result SetSystemConfig(List<SystemConfig> models)
		{
			List<SystemConfig> value = configService.GetConfig().ToList();
			if (configService.SetConfig(models))
			{
				if (models.Any((SystemConfig m) => m.ConfigurationItem == "ChannelCount"))
				{
					AppSettings.ChannelCount = models.First((SystemConfig m) => m.ConfigurationItem == "ChannelCount").SetValue;
				}
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(models));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SystemConfigService_SetSystemConfig_Condition_SetSystemConfigFailed, "Setting failed.");
		}

		[HttpPost]
		[Route("SetSingleSystemConfig")]
		[Log("SetSingleSystemConfig", LogType.OperateInfo, OperateType.Edit)]
		public Result SetSingleSystemConfig(SystemConfig config)
		{
			KeyValuePair<string, string> keyValuePair = configService.GetSystemConfigByItemStrings(new List<string> { config.ConfigurationItem }).FirstOrDefault();
			if (configService.SetSingleSystemConfig(config))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(keyValuePair));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(config));
				return Result.SetSuccess(1);
			}
			return Result.SetErr(ErrCode.SystemConfigService_SetSingleSystemConfig_Condition_SetSingleSystemConfigFailed, "Setting failed. 0 data was updated this time.");
		}

		[HttpPost]
		[Route("ChangeSystemRunMode")]
		[Log("ChangeSystemRunMode", LogType.OperateInfo, OperateType.Edit)]
		public Result ChangeSystemRunMode()
		{
			SystemConfig systemConfig = configService.GetSingleSystemConfigByItem("InDebug");
			if (systemConfig == null)
			{
				systemConfig = new SystemConfig
				{
					ConfigurationItem = "InDebug"
				};
			}
			systemConfig.SetValue = (GlobalParameter.InDebug ? "0" : "1");
			if (configService.SetSingleSystemConfig(systemConfig))
			{
				GlobalParameter.InDebug = !GlobalParameter.InDebug;
				return Result.SetSuccess(systemConfig.SetValue);
			}
			return Result.SetErr(ErrCode.SystemConfigService_ChangeSystemRunMode_Condition_ChangeSystemRunModeFailed);
		}

		[HttpPost]
		[Route("GetConfigByItemStrings")]
		[Log("GetConfigByItemStrings", LogType.SystemInfo)]
		public Result GetConfigByItemStrings(List<string> items)
		{
			return Result.SetSuccess(configService.GetSystemConfigByItemStrings(items));
		}

		[HttpPost]
		[Route("GetSingleSystemConfigByItem")]
		[Log("GetSingleSystemConfigByItem", LogType.SystemInfo)]
		public Result GetSingleSystemConfigByItem([FromForm] string item)
		{
			return Result.SetSuccess(configService.GetSingleSystemConfigByItem(item));
		}

		[HttpGet]
		[Route("GetCusMethods")]
		public Result GetCusMethods()
		{
			return configService.GetCusMethods();
		}

		[AllowAnonymous]
		[HttpGet]
		[Route("GetUnicode")]
		[Log("GetUnicode", LogType.SystemInfo)]
		public Result GetUnicode()
		{
			return Result.SetSuccess(configService.GetUnicode());
		}

		[HttpPost]
		[Route("UnicodeChanged")]
		[Log("UnicodeChanged", LogType.OperateInfo, OperateType.Edit)]
		public Result UnicodeChanged([FromForm] string unicode)
		{
			string unicode2 = configService.GetUnicode();
			if (configService.UnicodeChanged(unicode))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(unicode2));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(unicode));
				return Result.SetSuccess(unicode);
			}
			return Result.SetErr(ErrCode.SystemConfigService_UnicodeChanged_Condition_UnicodeChangedFailed);
		}

		[HttpGet]
		[Route("GetSupportUnicode")]
		[AllowAnonymous]
		public Result GetSupportUnicode()
		{
			return Result.SetSuccess(configService.GetSupportUnicode());
		}

		[HttpPost]
		[Route("RegChannel")]
		public Result RegChannel(ChannelQuery query)
		{
			ChannelStateInfo channelStateInfo = channelService.RegChannel(query);
			return Result.SetSuccess(query);
		}

		[HttpGet]
		[Route("GetChannels")]
		public Result GetChannels()
		{
			IEnumerable<ChannelStateInfo> channels = channelService.GetChannels();
			return Result.SetSuccess(channels);
		}

		[HttpPost]
		[Route("DeleteChannel")]
		public Result DeleteChannel(ChannelQuery query)
		{
			return channelService.DeleteChannel(query).Convert();
		}

		[HttpPost]
		[Route("DeleteAllChannel")]
		public Result DeleteAllChannel()
		{
			return channelService.DeleteAllChannel().Convert();
		}

		[HttpGet]
		[Route("GetDevices")]
		[Log("GetDevices", LogType.SystemInfo)]
		public Result GetDevices()
		{
			return Result.SetSuccess(configService.GetDevices());
		}

		[HttpPost]
		[Route("SetDevices")]
		[Log("SetDevices", LogType.OperateInfo, OperateType.Edit)]
		public Result SetDevices(List<Device> devices)
		{
			List<string> list = new List<string>();
			foreach (Device device in devices)
			{
				list.Add(device.DevName);
			}
			IEnumerable<Device> devicesByName = configService.GetDevicesByName(list);
			if (configService.SetDevices(devices))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(devicesByName));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(devices));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SystemConfigService_SetDevices_Condition_SetDevicesFailed, "Setting failed.");
		}

		[HttpPost]
		[Route("DelDevice")]
		[Log("DelDevice", LogType.OperateInfo, OperateType.Del)]
		public Result DelDevice(Device device)
		{
			if (configService.DelDevice(device))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(device));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SystemConfigService_DelDevice_Condition_DeleteDeviceFailed, "Deleting failed.");
		}

		[HttpGet]
		[Route("GetEnableCanDevices")]
		[Log("GetEnableCanDevices", LogType.SystemInfo)]
		public Result GetEnableCanDevices()
		{
			return Result.SetSuccess(configService.GetEnableCanDevices());
		}

		[HttpGet]
		[Route("FormatChannelNamePCAN")]
		public Result FormatChannelName_PCAN()
		{
			return Result.SetSuccess(configService.FormatChannelName_PCAN());
		}

		[HttpGet]
		[Route("GetPN_CodeFilters")]
		public Result GetPN_CodeFilters()
		{
			return Result.SetSuccess(configService.GetPN_CodeFilters());
		}

		[HttpPost]
		[Route("SetPN_CodeFilters")]
		[Log("SetPN_CodeFilters", LogType.OperateInfo, OperateType.Edit)]
		public Result SetPN_CodeFilters(IEnumerable<PN_CodeFilter> PN_CodeFilters)
		{
			if (configService.SetPN_CodeFilters(PN_CodeFilters))
			{
				IEnumerable<PN_CodeFilter> pN_CodeFilters = configService.GetPN_CodeFilters();
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(pN_CodeFilters));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(PN_CodeFilters));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SystemConfigService_SetPN_CodeFilters_Condition_SetPNCodeFiltersFailed, "Setting failed.");
		}

		[HttpPost]
		[Route("DelSinglePN_CodeFilterById")]
		[Log("DelSinglePN_CodeFilterById", LogType.OperateInfo, OperateType.Del)]
		public Result DelSinglePN_CodeFilterById([FromBody] string id)
		{
			if (configService.DelSinglePN_CodeFilterById(id))
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SystemConfigService_DelSinglePN_CodeFilterById_Condition_DelSinglePNCodeFilterByIdFailed, "Deleting failed. 0 data is deleted this time.");
		}

		[HttpGet]
		[Route("GetDatabaseSize")]
		[Log("GetDatabaseSize", LogType.SystemInfo)]
		public Result GetDatabaseSize()
		{
			return Result.SetSuccess(configService.GetDatabaseSize());
		}

		[HttpGet]
		[Route("GetDatabaseBackupInfo")]
		[Log("GetDatabaseBackupInfo", LogType.SystemInfo)]
		public Result GetDatabaseBackupInfo()
		{
			return Result.SetSuccess(configService.GetDatabaseBackupInfo());
		}

		[HttpPost]
		[Route("UpdateBackupInfo")]
		[Log("UpdateBackupInfo", LogType.OperateInfo, OperateType.Edit)]
		public Result UpdateBackupInfo(DBBackupInfo backupInfo)
		{
			if (configService.UpdateBackupInfo(backupInfo) == 1)
			{
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.SystemConfigService_UpdateBackupInfo_Condition_UpdateBackupInfoFailed);
		}

		[HttpPost]
		[Route("DatabaseBackup")]
		[Log("DatabaseBackup", LogType.OperateInfo, OperateType.Export)]
		public Result DatabaseBackup([FromBody] string path)
		{
			return configService.DatabaseBackup(path);
		}

		[HttpPost]
		[Route("DatabaseRestore")]
		[Log("DatabaseRestore", LogType.OperateInfo, OperateType.Import)]
		public Result DatabaseRestore([FromBody] string path)
		{
			if (configService.DatabaseRestore(path))
			{
				return Result.SetSuccess("path");
			}
			return Result.SetErr(ErrCode.SystemConfigService_DatabaseRestore_Condition_DatabaseRestoreFailed);
		}

		[HttpPost]
		[Route("SetBurnRobotConfig")]
		[Log("SetBurnRobotConfig", LogType.OperateInfo, OperateType.Edit)]
		public Result SetBurnRobotConfig(BurnRobot burn)
		{
			return configService.SetBurnRobotConfig(burn);
		}

		[HttpPost]
		[Route("DelBurnRobotConfig")]
		[Log("DelBurnRobotConfig", LogType.OperateInfo, OperateType.Del)]
		public Result DelBurnRobotConfig([FromBody] string id)
		{
			return configService.DelBurnRobotConfig(id);
		}

		[HttpGet]
		[Route("GetBurnRobotConfigs")]
		public Result GetBurnRobotConfigs()
		{
			return configService.GetBurnRobotConfigs();
		}

		[HttpPost]
		[Route("QuerySingleBurnRobotConfig")]
		[Log("QuerySingleBurnRobotConfig", LogType.OperateInfo, OperateType.Query)]
		public Result QuerySingleBurnRobotConfig([FromBody] string id)
		{
			return configService.QuerySingleBurnRobotConfig(id);
		}

		[HttpGet]
		[Route("GetOneEngineRemoteStartParameters")]
		public Result GetOneEngineRemoteStartParameters()
		{
			return configService.GetOneEngineRemoteStartParameters();
		}

		[HttpPost]
		[Route("SetOneEngineRemoteStartParameters")]
		public Result SetOneEngineRemoteStartParameters(Volvo_RemoteStartParameter parameter)
		{
			return configService.SetOneEngineRemoteStartParameters(parameter);
		}

		[HttpPost]
		[Route("VerifyServiceSoftwareVersion")]
		[AllowAnonymous]
		public Result VerifyServiceSoftwareVersion([FromBody] string version)
		{
			return configService.VerifyServiceSoftwareVersion(version);
		}

		[HttpGet]
		[Route("RuntimeExists")]
		[AllowAnonymous]
		public Result RuntimeExists()
		{
			return configService.RuntimeExists();
		}

		[HttpGet]
		[Route("QueryRuntime")]
		[AllowAnonymous]
		public Result QueryRuntime()
		{
			return configService.QueryRuntime();
		}

		[HttpPost]
		[Route("UpdateRuntime")]
		[AllowAnonymous]
		public Result UpdateRuntime([FromBody] long runtime)
		{
			return configService.UpdateRuntime(runtime);
		}

		[HttpGet]
		[Route("EnableProbeLimit")]
		public Result EnableProbeLimit()
		{
			return configService.EnableProbeLimit();
		}

		[HttpGet]
		[Route("ProbeLimits")]
		public Result ProbeLimits()
		{
			return configService.ProbeLimits();
		}

		[HttpPost]
		[Route("SetProbeLimit")]
		[Log("SetProbeLimit", LogType.OperateInfo, OperateType.Edit)]
		public Result SetProbeLimit(ProbeLimit probeLimit)
		{
			return configService.SetProbeLimit(probeLimit);
		}

		[HttpPost]
		[Route("SetProbeLimits")]
		[Log("SetProbeLimits", LogType.OperateInfo, OperateType.Edit)]
		public Result SetProbeLimits(List<ProbeLimit> probeLimits)
		{
			return configService.SetProbeLimits(probeLimits);
		}

		[HttpPost]
		[Route("QueryProbeLimit")]
		[Log("QueryProbeLimit", LogType.OperateInfo, OperateType.Query)]
		public Result QueryProbeLimit(ProbeRequest request)
		{
			return configService.QueryProbeLimit(request);
		}

		[HttpPost]
		[Route("ClearProbeICount")]
		[Log("ClearProbeICount", LogType.OperateInfo, OperateType.Edit)]
		public Result ClearProbeICount(ProbeRequest request)
		{
			return configService.ClearProbeICount(request);
		}

		[HttpPost]
		[Route("DelProbeLimit")]
		[Log("DelProbeLimit", LogType.OperateInfo, OperateType.Del)]
		public Result DelProbeLimit(ProbeLimit probeLimit)
		{
			return configService.DelProbeLimit(probeLimit);
		}

		[HttpGet]
		[Route("ComparisonTables")]
		public Result ComparisonTables()
		{
			return configService.ComparisonTables();
		}

		[HttpPost]
		[Route("DeleteComparisonTable")]
		[Log("DeleteComparisonTable", LogType.OperateInfo, OperateType.Del)]
		public Result DeleteComparisonTable([FromBody] string tableName)
		{
			return configService.DeleteComparisonTable(tableName);
		}

		[HttpGet]
		[Route("ResTemperatureFactorDetails")]
		public Result ResTemperatureFactorDetails()
		{
			return configService.ComparisonTableDetails<ResTemperatureFactor>();
		}

		[HttpPost]
		[Route("ImportResTemperatureFactor")]
		[Log("ImportResTemperatureFactor", LogType.OperateInfo, OperateType.Import)]
		public Result ImportResTemperatureFactor(IEnumerable<ResTemperatureFactor> resTemperatureFactorDetails)
		{
			return configService.ImportComparisonTable(resTemperatureFactorDetails);
		}

		[HttpGet]
		[Route("GetMasterInfo")]
		public Result GetMasterInfo()
		{
			return configService.GetMasterInfo();
		}

		[HttpPost]
		[Route("SetMasterInfo")]
		[Log("SetMasterInfo", LogType.OperateInfo, OperateType.Edit)]
		public Result SetMasterInfo(MasterLimit master)
		{
			return configService.SetMasterInfo(master);
		}

		[HttpGet]
		[Route("MasterCompleted")]
		public Result MasterCompleted()
		{
			return configService.MasterCompleted();
		}
	}
	[ApiController]
	[Route("[controller]")]
	public class SystemLogController : BaseController
	{
		private readonly ISystemLogService systemLogService;

		public SystemLogController(ISystemLogService systemLogService)
		{
			this.systemLogService = systemLogService;
		}

		[HttpPost]
		[Route("QueryLogInfos")]
		public Result QueryLogInfos(LogQueryCondition condition)
		{
			return Result.SetSuccess(systemLogService.QueryLogInfos(condition));
		}

		[HttpPost]
		[Route("QueryLogInfoDetail")]
		public Result QueryLogInfoDetail([FromBody] string id)
		{
			return Result.SetSuccess(systemLogService.QueryLogInfoDetail(id));
		}

		[HttpGet]
		[Route("GetFaultRecordForTheDay")]
		public Result GetFaultRecordForTheDay()
		{
			return Result.SetSuccess(systemLogService.GetFaultRecordForTheDay());
		}

		[HttpPost]
		[Route("SetFaultRecords")]
		public Result SetFaultRecords(IEnumerable<FaultRecord> faultRecords)
		{
			return systemLogService.SetFaultRecords(faultRecords);
		}

		[HttpPost]
		[Route("ClearLog")]
		[Log("ClearLog", LogType.OperateInfo, OperateType.Del)]
		public Result ClearLog([FromBody] LogType logType)
		{
			return systemLogService.ClearLog(logType);
		}
	}
	[ApiController]
	[Route("[controller]")]
	public class UserController : BaseController
	{
		private readonly IJwtService jwtService;

		private readonly IUserService userService;

		public UserController(IJwtService jwtService, IUserService userService)
		{
			this.jwtService = jwtService;
			this.userService = userService;
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("Login")]
		[Log("Login", LogType.OperateInfo, OperateType.Login)]
		public Result Login([FromBody] Login login)
		{
			if (jwtService.IsAuthenticated(login, out var token))
			{
				return Result.SetSuccess(token);
			}
			base.HttpContext.Response.StatusCode = 401;
			return Result.SetErr(ErrCode.UserService_Login_Condition_AuthenticatedFailed, "Authentication failed.");
		}

		[HttpGet]
		[Route("GetOnlineUserInfo")]
		[Log("GetOnlineUserInfo", LogType.SystemInfo)]
		public Result GetOnlineUserInfo()
		{
			ClaimsPrincipal user = base.Response.HttpContext.User;
			try
			{
				OnlineUser online = new OnlineUser
				{
					UserId = user.Claims.First((Claim m) => m.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier").Value,
					UserName = user.Claims.First((Claim m) => m.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value
				};
				if (userService.GetOnlineUserById(ref online))
				{
					return Result.SetSuccess(online);
				}
				return Result.SetErr(ErrCode.UserService_GetOnlineUserInfo_Condition_GetOnlineUserInfoFailed, "Get user role failed");
			}
			catch (Exception ex)
			{
				DataTools.SaveDebugModeToDisk(ErrCode.UserService_GetOnlineUserInfo_Exception_SystemException, ex.ToString());
				return Result.SetErr(ErrCode.UserService_GetOnlineUserInfo_Exception_SystemException, ex.Message);
			}
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("Logout")]
		[Log("Logout", LogType.OperateInfo, OperateType.Login)]
		public Result Logout()
		{
			return Result.SetSuccess();
		}

		[HttpPost]
		[Route("CreateUser")]
		[Log("CreateUser", LogType.OperateInfo, OperateType.Add)]
		public Result CreateUser([FromBody] User user)
		{
			string err = string.Empty;
			if (userService.CreateUser(user, out err))
			{
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(user));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.UserService_CreateUser_Condition_CreateUserFailed, err);
		}

		[HttpGet]
		[Route("GetUserList")]
		[Log("GetUserList", LogType.SystemInfo)]
		public Result GetUserList()
		{
			return Result.SetSuccess(userService.GetUserList());
		}

		[HttpGet]
		[Route("GetUserInfo")]
		public Result GetUserInfo()
		{
			ClaimsPrincipal user = base.Response.HttpContext.User;
			string value = user.Claims.First((Claim m) => m.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier").Value;
			User userByUserId = userService.GetUserByUserId(value);
			if (userByUserId == null)
			{
				return Result.SetErr(ErrCode.UserService_GetUserInfo_Condition_GetUserInfoFailed, "User[" + value + "] not found]");
			}
			return Result.SetSuccess(userByUserId);
		}

		[HttpPost]
		[Route("SetUser")]
		[Log("SetUser", LogType.OperateInfo, OperateType.Edit)]
		public Result SetUser(User user)
		{
			User userByUserId = userService.GetUserByUserId(user.UserId);
			if (userService.SetUser(user))
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(userByUserId));
				base.Response.HttpContext.Items.Add("curModel", JsonConvert.SerializeObject(user));
				return Result.SetSuccess();
			}
			return Result.SetErr(ErrCode.UserService_SetUser_Condition_SetUserFailed, "Setting failed.");
		}

		[HttpPost]
		[Route("DeleteUser")]
		[Log("DeleteUser", LogType.OperateInfo, OperateType.Del)]
		public Result DeleteUser(List<string> ids)
		{
			IEnumerable<User> value = userService.QueryUsersById(ids);
			int num = userService.DeleteUser(ids);
			if (num == ids.Count)
			{
				base.Response.HttpContext.Items.Add("oriModel", JsonConvert.SerializeObject(value));
				return Result.SetSuccess(num);
			}
			return Result.SetErr(ErrCode.UserService_DeleteUser_Condition_DeleteUserFailed, $"Deleting failed. {num} data is deleted this time.", num);
		}
	}
	[ApiController]
	[Route("[controller]")]
	public class WeatherForecastController : BaseController
	{
		private static readonly string[] Summaries = new string[10] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };

		private readonly IDbContext ctx;

		private readonly LoggerAsync logger;

		private readonly DeviceManage mGT;

		public WeatherForecastController(IDbContext ctx, DeviceManage mGT)
		{
			this.ctx = ctx;
			this.mGT = mGT;
		}

		[HttpGet]
		[Route("Test")]
		[AllowAnonymous]
		public JsonResult Get()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < 10; i++)
			{
				list.Add(i.ToString());
			}
			return Json(list[9]);
		}

		[HttpGet]
		[Route("FunctionDebug")]
		[AllowAnonymous]
		public JsonResult FunctionDebug()
		{
			return Json("OK");
		}

		[HttpGet]
		[Route("SendTest")]
		[AllowAnonymous]
		public JsonResult SendTest()
		{
			IDevice device = mGT.GetDevice("CANFD_200U_Channel1");
			Result data = device.Send(new Command
			{
				IsUDS = false,
				RequestID = "7c0",
				Content = "02 10 03"
			});
			return Json(data);
		}

		[HttpGet]
		[Route("GetDataTable2")]
		[AllowAnonymous]
		[EnableCors("CorsPolicy")]
		public JsonResult GetDataTable2()
		{
			List<List<object>> list = new List<List<object>>();
			list.Add(new List<object>
			{
				"Month", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"10", "11", "12"
			});
			List<object> list2 = new List<object> { "PASS" };
			List<object> list3 = new List<object> { "FAIL" };
			List<object> list4 = new List<object> { "TOTAL" };
			Random random = new Random();
			for (int i = 0; i < 12; i++)
			{
				int num = random.Next(1500, 3000);
				int num2 = random.Next(200, 1500);
				list2.Add(num);
				list3.Add(num2);
				list4.Add(num + num2);
			}
			list.Add(list2);
			list.Add(list3);
			list.Add(list4);
			return Json(list);
		}

		[HttpGet]
		[Route("GetDataTable3")]
		[AllowAnonymous]
		[EnableCors("CorsPolicy")]
		public JsonResult GetDataTable3()
		{
			Random random = new Random();
			double temperature = (double)random.Next(1800, 4200) * 1.0 / 100.0;
			double humidness = (double)random.Next(3000, 7200) * 1.0 / 100.0;
			return Json(new
			{
				title = "Temperature and humidity",
				temperature = temperature,
				humidness = humidness
			});
		}

		[HttpGet]
		[Route("GetDiskInfo")]
		[AllowAnonymous]
		[EnableCors("CorsPolicy")]
		public Result GetDiskInfo()
		{
			string hardDiskName = AppDomain.CurrentDomain.BaseDirectory.Substring(0, 1) + ":\\";
			DriveInfo[] drives = DriveInfo.GetDrives();
			DriveInfo driveInfo = drives.ToList().FirstOrDefault((DriveInfo m) => m.Name == hardDiskName);
			return Result.SetSuccess(new DiskInfo
			{
				TotalSize = driveInfo.TotalSize / 1048576,
				TotalFreeSpace = driveInfo.TotalFreeSpace / 1048576
			});
		}

		[HttpGet]
		[Route("OK")]
		[AllowAnonymous]
		public JsonResult Test()
		{
			return Json(new
			{
				title = "Temperature and humidity",
				temperature = 1,
				humidness = 2
			});
		}

		[HttpGet]
		[Route("ThrowException")]
		[AllowAnonymous]
		public JsonResult ThrowException()
		{
			List<int> list = new List<int>();
			return Json(list[1]);
		}
	}
}
namespace SystemPlatform.Controllers.ExtProgram.EIS
{
	[Route("[controller]")]
	[ApiController]
	public class EISController : BaseController
	{
		private readonly EIS01A_30TestService service;

		public EISController(EIS01A_30TestService service)
		{
			this.service = service;
		}

		[HttpPost]
		[Route("InitTest")]
		[Log("InitTest", LogType.OperateInfo, OperateType.Execute)]
		public Result InitTest(BeginTestModel begin)
		{
			return service.InitTest(begin);
		}

		[HttpPost]
		[Route("BeginTest")]
		[Log("BeginTest", LogType.OperateInfo, OperateType.Execute)]
		public Result BeginTest(BeginTestModel begin)
		{
			return service.BeginTest(begin);
		}

		[HttpPost]
		[Route("ProStop")]
		[Log("ProStop", LogType.OperateInfo, OperateType.Execute)]
		public Result ProStop(BeginTestModel begin)
		{
			return service.ProStop(begin);
		}

		[HttpPost]
		[Route("EisHisSearch")]
		[Log("EisHisSearch", LogType.OperateInfo, OperateType.Query)]
		public Result EisHisSearch(DataQuery<EisHisIndex> condition)
		{
			return Result.SetSuccess(service.EisHisSearch(condition));
		}

		[HttpPost]
		[Route("EISHisDataDetail")]
		[Log("EISHisDataDetail", LogType.OperateInfo, OperateType.Query)]
		public Result EISHisDataDetail([FromBody] string id)
		{
			return Result.SetSuccess(service.EISHisDataDetail(id));
		}

		[HttpPost]
		[Route("EISDataDetail")]
		public Result EISDataDetail([FromBody] string id)
		{
			return Result.SetSuccess(service.EISDataDetail(id));
		}

		[HttpGet]
		[Route("EISDevices")]
		public Result EISDevices()
		{
			return Result.SetSuccess(service.EISDevices());
		}

		[HttpGet]
		[Route("EISProjects")]
		[AllowAnonymous]
		public Result EISProjects()
		{
			return Result.SetSuccess(service.Projects());
		}
	}
}
