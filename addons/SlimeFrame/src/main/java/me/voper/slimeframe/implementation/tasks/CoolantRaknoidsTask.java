package me.voper.slimeframe.implementation.tasks;

import java.util.HashSet;
import java.util.Iterator;
import java.util.Set;
import java.util.UUID;

import javax.annotation.Nonnull;

import org.bukkit.Bukkit;
import org.bukkit.Color;
import org.bukkit.Location;
import org.bukkit.Particle;
import org.bukkit.entity.Entity;

import me.voper.slimeframe.SlimeFrame;

// This class manages the particles around each CoolantRaknoid
public class CoolantRaknoidsTask implements Runnable {

    public static final Set<UUID> RAKNOIDS_UUIDS = java.util.concurrent.ConcurrentHashMap.newKeySet();
    private static final double MULTIPLIER = 0.90D;
    private static volatile double angle = 0D;
    private final SlimeFrame plugin;

    public CoolantRaknoidsTask(@Nonnull SlimeFrame plugin) {
        this.plugin = plugin;
        plugin.getServer().getGlobalRegionScheduler().runAtFixedRate(plugin, t -> run(), 1L, 1L);
    }

    @Override
    public void run() {
        Iterator<UUID> iterator = RAKNOIDS_UUIDS.iterator();
        while (iterator.hasNext()) {
            UUID uuid = iterator.next();
            Entity entity = Bukkit.getEntity(uuid);
            if (entity == null || !entity.isValid()) {
                iterator.remove();
                continue;
            }

            // servidor-mine (Folia): particula no scheduler da propria entidade
            final double a = angle;
            entity.getScheduler().run(plugin, t -> {
                Location particleLoc = entity.getLocation().clone();
                particleLoc.setX(particleLoc.getX() + Math.cos(a) * MULTIPLIER);
                particleLoc.setZ(particleLoc.getZ() + Math.sin(a) * MULTIPLIER);
                entity.getWorld().spawnParticle(Particle.DUST, particleLoc, 1, new Particle.DustOptions(Color.fromRGB(87, 182, 255), 2));
            }, null);

            angle += 0.25D;
            if (angle > 360) {
                angle = 0D;
            }
        }
    }
}
