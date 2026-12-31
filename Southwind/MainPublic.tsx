import "./SCSS/custom.scss";
import "react-widgets-up/scss/styles.scss"
import "./site.css"
import "@framework/Frames/Frames.css"

import * as React from "react"
import { RouteObject } from 'react-router'
import { Localization } from "react-widgets-up"
import { createRoot, Root } from "react-dom/client"
import { createBrowserRouter, RouterProvider, Location } from "react-router-dom"

import * as luxon from "luxon"

import { NumberFormatSettings, reloadTypes } from "@framework/Reflection"
import * as AppContext from "@framework/AppContext"
import * as Services from "@framework/Services"
import Notify from "@framework/Frames/Notify"
import ErrorModal from "@framework/Modals/ErrorModal"

import { AuthClient } from "@extensions/Signum.Authorization/AuthClient"
import { ResetPasswordClient } from "@extensions/Signum.Authorization.ResetPassword/ResetPasswordClient"
import { PasskeyClient } from "@extensions/Signum.Authorization.Passkey/PasskeyClient"
import { CultureClient } from "@framework/Basics/CultureClient"


import Layout from './Layout'
import PublicCatalog from './Public/PublicCatalog'
import Home from './Home'
import NotFound from './NotFound'
import { AzureADAuthenticator } from '@extensions/Signum.Authorization.AzureAD/AzureADAuthenticator'

import { PublicClient } from './Public/PublicClient'

import * as ConfigureReactWidgets from "@framework/ConfigureReactWidgets"
import { VersionChangedAlert } from "@framework/Frames/VersionChangedAlert"

import { library } from '@fortawesome/fontawesome-svg-core'
import { fas } from '@fortawesome/free-solid-svg-icons'
import { far } from '@fortawesome/free-regular-svg-icons'

library.add(fas, far);

AppContext.setTitleFunction(pageTitle => document.title = pageTitle ? pageTitle + " - Southwind" : "Southwind");
AppContext.setTitle();


const dateLocalizer = ConfigureReactWidgets.getDateLocalizer();
const numberLocalizer = ConfigureReactWidgets.getNumberLocalizer();

Services.NotifyPendingFilter.Options.notifyPendingRequests = pending => {
  Notify.getSingleton()?.notifyPendingRequest(pending);
}

CultureClient.onCultureLoaded.push(ci => {
  const culture = ci.name!; //"en";

  luxon.Settings.defaultLocale = culture;
  NumberFormatSettings.Options.defaultNumberFormatLocale = culture;
}); //Culture

Services.VersionFilter.Options.versionHasChanged = () => {
  VersionChangedAlert.forceUpdateSingletone && VersionChangedAlert.forceUpdateSingletone();
}

Services.SessionSharing.setAppNameAndRequestSessionStorage("Southwind");

AuthClient.registerUserTicketAuthenticator();
if (window.__azureADConfig) {
  AzureADAuthenticator.registerAzureADAuthenticator();
}//__azureADConfig

ErrorModal.register();


let root: Root | undefined = undefined;
async function reload() : Promise<boolean> {
  await AuthClient.autoLogin();
  await reloadTypes();
  await CultureClient.loadCurrentCulture();

  AppContext.clearAllSettings();

  const routes: RouteObject[] = [];

  routes.push({ path: "/publicCatalog", element: <PublicCatalog /> });
  AuthClient.startPublic({ routes, userTicket: true, notifyLogout: true });
  ResetPasswordClient.startPublic({ routes });
  PasskeyClient.startPublic({ routes, suggestAfterPasswordLogin: true });
  PublicClient.startPublic({ routes });

  const isFull = Boolean(AuthClient.currentUser()) && AuthClient.currentUser().userName != "Anonymous"; //true;

  if (isFull)
    (await import("./MainAdmin")).startFull(routes);


  const reactDiv = document.getElementById("reactDiv")!;
  if (root)
    root.unmount();

  root = createRoot(reactDiv);

  const mainRoute: RouteObject = {
    path: "/",
    element: <Layout />,
    children: [
      {
        index: true,
        element: <Home />
      },
      ...routes,
      {
        path: "*",
        element: <NotFound />
      },
    ]
  };

  const router = createBrowserRouter([mainRoute], { basename: window.__baseName });

  AppContext.setRouter(router);

  const messages = ConfigureReactWidgets.getMessages();

  root.render(
    <Localization date={dateLocalizer} number={numberLocalizer} messages={messages} >
      <RouterProvider router={router} />
    </Localization>);

  return true;
}

AuthClient.Options.onLogin = (url?: string) => {
  reload().then(() => {
    const back: Location = AppContext.location().state?.back;

    AppContext.navigate(back ?? url ?? "/");
  });
};

AuthClient.Options.onLogout = async () => {
  AppContext.navigate("/");
  await reload();
};

reload();


