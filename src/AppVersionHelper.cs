using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace GPSoftware.Core {

    /// <summary>
    /// Central point for application version.
    /// </summary>
    public class AppVersionHelper {
        private readonly Assembly _assembly;
        private readonly FileVersionInfo _versionInfo;
        private readonly FileInfo _info;

        private static AppVersionHelper? s_instance;
        private static readonly object s_instanceLock = new object();

        /// <summary>
        ///
        /// </summary>
        /// <param name="assembly"></param>
        private AppVersionHelper(Assembly assembly) {
            _assembly = assembly;
            _info = new FileInfo(assembly.Location);
            _versionInfo = FileVersionInfo.GetVersionInfo(_assembly.Location);
        }

        /// <summary>
        ///     Returns the cached instance for the specified assembly, creating it when needed.
        ///     The access is thread-safe.
        /// </summary>
        /// <param name="assembly">The assembly whose version information is required.</param>
        public static AppVersionHelper GetInstance(Assembly assembly) {
            if (assembly is null) throw new ArgumentNullException(nameof(assembly));

            lock (s_instanceLock) {
                if (s_instance?._assembly != assembly) {
                    s_instance = new AppVersionHelper(assembly);
                }
                return s_instance;
            }
        }

        /// <summary>
        ///     Gets the current product version of the application, or null if the file did not contain version information.
        /// </summary>
        public string? Version {
            get {
                return _versionInfo.ProductVersion;
            }
        }

        /// <summary>
        /// Gets release (last build) date of the application.
        /// It's shown in the web page.
        /// </summary>
        public DateTime ReleaseDate {
            get {
                return _info.LastWriteTime;
            }
        }

        public string AssemblyTitle {
            get {
                object[] attributes = _assembly.GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length > 0) {
                    AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                    if (titleAttribute.Title != string.Empty) {
                        return titleAttribute.Title;
                    }
                }
                return "n/a";
            }
        }

        public string? AssemblyVersion {
            get {
                return _assembly.GetName().Version?.ToString();
            }
        }

        /// <summary>
        ///     Gets the informational version of the assembly (for example <c>"1.2.3+abcdef"</c>), or null when not defined.
        /// </summary>
        public string? InformationalVersion {
            get {
                return _assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            }
        }

        /// <summary>
        ///     Return the short version of the assembly version (all the segments except the last one).
        /// </summary>
        public string? AssemblyVersionShort {
            get {
                var version = this.AssemblyVersion;
                if (string.IsNullOrEmpty(version)) return version;
                int lastDot = version!.LastIndexOf('.');
                return lastDot <= 0 ? version : version.Substring(0, lastDot);
            }
        }

        public string AssemblyDescription {
            get {
                object[] attributes = _assembly.GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0) {
                    return string.Empty;
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public string AssemblyProduct {
            get {
                object[] attributes = _assembly.GetCustomAttributes(typeof(AssemblyProductAttribute), false);
                if (attributes.Length == 0) {
                    return string.Empty;
                }
                return ((AssemblyProductAttribute)attributes[0]).Product;
            }
        }

        public string AssemblyCopyright {
            get {
                object[] attributes = _assembly.GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0) {
                    return string.Empty;
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public string AssemblyCompany {
            get {
                object[] attributes = _assembly.GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0) {
                    return string.Empty;
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }
    }
}