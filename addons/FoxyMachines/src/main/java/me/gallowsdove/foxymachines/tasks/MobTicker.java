package me.gallowsdove.foxymachines.tasks;

import me.gallowsdove.foxymachines.FoxyMachines;
import me.gallowsdove.foxymachines.abstracts.CustomMob;
import org.bukkit.Bukkit;
import org.bukkit.entity.Entity;
import org.bukkit.entity.LivingEntity;

import java.util.HashSet;
import java.util.Map;
import java.util.Set;
import java.util.UUID;

public class MobTicker implements Runnable {
    int tick = 0;

    @Override
    public void run() {
        for (CustomMob mob : CustomMob.MOBS.values()) {
            mob.onUniqueTick(tick);
        }

        // servidor-mine (Folia): cada mob e processado no scheduler da propria entidade
        final int currentTick = tick;

        for (Map.Entry<CustomMob, Set<UUID>> entry : CustomMob.MOB_CACHE.entrySet()) {
            CustomMob customMob = entry.getKey();
            Set<UUID> entities = entry.getValue();
            for (UUID uuid : new HashSet<>(entities)) {
                Entity entity = Bukkit.getEntity(uuid);
                if (!(entity instanceof LivingEntity livingEntity)) {
                    if (entity != null) {
                        entity.getScheduler().run(FoxyMachines.getInstance(), task -> entity.remove(), null);
                    }

                    customMob.uncacheEntity(uuid);
                    continue;
                }

                livingEntity.getScheduler().run(FoxyMachines.getInstance(), task -> customMob.onMobTick(livingEntity, currentTick), null);
            }
        }

        if (tick == 100) {
            tick = 0;
        }
        tick++;
    }
}