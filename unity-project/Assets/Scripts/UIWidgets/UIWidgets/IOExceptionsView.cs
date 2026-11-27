using System;
using System.IO;
using System.Security;
using UIWidgets.Styles;
using UnityEngine;

namespace UIWidgets
{
	public class IOExceptionsView : MonoBehaviour, IStylable
	{
		[SerializeField]
		public GameObject ErrorArgument;

		[SerializeField]
		public GameObject ErrorLongPath;

		[SerializeField]
		public GameObject ErrorUnauthorizedAccess;

		[SerializeField]
		public GameObject ErrorSecurity;

		[SerializeField]
		public GameObject ErrorDirectoryNotFound;

		[SerializeField]
		public GameObject ErrorIO;

		protected GameObject currentError;

		private bool isInited;

		public virtual GameObject CurrentError
		{
			get
			{
				return currentError;
			}
			set
			{
				if (currentError != null)
				{
					currentError.gameObject.SetActive(false);
				}
				currentError = value;
				if (currentError != null)
				{
					currentError.gameObject.SetActive(true);
				}
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				ErrorArgument.SetActive(false);
				ErrorLongPath.SetActive(false);
				ErrorUnauthorizedAccess.SetActive(false);
				ErrorSecurity.SetActive(false);
				ErrorDirectoryNotFound.SetActive(false);
				ErrorIO.SetActive(false);
			}
		}

		public virtual void Execute(Action action)
		{
			Init();
			CurrentError = null;
			try
			{
				action();
			}
			catch (UnauthorizedAccessException)
			{
				CurrentError = ErrorUnauthorizedAccess;
			}
			catch (SecurityException)
			{
				CurrentError = ErrorSecurity;
			}
			catch (DirectoryNotFoundException)
			{
				CurrentError = ErrorDirectoryNotFound;
			}
			catch (PathTooLongException)
			{
				CurrentError = ErrorLongPath;
			}
			catch (IOException)
			{
				CurrentError = ErrorIO;
			}
			catch (ArgumentNullException)
			{
				CurrentError = ErrorArgument;
			}
			catch (ArgumentException)
			{
				CurrentError = ErrorArgument;
			}
		}

		public virtual bool SetStyle(Style style)
		{
			style.IOCollectionsErrors.ApplyTo(ErrorArgument);
			style.IOCollectionsErrors.ApplyTo(ErrorLongPath);
			style.IOCollectionsErrors.ApplyTo(ErrorUnauthorizedAccess);
			style.IOCollectionsErrors.ApplyTo(ErrorSecurity);
			style.IOCollectionsErrors.ApplyTo(ErrorDirectoryNotFound);
			style.IOCollectionsErrors.ApplyTo(ErrorIO);
			return true;
		}
	}
}
