package com.vytsystems.auditoriaciudadana

import android.annotation.SuppressLint
import android.content.Intent
import android.graphics.Bitmap
import android.net.Uri
import android.os.Bundle
import android.os.Message
import android.view.ViewGroup
import android.webkit.CookieManager
import android.webkit.ValueCallback
import android.webkit.WebChromeClient
import android.webkit.WebResourceError
import android.webkit.WebResourceRequest
import android.webkit.WebSettings
import android.webkit.WebView
import android.webkit.WebViewClient
import androidx.activity.ComponentActivity
import androidx.activity.SystemBarStyle
import androidx.activity.compose.BackHandler
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.animation.AnimatedVisibility
import androidx.compose.animation.fadeOut
import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.systemBarsPadding
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.Button
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.viewinterop.AndroidView

class MainActivity : ComponentActivity() {

  private var filePathCallback: ValueCallback<Array<Uri>>? = null

  private val fileChooserLauncher =
    registerForActivityResult(ActivityResultContracts.StartActivityForResult()) { result ->
      val callback = filePathCallback
      filePathCallback = null
      if (callback == null) return@registerForActivityResult

      val uris = WebChromeClient.FileChooserParams.parseResult(result.resultCode, result.data)
      callback.onReceiveValue(uris)
    }

  override fun onCreate(savedInstanceState: Bundle?) {
    enableEdgeToEdge(
      statusBarStyle = SystemBarStyle.dark(android.graphics.Color.parseColor("#0E2551")),
      navigationBarStyle = SystemBarStyle.light(
        android.graphics.Color.parseColor("#F5F7FB"),
        android.graphics.Color.parseColor("#0E2551"),
      ),
    )
    super.onCreate(savedInstanceState)

    setContent {
      MaterialTheme {
        AuditoriaWebAppScreen(
          baseUrl = BuildConfig.APP_BASE_URL,
          onOpenExternalUri = { uri -> openExternalUri(uri) },
          onLaunchFileChooser = { callback, chooserIntent ->
            filePathCallback?.onReceiveValue(null)
            filePathCallback = callback
            try {
              fileChooserLauncher.launch(chooserIntent)
              true
            } catch (_: Exception) {
              filePathCallback = null
              false
            }
          },
        )
      }
    }
  }

  override fun onPause() {
    super.onPause()
    CookieManager.getInstance().flush()
  }

  private fun openExternalUri(uri: Uri) {
    try {
      startActivity(Intent(Intent.ACTION_VIEW, uri))
    } catch (_: Exception) {
      // Ignorar si no existe visor instalado para el esquema solicitado
    }
  }
}

@SuppressLint("SetJavaScriptEnabled")
@Composable
private fun AuditoriaWebAppScreen(
  baseUrl: String,
  onOpenExternalUri: (Uri) -> Unit,
  onLaunchFileChooser: (ValueCallback<Array<Uri>>, Intent) -> Boolean,
) {
  var webViewRef by remember { mutableStateOf<WebView?>(null) }
  var canGoBack by remember { mutableStateOf(false) }
  var isInitialLoading by remember { mutableStateOf(true) }
  var connectionError by remember { mutableStateOf(false) }

  val baseHost = remember(baseUrl) { Uri.parse(baseUrl).host?.lowercase().orEmpty() }

  BackHandler(enabled = canGoBack) {
    webViewRef?.goBack()
  }

  Box(
    modifier = Modifier
      .fillMaxSize()
      .background(Color(0xFF0E2551))
      .systemBarsPadding(),
  ) {
    AndroidView(
      modifier = Modifier
        .fillMaxSize()
        .background(Color(0xFFF5F7FB)),
      factory = { context ->
        WebView(context).apply {
          layoutParams = ViewGroup.LayoutParams(
            ViewGroup.LayoutParams.MATCH_PARENT,
            ViewGroup.LayoutParams.MATCH_PARENT,
          )

          val cookieManager = CookieManager.getInstance()
          cookieManager.setAcceptCookie(true)
          cookieManager.setAcceptThirdPartyCookies(this, true)

          settings.apply {
            javaScriptEnabled = true
            domStorageEnabled = true
            loadsImagesAutomatically = true
            mixedContentMode = WebSettings.MIXED_CONTENT_NEVER_ALLOW
            useWideViewPort = true
            loadWithOverviewMode = true
            setSupportZoom(false)
            builtInZoomControls = false
            displayZoomControls = false
            setSupportMultipleWindows(true)
            javaScriptCanOpenWindowsAutomatically = true
            cacheMode = WebSettings.LOAD_DEFAULT
            userAgentString = "$userAgentString AuditoriaCiudadanaAndroid/1.0"
          }

          setDownloadListener { url, _, _, _, _ ->
            if (!url.isNullOrBlank()) {
              onOpenExternalUri(Uri.parse(url))
            }
          }

          webViewClient = object : WebViewClient() {
            override fun shouldOverrideUrlLoading(
              view: WebView,
              request: WebResourceRequest,
            ): Boolean {
              val targetUri = request.url
              val scheme = targetUri.scheme?.lowercase().orEmpty()
              if (scheme != "http" && scheme != "https") {
                onOpenExternalUri(targetUri)
                return true
              }

              val targetHost = targetUri.host?.lowercase().orEmpty()
              if (baseHost.isNotEmpty() && targetHost != baseHost) {
                onOpenExternalUri(targetUri)
                return true
              }

              return false
            }

            override fun onPageStarted(view: WebView, url: String?, favicon: Bitmap?) {
              super.onPageStarted(view, url, favicon)
              connectionError = false
              canGoBack = view.canGoBack()
            }

            override fun onPageFinished(view: WebView, url: String?) {
              super.onPageFinished(view, url)
              canGoBack = view.canGoBack()
              if (!connectionError) {
                isInitialLoading = false
              }
              CookieManager.getInstance().flush()
            }

            override fun onReceivedError(
              view: WebView,
              request: WebResourceRequest,
              error: WebResourceError,
            ) {
              super.onReceivedError(view, request, error)
              if (request.isForMainFrame) {
                connectionError = true
                isInitialLoading = false
              }
            }
          }

          webChromeClient = object : WebChromeClient() {
            override fun onCreateWindow(
              view: WebView,
              isDialog: Boolean,
              isUserGesture: Boolean,
              resultMsg: Message?,
            ): Boolean {
              val hitResult = view.hitTestResult
              val extra = hitResult.extra
              if (!extra.isNullOrBlank()) {
                onOpenExternalUri(Uri.parse(extra))
                return false
              }

              val tempWebView = WebView(view.context)
              tempWebView.webViewClient = object : WebViewClient() {
                override fun shouldOverrideUrlLoading(
                  v: WebView,
                  req: WebResourceRequest,
                ): Boolean {
                  onOpenExternalUri(req.url)
                  v.destroy()
                  return true
                }
              }
              val transport = resultMsg?.obj as? WebView.WebViewTransport ?: return false
              transport.webView = tempWebView
              resultMsg.sendToTarget()
              return true
            }

            override fun onShowFileChooser(
              webView: WebView,
              filePathCallback: ValueCallback<Array<Uri>>,
              fileChooserParams: FileChooserParams,
            ): Boolean {
              return onLaunchFileChooser(filePathCallback, fileChooserParams.createIntent())
            }
          }

          webViewRef = this
          loadUrl(baseUrl)
        }
      },
    )

    if (connectionError) {
      Column(
        modifier = Modifier
          .fillMaxSize()
          .background(Color(0xFF0E2551))
          .padding(32.dp),
        horizontalAlignment = Alignment.CenterHorizontally,
        verticalArrangement = Arrangement.Center,
      ) {
        Image(
          painter = painterResource(id = R.drawable.app_logo),
          contentDescription = "Logo Auditoría Ciudadana",
          modifier = Modifier.size(120.dp),
        )
        Spacer(modifier = Modifier.height(24.dp))
        Text(
          text = "Sin conexión con el servidor",
          color = Color.White,
          fontSize = 20.sp,
          fontWeight = FontWeight.Bold,
          textAlign = TextAlign.Center,
        )
        Spacer(modifier = Modifier.height(10.dp))
        Text(
          text = "Verifica tu conexión a internet o espera unos segundos mientras inicia el servicio e inténtalo nuevamente.",
          color = Color(0xFFCBD5E1),
          fontSize = 14.sp,
          textAlign = TextAlign.Center,
        )
        Spacer(modifier = Modifier.height(24.dp))
        Button(
          onClick = {
            connectionError = false
            isInitialLoading = true
            webViewRef?.reload()
          },
          shape = RoundedCornerShape(10.dp),
          colors = ButtonDefaults.buttonColors(
            containerColor = Color(0xFF1D4ED8),
            contentColor = Color.White,
          ),
        ) {
          Text(
            text = "Reintentar conexión",
            fontWeight = FontWeight.SemiBold,
            modifier = Modifier.padding(horizontal = 12.dp, vertical = 4.dp),
          )
        }
      }
    }

    AnimatedVisibility(
      visible = isInitialLoading && !connectionError,
      exit = fadeOut(),
    ) {
      Column(
        modifier = Modifier
          .fillMaxSize()
          .background(Color(0xFF0E2551))
          .padding(32.dp),
        horizontalAlignment = Alignment.CenterHorizontally,
        verticalArrangement = Arrangement.Center,
      ) {
        Image(
          painter = painterResource(id = R.drawable.app_logo),
          contentDescription = "Logo Auditoría Ciudadana",
          modifier = Modifier.size(132.dp),
        )
        Spacer(modifier = Modifier.height(20.dp))
        Text(
          text = "Auditoría Ciudadana",
          color = Color.White,
          fontSize = 22.sp,
          fontWeight = FontWeight.Bold,
        )
        Spacer(modifier = Modifier.height(8.dp))
        Text(
          text = "Conectando de forma segura…",
          color = Color(0xFF93C5FD),
          fontSize = 14.sp,
        )
        Spacer(modifier = Modifier.height(24.dp))
        CircularProgressIndicator(
          color = Color(0xFF60A5FA),
          strokeWidth = 3.dp,
          modifier = Modifier.size(34.dp),
        )
      }
    }
  }
}
