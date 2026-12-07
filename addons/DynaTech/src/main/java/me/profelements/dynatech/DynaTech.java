package me.profelements.dynatech;

import org.bukkit.entity.Entity;
import org.bukkit.block.Block;
import org.bukkit.Location;
import java.util.concurrent.TimeUnit;
import io.github.thebusybiscuit.slimefun4.api.SlimefunAddon;
import io.github.thebusybiscuit.slimefun4.implementation.Slimefun;
import me.profelements.dynatech.items.backpacks.PicnicBasket;
import me.profelements.dynatech.items.misc.DimensionalHomeDimension;
import me.profelements.dynatech.items.tools.ElectricalStimulator;
import me.profelements.dynatech.listeners.BlockBreakBlockListener;
import me.profelements.dynatech.listeners.CoalCokeListener;
import me.profelements.dynatech.listeners.ElectricalStimulatorListener;
import me.profelements.dynatech.listeners.ExoticGardenIntegrationListener;
import me.profelements.dynatech.listeners.GastronomiconIntegrationListener;
import me.profelements.dynatech.listeners.InventoryFilterListener;
import me.profelements.dynatech.listeners.PicnicBasketListener;
import me.profelements.dynatech.listeners.RegistryListeners;
import me.profelements.dynatech.listeners.UpgradesListener;
import me.profelements.dynatech.registries.ItemGroups;
import me.profelements.dynatech.registries.Items;
import me.profelements.dynatech.registries.RecipeTypes;
import me.profelements.dynatech.registries.Recipes;
import me.profelements.dynatech.registries.Registries;
import me.profelements.dynatech.setup.DynaTechItemsSetup;
import me.profelements.dynatech.tasks.ItemBandTask;
import me.profelements.dynatech.utils.Liquid;
import me.profelements.dynatech.utils.LiquidRegistry;
import me.profelements.dynatech.utils.RecipeRegistry;

import org.bukkit.Bukkit;
import org.bukkit.WorldCreator;
import org.bukkit.plugin.java.JavaPlugin;
import org.bukkit.scheduler.BukkitTask;

import javax.annotation.Nonnull;
import javax.annotation.Nullable;

import com.google.common.base.Preconditions;

public class DynaTech extends JavaPlugin implements SlimefunAddon {

    private static DynaTech instance;
    private static boolean exoticGardenInstalled;
    private static boolean infinityExpansionInstalled;
    private static RecipeRegistry rRegistry;
    private static LiquidRegistry lRegistry;

    private int tickInterval;

    @Override
    public void onEnable() {
        setInstance(this);
        rRegistry = RecipeRegistry.init();
        lRegistry = LiquidRegistry.init();
        setExoticGardenInstalled(Bukkit.getPluginManager().isPluginEnabled("ExoticGarden"));
        setInfinityExpansionInstalled(Bukkit.getPluginManager().isPluginEnabled("InfinityExpansion"));

        final int TICK_TIME = Slimefun.getTickerTask().getTickRate();

        saveDefaultConfig();

        if (!getConfig().getBoolean("options.disable-dimensionalhome-world")) {
            WorldCreator worldCreator = new WorldCreator("dimensionalhome");
            worldCreator.generator(new DimensionalHomeDimension());
            try {
                worldCreator.createWorld();
            } catch (UnsupportedOperationException e) {
                // servidor-mine: o Folia nao deixa plugins criarem mundos; o Dimensional Home fica desativado
                getLogger().warning("Folia nao permite criar o mundo 'dimensionalhome': Dimensional Home desativado.");
            }
        }
        DynaTechLiquids.registerLiquids(DynaTech.getLiquidRegistry());

        DynaTechItemsSetup.setup(this);
        new PicnicBasketListener(this, (PicnicBasket) Items.PICNIC_BASKET.stack().getItem());
        new ElectricalStimulatorListener(this, (ElectricalStimulator) Items.ELECTRICAL_STIMULATOR.stack().getItem());
        new InventoryFilterListener(this);
        new UpgradesListener(this);
        new CoalCokeListener(this);
        new BlockBreakBlockListener(this);
        new RegistryListeners(this);
        try {
            Class.forName("io.github.schntgaispock.gastronomicon.api.items.FoodItemStack");
            new GastronomiconIntegrationListener(this);
        } catch (ClassNotFoundException ex) {

        }

        try {
            Class.forName("com.github.drakescraft_labs.exoticgarden.items.CustomFood");
            new ExoticGardenIntegrationListener(this);
        } catch (ClassNotFoundException ex) {
        }

        // Tasks
        // servidor-mine (Folia): ItemBandTask so distribui o trabalho para cada jogador; contador no global
        ItemBandTask itemBandTask = new ItemBandTask();
        Bukkit.getAsyncScheduler().runAtFixedRate(this, task -> itemBandTask.run(), 50L, 5000L, TimeUnit.MILLISECONDS);
        Bukkit.getGlobalRegionScheduler().runAtFixedRate(this, task -> this.tickInterval++, 1L, Math.max(1, TICK_TIME));

        setupRegistries();
    }

    private static void setupRegistries() {
        ItemGroups.init(Registries.ITEM_GROUPS);
        RecipeTypes.init(Registries.RECIPE_TYPES);
        Recipes.init(Registries.RECIPES);
        Registries.ITEMS.freeze();
        Registries.ITEM_GROUPS.freeze();
        Registries.RECIPE_TYPES.freeze();
        Registries.RECIPES.freeze();

    }

    @Override
    public void onDisable() {
        Bukkit.getGlobalRegionScheduler().cancelTasks(this);
        Bukkit.getAsyncScheduler().cancelTasks(this);

        setInstance(null);
    }

    @Override
    public String getBugTrackerURL() {
        return "https://github.com/ProfElements/DynaTech/issues";
    }

    @Nonnull
    @Override
    public JavaPlugin getJavaPlugin() {
        return this;
    }

    @Nonnull
    public static DynaTech getInstance() {
        return instance;
    }

    @Nonnull
    public static RecipeRegistry getRecipeRegistry() {
        return RecipeRegistry.getInstance();
    }

    @Nonnull
    public static LiquidRegistry getLiquidRegistry() {
        return LiquidRegistry.getInstance();
    }

    public int getTickInterval() {
        return tickInterval;
    }

    public static boolean isExoticGardenInstalled() {
        return exoticGardenInstalled;
    }

    public static boolean isInfinityExpansionInstalled() {
        return infinityExpansionInstalled;
    }

    public static void setInstance(DynaTech inst) {
        instance = inst;
    }

    public static void setExoticGardenInstalled(boolean isExoticGardenInstalled) {
        exoticGardenInstalled = isExoticGardenInstalled;
    }

    public static void setInfinityExpansionInstalled(boolean isInfinityExpansionInstalled) {
        infinityExpansionInstalled = isInfinityExpansionInstalled;
    }

    // servidor-mine (Folia): sem thread principal. Sem ancora = regiao global (clima do mundo etc.);
    // blocos na regiao deles; jogadores/entidades no scheduler da entidade.
    public static void runSync(@Nonnull Runnable runnable) {
        Preconditions.checkNotNull(runnable, "Cannot run null");
        if (instance != null && instance.isEnabled()) {
            Bukkit.getGlobalRegionScheduler().run(instance, task -> runnable.run());
        }
    }

    public static void runSync(@Nonnull Location location, @Nonnull Runnable runnable) {
        Preconditions.checkNotNull(runnable, "Cannot run null");
        if (instance != null && instance.isEnabled()) {
            Bukkit.getRegionScheduler().run(instance, location, task -> runnable.run());
        }
    }

    public static void runSync(@Nonnull Block block, @Nonnull Runnable runnable) {
        runSync(block.getLocation(), runnable);
    }

    public static void runSync(@Nonnull Entity entity, @Nonnull Runnable runnable) {
        Preconditions.checkNotNull(runnable, "Cannot run null");
        if (instance != null && instance.isEnabled()) {
            entity.getScheduler().run(instance, task -> runnable.run(), null);
        }
    }

}
