using System;
using System.Collections.Generic;
using UnityEngine;
using XUnity.AutoTranslator.Plugin.Core.Endpoints;

namespace XUnity.AutoTranslator.Plugin.Core.UI
{
   internal class DropdownViewModel<TDropdownOptionViewModel, TSelection>
      where TDropdownOptionViewModel : DropdownOptionViewModel<TSelection>
      where TSelection : class
   {
      private Action<TSelection> _onSelected;

      public DropdownViewModel(
         string noSelection,
         string noSelectionTooltip,
         string unselect,
         string unselectTooltip,
         IEnumerable<TDropdownOptionViewModel> options,
         Action<TSelection> onSelected )
      {
         NoSelection = noSelection;
         NoSelectionTooltip = noSelectionTooltip;
         Unselect = unselect;
         UnselectTooltip = unselectTooltip;
         _onSelected = onSelected;

         Options = new List<TDropdownOptionViewModel>();
         foreach( var item in options )
         {
            if( item.IsSelected() )
            {
               CurrentSelection = item;
            }
            Options.Add( item );
         }
      }

      public TDropdownOptionViewModel CurrentSelection { get; set; }

      public List<TDropdownOptionViewModel> Options { get; set; }
      public string NoSelection { get; }
      public string NoSelectionTooltip { get; }
      public string Unselect { get; }
      public string UnselectTooltip { get; }

      public void Select( TDropdownOptionViewModel option )
      {
         if( option?.IsSelected() == true ) return;

         CurrentSelection = option;
         _onSelected?.Invoke( CurrentSelection?.Selection );
      }
   }

   internal class DropdownOptionViewModel<TSelection>
   {
      public DropdownOptionViewModel( string text, Func<bool> isSelected, Func<bool> isEnabled, TSelection selection )
      {
         Text = GUIUtil.CreateContent( text );
         IsSelected = isSelected;
         IsEnabled = isEnabled;
         Selection = selection;
      }

      public virtual GUIContent Text { get; set; }

      public Func<bool> IsEnabled { get; set; }

      public Func<bool> IsSelected { get; set; }

      public TSelection Selection { get; set; }
   }

   internal class TranslatorDropdownOptionViewModel : DropdownOptionViewModel<TranslationEndpointManager>
   {
      private GUIContent _selected;
      private GUIContent _normal;
      private GUIContent _disabled;

      public TranslatorDropdownOptionViewModel( bool fallback, Func<bool> isSelected, TranslationEndpointManager selection ) : base( selection.Endpoint.FriendlyName, isSelected, () => selection.Error == null, selection )
      {
         if( fallback )
         {
            _selected = GUIUtil.CreateContent( selection.Endpoint.FriendlyName, $"<b>TRADUCTOR DE RESPALDO ACTUAL</b>\n{selection.Endpoint.FriendlyName} es el traductor de respaldo seleccionado actualmente y se usará cuando falle el traductor principal." );
            _disabled = GUIUtil.CreateContent( selection.Endpoint.FriendlyName, $"<b>NO SE PUEDE SELECCIONAR RESPALDO</b>\nNo se puede seleccionar {selection.Endpoint.FriendlyName} porque falló su inicialización. {selection.Error?.Message}" );
            _normal = GUIUtil.CreateContent( selection.Endpoint.FriendlyName, $"<b>SELECCIONAR TRADUCTOR DE RESPALDO</b>\nSe seleccionará {selection.Endpoint.FriendlyName} como traductor de respaldo." );
         }
         else
         {
            _selected = GUIUtil.CreateContent( selection.Endpoint.FriendlyName, $"<b>TRADUCTOR ACTUAL</b>\n{selection.Endpoint.FriendlyName} es el traductor seleccionado actualmente para realizar traducciones." );
            _disabled = GUIUtil.CreateContent( selection.Endpoint.FriendlyName, $"<b>NO SE PUEDE SELECCIONAR TRADUCTOR</b>\nNo se puede seleccionar {selection.Endpoint.FriendlyName} porque falló su inicialización. {selection.Error?.Message}" );
            _normal = GUIUtil.CreateContent( selection.Endpoint.FriendlyName, $"<b>SELECCIONAR TRADUCTOR</b>\nSe seleccionará {selection.Endpoint.FriendlyName} como traductor principal." );
         }
      }

      public override GUIContent Text
      {
         get
         {
            if( Selection.Error != null )
            {
               return _disabled;
            }
            else if( IsSelected() )
            {
               return _selected;
            }
            else
            {
               return _normal;
            }
         }
      }
   }
}
