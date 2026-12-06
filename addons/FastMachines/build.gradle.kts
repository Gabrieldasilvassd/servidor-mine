import org.jetbrains.kotlin.gradle.dsl.JvmTarget
import org.jetbrains.kotlin.gradle.dsl.KotlinVersion

// servidor-mine: FastMachines (ybw0014, fork DrakesCraft) portado para Folia.
// Compila contra o NOSSO Slimefun e os nossos ports (mavenLocal: "mvn install" na raiz e nos addons usados).
plugins {
    kotlin("jvm") version "2.3.0"
    id("com.gradleup.shadow") version "9.4.1"
    id("de.eldoria.plugin-yml.bukkit") version "0.8.0"
}

repositories {
    maven("https://pack.drakescraft.cl/builds/maven/")
    maven("https://maven.drakescraft.cl/")
    mavenLocal()
    mavenCentral()
    maven("https://repo.papermc.io/repository/maven-public/")
    maven("https://repo.alessiodp.com/releases/")
    maven("https://jitpack.io")
}

dependencies {
    compileOnly(kotlin("stdlib")) // carregada em runtime pelo library loader (FastMachines.load)
    compileOnly(kotlin("reflect"))
    compileOnly("io.papermc.paper:paper-api:1.21.11-R0.1-SNAPSHOT")
    compileOnly("com.github.slimefun:Slimefun:4.9-UNOFFICIAL") { isTransitive = false }
    // Integrações opcionais (softdepend): os nossos ports quando existem
    compileOnly("servidor-mine.addons:SlimeHUD:1.0.0-folia") { isTransitive = false }
    compileOnly("servidor-mine.addons:InfinityExpansion:1.0.0-folia") { isTransitive = false }
    compileOnly("servidor-mine.addons:SlimeFrame:1.0.0-folia") { isTransitive = false }
    compileOnly("com.github.drakescraft_labs:SlimefunTranslation:11.0-Universal-26.x-SNAPSHOT") { isTransitive = false }
    compileOnly("net.guizhanss:InfinityExpansion2:8d3e6c40f6") { isTransitive = false }
    // GuizhanLib embutida e renomeada (o Scheduler dela é trocado pela versão Folia em src/main/java)
    implementation("net.guizhanss:guizhanlib-all:2.5.0") {
        exclude(group = "org.bstats", module = "bstats-bukkit")
    }
    implementation("net.guizhanss:guizhanlib-kt-all:0.2.0") {
        exclude(group = "org.bstats", module = "bstats-bukkit")
    }
}

group = "servidor-mine.addons"
description = "FastMachines"
version = "1.0.0-folia"

val mainPackage = "net.guizhanss.fastmachines"

java {
    disableAutoTargetJvm()
    sourceCompatibility = JavaVersion.VERSION_21
    targetCompatibility = JavaVersion.VERSION_21
}

kotlin {
    compilerOptions {
        javaParameters = true
        jvmTarget = JvmTarget.JVM_21
        // a kotlin-stdlib baixada em runtime (FastMachines.load) e a 2.1.10: nao usar API mais nova
        apiVersion = KotlinVersion.KOTLIN_2_1
    }
}

tasks.named<Jar>("jar") {
    enabled = true
    archiveClassifier.set("thin")
}

tasks.shadowJar {
    // as classes do projeto (o Scheduler Folia) entram antes das da GuizhanLib; duplicatas ficam com a primeira
    duplicatesStrategy = DuplicatesStrategy.EXCLUDE
    fun doRelocate(from: String, to: String? = null) {
        val last = to ?: from.split(".").last()
        relocate(from, "net.guizhanss.fastmachines.libs.$last")
    }

    doRelocate("net.byteflux.libby")
    doRelocate("net.guizhanss.guizhanlib")
    doRelocate("io.papermc.lib", "paperlib")
    archiveClassifier.set("")
    archiveFileName.set("FastMachines-1.0.0-folia.jar")
}

bukkit {
    main = "$mainPackage.FastMachines"
    apiVersion = "1.21"
    authors = listOf("ybw0014")
    description = "More Slimefun machines that bulk craft items with all shapeless recipes"
    depend = listOf("Slimefun")
    softDepend = listOf(
        "GuizhanLibPlugin",
        "SlimefunTranslation",
        "InfinityExpansion",
        "SlimeFrame",
        "SlimeHUD",
        "InfinityExpansion2",
    )
    loadBefore = listOf(
        "SlimeCustomizer",
        "RykenSlimeCustomizer",
        "SlimeFunRecipe"
    )
    // servidor-mine: roda no Folia
    foliaSupported = true
}