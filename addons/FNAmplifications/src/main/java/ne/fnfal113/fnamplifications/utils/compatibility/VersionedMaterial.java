package ne.fnfal113.fnamplifications.utils.compatibility;

import javax.annotation.Nonnull;

import org.bukkit.Bukkit;
import org.bukkit.Material;
import org.bukkit.NamespacedKey;
import org.bukkit.Registry;

public class VersionedMaterial {

    public static Material SHORT_GRASS;

    // servidor-mine: compilado contra a API 1.21+, onde SHORT_GRASS sempre existe (o parse antigo quebrava com "26.3.build.30")
    static {
      SHORT_GRASS = Material.SHORT_GRASS;
    }

    public VersionedMaterial() {}

    @Nonnull
    private static Material getKey(@Nonnull String key) {
      return (Material) Registry.MATERIAL.get(NamespacedKey.minecraft(key));
    }

}
