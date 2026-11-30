plugins {
  alias(libs.plugins.android.application)
  alias(libs.plugins.compose.compiler)
}

val appBaseUrl = (project.findProperty("APP_BASE_URL") as String?)
  ?.trim()
  ?.takeIf { it.isNotEmpty() }
  ?: "https://auditoriaciudadana-1.onrender.com"

android {
  namespace = "com.vytsystems.auditoriaciudadana"
  compileSdk = 36

  defaultConfig {
    applicationId = "com.vytsystems.auditoriaciudadana"
    minSdk = 26
    targetSdk = 36
    versionCode = 1
    versionName = "1.0.0"

    buildConfigField("String", "APP_BASE_URL", "\"$appBaseUrl\"")
  }

  val keystoreFile = rootProject.file("keystore/auditoria-release.jks")
  signingConfigs {
    if (keystoreFile.exists()) {
      create("release") {
        storeFile = keystoreFile
        storePassword = (project.findProperty("KEYSTORE_PASSWORD") as String?) ?: "Auditoria2026!"
        keyAlias = (project.findProperty("KEY_ALIAS") as String?) ?: "auditoriaciudadana"
        keyPassword = (project.findProperty("KEY_PASSWORD") as String?) ?: "Auditoria2026!"
      }
    }
  }

  buildTypes {
    release {
      isMinifyEnabled = false
      if (keystoreFile.exists()) {
        signingConfig = signingConfigs.getByName("release")
      }
      proguardFiles(getDefaultProguardFile("proguard-android-optimize.txt"), "proguard-rules.pro")
    }
  }

  compileOptions {
    sourceCompatibility = JavaVersion.VERSION_17
    targetCompatibility = JavaVersion.VERSION_17
  }

  buildFeatures {
    compose = true
    buildConfig = true
    aidl = false
    shaders = false
  }

  packaging {
    resources {
      excludes += "/META-INF/{AL2.0,LGPL2.1}"
    }
  }
}

kotlin {
  jvmToolchain(17)
}

dependencies {
  val composeBom = platform(libs.androidx.compose.bom)
  implementation(composeBom)

  implementation(libs.androidx.core.ktx)
  implementation(libs.androidx.lifecycle.runtime.ktx)
  implementation(libs.androidx.activity.compose)
  implementation(libs.androidx.compose.ui)
  implementation(libs.androidx.compose.material3)
}
