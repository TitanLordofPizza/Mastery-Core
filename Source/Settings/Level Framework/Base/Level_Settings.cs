using Verse;

using Mastery.Core.Data.Level_Framework;
using Mastery.Core.Data.Level_Framework.Comps;
using Mastery.Core.Data.Level_Framework.Extensions;

namespace Mastery.Core.Settings.Level_Framework.Base
{
    public class Level_Settings : IExposable
    {
        public virtual string LevelKey => "Level";

        public bool Active = true; //Is this Level Settings Enabled?

        public bool TabActive = false; // Is This Level Systems Tabs Enabled?

        public Level_Action_Extension ActionBase;

        public virtual ILevel_Base IGetConfig(string defName) => null;

        public virtual bool ActiveConfig(string defName) => false;

        public virtual bool HasConfig(string defName) => false;

        public virtual TaggedString GetLabelCap(string defName) => defName.CapitalizeFirst();

        public virtual void Initilize() => Level_Settings_Manager.AddSettings(LevelKey, this);

        public bool ActiveOnThing(ThingWithComps thing) => Active && thing != null && thing.HasComp<Level_Comp_Manager>() && thing.GetComp<Level_Comp_Manager>().Comps.ContainsKey(LevelKey);

        public bool ActiveOnThing(ThingWithComps thing, string defName)
        {
            return ActiveConfig(defName) && ActiveOnThing(thing);
        }

        protected bool ActiveOnThing<TComp>(ThingWithComps thing, out TComp comp) where TComp : Level_Comp
        {
            if (!ActiveOnThing(thing))
            {
                comp = null;

                return false;
            }

            comp = thing.GetComp<Level_Comp_Manager>().Comps[LevelKey] as TComp;

            return true;
        }

        protected bool ActiveOnThing<TComp>(ThingWithComps thing, string defName, out TComp comp) where TComp : Level_Comp
        {
            if (!ActiveOnThing(thing, defName))
            {
                comp = null;

                return false;
            }

            comp = thing.GetComp<Level_Comp_Manager>().Comps[LevelKey] as TComp;

            return true;
        }

        public virtual void ExposeData()
        {
            Scribe_Values.Look(ref Active, "active");
            Scribe_Values.Look(ref TabActive, "tabActive");

            Scribe_Deep.Look(ref ActionBase, "action");
        }
    }
}