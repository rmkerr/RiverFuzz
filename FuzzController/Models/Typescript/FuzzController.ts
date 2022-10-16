/* eslint-disable */
/* tslint:disable */
/*
 * ---------------------------------------------------------------
 * ## THIS FILE WAS GENERATED VIA SWAGGER-TYPESCRIPT-API        ##
 * ##                                                           ##
 * ## AUTHOR: acacode                                           ##
 * ## SOURCE: https://github.com/acacode/swagger-typescript-api ##
 * ---------------------------------------------------------------
 */

export interface DictionaryUploadViewModel {
  files?: File[] | null;
  name?: string | null;
}

export interface EndpointFileViewModel {
  files?: File[] | null;
  fileFormat?: string | null;
}

export interface FuzzerGenerationViewModel {
  /** @format int32 */
  id?: number | null;
  /** @format int32 */
  run_id?: number;
  /** @format int32 */
  run_position?: number;
  /** @format int32 */
  population_size?: number;
  /** @format int32 */
  executed_requests?: number;
  execution_time?: TimeSpan;
}

export interface FuzzerRunViewModel {
  generations?: FuzzerGenerationViewModel[] | null;
  /** @format int32 */
  id?: number | null;
  name?: string | null;
  /** @format date-time */
  start_time?: string;
  /** @format date-time */
  end_time?: string;
}

export interface KnownEndpointEntity {
  /** @format int32 */
  id?: number | null;
  url?: string | null;
  method?: string | null;
  headers?: string | null;
  content?: string | null;
  friendly_name?: string | null;
}

export interface RequestEntity {
  /** @format int32 */
  id?: number | null;
  url?: string | null;
  method?: string | null;
  headers?: string | null;
  content?: string | null;
  /** @format int32 */
  sequence_id?: number | null;
  /** @format int32 */
  sequence_position?: number | null;
}

export interface RequestSequenceEntity {
  /** @format int32 */
  id?: number | null;
  /** @format int32 */
  request_count?: number;
  /** @format int32 */
  substitution_count?: number;
  /** @format int32 */
  run_id?: number;
  /** @format int32 */
  next_id?: number | null;
  /** @format int32 */
  prev_id?: number | null;
}

export interface RequestSequenceLabelViewModel {
  /** @format int32 */
  id?: number | null;
  /** @format int32 */
  sequence_id?: number;
  name?: string | null;
}

export interface RequestSequenceViewModel {
  /** @format int32 */
  id?: number | null;
  /** @format int32 */
  request_count?: number;
  /** @format int32 */
  substitution_count?: number;
  /** @format int32 */
  run_id?: number;
  /** @format int32 */
  next_id?: number | null;
  /** @format int32 */
  prev_id?: number | null;
  requests?: RequestViewModel[] | null;
  responses?: ResponseViewModel[] | null;
  substitutions?: SubstitutionViewModel[][] | null;
  labels?: RequestSequenceLabelViewModel[] | null;
  showMetadata?: boolean;
  metadata?: SequenceMetadataViewModel[] | null;
}

export interface RequestViewModel {
  /** @format int32 */
  id?: number | null;
  url?: string | null;
  method?: string | null;
  headers?: string | null;
  content?: string | null;
  /** @format int32 */
  sequence_id?: number | null;
  /** @format int32 */
  sequence_position?: number | null;
  sequence?: RequestSequenceViewModel;
}

export interface ResponseViewModel {
  /** @format int32 */
  id?: number | null;
  status?: string | null;
  headers?: string | null;
  content?: string | null;
  /** @format int32 */
  sequence_id?: number | null;
  /** @format int32 */
  sequence_position?: number | null;
  sequence?: RequestSequenceViewModel;
}

export interface SequenceMetadataViewModel {
  type?: string | null;
  content?: string | null;
}

export interface SubstitutionEntity {
  /** @format int32 */
  id?: number | null;
  type?: string | null;
  summary?: string | null;
  /** @format int32 */
  sequence_id?: number | null;
  /** @format int32 */
  sequence_position?: number | null;
}

export interface SubstitutionViewModel {
  /** @format int32 */
  id?: number | null;
  type?: string | null;
  summary?: string | null;
  /** @format int32 */
  sequence_id?: number | null;
  /** @format int32 */
  sequence_position?: number | null;
}

export interface TimeSpan {
  /** @format int64 */
  ticks?: number;
  /** @format int32 */
  days?: number;
  /** @format int32 */
  hours?: number;
  /** @format int32 */
  milliseconds?: number;
  /** @format int32 */
  minutes?: number;
  /** @format int32 */
  seconds?: number;
  /** @format double */
  totalDays?: number;
  /** @format double */
  totalHours?: number;
  /** @format double */
  totalMilliseconds?: number;
  /** @format double */
  totalMinutes?: number;
  /** @format double */
  totalSeconds?: number;
}

export type QueryParamsType = Record<string | number, any>;
export type ResponseFormat = keyof Omit<Body, "body" | "bodyUsed">;

export interface FullRequestParams extends Omit<RequestInit, "body"> {
  /** set parameter to `true` for call `securityWorker` for this request */
  secure?: boolean;
  /** request path */
  path: string;
  /** content type of request body */
  type?: ContentType;
  /** query params */
  query?: QueryParamsType;
  /** format of response (i.e. response.json() -> format: "json") */
  format?: ResponseFormat;
  /** request body */
  body?: unknown;
  /** base url */
  baseUrl?: string;
  /** request cancellation token */
  cancelToken?: CancelToken;
}

export type RequestParams = Omit<FullRequestParams, "body" | "method" | "query" | "path">;

export interface ApiConfig<SecurityDataType = unknown> {
  baseUrl?: string;
  baseApiParams?: Omit<RequestParams, "baseUrl" | "cancelToken" | "signal">;
  securityWorker?: (securityData: SecurityDataType | null) => Promise<RequestParams | void> | RequestParams | void;
  customFetch?: typeof fetch;
}

export interface HttpResponse<D extends unknown, E extends unknown = unknown> extends Response {
  data: D;
  error: E;
}

type CancelToken = Symbol | string | number;

export enum ContentType {
  Json = "application/json",
  FormData = "multipart/form-data",
  UrlEncoded = "application/x-www-form-urlencoded",
}

export class HttpClient<SecurityDataType = unknown> {
  public baseUrl: string = "";
  private securityData: SecurityDataType | null = null;
  private securityWorker?: ApiConfig<SecurityDataType>["securityWorker"];
  private abortControllers = new Map<CancelToken, AbortController>();
  private customFetch = (...fetchParams: Parameters<typeof fetch>) => fetch(...fetchParams);

  private baseApiParams: RequestParams = {
    credentials: "same-origin",
    headers: {},
    redirect: "follow",
    referrerPolicy: "no-referrer",
  };

  constructor(apiConfig: ApiConfig<SecurityDataType> = {}) {
    Object.assign(this, apiConfig);
  }

  public setSecurityData = (data: SecurityDataType | null) => {
    this.securityData = data;
  };

  protected encodeQueryParam(key: string, value: any) {
    const encodedKey = encodeURIComponent(key);
    return `${encodedKey}=${encodeURIComponent(typeof value === "number" ? value : `${value}`)}`;
  }

  protected addQueryParam(query: QueryParamsType, key: string) {
    return this.encodeQueryParam(key, query[key]);
  }

  protected addArrayQueryParam(query: QueryParamsType, key: string) {
    const value = query[key];
    return value.map((v: any) => this.encodeQueryParam(key, v)).join("&");
  }

  protected toQueryString(rawQuery?: QueryParamsType): string {
    const query = rawQuery || {};
    const keys = Object.keys(query).filter((key) => "undefined" !== typeof query[key]);
    return keys
      .map((key) => (Array.isArray(query[key]) ? this.addArrayQueryParam(query, key) : this.addQueryParam(query, key)))
      .join("&");
  }

  protected addQueryParams(rawQuery?: QueryParamsType): string {
    const queryString = this.toQueryString(rawQuery);
    return queryString ? `?${queryString}` : "";
  }

  private contentFormatters: Record<ContentType, (input: any) => any> = {
    [ContentType.Json]: (input: any) =>
      input !== null && (typeof input === "object" || typeof input === "string") ? JSON.stringify(input) : input,
    [ContentType.FormData]: (input: any) =>
      Object.keys(input || {}).reduce((formData, key) => {
        const property = input[key];
        formData.append(
          key,
          property instanceof Blob
            ? property
            : typeof property === "object" && property !== null
            ? JSON.stringify(property)
            : `${property}`,
        );
        return formData;
      }, new FormData()),
    [ContentType.UrlEncoded]: (input: any) => this.toQueryString(input),
  };

  protected mergeRequestParams(params1: RequestParams, params2?: RequestParams): RequestParams {
    return {
      ...this.baseApiParams,
      ...params1,
      ...(params2 || {}),
      headers: {
        ...(this.baseApiParams.headers || {}),
        ...(params1.headers || {}),
        ...((params2 && params2.headers) || {}),
      },
    };
  }

  protected createAbortSignal = (cancelToken: CancelToken): AbortSignal | undefined => {
    if (this.abortControllers.has(cancelToken)) {
      const abortController = this.abortControllers.get(cancelToken);
      if (abortController) {
        return abortController.signal;
      }
      return void 0;
    }

    const abortController = new AbortController();
    this.abortControllers.set(cancelToken, abortController);
    return abortController.signal;
  };

  public abortRequest = (cancelToken: CancelToken) => {
    const abortController = this.abortControllers.get(cancelToken);

    if (abortController) {
      abortController.abort();
      this.abortControllers.delete(cancelToken);
    }
  };

  public request = async <T = any, E = any>({
    body,
    secure,
    path,
    type,
    query,
    format,
    baseUrl,
    cancelToken,
    ...params
  }: FullRequestParams): Promise<HttpResponse<T, E>> => {
    const secureParams =
      ((typeof secure === "boolean" ? secure : this.baseApiParams.secure) &&
        this.securityWorker &&
        (await this.securityWorker(this.securityData))) ||
      {};
    const requestParams = this.mergeRequestParams(params, secureParams);
    const queryString = query && this.toQueryString(query);
    const payloadFormatter = this.contentFormatters[type || ContentType.Json];
    const responseFormat = format || requestParams.format;

    return this.customFetch(`${baseUrl || this.baseUrl || ""}${path}${queryString ? `?${queryString}` : ""}`, {
      ...requestParams,
      headers: {
        ...(requestParams.headers || {}),
        ...(type && type !== ContentType.FormData ? { "Content-Type": type } : {}),
      },
      signal: cancelToken ? this.createAbortSignal(cancelToken) : requestParams.signal,
      body: typeof body === "undefined" || body === null ? null : payloadFormatter(body),
    }).then(async (response) => {
      const r = response as HttpResponse<T, E>;
      r.data = null as unknown as T;
      r.error = null as unknown as E;

      const data = !responseFormat
        ? r
        : await response[responseFormat]()
            .then((data) => {
              if (r.ok) {
                r.data = data;
              } else {
                r.error = data;
              }
              return r;
            })
            .catch((e) => {
              r.error = e;
              return r;
            });

      if (cancelToken) {
        this.abortControllers.delete(cancelToken);
      }

      if (!response.ok) throw data;
      return data;
    });
  };
}

/**
 * @title FuzzController
 * @version 1.0
 */
export class Api<SecurityDataType extends unknown> extends HttpClient<SecurityDataType> {
  dictionary = {
    /**
     * No description
     *
     * @tags Dictionary
     * @name AddFromFileCreate
     * @request POST:/Dictionary/AddFromFile
     */
    addFromFileCreate: (data: DictionaryUploadViewModel, params: RequestParams = {}) =>
      this.request<void, any>({
        path: `/Dictionary/AddFromFile`,
        method: "POST",
        body: data,
        type: ContentType.Json,
        ...params,
      }),
  };
  endpoints = {
    /**
     * No description
     *
     * @tags Endpoints
     * @name ApiByIdDetail
     * @request GET:/Endpoints/API/ById/{id}
     */
    apiByIdDetail: (id: number, params: RequestParams = {}) =>
      this.request<KnownEndpointEntity, any>({
        path: `/Endpoints/API/ById/${id}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Endpoints
     * @name ApiAllList
     * @request GET:/Endpoints/API/All
     */
    apiAllList: (params: RequestParams = {}) =>
      this.request<KnownEndpointEntity[], any>({
        path: `/Endpoints/API/All`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Endpoints
     * @name ApiAddCreate
     * @request POST:/Endpoints/API/Add
     */
    apiAddCreate: (data: RequestViewModel, params: RequestParams = {}) =>
      this.request<void, any>({
        path: `/Endpoints/API/Add`,
        method: "POST",
        body: data,
        type: ContentType.Json,
        ...params,
      }),

    /**
     * No description
     *
     * @tags Endpoints
     * @name ApiAddFromFileCreate
     * @request POST:/Endpoints/API/AddFromFile
     */
    apiAddFromFileCreate: (data: EndpointFileViewModel, params: RequestParams = {}) =>
      this.request<void, any>({
        path: `/Endpoints/API/AddFromFile`,
        method: "POST",
        body: data,
        type: ContentType.Json,
        ...params,
      }),
  };
  results = {
    /**
     * No description
     *
     * @tags Results
     * @name ApiRequestsByIdDetail
     * @request GET:/Results/API/Requests/ById/{id}
     */
    apiRequestsByIdDetail: (id: number, params: RequestParams = {}) =>
      this.request<RequestEntity, any>({
        path: `/Results/API/Requests/ById/${id}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Results
     * @name ApiRequestsBySequenceDetail
     * @request GET:/Results/API/Requests/BySequence/{id}
     */
    apiRequestsBySequenceDetail: (id: number, params: RequestParams = {}) =>
      this.request<RequestEntity[], any>({
        path: `/Results/API/Requests/BySequence/${id}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Results
     * @name ApiRequestsAllList
     * @request GET:/Results/API/Requests/All
     */
    apiRequestsAllList: (params: RequestParams = {}) =>
      this.request<RequestEntity[], any>({
        path: `/Results/API/Requests/All`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Results
     * @name ApiSubstitutionsByIdDetail
     * @request GET:/Results/API/Substitutions/ById/{id}
     */
    apiSubstitutionsByIdDetail: (id: number, params: RequestParams = {}) =>
      this.request<SubstitutionEntity, any>({
        path: `/Results/API/Substitutions/ById/${id}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Results
     * @name ApiSubstitutionsBySequenceDetail
     * @request GET:/Results/API/Substitutions/BySequence/{id}
     */
    apiSubstitutionsBySequenceDetail: (id: number, params: RequestParams = {}) =>
      this.request<SubstitutionEntity[], any>({
        path: `/Results/API/Substitutions/BySequence/${id}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Results
     * @name ApiSubstitutionsAllList
     * @request GET:/Results/API/Substitutions/All
     */
    apiSubstitutionsAllList: (params: RequestParams = {}) =>
      this.request<SubstitutionEntity[], any>({
        path: `/Results/API/Substitutions/All`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Results
     * @name ApiSequencesAllList
     * @request GET:/Results/API/Sequences/All
     */
    apiSequencesAllList: (params: RequestParams = {}) =>
      this.request<RequestSequenceEntity[], any>({
        path: `/Results/API/Sequences/All`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Results
     * @name ApiSequencesByIdDetail
     * @request GET:/Results/API/Sequences/ById/{id}
     */
    apiSequencesByIdDetail: (id: number, params: RequestParams = {}) =>
      this.request<RequestSequenceEntity, any>({
        path: `/Results/API/Sequences/ById/${id}`,
        method: "GET",
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Results
     * @name ApiStatisticsList
     * @request GET:/Results/API/Statistics
     */
    apiStatisticsList: (params: RequestParams = {}) =>
      this.request<FuzzerRunViewModel[], any>({
        path: `/Results/API/Statistics`,
        method: "GET",
        format: "json",
        ...params,
      }),
  };
}
