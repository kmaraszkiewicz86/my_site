using kmaraszkiewicz.webapi.Exceptions;
using kmaraszkiewicz.webapi.Log4Net;
using kmaraszkiewicz.webapi.Models.Auth.ViewModel;
using Localization;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using System;
using System.Threading.Tasks;
using System.Web.Http;

namespace kmaraszkiewicz.webapi.Controllers
{
	/// <summary>
	/// Base class of api controllers
	/// </summary>
	/// <seealso cref="System.Web.Http.ApiController" />
	public class BaseApiController : ApiController
	{
		/// <summary>
		/// Instance of <see cref="Log4NetUtils"/>
		/// </summary>
		private readonly Log4NetUtils _log4NetUtils;

		/// <summary>
		/// Gets the access <see cref="ISecureDataFormat{AuthenticationTicket}"/>.
		/// </summary>
		/// <value>
		/// Object of <see cref="ISecureDataFormat{AuthenticationTicket}"/>.
		/// </value>
		public ISecureDataFormat<AuthenticationTicket> AccessTokenFormat { get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="BaseApiController"/> class.
		/// </summary>
		public BaseApiController()
		{
			_log4NetUtils = new Log4NetUtils();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="BaseApiController"/> class.
		/// </summary>
		/// <param name="accessTokenFormat"><see cref="AccessTokenFormat"/></param>
		public BaseApiController(ISecureDataFormat<AuthenticationTicket> accessTokenFormat)
		{
			AccessTokenFormat = accessTokenFormat;
		}

		#region Helpers

		/// <summary>
		/// Gets the error result.
		/// </summary>
		/// <param name="result">The result.</param>
		/// <returns>return <see cref="IHttpActionResult"/> object</returns>
		protected IHttpActionResult GetErrorResult(IdentityResult result)
		{
			if (result == null)
			{
				return InternalServerError();
			}

			if (!result.Succeeded)
			{
				if (result.Errors != null)
				{
					foreach (string error in result.Errors)
					{
						ModelState.AddModelError("", error);
					}
				}

				if (ModelState.IsValid)
				{
					// No ModelState errors are available to send, so just return an empty BadRequest.
					return BadRequest();
				}

				return BadRequest(ModelState);
			}

			return null;
		}

		/// <summary>
		/// Set <paramref name="action"/> in try catch block.
		/// </summary>
		/// <typeparam name="TReturn">The type of the return.</typeparam>
		/// <param name="model">The model.</param>
		/// <param name="action">The action.</param>
		/// <returns>return <see cref="Task{TReturn}"/> object</returns>
		protected TReturn OnModelRequest<TReturn>(object model, Func<TReturn> action)
			where TReturn : BaseViewModel, new()
		{
			return OnModelRequest(() =>
			{
				if (model == null)
					throw new BadRequestException(LocalizationResource.NullModelState);

				if (!ModelState.IsValid)
					throw new ModelStateException(ModelState);

				return action();
			});
		}

		/// <summary>
		/// Set <paramref name="action"/> in try catch block.
		/// </summary>
		/// <typeparam name="TReturn">The type of the return.</typeparam>
		/// <param name="action">The action.</param>
		/// <returns>return <see cref="TReturn"/> object</returns>
		protected TReturn OnModelRequest<TReturn>(Func<TReturn> action)
			where TReturn : BaseViewModel, new()
		{
			try
			{
				return action();
			}
			catch (BadRequestException err)
			{
				_log4NetUtils.Error(err);
				return BaseViewModel.GetErrorModel<TReturn>(err.Message);
			}
			catch (IdentityResultException err)
			{
				_log4NetUtils.Error(err);
				return BaseViewModel.GetErrorModel<TReturn>(err.Message);
			}
			catch (ModelStateException err)
			{
				_log4NetUtils.Error(err);
				return BaseViewModel.GetErrorModel<TReturn>(err.Message);
			}
			catch (NotFoundException err)
			{
				_log4NetUtils.Error(err);
				return BaseViewModel.GetErrorModel<TReturn>(err.Message);
			}
		}

		/// <summary>
		/// Set <paramref name="action"/> in try catch block.
		/// </summary>
		/// <param name="action">The action.</param>
		/// <returns>return <see cref="Task{IHttpActionResult}"/> object</returns>
		protected IHttpActionResult OnHttpActionResultRequest(object model, Func<IHttpActionResult> action)
		{
			return OnHttpActionResultRequest(() =>
			{
				if (model == null)
					throw new BadRequestException(LocalizationResource.NullModelState);

				if (!ModelState.IsValid)
					throw new ModelStateException(ModelState);

				return action();
			});
		}

		/// <summary>
		/// Set <paramref name="action"/> in try catch block.
		/// </summary>
		/// <param name="action">The action.</param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		protected IHttpActionResult OnHttpActionResultRequest(Func<IHttpActionResult> action)
		{
			try
			{
				return action();
			}
			catch (BadRequestException err)
			{
				_log4NetUtils.Error(err);
				return BadRequest(err.Message);
			}
			catch (IdentityResultException err)
			{
				_log4NetUtils.Error(err);
				return GetErrorResult(err.Result);
			}
			catch (ModelStateException err)
			{
				_log4NetUtils.Error(err);
				return BadRequest(err.ModelState);
			}
			catch (NotFoundException err)
			{
				_log4NetUtils.Error(err);
				return NotFound();
			}
		}

		/// <summary>
		/// Set <paramref name="action"/> in try catch block.
		/// </summary>
		/// <param name="action">The action.</param>
		/// <returns>return <see cref="Task{IHttpActionResult}"/> object</returns>
		protected async Task<IHttpActionResult> OnHttpActionResultRequestAsync(object model, Func<Task<IHttpActionResult>> action)
		{
			return await OnHttpActionResultRequestAsync(async () =>
			{
				if (model == null)
					throw new BadRequestException(LocalizationResource.NullModelState);

				if (!ModelState.IsValid)
					throw new ModelStateException(ModelState);

				return await action();
			});
		}

		/// <summary>
		/// Set <paramref name="action"/> in try catch block.
		/// </summary>
		/// <param name="action">The action.</param>
		/// <returns><see cref="Task{IHttpActionResult}"/></returns>
		protected async Task<IHttpActionResult> OnHttpActionResultRequestAsync(Func<Task<IHttpActionResult>> action)
		{
			try
			{
				return await action();
			}
			catch (BadRequestException err)
			{
				_log4NetUtils.Error(err);
				return BadRequest(err.Message);
			}
			catch (IdentityResultException err)
			{
				_log4NetUtils.Error(err);
				return GetErrorResult(err.Result);
			}
			catch (ModelStateException err)
			{
				_log4NetUtils.Error(err);
				return BadRequest(err.ModelState);
			}
			catch (NotFoundException err)
			{
				_log4NetUtils.Error(err);
				return NotFound();
			}
		}

		#endregion
	}
}
