import{E as pi,P as Ot,Q as hi,R as Jo,S as di,T as yi,U as it,V as Zo,W as ea,X as br,Y as ta,c as ui,e as ce,g as Te,h as fi,j as Yo,jb as na,q as Ft,r as nn,s as Gt,t as mi,u as Xo,v as xr,w as $o,x as Ko,y as Qo}from"./chunk-VOGZAW6N.js";import{$ as ao,$c as ft,Ck as j,Db as ho,Dj as W,Ek as E,F as ro,Fb as ti,Fg as tt,Fk as Ye,G as io,Gb as yo,Gk as Ar,Gl as wr,Ha as Ht,Hg as Uo,Hi as Kt,Hk as B,Hm as gr,Il as D,Ji as Ro,Jj as ai,Jl as ie,K as We,Kb as k,Kf as So,Kj as Do,Kl as C,Km as Z,Lb as vo,Ll as zo,M as Me,Ma as fo,Mb as ni,Mi as To,Na as mo,Ni as _o,Nk as R,Oa as po,Ob as Ao,Of as Io,Ok as L,Pi as ii,Pk as Lt,Qa as fr,Qk as H,R as Q,Ra as Se,Rb as wo,Ri as mt,Rk as ko,Rl as jo,S as ze,Sb as gn,Si as Pt,Sl as ht,T as g,Ta as Ie,Tb as F,Tj as Qt,Tk as rt,U as V,Ua as Vt,Ub as q,Uc as go,Ui as Po,Uk as ci,Ul as xe,Vb as ri,Vf as Ut,Vi as Bo,Vk as xn,Vl as Ho,Wb as re,Wj as Fo,Wl as Re,Xa as Yt,Xi as Lo,Yc as Xt,Yf as Le,Yi as Bt,Yk as Zt,Yl as le,Z as oo,Zl as p,_ as An,_c as M,_h as dr,ac as He,al as en,am as Vo,bm as x,c as A,ca as K,cd as S,cg as Co,ck as si,cl as tn,cm as J,d as to,dd as hr,df as Be,ea as so,ec as ge,el as se,fa as ne,fc as ae,fd as xo,fm as s,g as lr,gg as De,gk as Go,gm as w,ha as je,hg as Fe,hk as Oo,hl as No,ia as ct,ik as Oe,il as Xe,j as de,jc as ut,jk as li,ka as ur,kd as Ve,kg as Ge,kk as qo,lk as nt,mg as Rt,na as lo,ng as Tt,nj as oi,o as cr,ob as mr,of as $t,om as v,pb as wn,pd as Ce,pf as bo,pg as _t,pl as fe,q as no,qa as $,qb as we,ql as me,ra as ye,rk as pt,rl as pe,s as Ct,t as jt,tb as oe,tk as Jt,uk as Ee,va as co,vk as yr,vl as he,wi as te,wl as Wo,x as Et,xa as uo,xc as pr,xk as Ue,xl as Mo,yg as Eo,yk as vr,yl as Dt,z as ei}from"./chunk-OKSFRXE3.js";var Si=null,qt=new Map;async function Ii(){Si=await import("./callbacks-C4LEQYRV.js")}var Bs=new Map;function kt(n,e,t){if(!(n instanceof Uint8Array)||e<0||t<0||e>n.byteLength-t)throw new RangeError("Invalid buffer range");return new Uint8Array(n.buffer,n.byteOffset+e,t)}function oa(n){let e=globalThis.__awauiCanvases,t=e&&typeof e.get=="function"?e.get(n):null;return t||(typeof document<"u"&&typeof document.querySelector=="function"?document.querySelector(`canvas[data-awaui-handle="${n}"]`):null)}function Ci(n,e,t,r,i,o,a=null,l=null,c=!1){let f=qt.get(n);if(f)return f.lost?0:1;let u=oa(n);if(!u||typeof u.getContext!="function")return 0;let m=null;try{m=u.getContext("webgl2",{alpha:!!r,premultipliedAlpha:!0,antialias:!!i,depth:!1,stencil:!1,preserveDrawingBuffer:!!o,failIfMajorPerformanceCaveat:c,powerPreference:"high-performance"})}catch{m=null}if(!m)return 0;let d=new AbortController,h={handle:n,canvas:u,gl:m,abort:d,lost:!1,fullLoc:null,solidLoc:null,variants:[],loc:null,vao:null,vaoConfigured:!1,perspectiveProgram:null,perspectiveVao:null,perspectiveLoc:null,pVaoConfigured:!1,triangleProgram:null,triangleVao:null,triangleLoc:null,tVaoConfigured:!1,activePipeline:0,blendMode:-1,unpackAligned:!1,lastUniformTarget:new Float32Array(4),hasUniformTarget:!1,lastUniformDst:new Float32Array(4),hasUniformDst:!1,boundTex:[-1,-1,-1,-1,-1],maskFallback:null,layerFallback:null,quadBits:0,activeTexSlot:-1,boundBuffer:null,boundOffset:-1,boundAttribPipeline:-1,textures:new Map,buffers:new Map,vboPool:[],vboUsed:0,instance:null,clipTexture:null,clipCapacity:0,passHeight:0,passTarget:0,targetWidth:0,targetHeight:0};return ua(h,e,t,a,l)?(Ls(h),qt.set(n,h),1):0}function Ei(n){let e=qt.get(n);return!e||e.lost?0:e.gl.getParameter(e.gl.MAX_TEXTURE_SIZE)|0}function aa(n){let e=qt.get(n);if(e){qt.delete(n);try{e.abort.abort()}catch{}for(let t of e.textures.values())fa(e,t);e.textures.clear(),Ri(e,!0),e.clipTexture&&(e.gl.deleteTexture(e.clipTexture),e.clipTexture=null,e.clipCapacity=0),e.maskFallback&&e.gl.deleteTexture(e.maskFallback),e.layerFallback&&e.gl.deleteTexture(e.layerFallback),e.fullLoc&&e.gl.deleteProgram(e.fullLoc.program),e.solidLoc&&e.gl.deleteProgram(e.solidLoc.program);for(let t of e.variants)t&&e.gl.deleteProgram(t.program);e.vao&&(e.gl.deleteVertexArray(e.vao),e.vao=null),e.perspectiveProgram&&(e.gl.deleteProgram(e.perspectiveProgram),e.perspectiveProgram=null),e.perspectiveVao&&(e.gl.deleteVertexArray(e.perspectiveVao),e.perspectiveVao=null),e.triangleProgram&&(e.gl.deleteProgram(e.triangleProgram),e.triangleProgram=null),e.triangleVao&&(e.gl.deleteVertexArray(e.triangleVao),e.triangleVao=null)}}function Ui(n,e,t){let r=qt.get(n);return!r||r.lost||!e||!t?0:(r.sources&&(r.sources.tVertex=e,r.sources.tFragment=t),sa(r,e,t)?1:0)}function sa(n,e,t){let r=n.gl,i=bn(r,e,t);return i?(n.triangleProgram=i,n.triangleVao=r.createVertexArray(),n.tVaoConfigured=!1,r.useProgram(i),n.triangleLoc={target:r.getUniformLocation(i,"u_target"),dst:r.getUniformLocation(i,"u_dst"),targetSize:r.getUniformLocation(i,"u_targetSize"),flipY:r.getUniformLocation(i,"u_flipY")},r.uniform1i(r.getUniformLocation(i,"u_lut"),1),r.uniform1i(r.getUniformLocation(i,"u_clip"),2),r.uniform1i(r.getUniformLocation(i,"u_dstTex"),3),r.uniform1i(r.getUniformLocation(i,"u_clips"),4),n.loc&&r.useProgram(n.loc.program),!0):!1}function Ls(n){let e=n.abort.signal;n.canvas.addEventListener("webglcontextlost",t=>{t.preventDefault(),la(n)},{signal:e}),n.canvas.addEventListener("webglcontextrestored",()=>{Ds(n)},{signal:e})}function la(n){if(!n.lost){n.lost=!0,n.textures.clear(),Ri(n,!1),n.clipTexture=null,n.clipCapacity=0,n.maskFallback=n.layerFallback=null,n.fullLoc=n.solidLoc=n.loc=null,n.variants.length=0,n.vao=null,n.vaoConfigured=!1,n.perspectiveProgram=null,n.perspectiveVao=null,n.pVaoConfigured=!1,n.perspectiveLoc=null,n.triangleProgram=null,n.triangleVao=null,n.tVaoConfigured=!1,n.triangleLoc=null,n.blendMode=-1,n.unpackAligned=!1,n.boundTex.fill(-1),n.activeTexSlot=-1;try{Si?.OnContextLost(n.handle)}catch{}}}function Ds(n){n.lost=!1;let e=n.canvas.getContext("webgl2");if(e){if(n.gl=e,n.textures.clear(),Ri(n,!1),n.maskFallback=n.layerFallback=null,n.fullLoc=n.solidLoc=n.loc=null,n.variants.length=0,n.vao=null,n.vaoConfigured=!1,n.perspectiveProgram=null,n.perspectiveVao=null,n.pVaoConfigured=!1,n.triangleProgram=null,n.triangleVao=null,n.tVaoConfigured=!1,n.triangleLoc=null,n.blendMode=-1,n.unpackAligned=!1,n.boundTex.fill(-1),n.activeTexSlot=-1,n.sources&&!ua(n,n.sources.vertex,n.sources.fragment,n.sources.pVertex,n.sources.pFragment)){n.lost=!0;return}n.sources?.tVertex&&n.sources?.tFragment&&sa(n,n.sources.tVertex,n.sources.tFragment);try{Si?.OnContextRestored(n.handle)}catch{}}}function ra(n,e,t){let r=n.createShader(e);return n.shaderSource(r,t),n.compileShader(r),n.getShaderParameter(r,n.COMPILE_STATUS)?r:(console.error("AwAUI WebGL shader compile failed: "+n.getShaderInfoLog(r)),n.deleteShader(r),null)}function bn(n,e,t){let r=ra(n,n.VERTEX_SHADER,e),i=ra(n,n.FRAGMENT_SHADER,t);if(!r||!i)return r&&n.deleteShader(r),i&&n.deleteShader(i),null;let o=n.createProgram();return n.attachShader(o,r),n.attachShader(o,i),n.linkProgram(o),n.deleteShader(r),n.deleteShader(i),n.getProgramParameter(o,n.LINK_STATUS)?o:(console.error("AwAUI WebGL program link failed: "+n.getProgramInfoLog(o)),n.deleteProgram(o),null)}function wi(n,e){n.useProgram(e);let t={program:e,coverage:n.getUniformLocation(e,"u_coverage"),layer:n.getUniformLocation(e,"u_layer"),clip:n.getUniformLocation(e,"u_clip"),samplers:-1,target:n.getUniformLocation(e,"u_target"),dst:n.getUniformLocation(e,"u_dst"),targetSize:n.getUniformLocation(e,"u_targetSize"),flipY:n.getUniformLocation(e,"u_flipY")};return n.uniform1i(t.coverage,0),n.uniform1i(n.getUniformLocation(e,"u_lut"),1),n.uniform1i(t.clip,2),n.uniform1i(n.getUniformLocation(e,"u_dstTex"),3),n.uniform1i(n.getUniformLocation(e,"u_clips"),4),t}function vi(n,e){let t=n.gl;n.loc=e,t.useProgram(e.program),t.bindVertexArray(n.vao),e.targetSize&&t.uniform2f(e.targetSize,n.targetWidth,n.targetHeight),e.flipY&&t.uniform1f(e.flipY,n.passTarget===0?1:0),n.hasUniformTarget&&e.target&&t.uniform4f(e.target,n.lastUniformTarget[0],n.lastUniformTarget[1],n.lastUniformTarget[2],n.lastUniformTarget[3]),n.hasUniformDst&&e.dst&&t.uniform4f(e.dst,n.lastUniformDst[0],n.lastUniformDst[1],n.lastUniformDst[2],n.lastUniformDst[3])}var gi=5,ca=6,xi=1,bi=2,Sr=4;function ia(n,e,t){let r=n.createTexture();return n.activeTexture(n.TEXTURE0+e),n.bindTexture(n.TEXTURE_2D,r),n.texStorage2D(n.TEXTURE_2D,1,t,3,3),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_MIN_FILTER,n.NEAREST),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_MAG_FILTER,n.NEAREST),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_WRAP_S,n.CLAMP_TO_EDGE),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_WRAP_T,n.CLAMP_TO_EDGE),r}function Fs(n,e,t){let r=e.samplers<0?-1:e.samplers^t;r&xi&&n.uniform1i(e.coverage,t&xi?0:gi),r&bi&&n.uniform1i(e.layer,t&bi?0:ca),r&Sr&&n.uniform1i(e.clip,t&Sr?2:gi),e.samplers=t}function Gs(n,e,t,r){let i=t+r*176;if(!e||t<0||i>e.byteLength)return n.fullLoc;let o=1,a=0;for(let l=t+160;l<i;l+=176){let c=e.getUint32(l,!0);if(c===3&&(a|=xi),c===4&&(a|=bi),!(a&Sr)&&e.getFloat32(l-24,!0)!==0&&(a|=Sr),c>6)return c===7&&r===1&&e.getUint32(l+8,!0)<=8?Ai(n,4):n.fullLoc;let f=e.getUint32(l+4,!0)&15,u=e.getUint32(l+12,!0);if(!(f===0&&u===0)){if(f>5||u>27)return n.fullLoc;if(u===2&&r===1&&c===4)return Ai(n,5);u!==0?o=3:f!==5&&o!==3?o=6:o===1&&(o=2)}}return n.quadBits=a,o===1?n.solidLoc:Ai(n,o)}function Ai(n,e){if(n.variants[e]===void 0){let t=n.sources.fragment.replace("#define AWAUI_SIMPLE 0","#define AWAUI_SIMPLE "+e),r=bn(n.gl,n.sources.vertex,t);n.variants[e]=r?wi(n.gl,r):null}return n.variants[e]??n.fullLoc}function ua(n,e,t,r,i){n.sources||(n.sources={vertex:e,fragment:t,pVertex:r,pFragment:i});let o=n.gl,a=bn(o,e,t);if(!a)return!1;n.vao=o.createVertexArray(),o.bindVertexArray(n.vao),n.fullLoc=wi(o,a),t.includes("#define AWAUI_PAINT")||(n.variants[3]=n.variants[4]=null),t.includes("#define AWAUI_BLEND")||(n.variants[5]=n.variants[6]=null);let l=t.replace("#define AWAUI_SIMPLE 0","#define AWAUI_SIMPLE 1");if(l!==t){let c=bn(o,e,l);c&&(n.solidLoc=wi(o,c))}if(n.loc=n.solidLoc??n.fullLoc,r&&i){let c=bn(o,r,i);if(!c)return!1;n.perspectiveProgram=c,n.perspectiveVao=o.createVertexArray(),o.useProgram(c),n.perspectiveLoc={target:o.getUniformLocation(c,"u_target"),dst:o.getUniformLocation(c,"u_dst"),targetSize:o.getUniformLocation(c,"u_targetSize"),flipY:o.getUniformLocation(c,"u_flipY")},o.uniform1i(o.getUniformLocation(c,"u_coverage"),0),o.uniform1i(o.getUniformLocation(c,"u_clip"),2),o.uniform1i(o.getUniformLocation(c,"u_dstTex"),3),o.uniform1i(o.getUniformLocation(c,"u_clips"),4),o.useProgram(n.loc.program)}return n.solidLoc?.layer&&t.includes("sampler2D u_layer;")&&(n.maskFallback=ia(o,gi,o.R8),n.layerFallback=ia(o,ca,o.RGBA8),o.activeTexture(o.TEXTURE0),n.activeTexSlot=0),o.disable(o.DEPTH_TEST),o.disable(o.CULL_FACE),o.disable(o.SCISSOR_TEST),o.disable(o.BLEND),n.blendMode=0,!0}function fa(n,e){let t=n.gl;e.tex&&t.deleteTexture(e.tex),e.fbo&&t.deleteFramebuffer(e.fbo),e.readFbo&&t.deleteFramebuffer(e.readFbo),e.drawFbo&&t.deleteFramebuffer(e.drawFbo)}function Os(n,e,t,r,i,o,a){let l=n.gl,c=l.createTexture();l.activeTexture(l.TEXTURE0),n.activeTexSlot=0,n.boundTex[0]=-1,l.bindTexture(l.TEXTURE_2D,c),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_MIN_FILTER,l.NEAREST),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_MAG_FILTER,l.NEAREST),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_WRAP_S,l.CLAMP_TO_EDGE),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_WRAP_T,l.CLAMP_TO_EDGE);let f=i===2?l.R8:i===3&&l.RGBA16F?l.RGBA16F:l.RGBA8,u=(a||i===2)&&t>=32&&r>=32,m=u&&t<2048&&(t&t-1)===0?t+1:t,d=u&&r<2048&&(r&r-1)===0?r+1:r;l.texStorage2D(l.TEXTURE_2D,1,f,m,d);let h={tex:c,fbo:null,readFbo:null,drawFbo:null,w:t,h:r,format:i,usage:o,filter:0};if(a){let y=l.createFramebuffer();l.bindFramebuffer(l.FRAMEBUFFER,y),l.framebufferTexture2D(l.FRAMEBUFFER,l.COLOR_ATTACHMENT0,l.TEXTURE_2D,c,0),l.checkFramebufferStatus(l.FRAMEBUFFER)!==l.FRAMEBUFFER_COMPLETE&&console.error("AwAUI WebGL framebuffer incomplete for texture "+e),h.fbo=y,l.bindFramebuffer(l.FRAMEBUFFER,null)}n.textures.set(e,h)}function ma(n,e){if(e.fbo)return e.fbo;if(e.readFbo)return e.readFbo;let t=n.gl,r=t.createFramebuffer();return t.bindFramebuffer(t.READ_FRAMEBUFFER,r),t.framebufferTexture2D(t.READ_FRAMEBUFFER,t.COLOR_ATTACHMENT0,t.TEXTURE_2D,e.tex,0),e.readFbo=r,r}function qs(n,e){if(e.fbo)return e.fbo;if(e.drawFbo)return e.drawFbo;let t=n.gl,r=t.createFramebuffer();return t.bindFramebuffer(t.DRAW_FRAMEBUFFER,r),t.framebufferTexture2D(t.DRAW_FRAMEBUFFER,t.COLOR_ATTACHMENT0,t.TEXTURE_2D,e.tex,0),e.drawFbo=r,r}function ks(n,e,t,r,i,o,a,l,c,f){let u=n.textures.get(e);if(!u)return;let m=n.gl;n.activeTexSlot!==0&&(m.activeTexture(m.TEXTURE0),n.activeTexSlot=0),n.boundTex[0]!==e&&(m.bindTexture(m.TEXTURE_2D,u.tex),n.boundTex[0]=e),n.unpackAligned||(m.pixelStorei(m.UNPACK_ALIGNMENT,1),n.unpackAligned=!0),m.texSubImage2D(m.TEXTURE_2D,0,t,r,i,o,u.format===2?m.RED:m.RGBA,m.UNSIGNED_BYTE,kt(a,l+c,f))}function Ns(n,e,t,r,i,o,a,l,c){let f=n.gl,u=e===0?null:n.textures.get(e),m=n.textures.get(a);if(!m)return;let d=u?u.h:n.canvas.height;f.disable(f.SCISSOR_TEST),f.bindFramebuffer(f.READ_FRAMEBUFFER,u?ma(n,u):null),f.bindFramebuffer(f.DRAW_FRAMEBUFFER,qs(n,m));let h=e===0?d-r:r,y=e===0?d-(r+o):r+o;f.blitFramebuffer(t,h,t+i,y,l,c,l+i,c+o,f.COLOR_BUFFER_BIT,f.NEAREST)}function Ws(n,e,t,r){let i=n.gl;if(n.activeTexSlot!==4&&(i.activeTexture(i.TEXTURE4),n.activeTexSlot=4),n.boundTex[4]=-1,n.clipTexture?i.bindTexture(i.TEXTURE_2D,n.clipTexture):(n.clipTexture=i.createTexture(),n.clipCapacity=0,i.bindTexture(i.TEXTURE_2D,n.clipTexture),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MIN_FILTER,i.NEAREST),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MAG_FILTER,i.NEAREST),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_WRAP_S,i.CLAMP_TO_EDGE),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_WRAP_T,i.CLAMP_TO_EDGE)),r<=0||r%64!==0){n.clipCapacity===0&&(i.texImage2D(i.TEXTURE_2D,0,i.RGBA32F,4,1,0,i.RGBA,i.FLOAT,null),n.clipCapacity=1);return}let o=r/64,a=kt(e,t,r),l=new Float32Array(a.buffer,a.byteOffset,r>>2);o<=n.clipCapacity&&typeof i.texSubImage2D=="function"?i.texSubImage2D(i.TEXTURE_2D,0,0,0,4,o,i.RGBA,i.FLOAT,l):(i.texImage2D(i.TEXTURE_2D,0,i.RGBA32F,4,o,0,i.RGBA,i.FLOAT,l),n.clipCapacity=o)}function Ms(n,e,t,r,i,o,a,l){let c=n.gl,f=oa(t);n.activeTexSlot!==0&&(c.activeTexture(c.TEXTURE0),n.activeTexSlot=0),n.boundTex[0]=e;let u=n.textures.get(e);if(u)c.bindTexture(c.TEXTURE_2D,u.tex),u.w=r,u.h=i;else{let h=c.createTexture();c.bindTexture(c.TEXTURE_2D,h),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_MIN_FILTER,c.NEAREST),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_MAG_FILTER,c.NEAREST),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_WRAP_S,c.CLAMP_TO_EDGE),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_WRAP_T,c.CLAMP_TO_EDGE),u={tex:h,fbo:null,readFbo:null,drawFbo:null,w:r,h:i,format:o,usage:1,filter:0},n.textures.set(e,u)}if(!f)return;c.UNPACK_FLIP_Y_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_FLIP_Y_WEBGL,a?1:0),c.UNPACK_PREMULTIPLY_ALPHA_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_PREMULTIPLY_ALPHA_WEBGL,l?1:0);let m=o===3&&c.RGBA16F?c.RGBA16F:c.RGBA8,d=o===3&&c.HALF_FLOAT?c.HALF_FLOAT:c.UNSIGNED_BYTE;c.texImage2D(c.TEXTURE_2D,0,m,c.RGBA,d,f),c.UNPACK_FLIP_Y_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_FLIP_Y_WEBGL,0),c.UNPACK_PREMULTIPLY_ALPHA_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_PREMULTIPLY_ALPHA_WEBGL,0)}function zs(n,e,t){if(n.boundBuffer===e&&n.boundOffset===t&&n.boundAttribPipeline===n.activePipeline)return;let r=n.gl;if(r.bindBuffer(r.ARRAY_BUFFER,e),n.activePipeline===4){if(!n.pVaoConfigured){for(let i=0;i<8;i++)r.enableVertexAttribArray(i),r.vertexAttribDivisor(i,1);n.pVaoConfigured=!0}for(let i=0;i<8;i++)r.vertexAttribPointer(i,4,r.FLOAT,!1,128,t+i*16)}else if(n.activePipeline===10){if(!n.tVaoConfigured){for(let i=0;i<9;i++)r.enableVertexAttribArray(i),r.vertexAttribDivisor(i,1);n.tVaoConfigured=!0}for(let i=0;i<9;i++)r.vertexAttribPointer(i,4,r.FLOAT,!1,144,t+i*16)}else{if(!n.vaoConfigured){for(let i=0;i<11;i++)r.enableVertexAttribArray(i),r.vertexAttribDivisor(i,1);n.vaoConfigured=!0}for(let i=0;i<10;i++)r.vertexAttribPointer(i,4,r.FLOAT,!1,176,t+i*16);r.vertexAttribIPointer(10,4,r.UNSIGNED_INT,176,t+160)}n.boundBuffer=e,n.boundOffset=t,n.boundAttribPipeline=n.activePipeline}function js(n,e){let t=n.gl,r;n.vboUsed<n.vboPool.length?r=n.vboPool[n.vboUsed++]:(r={buf:t.createBuffer(),cap:0},n.vboPool.push(r),n.vboUsed++),t.bindBuffer(t.ARRAY_BUFFER,r.buf);let i=e.byteLength;return i<=r.cap&&typeof t.bufferSubData=="function"?t.bufferSubData(t.ARRAY_BUFFER,0,e):(t.bufferData(t.ARRAY_BUFFER,e,t.DYNAMIC_DRAW??t.STATIC_DRAW),r.cap=i),r.buf}function pa(n){n.buffers&&n.buffers.clear(),n.vboUsed=0,n.instance=null,n.boundBuffer=null,n.boundOffset=-1,n.boundAttribPipeline=-1}function Ri(n,e){if(e&&n.vboPool)for(let t=0;t<n.vboPool.length;t++)n.gl.deleteBuffer(n.vboPool[t].buf);n.vboPool&&(n.vboPool.length=0),pa(n)}function ha(n,e,t,r,i){let o=qt.get(n);if(!o)return 2;if(o.lost||o.gl.isContextLost())return 1;try{let a=kt(r,0,i),l=kt(e,0,t),c=new DataView(l.buffer,l.byteOffset,l.byteLength);return Hs(o,c,a,0),o.gl.isContextLost()?(la(o),1):0}catch(a){return console.error("AwAUI WebGL interpreter failed: "+(a&&a.stack?a.stack:a)),2}finally{pa(o)}}function Hs(n,e,t,r){let i=n.gl,o=0,a=()=>{let f=e.getInt32(o,!0);return o+=4,f},l=()=>{let f=e.getFloat32(o,!0);return o+=4,f},c=()=>e.getUint8(o++);for(;o<e.byteLength;){let f=e.getUint8(o++);switch(f){case 1:{let u=a(),m=a(),d=a(),h=c(),y=c(),b=c();Os(n,u,m,d,h,y,b!==0);break}case 2:{let u=a(),m=n.textures.get(u);if(m){fa(n,m),n.textures.delete(u);for(let d=0;d<n.boundTex.length;d++)n.boundTex[d]===u&&(n.boundTex[d]=-1)}break}case 3:{let u=a(),m=a(),d=a(),h=a(),y=a(),b=a(),I=a();ks(n,u,m,d,h,y,t,r,b,I);break}case 4:{let u=a(),m=a(),d=a(),h=a(),y=a(),b=a(),I=a(),N=a();Ns(n,u,m,d,h,y,b,I,N);break}case 5:{let u=a(),m=a(),d=a(),h=c(),y=l(),b=l(),I=l(),N=l();if(n.passTarget=u,u===0)n.canvas.width!==m&&(n.canvas.width=m),n.canvas.height!==d&&(n.canvas.height=d),i.bindFramebuffer(i.FRAMEBUFFER,null),n.passHeight=n.canvas.height;else{let T=n.textures.get(u);if(!T||!T.fbo)throw new Error("Render target texture "+u+" is missing.");i.bindFramebuffer(i.FRAMEBUFFER,T.fbo),n.passHeight=T.h}n.targetWidth=m,n.targetHeight=d,n.activePipeline=0,n.hasUniformTarget=!1,n.hasUniformDst=!1,n.boundBuffer=null,n.boundOffset=-1,i.viewport(0,0,m,d),i.disable(i.SCISSOR_TEST),vi(n,n.loc),i.colorMask(!0,!0,!0,!0),h===1?(i.clearColor(y,b,I,N),i.clear(i.COLOR_BUFFER_BIT)):h===2&&u!==0&&i.invalidateFramebuffer(i.DRAW_FRAMEBUFFER,[i.COLOR_ATTACHMENT0]);break}case 6:i.disable(i.SCISSOR_TEST);break;case 7:{let u=c(),m=c();if(u===0)n.activePipeline!==0&&(n.activePipeline=0,n.boundBuffer=null,vi(n,n.loc));else if(u===4){if(!n.perspectiveProgram)throw new Error("PerspectiveQuad pipeline is not initialized.");n.activePipeline!==4&&(n.activePipeline=4,n.boundBuffer=null,i.useProgram(n.perspectiveProgram),i.bindVertexArray(n.perspectiveVao),n.perspectiveLoc.targetSize&&i.uniform2f(n.perspectiveLoc.targetSize,n.targetWidth,n.targetHeight),n.perspectiveLoc.flipY&&i.uniform1f(n.perspectiveLoc.flipY,n.passTarget===0?1:0),n.hasUniformTarget&&n.perspectiveLoc.target&&i.uniform4f(n.perspectiveLoc.target,n.lastUniformTarget[0],n.lastUniformTarget[1],n.lastUniformTarget[2],n.lastUniformTarget[3]),n.hasUniformDst&&n.perspectiveLoc.dst&&i.uniform4f(n.perspectiveLoc.dst,n.lastUniformDst[0],n.lastUniformDst[1],n.lastUniformDst[2],n.lastUniformDst[3]))}else if(u===10){if(!n.triangleProgram)throw new Error("TriangleMesh pipeline is not initialized.");n.activePipeline!==10&&(n.activePipeline=10,n.boundBuffer=null,i.useProgram(n.triangleProgram),i.bindVertexArray(n.triangleVao),n.triangleLoc.targetSize&&i.uniform2f(n.triangleLoc.targetSize,n.targetWidth,n.targetHeight),n.triangleLoc.flipY&&i.uniform1f(n.triangleLoc.flipY,n.passTarget===0?1:0),n.hasUniformTarget&&n.triangleLoc.target&&i.uniform4f(n.triangleLoc.target,n.lastUniformTarget[0],n.lastUniformTarget[1],n.lastUniformTarget[2],n.lastUniformTarget[3]),n.hasUniformDst&&n.triangleLoc.dst&&i.uniform4f(n.triangleLoc.dst,n.lastUniformDst[0],n.lastUniformDst[1],n.lastUniformDst[2],n.lastUniformDst[3]))}else throw new Error("Unknown pipeline kind "+u+".");let d=m===0?0:1;if(n.blendMode!==d)if(n.blendMode=d,d===0)i.disable(i.BLEND);else if(u===10){if(!n.triangleProgram)throw new Error("TriangleMesh pipeline is not initialized.");n.activePipeline!==10&&(n.activePipeline=10,n.boundBuffer=null,i.useProgram(n.triangleProgram),i.bindVertexArray(n.triangleVao),n.triangleLoc.targetSize&&i.uniform2f(n.triangleLoc.targetSize,n.targetWidth,n.targetHeight),n.triangleLoc.flipY&&i.uniform1f(n.triangleLoc.flipY,n.passTarget===0?1:0),n.hasUniformTarget&&n.triangleLoc.target&&i.uniform4f(n.triangleLoc.target,n.lastUniformTarget[0],n.lastUniformTarget[1],n.lastUniformTarget[2],n.lastUniformTarget[3]),n.hasUniformDst&&n.triangleLoc.dst&&i.uniform4f(n.triangleLoc.dst,n.lastUniformDst[0],n.lastUniformDst[1],n.lastUniformDst[2],n.lastUniformDst[3]))}else i.enable(i.BLEND),i.blendEquation(i.FUNC_ADD),i.blendFuncSeparate(i.ONE,i.ONE_MINUS_SRC_ALPHA,i.ONE,i.ONE_MINUS_SRC_ALPHA);break}case 8:{let u=a(),m=a(),d=a(),h=a();i.enable(i.SCISSOR_TEST);let y=n.passTarget===0?n.passHeight-(m+h):m;i.scissor(u,y,d,h);break}case 9:{let u=c(),m=a(),d=c(),h=n.textures.get(m);if(!h)break;let y=n.boundTex[u]!==m,b=h.filter!==d;if((y||b)&&(n.activeTexSlot!==u&&(i.activeTexture(i.TEXTURE0+u),n.activeTexSlot=u),y&&(i.bindTexture(i.TEXTURE_2D,h.tex),n.boundTex[u]=m),b)){let I=d===1?i.LINEAR:i.NEAREST;i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MIN_FILTER,I),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MAG_FILTER,I),h.filter=d}break}case 10:{let u=c(),m=a(),d=a(),h=a(),y=a(),b=a();if(u===0){let I=n.buffers.get(m);if(!I){let N=kt(t,r+y,b);I={buffer:js(n,N),data:n.solidLoc?new DataView(N.buffer,N.byteOffset,N.byteLength):null,rangeOffset:d,rangeLength:h},n.buffers.set(m,I)}I.rangeOffset=d,I.rangeLength=h,n.instance=I}else if(u===2){let I=n.instance&&n.buffers.get(m)===n.instance&&n.instance.rangeOffset===d&&n.instance.rangeLength===h;Ws(n,t,r+y+d,I?0:h)}break}case 11:{let u=c(),m=a(),d=a(),h=n.activePipeline===4?n.perspectiveLoc:n.activePipeline===10?n.triangleLoc:n.loc;if(u!==1||!h)break;let y=kt(t,r+m,d),b=new DataView(y.buffer,y.byteOffset,y.byteLength);if(d>=16){let I=b.getFloat32(0,!0),N=b.getFloat32(4,!0),T=b.getFloat32(8,!0),U=b.getFloat32(12,!0);n.lastUniformTarget[0]=I,n.lastUniformTarget[1]=N,n.lastUniformTarget[2]=T,n.lastUniformTarget[3]=U,n.hasUniformTarget=!0,h.target&&i.uniform4f(h.target,I,N,T,U)}if(d>=32){let I=b.getFloat32(16,!0),N=b.getFloat32(20,!0),T=b.getFloat32(24,!0),U=b.getFloat32(28,!0);n.lastUniformDst[0]=I,n.lastUniformDst[1]=N,n.lastUniformDst[2]=T,n.lastUniformDst[3]=U,n.hasUniformDst=!0,h.dst&&i.uniform4f(h.dst,I,N,T,U)}break}case 12:{let u=a(),m=a(),d=a();if(!n.instance||u<=0||m<=0)break;let h=n.activePipeline===4?128:n.activePipeline===10?144:176,y=n.instance.rangeOffset+d*h;if(n.solidLoc&&n.activePipeline===0){let b=Gs(n,n.instance.data,y,m);b!==n.loc&&vi(n,b),b.layer&&n.maskFallback&&b.samplers!==n.quadBits&&Fs(i,b,n.quadBits)}zs(n,n.instance.buffer,y),i.drawArraysInstanced(i.TRIANGLE_STRIP,0,u,m);break}case 13:{let u=a(),m=a(),d=a(),h=a(),y=a(),b=a();Vs(n,Bs.get(b),u,m,d,h,y,0);break}case 14:i.flush();break;case 15:{let u=a(),m=a(),d=a(),h=a(),y=c(),b=c(),I=c();Ms(n,u,m,d,h,y,b!==0,I!==0);break}default:throw new Error("Unknown WebGL command opcode "+f+".")}}}function Vs(n,e,t,r,i,o,a,l){let c=n.gl,f=t===0?null:n.textures.get(t);if(!f&&t!==0)return;let u=f?f.h:n.canvas.height;c.bindFramebuffer(c.FRAMEBUFFER,f?ma(n,f):null);let m=new Uint8Array(o*a*4);c.readPixels(r,f?i:u-(i+a),o,a,c.RGBA,c.UNSIGNED_BYTE,m);let d=f?f.format:0,h=d===2?1:4,y=kt(e,l,o*a*h),b=t===0;for(let I=0;I<a;I++){let N=(b?a-1-I:I)*o*4;if(h===1){let T=I*o;for(let U=0;U<o;U++)y[T+U]=m[N+U*4]}else if(d===1){let T=I*o*4;for(let U=0;U<o*4;U+=4)y[T+U]=m[N+U+2],y[T+U+1]=m[N+U+1],y[T+U+2]=m[N+U],y[T+U+3]=m[N+U+3]}else y.set(m.subarray(N,N+o*4),I*o*4)}}var Ys={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiNtHandle","DxgiGlobalHandle","IOSurface","DmaBufFd","VulkanOpaqueFd","HardwareBuffer","WebCanvasHandle"],values:[0n,1n,2n,3n,4n,5n,6n,7n],format:de},Xs={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiKeyedMutex","MetalSharedEvent","ExternalSemaphore","ImplicitSameQueue"],values:[0n,1n,2n,3n,4n],format:de},Nt=class n{constructor(e,t,r,i,o,a,l,c){A(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuCapabilities","System.Object"],n.prototype,null,"AwAUI.Render.Rhi.GpuCapabilities"),this.G1e=e|0,this.Zd0=!!t,this.V1e=!!r,this.P1e=!!i,this.k1e=!!o,this.L1e=!!a,this.O1e=!!l,this.j1e=!!c}G1e=0;O1e=!1;_d0=!1;tS0=!1;eS0=!1;V1e=!1;P1e=!1;Zd0=!1;j1e=!1;L1e=!1;sS0=!1;nS0=!1;k1e=!1;H1e=!1;fN(){return s(this).G1e}Q1e(){return s(this).V1e}iS0(){return s(this).P1e}lS0(){return s(this).k1e}Y1e(){return s(this).nS0}rS0(){return s(this).L1e}uS0(){return s(this).O1e}oS0(){return s(this).j1e}aS0(){return s(this).tS0}AS0(){return s(this).sS0}cS0(){return s(this)._d0}z1e(){return s(this).eS0}mS0(){return s(this).H1e}AHt(e){this.H1e=!!e}},Sn=class{DeviceLost=null;hS0(){return 2048}IsTextureInUse(e){return 0}TrimMemory(e){}add_DeviceLost(e){let t,r=this.DeviceLost;do{t=r;let i=le(Ct(t,e),"System.Action");r=Be(Q(this,"DeviceLost",da),i,t)}while(r!==t)}remove_DeviceLost(e){let t,r=this.DeviceLost;do{t=r;let i=le(Et(t,e),"System.Action");r=Be(Q(this,"DeviceLost",da),i,t)}while(r!==t)}OnDeviceLost(){(0,s(this).DeviceLost)?.()}nt(){}},In=class n{constructor(e,t,r,i,o){A(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuDeviceInteropInfo","System.Object"],n.prototype,null,"AwAUI.Render.Rhi.GpuDeviceInteropInfo",["$backing$AdapterLuid","$backing$DeviceUuid"]),this.IS0=e??ie("[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind[]",$s),this.wS0=t??ie("[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind[]",Ks);let a=p(r);this.$backing$AdapterLuid=p(a,this.$backing$AdapterLuid);let l=p(i);this.$backing$DeviceUuid=p(l,this.$backing$DeviceUuid),this.fS0=o}$backing$AdapterLuid=new $t;$backing$DeviceUuid=new $t;fS0=0;IS0=null;wS0=null};function da(n,e){return J(n,e,()=>n[e],t=>{n[e]=t})}g(new URL("./AwAUI/Render/Rhi/GpuDevice.js",import.meta.url).href,[["[AwAUI.Render]AwAUI.Render.Rhi.GpuCapabilities",Nt.prototype,null,[],!1],["[AwAUI.Render]AwAUI.Render.Rhi.GpuDeviceInteropInfo",In.prototype,null,[],!1]],[],[],[],null);function $s(n){return xe(D(V(Uint8Array),n,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",null),null,Ys)}function Ks(n){return xe(D(V(Uint8Array),n,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",null),null,Xs)}var Cn=class{UploadTextureImmediate(e,t,r,i){let o=p(t);this.UploadTexture(e,o,r,i)}AcquireExternalSync(e,t){return 1}ReleaseExternalSync(e,t){}nt(){}},En=class{nt(){}},Ir=class n{constructor(){A(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuRenderPassDesc","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Render.Rhi.GpuRenderPassDesc")}Dg=new Ve;fK=0;Bi=null;static j(e,t){return t??=new n,t.Dg=p(e.Dg,t.Dg),t.fK=e.fK,t.Bi=e.Bi,t}$fieldsEqual(e){return!(!w(this.Bi,e.Bi,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTexture")||!w(this.fK,e.fK,"[AwAUI.Render]AwAUI.Render.Rhi.GpuLoadAction")||!w(this.Dg,e.Dg,"[AwAUI.Foundation]AwAUI.Color"))}$hashCode(){return(this.Bi??null)!==null?K(this.Bi,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTexture"):K(this.fK,"[AwAUI.Render]AwAUI.Render.Rhi.GpuLoadAction")}static J(e,t,r){let i=new n;return i.nt(e,t,r),i}nt(e,t,r){this.Bi=e??(()=>{throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"target")})(),this.fK=t,this.Dg=p(r,this.Dg)}Dn(){return this.Bi}yS0(){return this.fK}bB(){return p(this.Dg)}},Un=class{nt(){}};g(new URL("./AwAUI/Render/Rhi/GpuCommandList.js",import.meta.url).href,[["[AwAUI.Render]AwAUI.Render.Rhi.GpuRenderPassDesc",Ir.prototype,Ir.j,[],!1]],[],[],["../../Color.js"],null);var dt=class n{W1e=!1;UA(){return s(this).W1e}pS0(e){s(this).W1e=!!e}Dispose(){n.prototype.UA.call(this)||(n.prototype.pS0.call(this,1),s(this).Release())}nt(){}},Rn=class extends dt{Rs=0;nt(e){dt.prototype.nt.call(this),s(this).Rs=e|0}ge(){return this.Rs}},rn=class n{constructor(){A(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuBufferRange","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Render.Rhi.GpuBufferRange")}XQ=null;Rs=0;$backing$Offset=0;static j(e,t){return t??=new n,t.XQ=e.XQ,t.Rs=e.Rs,t.$backing$Offset=e.$backing$Offset,t}$fieldsEqual(e){return!(!w(this.XQ,e.XQ,"[AwAUI.Render]AwAUI.Render.Rhi.GpuBuffer")||!w(this.$backing$Offset,e.$backing$Offset,"System.Int32")||!w(this.Rs,e.Rs,"System.Int32"))}$hashCode(){return(this.XQ??null)!==null?K(this.XQ,"[AwAUI.Render]AwAUI.Render.Rhi.GpuBuffer"):K(this.$backing$Offset,"System.Int32")}static J(e,t,r){let i=new n;return i.nt(e,t,r),i}nt(e,t,r){this.XQ=e,this.$backing$Offset=t|0,this.Rs=r|0}yN(){return this.XQ}f0(){return this.$backing$Offset}ge(){return this.Rs}},Tn=class extends dt{PrepareForFrame(e){}J1e(){return 0}nt(){dt.prototype.nt.call(this)}},ot=class extends dt{tI=0;$backing$Height=0;K5=0;$backing$Width=0;nt(e,t,r,i){dt.prototype.nt.call(this),s(this).$backing$Width=e|0,this.$backing$Height=t|0,this.tI=r,this.K5=i}rt(){return s(this).$backing$Width}ot(){return s(this).$backing$Height}Ye(){return Te.J(this.rt(),this.ot())}cn(){return this.tI}HIt(){return this.K5}static BytesPerPixel(e){switch(e|0){case 2:return 1;case 3:return 8;default:return 4}}},Cr=class n{constructor(){A(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureDesc","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Render.Rhi.GpuTextureDesc")}tI=0;$backing$Height=0;Im=null;K5=0;$backing$Width=0;static j(e,t){return t??=new n,t.tI=e.tI,t.$backing$Height=e.$backing$Height,t.Im=e.Im,t.K5=e.K5,t.$backing$Width=e.$backing$Width,t}$fieldsEqual(e){return!(!w(this.$backing$Width,e.$backing$Width,"System.Int32")||!w(this.$backing$Height,e.$backing$Height,"System.Int32")||!w(this.tI,e.tI,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureFormat")||!w(this.K5,e.K5,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureUsage")||!w(this.Im,e.Im,"System.String"))}$hashCode(){return K(this.$backing$Width,"System.Int32")}static J(e,t,r,i,o){let a=new n;return a.nt(e,t,r,i,o),a}nt(e,t,r,i,o){if((e|0)<=0)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"width");if((t|0)<=0)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"height");this.$backing$Width=e|0,this.$backing$Height=t|0,this.tI=r,this.K5=i,this.Im=o}rt(){return this.$backing$Width}ot(){return this.$backing$Height}cn(){return this.tI}HIt(){return this.K5}};g(new URL("./AwAUI/Render/Rhi/GpuResources.js",import.meta.url).href,[["[AwAUI.Render]AwAUI.Render.Rhi.GpuBufferRange",rn.prototype,rn.j,[],!1],["[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureDesc",Cr.prototype,Cr.j,[],!1]],[],[],["../../Pixels.js"],null);var _n=class n extends Rn{constructor(e,t,r){super(),A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLBuffer","[AwAUI.Render]AwAUI.Render.Rhi.GpuBuffer","[AwAUI.Render]AwAUI.Render.Rhi.GpuResource","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLBuffer"),Rn.prototype.nt.call(this,t),this.$backing$Id=e|0,this.K1e=r|0}K1e=0;$backing$Id=0;qt(){return this.$backing$Id}dS0(){return this.K1e}Release(){}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},$e=class n extends Un{constructor(e){super(),A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSubmission","[AwAUI.Render]AwAUI.Render.Rhi.GpuSubmission","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLSubmission"),Un.prototype.nt.call(this),this.mN=e}mN=null},Wt=class n extends ot{constructor(e,t,r,i,o,a,l,c,f,u){super(),A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture","[AwAUI.Render]AwAUI.Render.Rhi.GpuTexture","[AwAUI.Render]AwAUI.Render.Rhi.GpuResource","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLTexture"),ot.prototype.nt.call(this,r,i,o,a),this.Gn=e,this.$backing$Id=t|0,this.$1e=!!l,this.q1e=c|0,this.X1e=!!f,this.Z1e=!!u}q1e=0;X1e=!1;Z1e=!1;_1e=!1;$backing$Id=0;$1e=!1;Gn=null;qt(){return this.$backing$Id}t2e(){return this._1e}QIt(e){this._1e=!!e}SS0(){return this.$1e}e2e(){return this.q1e}s2e(){return(this.e2e()|0)>0?1:0}gS0(){return this.X1e}US0(){return this.Z1e}Release(){this.SS0()&&s(this.Gn).ReleaseTexture(this)}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}};g(new URL("./AwAUI/Rhi/WebGL/WebGLResources.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLBuffer",_n.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSubmission",$e.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture",Wt.prototype,null,[],!1]],[],[],["../../Render/Rhi/GpuCommandList.js","../../Render/Rhi/GpuResources.js"],null);var Qs={type:"[AwAUI.Render]AwAUI.Render.Rhi.GpuPipelineKind",width:8,unsigned:!0,flags:!1,names:["Quad","QuadFast","QuadFilter","QuadFramebufferFetch","PerspectiveQuad","QuadGlass","CircleRun","QuadLcd","CapsuleRun","QuadSolid","TriangleMesh"],values:[0n,1n,2n,3n,4n,5n,6n,7n,8n,9n,10n],format:de},Pn=class n extends Cn{constructor(e,t){super(),A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandList","[AwAUI.Render]AwAUI.Render.Rhi.GpuCommandList","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLCommandList"),this.n2e=ae("System.Collections.Generic.List<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLReadback>",null),Cn.prototype.nt.call(this),this.Gn=e,this.Vu=t}Gn=null;Ab=!1;Vu=null;Hb=null;i2e=!1;n2e=null;cHt=null;CS0=!1;Upload(e,t){if(this.ThrowIfDone(),(t|0)<16||t&t-1)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"alignment");let r=s(this.Vu).AppendData(e,4);return rn.J(new _n(s(this.Gn).AllocateBufferId(),ye(e),r),0,ye(e))}UploadTexture(e,t,r,i){this.ThrowIfDone(),this.ThrowIfInPass();let o=le(e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture");if(!t.Mt()){if((t.ut()|0)<0||(t.ht()|0)<0||(t.Ut()|0)>(s(o).rt()|0)||(t.St()|0)>(o.ot()|0))throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"region");let a=ot.BytesPerPixel(s(o).cn()),l=Math.imul(t.rt(),a);if((i|0)<l)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"rowBytes");let c=BigInt.asIntN(64,BigInt(i)*BigInt(t.ot()-1|0)+BigInt(l));if(BigInt(ye(r))<c)throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Not enough pixel data for the region.",null,"data");let f=this.Vu,u=s(o).qt(),m=p(t),d=o.cn();s(f).UploadTexture(u,m,r,i,d)}}CopyTexture(e,t,r,i,o){this.ThrowIfDone(),this.ThrowIfInPass();let a=le(e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture"),l=le(r,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture");if((s(a).cn()|0)!==(s(l).cn()|0))throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Texture formats must match.",null,"destination");if(!t.Mt()){if((t.ut()|0)<0||(t.ht()|0)<0||(t.Ut()|0)>(s(a).rt()|0)||(t.St()|0)>(a.ot()|0)||(i|0)<0||(o|0)<0||(i+t.rt()|0)>(s(l).rt()|0)||(o+t.ot()|0)>(l.ot()|0))throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"sourceRect");let c=this.Vu,f=s(a).qt(),u=p(t),m=s(l).qt();s(c).CopyTexture(f,u,m,i,o)}}BeginRenderPass(e){this.ThrowIfDone(),this.ThrowIfInPass();let t=le(e.get().Dn(),"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture");if(!(s(t).HIt()&2))throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"The texture is not a render target.",null,"desc");let r=this.Vu,i=s(t).qt(),o=t.rt(),a=t.ot(),l=e.get().yS0(),c=e.get().bB();s(r).BeginPass(i,o,a,l,c);let f=new Er(this,this.Vu,t);return this.Hb=f,this.Hb}PassEnded(e){this.Hb===e&&(this.Hb=null)}Present(e){this.ThrowIfDone();let t=v(e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSwapchain")!==null?1:0;this.i2e=!!t}Submit(){if(this.ThrowIfDone(),(this.Hb??null)!==null)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"End the render pass before submitting.",null,null);this.Ab=!0,this.i2e&&s(this.Vu).Present(),this.CS0=!0;let e=this.Vu;this.Vu=null;{let r=null;try{let i=this.Gn,o=s(e).mHt(),a=e.hHt(),l=e.bS0(),c=e.TS0(),f=s(i).Submit(o,a,l,c);this.cHt=f}catch(i){throw r=j(i),i}finally{s(this.Gn).ReturnEncoder(e),r!==null&&H(r)}}let t=me(this.n2e);{let r=null;try{for(;he(t);){let i=pe(t),o=this.cHt;s(i).Attach(o)}}catch(i){throw r=j(i),i}finally{fe(t),r!==null&&H(r)}}return this.cHt}ThrowIfDone(){if(this.Ab)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"The command list has already been submitted or disposed.",null,null)}ThrowIfInPass(){if((this.Hb??null)!==null)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"This operation is not allowed while a render pass is open.",null,null)}Dispose(){if(!this.Ab){this.Ab=!0,this.Hb?.End(),this.Hb=null;let e=this.Vu;(e??null)!==null&&(this.Vu=null,s(this.Gn).ReturnEncoder(e))}}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Er=class n extends En{constructor(e,t,r){super(),A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLRenderPass","[AwAUI.Render]AwAUI.Render.Rhi.GpuRenderPass","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLRenderPass"),En.prototype.nt.call(this),this._owner=e,this.Vu=t,this.U0=r}Vu=null;IHt=!1;_owner=null;U0=null;EnsureOpen(){if(this.IHt)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"The render pass has ended.",null,null)}SetPipeline(e,t){if(this.EnsureOpen(),e&&(e|0)!==4&&(e|0)!==10){let r=Vt(52,1);Ie(r,"The WebGL2 backend does not implement the "),Se(r,lr(e,Qs)),Ie(r," pipeline.");let i=Yt(r);throw E(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],i??"Specified method is not supported.",null,null)}s(this.Vu).SetPipeline(e,t)}SetTexture(e,t,r){this.EnsureOpen();let i=le(t,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture"),o=this.Vu,a=s(i).qt();s(o).SetTexture(e,a,r)}SetBuffer(e,t){this.EnsureOpen();let r=v(t.get().yN(),"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLBuffer");if(r===null)throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"The buffer was not created by this device.",null,"range");let i=this.Vu,o=s(r).qt(),a=t.get().f0(),l=t.get().ge(),c=r.dS0(),f=r.ge();s(i).SetBuffer(e,o,a,l,c,f)}SetUniforms(e,t){if(this.EnsureOpen(),(ye(t)|0)>4096)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Uniform data is limited to 4 KB.",null,"data");let r=s(this.Vu).AppendData(t,4),i=this.Vu,o=ye(t);s(i).SetUniforms(e,r,o)}DrawInstanced(e,t,r){this.EnsureOpen(),(e|0)>0&&(t|0)>0&&s(this.Vu).Draw(e,t,r)}End(){this.IHt||(this.IHt=!0,s(this.Vu).EndPass(),s(this._owner).PassEnded(this))}};g(new URL("./AwAUI/Rhi/WebGL/WebGLCommandList.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandList",Pn.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLRenderPass",Er.prototype,null,[],!1]],[],[],["../../Render/Rhi/GpuCommandList.js","../../Render/Rhi/GpuResources.js","./WebGLResources.js"],null);var on=class n{constructor(e){A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandWriter","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLCommandWriter"),this._buffer=D(V(Uint8Array),16>=e?16:e,"System.Byte",null)}_buffer=null;$t=0;yN(){return this._buffer}ge(){return this.$t}Clear(){this.$t=0}Ensure(e){let t=this.$t+e|0;if(t<=s(this._buffer).length)return;let r=s(this._buffer).length;for(;r<t;)r=r<=1073741823?r*2|0:t;jo(Q(this,"_buffer",Js),r,"System.Byte[]",Zs)}WriteByte(e){this.Ensure(1);let t=this._buffer,r=this.$t;this.$t=r+1|0,ht(t,r,e|0,!1)}WriteInt32(e){this.Ensure(4),bo.WriteInt32LittleEndian(Ht(this._buffer,this.$t,4,null),e);let t=this.$t;this.$t=t+4|0}WriteFloat(e){this.WriteInt32(po.SingleToInt32Bits(e))}WriteBytes(e){if(!co(e)){this.Ensure(ye(e)),ur(e,Ht(this._buffer,this.$t,ye(e),null));let t=this.$t;this.$t=t+ye(e)|0}}Align(e){if((e|0)<=1)return this.$t;let t=Lo(this.$t,e);if(!t)return this.$t;let r=e-t|0;this.Ensure(r),lo(Ht(this._buffer,this.$t,r,null),0);let i=this.$t;return this.$t=i+r|0,this.$t}Append(e,t){let r=this.Align(t);return this.WriteBytes(e),r}};function Js(n,e){return J(n,e,()=>n[e],t=>{n[e]=t})}g(new URL("./AwAUI/Rhi/WebGL/WebGLCommandWriter.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandWriter",on.prototype,null,[],!1]],[],[],[],null);function Zs(n){return D(V(Uint8Array),n,"System.Byte",null)}var an=class{static FormatBgra=0;static FormatR8=0;static FormatRgba=0;static FormatRgba16F=0;static EncodeFormat(e){switch(e|0){case 0:return 0;case 1:return 1;case 2:return 2;case 3:return 3;default:throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"format")}}static PackRows(e,t,r,i,o,a){let l=Pt(i,ot.BytesPerPixel(e)),c=(e|0)===1?1:0;for(let f=0;f<(o|0);f++){let u=uo(t,Math.imul(f,r),l);if(!c){s(a).WriteBytes(u);continue}for(let m=0;m<(i|0);m++){let d=m*4|0,h=$(u,d+2|0).get();s(a).WriteByte(h);let y=$(u,d+1|0).get();a.WriteByte(y);let b=$(u,d).get();a.WriteByte(b);let I=$(u,d+3|0).get();a.WriteByte(I)}}return Math.imul(l,o)}};g(new URL("./AwAUI/Rhi/WebGL/WebGLPixelConverter.js",import.meta.url).href,[],[],[],["../../Render/Rhi/GpuResources.js"],null);var yt=class n{constructor(){A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLEncoder","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLEncoder"),this.gs=new on(1024),this._data=new on(4096)}gs=null;_data=null;mHt(){return s(this.gs).yN()}hHt(){return s(this.gs).ge()}bS0(){return s(this._data).yN()}TS0(){return s(this._data).ge()}Reset(){s(this.gs).Clear(),s(this._data).Clear()}AppendData(e,t){return s(this._data).Append(e,t)}Op(e){s(this.gs).WriteByte(e)}CreateTexture(e,t,r,i,o){this.Op(1),s(this.gs).WriteInt32(e),s(this.gs).WriteInt32(t),s(this.gs).WriteInt32(r);let a=this.gs,l=an.EncodeFormat(i);s(a).WriteByte(l),s(this.gs).WriteByte(o),s(this.gs).WriteByte((o&2)!==0&255)}DestroyTexture(e){this.Op(2),s(this.gs).WriteInt32(e)}UploadTexture(e,t,r,i,o){s(this._data).Align(4);let a=s(this._data).ge(),l=an.PackRows(o,r,i,t.rt(),t.ot(),this._data);this.Op(3),s(this.gs).WriteInt32(e);let c=this.gs,f=t.ut();s(c).WriteInt32(f);let u=this.gs,m=t.ht();s(u).WriteInt32(m);let d=this.gs,h=t.rt();s(d).WriteInt32(h);let y=this.gs,b=t.ot();s(y).WriteInt32(b),s(this.gs).WriteInt32(a),s(this.gs).WriteInt32(l)}CopyTexture(e,t,r,i,o){this.Op(4),s(this.gs).WriteInt32(e);let a=this.gs,l=t.ut();s(a).WriteInt32(l);let c=this.gs,f=t.ht();s(c).WriteInt32(f);let u=this.gs,m=t.rt();s(u).WriteInt32(m);let d=this.gs,h=t.ot();s(d).WriteInt32(h),s(this.gs).WriteInt32(r),s(this.gs).WriteInt32(i),s(this.gs).WriteInt32(o)}BeginPass(e,t,r,i,o){let a,l=n.Clamp01(o.o0());this.Op(5),s(this.gs).WriteInt32(e),s(this.gs).WriteInt32(t),s(this.gs).WriteInt32(r);let c=this.gs;switch(i|0){case 1:a=1;break;case 2:a=2;break;default:a=0}s(c).WriteByte(a);let f=this.gs,u=Math.fround(n.Clamp01(o.dl())*l);s(f).WriteFloat(u);let m=this.gs,d=Math.fround(n.Clamp01(o.Cu())*l);s(m).WriteFloat(d);let h=this.gs,y=Math.fround(n.Clamp01(o.rn())*l);s(h).WriteFloat(y),s(this.gs).WriteFloat(l)}static Clamp01(e){return e<0?0:e>1?1:e}EndPass(){this.Op(6)}SetPipeline(e,t){this.Op(7),s(this.gs).WriteByte(e),s(this.gs).WriteByte(t)}SetTexture(e,t,r){this.Op(9),s(this.gs).WriteByte(e&255),s(this.gs).WriteInt32(t),s(this.gs).WriteByte(r)}SetBuffer(e,t,r,i,o,a){this.Op(10),s(this.gs).WriteByte(e&255),s(this.gs).WriteInt32(t),s(this.gs).WriteInt32(r),s(this.gs).WriteInt32(i),s(this.gs).WriteInt32(o),s(this.gs).WriteInt32(a)}SetUniforms(e,t,r){this.Op(11),s(this.gs).WriteByte(e&255),s(this.gs).WriteInt32(t),s(this.gs).WriteInt32(r)}Draw(e,t,r){this.Op(12),s(this.gs).WriteInt32(e),s(this.gs).WriteInt32(t),s(this.gs).WriteInt32(r)}Present(){this.Op(14)}ImportExternalTexture(e,t,r,i,o,a,l){this.Op(15),s(this.gs).WriteInt32(e),s(this.gs).WriteInt32(t),s(this.gs).WriteInt32(r),s(this.gs).WriteInt32(i);let c=this.gs,f=an.EncodeFormat(o);s(c).WriteByte(f),s(this.gs).WriteByte(!!a&255),s(this.gs).WriteByte(!!l&255)}};g(new URL("./AwAUI/Rhi/WebGL/WebGLEncoder.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLEncoder",yt.prototype,null,[],!1]],[],[],["./WebGLCommandWriter.js","./WebGLPixelConverter.js"],null);var qe=class n{static $storage$backing$TriangleMeshFragmentSource=null;static get $backing$TriangleMeshFragmentSource(){return n.f(),n.$storage$backing$TriangleMeshFragmentSource}static set $backing$TriangleMeshFragmentSource(e){n.f(),n.$storage$backing$TriangleMeshFragmentSource=e}static l2e=null;static get FragmentSource(){return n.f(),n.l2e}static set FragmentSource(e){n.f(),n.l2e=e}static r2e=null;static get PerspectiveFragmentSource(){return n.f(),n.r2e}static set PerspectiveFragmentSource(e){n.f(),n.r2e=e}static u2e=null;static get PerspectiveVertexSource(){return n.f(),n.u2e}static set PerspectiveVertexSource(e){n.f(),n.u2e=e}static o2e=null;static get TriangleMeshVertexSource(){return n.f(),n.o2e}static set TriangleMeshVertexSource(e){n.f(),n.o2e=e}static a2e=null;static get VertexSource(){return n.f(),n.a2e}static set VertexSource(e){n.f(),n.a2e=e}static A2e(){return n.$backing$TriangleMeshFragmentSource}static BuildTriangleMeshFragmentSource(){return(Oo(Ee(`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`,0,Fo(`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`,"void main()",4)),`uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;`,`uniform highp sampler2D u_lut;       // 槽位 1
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec4 v_color;
in vec2 v_uv;`,4)??"")+`void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    uint flags = uint(v_params.z + 0.5);
    vec4 src = v_color;
    if ((flags & 1u) != 0u) {
        vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
        vec4 texel;
        if ((flags & 2u) == 0u) {
            texel = texelFetch(u_lut, ivec2(clamp(floor(v_uv), lo, hi)), 0);
        } else {
            vec2 f = v_uv - 0.5;
            vec2 i0 = floor(f);
            vec2 t = clamp(f - i0, 0.0, 1.0);
            ivec2 a = ivec2(clamp(i0, lo, hi));
            ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
            vec4 c00 = texelFetch(u_lut, ivec2(a.x, a.y), 0);
            vec4 c10 = texelFetch(u_lut, ivec2(b.x, a.y), 0);
            vec4 c01 = texelFetch(u_lut, ivec2(a.x, b.y), 0);
            vec4 c11 = texelFetch(u_lut, ivec2(b.x, b.y), 0);
            vec4 top = c00 + (c10 - c00) * t.x;
            vec4 bottom = c01 + (c11 - c01) * t.x;
            texel = top + (bottom - top) * t.y;
        }
        src *= texel;
    }
    src = clamp(src, vec4(0.0), vec4(1.0));

    float cov = v_params.x;
    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`}};g(new URL("./AwAUI/Rhi/WebGL/WebGLShaderSources.js",import.meta.url).href,[],[],[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLShaderSources",qe,[["$backing$TriangleMeshFragmentSource","$storage$backing$TriangleMeshFragmentSource",!1]]]],[],()=>{qe.f=()=>{qe.f=()=>{};try{ze(new URL("./AwAUI/Rhi/WebGL/WebGLShaderSources.js",import.meta.url).href,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLShaderSources",()=>{qe.$backing$TriangleMeshFragmentSource=qe.BuildTriangleMeshFragmentSource()})}catch(n){let e=Ye("[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLShaderSources",n);throw qe.f=()=>{throw e},e}}});var Bn=class n extends Tn{constructor(e,t){super(),A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSwapchain","[AwAUI.Render]AwAUI.Render.Rhi.GpuSwapchain","[AwAUI.Render]AwAUI.Render.Rhi.GpuResource","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLSwapchain",["_size"]),Tn.prototype.nt.call(this),this.Gn=e;let r=p(t);this._size=p(r,this._size)}Gn=null;_size=new Te;hI=null;Ye(){return p(this._size)}cn(){return 0}Resize(e){let t=p(e);this._size=p(t,this._size)}AcquireNextTexture(){if(this._size.Mt()||s(this.Gn).BS0())return null;if(!((this.hI??null)!==null&&(s(this.hI).rt()|0)===(this._size.rt()|0)&&(s(this.hI).ot()|0)===(this._size.ot()|0))){let e=this.hI;(e??null)===null||e.Dispose();let t=new Wt(this.Gn,0,this._size.rt(),this._size.ot(),0,3,0,0,0,0);this.hI=t}return this.hI}Release(){let e=this.hI;(e??null)===null||e.Dispose(),this.hI=null}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}};g(new URL("./AwAUI/Rhi/WebGL/WebGLSwapchain.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSwapchain",Bn.prototype,null,[],!1]],[],[],["../../Pixels.js","../../Render/Rhi/GpuResources.js","./WebGLResources.js"],null);var el={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiNtHandle","DxgiGlobalHandle","IOSurface","DmaBufFd","VulkanOpaqueFd","HardwareBuffer","WebCanvasHandle"],values:[0n,1n,2n,3n,4n,5n,6n,7n],format:de},tl={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiKeyedMutex","MetalSharedEvent","ExternalSemaphore","ImplicitSameQueue"],values:[0n,1n,2n,3n,4n],format:de},Mt=class n extends Sn{constructor(e,t){super(),A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice","[AwAUI.Render]AwAUI.Render.Rhi.GpuDevice","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLDevice"),this.yK=Ao("System.Collections.Generic.HashSet<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture>",null),this.ZQ=ae("System.Collections.Generic.List<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture>",null),this._Q=ae("System.Collections.Generic.List<System.Int32>","System.Int32"),this.Ext=new yt,this.Mxt=new yt,this.ont=new yt,this.ant=ie("System.Byte[]",ya),this.wHt=1,this.fHt=1,Sn.prototype.nt.call(this),this.pK=e|0;let r=new Nt((t|0)<=0?4096:t,0,0,0,0,1,0,0);r.AHt(1),this.Fxt=r,_e.Register(e,this)}DeviceRestored=null;pK=0;Fxt=null;ant=null;pn=!1;Mxt=null;Ant=0;xxt=!1;cnt=!1;YIt=!1;fHt=0;wHt=0;ZQ=null;_Q=null;Ext=null;ont=null;yK=null;static TryCreateAsync(e,t,r,i,o){return _t((function*(){if((e|0)<=0)return null;let a=new n(e,0);{let l=B(c=>{try{if((()=>{let f=v(c,"System.Exception");return f!==null&&v(f,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let c=De(Le(Ii(),1));if(!Ge(c)){let h=c;R(l);try{yield h}finally{Lt(l,l)}}if(Fe(c),a.xxt=!0,!Ci(e,`#version 300 es
precision highp float;
precision highp int;

// GpuQuadInstance（176 字节）的字段，按 16 字节步长作为实例属性（每实例 11 个四元组）
layout(location = 0) in vec4 a_bounds;
layout(location = 1) in vec4 a_shape;
layout(location = 2) in vec4 a_radiiX;
layout(location = 3) in vec4 a_radiiY;
layout(location = 4) in vec4 a_color;
layout(location = 5) in vec4 a_paint0;
layout(location = 6) in vec4 a_paint1;
layout(location = 7) in vec4 a_tex;
layout(location = 8) in vec4 a_clip;
layout(location = 9) in vec4 a_extra;
layout(location = 10) in uvec4 a_kinds;

uniform vec4 u_target; // xy = 附件左上角设备像素，zw = 2 / 宽、2 / 高
uniform float u_flipY; // 1 = 默认帧缓冲（canvas 显示需要 y 翻转），0 = 纹理（存储行号即左上原点行号）

flat out vec4 v_shape;
flat out vec4 v_radiiX;
flat out vec4 v_radiiY;
flat out vec4 v_color;
flat out vec4 v_paint0;
flat out vec4 v_paint1;
flat out vec4 v_tex;
flat out vec4 v_clip;
flat out vec4 v_extra;
flat out uvec4 v_kinds;

void main()
{
    float x = ((gl_VertexID & 1) != 0) ? a_bounds.z : a_bounds.x;
    float y = ((gl_VertexID & 2) != 0) ? a_bounds.w : a_bounds.y;
    float ndcY = (y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) ndcY = -ndcY;
    gl_Position = vec4((x - u_target.x) * u_target.z - 1.0, ndcY, 0.0, 1.0);
    v_shape = a_shape;
    v_radiiX = a_radiiX;
    v_radiiY = a_radiiY;
    v_color = a_color;
    v_paint0 = a_paint0;
    v_paint1 = a_paint1;
    v_tex = a_tex;
    v_clip = a_clip;
    v_extra = a_extra;
    v_kinds = a_kinds;
}`,`#version 300 es
// awaui-webgl.js 按批次选用 0（完整）、1（纯色）、2（含位图）、3（混合）、
// 4（滤镜）、5（Src 图层合成）或 6（渐变、无混合）。
#define AWAUI_SIMPLE 0
#define AWAUI_BLEND (AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 3)
#define AWAUI_PAINT (AWAUI_BLEND || AWAUI_SIMPLE == 6)
precision highp float;
precision highp int;

struct QuadInstance {
    vec4 bounds;
    vec4 shape;
    vec4 radiiX;
    vec4 radiiY;
    vec4 color;
    vec4 paint0;
    vec4 paint1;
    vec4 tex;
    vec4 clip;
    vec4 extra;
    uvec4 kinds;
};

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;      // 附件的设备像素尺寸（附件的存储行 0 在左下）
uniform float u_flipY;          // 1 = 默认帧缓冲（gl_FragCoord 是翻转的），0 = 纹理
uniform highp sampler2D u_coverage;  // 槽位 0
#if (AWAUI_SIMPLE >= 1 && AWAUI_SIMPLE <= 3) || AWAUI_SIMPLE == 6
// 蒙版与离屏图层都来自逻辑槽位 0；未读的采样器保留各自的纹理格式。
uniform highp sampler2D u_layer;
#else
#define u_layer u_coverage
#endif
uniform highp sampler2D u_lut;       // 槽位 1
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

flat in vec4 v_shape;
flat in vec4 v_radiiX;
flat in vec4 v_radiiY;
flat in vec4 v_color;
flat in vec4 v_paint0;
flat in vec4 v_paint1;
flat in vec4 v_tex;
flat in vec4 v_clip;
flat in vec4 v_extra;
flat in uvec4 v_kinds;

out vec4 fragColor;

// ---------------------------------------------------------------- 覆盖率

// 像素 [p-0.5, p+0.5]² 与矩形 r 的重叠面积（与软件后端 FillRect 相同）
float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

// 单位像素被半平面 { x : n·(x − c) ≤ s } 覆盖的精确面积；n 为单位向量，s 为像素中心到边界的有符号距离（内部为正）
float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);   // 指向角外为正
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    // 到椭圆的近似有符号距离（圆时精确）与法线
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float applyAliasing(float cov, uint paintBits)
{
    return (paintBits & 256u) != 0u ? (cov >= 0.5 ? 1.0 : 0.0) : cov;
}

// ---------------------------------------------------------------- 阴影（解析高斯模糊）

// Abramowitz–Stegun 7.1.26，最大误差 1.5e-7
float erfApprox(float x)
{
    float a = abs(x);
    float t = 1.0 / (1.0 + 0.3275911 * a);
    float y = 1.0 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t - 0.284496736) * t + 0.254829592) * t * exp(-a * a);
    return x < 0.0 ? -y : y;
}

// 标准差 sigma 的高斯分布在 (-inf, x] 上的积分
float gaussCdf(float x, float sigma)
{
    return 0.5 + 0.5 * erfApprox(x * (0.70710678 / sigma));
}

// 圆角矩形在高度 y 处的水平范围
vec2 roundRectSpan(vec4 r, vec4 rx, vec4 ry, float y)
{
    float l = r.x, rr = r.z;
    if (rx.x > 0.0 && ry.x > 0.0 && y < r.y + ry.x) {
        float d = (r.y + ry.x - y) / ry.x;
        l = r.x + rx.x * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.w > 0.0 && ry.w > 0.0 && y > r.w - ry.w) {
        float d = (y - (r.w - ry.w)) / ry.w;
        l = r.x + rx.w * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    if (rx.y > 0.0 && ry.y > 0.0 && y < r.y + ry.y) {
        float d = (r.y + ry.y - y) / ry.y;
        rr = r.z - rx.y * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.z > 0.0 && ry.z > 0.0 && y > r.w - ry.z) {
        float d = (y - (r.w - ry.z)) / ry.z;
        rr = r.z - rx.z * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    return vec2(l, rr);
}

// [y0, y1] 上按 n 段分段常数积分：∑ 横向覆盖(y_k) · 纵向高斯权重
float blurBand(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p, float y0, float y1, int n)
{
    if (y1 <= y0) return 0.0;
    float step = (y1 - y0) / float(n);
    float sum = 0.0;
    float prev = gaussCdf(p.y - y0, sigma);
    for (int i = 0; i < n; i++) {
        float ya = y0 + step * float(i);
        float yb = ya + step;
        float next = gaussCdf(p.y - yb, sigma);
        vec2 span = roundRectSpan(r, rx, ry, 0.5 * (ya + yb));
        float h = gaussCdf(p.x - span.x, sigma) - gaussCdf(p.x - span.y, sigma);
        sum += h * (prev - next);
        prev = next;
    }
    return sum;
}

// 圆角矩形覆盖率与各向同性高斯核的卷积：直边部分在 y 方向精确积分，圆角带按分段常数积分
float blurredRoundRect(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p)
{
    float reach = 4.0 * sigma;
    float y0 = max(r.y, p.y - reach), y1 = min(r.w, p.y + reach);
    if (y1 <= y0) return 0.0;
    // 离左右两侧的圆角列都超过 4σ：横向因子恒为 1，只剩纵向的闭式积分
    if (p.x - reach > r.x + max(rx.x, rx.w) && p.x + reach < r.z - max(rx.y, rx.z))
        return clamp(gaussCdf(p.y - r.y, sigma) - gaussCdf(p.y - r.w, sigma), 0.0, 1.0);
    float m0 = min(r.y + max(ry.x, ry.y), r.w);
    float m1 = max(r.w - max(ry.z, ry.w), m0);
    float sum = 0.0;
    sum += blurBand(r, rx, ry, sigma, p, y0, min(y1, m0), 12);
    float a = max(y0, m0), b = min(y1, m1);
    if (b > a) {
        float h = gaussCdf(p.x - r.x, sigma) - gaussCdf(p.x - r.z, sigma);
        sum += h * (gaussCdf(p.y - a, sigma) - gaussCdf(p.y - b, sigma));
    }
    sum += blurBand(r, rx, ry, sigma, p, max(y0, m1), y1, 12);
    return clamp(sum, 0.0, 1.0);
}

float shadowShape(QuadInstance q, vec2 p)
{
    float sigma = q.extra.x;
    return sigma < 0.3 ? roundRectCoverage(q.shape, q.radiiX, q.radiiY, p)
                       : blurredRoundRect(q.shape, q.radiiX, q.radiiY, sigma, p);
}

#if AWAUI_PAINT
// ---------------------------------------------------------------- 画刷

float applySpread(float t, uint spread)
{
    if (spread == 1u) return t - floor(t);
    if (spread == 2u) {
        // GLSL ES 3.00 没有 fmod（ANGLE 也拒绝它）；mod 正好是 d 上的 [0, d) 回绕，
        // 与 Metal 的 fmod 加负值补偿等价。
        float m = mod(t, 2.0);
        return m > 1.0 ? 2.0 - m : m;
    }
    return clamp(t, 0.0, 1.0);
}

// 双点锥形渐变（QuadPaint.TwoPointConical）：取 r0 + t·dr ≥ 0 的最大根；无解返回 false（像素透明）。
// 不用 NaN 表示无解：着色器按快速数学编译，NaN 的比较与 isnan 不可靠。
bool twoPointConical(vec2 q, vec4 e, float a, out float t)
{
    float b = dot(q, e.xy) + e.z * e.w;
    float c = dot(q, q) - e.z * e.z;
    if (abs(a) < 1e-5) {
        if (b == 0.0) return false;
        t = c / (2.0 * b);
        return e.z + t * e.w >= 0.0;
    }
    float disc = b * b - a * c;
    if (disc < 0.0) return false;
    float sq = sqrt(disc);
    float t1 = (b + sq) / a, t2 = (b - sq) / a;
    float hi = max(t1, t2), lo = min(t1, t2);
    if (e.z + hi * e.w >= 0.0) { t = hi; return true; }
    if (e.z + lo * e.w >= 0.0) { t = lo; return true; }
    return false;
}

vec4 gradientColor(QuadInstance q, vec2 p, uint kind, uint spread, sampler2D lut)
{
    vec3 hp = vec3(p, 1.0);
    float qx = dot(q.paint0.xyz, hp);
    float t;
    if (kind == 1u) {
        t = applySpread(qx, spread);
    } else if (kind == 2u) {
        float qy = dot(q.paint1.xyz, hp);
        t = applySpread(sqrt(qx * qx + qy * qy), spread);
    } else if (kind == 4u) {
        float qy = dot(q.paint1.xyz, hp);
        float tc = 0.0;
        if (!twoPointConical(vec2(qx, qy), q.extra, q.paint1.w, tc)) return vec4(0.0);
        t = applySpread(tc, spread);
    } else {
        float qy = dot(q.paint1.xyz, hp);
        const float twoPi = 6.28318530718;
        // 同上：mod 把任意角度回绕到 [0, 2π)，取代 GLSL ES 3.00 不提供的 fmod。
        float a = mod(atan(qy, qx) - q.paint1.w, twoPi);
        t = applySpread((a / twoPi - q.extra.x) * q.extra.y, spread);   // 转数 → t（Extra.xy，见 QuadPaint.Conic）
    }
    int row = int(q.paint0.w);
    float f = t * 255.0;
    int k = int(f);
    if (k >= 255) return texelFetch(lut, ivec2(255, row), 0);
    if (k < 0) return texelFetch(lut, ivec2(0, row), 0);
    vec4 c0 = texelFetch(lut, ivec2(k, row), 0);
    vec4 c1 = texelFetch(lut, ivec2(k + 1, row), 0);
    return c0 + (c1 - c0) * (f - float(k));
}

#endif

#if AWAUI_SIMPLE != 1
// 位图采样（QuadPaint.Image，与软件后端 ImageShader 相同）：(u, v) = (paint0·(p,1), paint1·(p,1)) 为纹素坐标；
// extra = 纹素下标的钳制范围 (x0, y0, x1, y1)（含两端）；mode 0 = 最近，1 = 双线性；paint1.w = 不透明度。
// 下标先在浮点域钳制再转整数（巨大或越界的坐标也只会读到钳制范围内的纹素）。
vec4 imageColor(QuadInstance q, vec2 p, uint mode, sampler2D img)
{
    vec3 hp = vec3(p, 1.0);
    vec2 uv = vec2(dot(q.paint0.xyz, hp), dot(q.paint1.xyz, hp));
    vec2 lo = q.extra.xy, hi = q.extra.zw;
    vec4 c;
    if (mode == 0u) {
        c = texelFetch(img, ivec2(clamp(floor(uv), lo, hi)), 0);
    } else {
        vec2 f = uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(img, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(img, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(img, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(img, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        c = top + (bottom - top) * t.y;
    }
    if ((q.kinds.y & 512u) != 0u) c.rgb *= c.a;
    return c * q.paint1.w;
}

#endif

#if AWAUI_BLEND
// ---------------------------------------------------------------- 混合（W3C Compositing 1）

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}


float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l)
{
    return clipColor(c + vec3(l - luminosity(c)));
}

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));   // Hue
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));   // Saturation
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));                                  // Color
    return setLuminosity(cb, luminosity(cs));                                                   // Luminosity
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;                                     // Multiply
        case 7u: b = Cs + Cb - Cs * Cb; break;                           // Screen
        case 8u: b = hardLight(Cb, Cs); break;                           // Overlay
        case 9u: b = min(Cs, Cb); break;                                 // Darken
        case 10u: b = max(Cs, Cb); break;                                // Lighten
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;          // ColorDodge
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;    // ColorBurn
        case 13u: b = hardLight(Cs, Cb); break;                          // HardLight
        case 14u: b = softLight(Cs, Cb); break;                          // SoftLight
        case 15u: b = abs(Cs - Cb); break;                               // Difference
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;                    // Exclusion
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);           // SrcOver
        case 1u: return s;                              // Src
        case 2u: return vec4(0.0);                      // Clear
        case 3u: return d * s.w;                        // DstIn
        case 4u: return d * (1.0 - s.w);                // DstOut
        case 5u: return min(vec4(1.0), s + d);          // Plus
        case 21u: return s * d.w;                       // SrcIn
        case 22u: return s * (1.0 - d.w);               // SrcOut
        case 23u: return s * d.w + d * (1.0 - s.w);     // SrcAtop
        case 24u: return d + s * (1.0 - d.w);           // DstOver
        case 25u: return d * s.w + s * (1.0 - d.w);     // DstAtop
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w); // Xor
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b,
                    sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

#endif

#if AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 4
// ---------------------------------------------------------------- 滤镜（QuadShape.Filter，与软件后端的 FilterExecutor 逐步相同）

vec4 filterRead(sampler2D t, ivec2 c, vec4 valid)
{
    if (c.x < int(valid.x) || c.y < int(valid.y) || c.x >= int(valid.z) || c.y >= int(valid.w)) return vec4(0.0);
    return texelFetch(t, c, 0);
}

// ---------------------------------------------------------------- 液态玻璃（QuadFilterOp.Glass = 8，与 GlassMath / FilterExecutor.Glass 逐句相同）

float glassPick(vec4 v, int i) {
    return i == 0 ? v.x : (i == 1 ? v.y : (i == 2 ? v.z : v.w));
}

void glassSdf(QuadInstance q, vec2 u, out float s, out vec2 n) {
    float cx = q.shape.x;
    float cy = q.shape.y;
    float hx = q.shape.z;
    float hy = q.shape.w;
    float wx = u.x - cx;
    float wy = u.y - cy;
    float ax = abs(wx);
    float ay = abs(wy);
    int corner = wy < 0.0 ? (wx < 0.0 ? 0 : 1) : (wx < 0.0 ? 3 : 2);
    float rx = glassPick(q.radiiX, corner);
    float ry = glassPick(q.color, corner);
    float ex = ax - (hx - rx);
    float ey = ay - (hy - ry);
    float d;
    float nax;
    float nay;
    if (ex > 0.0 && ey > 0.0 && rx > 0.0 && ry > 0.0) {
        float kx = ex / rx;
        float ky = ey / ry;
        float k = sqrt(kx * kx + ky * ky);
        float gx = ex / (rx * rx);
        float gy = ey / (ry * ry);
        float gl = sqrt(gx * gx + gy * gy);
        d = (k - 1.0) * k / gl;
        nax = gx / gl;
        nay = gy / gl;
    } else {
        float qx = ax - hx;
        float qy = ay - hy;
        if (qx > qy) { d = qx; nax = 1.0; nay = 0.0; }
        else { d = qy; nax = 0.0; nay = 1.0; }
    }
    n = vec2(wx < 0.0 ? -nax : nax, wy < 0.0 ? -nay : nay);
    s = -d;
}

float glassLens(float x) {
    float a = 1.0 - x;
    float a2 = a * a;
    float a4 = a2 * a2;
    float a6 = a4 * a2;
    float b = 1.0 - a4;
    float b15 = b * sqrt(b);
    float den = b15 + a6;
    if (!(den > 0.0)) return 0.0;
    float sinA = sqrt(a6 / den);
    float cosA = sqrt(b15 / den);
    float sinB = sinA * (1.0 / 1.5);
    float cosB = sqrt(1.0 - sinB * sinB);
    float sinD = sinA * cosB - cosA * sinB;
    float cosD = cosA * cosB + sinA * sinB;
    return sinD / cosD * 0.894427191;
}

vec4 glassFetch(sampler2D t, ivec2 c, ivec2 vmin, ivec2 vmax) {
    if (c.x < vmin.x || c.y < vmin.y || c.x >= vmax.x || c.y >= vmax.y) return vec4(0.0);
    return texelFetch(t, c, 0);
}

vec4 glassBilinear(sampler2D t, vec2 uv, ivec2 vmin, ivec2 vmax) {
    if (vmax.x <= vmin.x || vmax.y <= vmin.y) return vec4(0.0);
    uv = clamp(uv, vec2(vmin), vec2(vmax - ivec2(1)));
    vec2 f = floor(uv);
    ivec2 i0 = ivec2(f);
    vec2 tt = uv - f;
    ivec2 i1 = min(i0 + ivec2(1), vmax - ivec2(1));
    vec4 c00 = texelFetch(t, i0, 0);
    vec4 c10 = texelFetch(t, ivec2(i1.x, i0.y), 0);
    vec4 c01 = texelFetch(t, ivec2(i0.x, i1.y), 0);
    vec4 c11 = texelFetch(t, i1, 0);
    vec4 top = c00 + (c10 - c00) * tt.x;
    vec4 bottom = c01 + (c11 - c01) * tt.x;
    return top + (bottom - top) * tt.y;
}

vec4 glassPass(QuadInstance q, ivec2 ip, sampler2D src) {
    ivec2 off = ivec2(q.tex.xy);
    ivec2 vmin = max(ivec2(q.radiiY.xy), ivec2(0));
    ivec2 vmax = min(ivec2(q.radiiY.zw), textureSize(src, 0));
    float i11 = q.paint0.x;
    float i12 = q.paint0.y;
    float i21 = q.paint0.z;
    float i22 = q.paint0.w;
    vec2 pc = vec2(ip) + 0.5;
    float ux = pc.x * i11 + pc.y * i21 + q.paint1.x;
    float uy = pc.x * i12 + pc.y * i22 + q.paint1.y;
    float s;
    vec2 n;
    glassSdf(q, vec2(ux, uy), s, n);
    if (s < 0.0) return glassFetch(src, ip + off, vmin, vmax);
    vec4 c;
    float bezel = q.paint1.z;
    float disp = q.paint1.w;
    float k = q.extra.x;
    // 弧面带 / 高光带之外（平坦区）透镜剖面与高光衰减都为 0，结果恰为原纹素：跳过透镜与位移采样
    bool inBezel = bezel > 0.0 && disp != 0.0 && s < bezel;
    bool inBand = q.extra.y > 0.0 && q.extra.z > 0.0 && s < q.extra.z;
    if (!inBezel && !inBand) return glassFetch(src, ip + off, vmin, vmax);
    if (inBezel) {
        float m = disp * glassLens(min(s / bezel, 1.0));
        float dlx = n.x * m;
        float dly = n.y * m;
        vec2 dd = vec2(dlx * q.clip.x + dly * q.clip.z, dlx * q.clip.y + dly * q.clip.w);
        vec2 b = vec2(ip + off);
        vec4 cg = glassBilinear(src, b + dd, vmin, vmax);
        if (k > 0.0) {
            vec4 cr = glassBilinear(src, b + dd * (1.0 - k), vmin, vmax);
            vec4 cb = glassBilinear(src, b + dd * (1.0 + k), vmin, vmax);
            c = vec4(cr.x, cg.y, cb.z, max(max(cr.w, cg.w), cb.w));
        } else {
            c = cg;
        }
    } else {
        c = glassFetch(src, ip + off, vmin, vmax);
    }
    if (inBand) {
        float t = 1.0 - min(s / q.extra.z, 1.0);
        float band = t * t;
        float dt = n.x * q.tex.z + n.y * q.tex.w;
        float lit = dt > 0.0 ? 0.2 + 0.8 * dt * dt : 0.2 + 0.4 * dt * dt;
        float h = min(q.extra.y * band * lit, 1.0);
        c = vec4(c.xyz + (vec3(c.w) - c.xyz) * h, c.w);
    }
    return c;
}


vec4 filterPass(QuadInstance q, vec2 p, ivec2 ip, sampler2D src, sampler2D src2)
{
    uint op = q.kinds.z;
    ivec2 off = ivec2(q.tex.xy);
    if (op == 8u) return glassPass(q, ip, src);
    if (op == 0u) {
        vec4 c = filterRead(src, ip + off, q.radiiY);
        float a = c.w;
        vec4 u = a > 0.0 ? vec4(c.xyz / a, a) : vec4(0.0, 0.0, 0.0, a);
        float nr = clamp(dot(q.paint0, u) + q.extra.x, 0.0, 1.0);
        float ng = clamp(dot(q.paint1, u) + q.extra.y, 0.0, 1.0);
        float nb = clamp(dot(q.shape, u) + q.extra.z, 0.0, 1.0);
        float na = clamp(dot(q.radiiX, u) + q.extra.w, 0.0, 1.0);
        return vec4(nr * na, ng * na, nb * na, na);
    }
    if (op == 1u) {
        int k = int(q.extra.x);
        vec4 acc = vec4(0.0);
        for (int b = 0; b < k; b++)
            for (int a = 0; a < k; a++)
                acc += filterRead(src, ip * k + ivec2(a, b) + off, q.radiiY);
        return acc / float(k * k);
    }
    if (op == 2u || op == 3u) {
        float inv = q.extra.x;
        int r = int(q.extra.y);
        ivec2 axis = op == 2u ? ivec2(1, 0) : ivec2(0, 1);
        ivec2 c = ip + off;
        vec4 acc = vec4(0.0);
        for (int t = r; t >= 1; t--) {
            float w = exp(-float(t * t) * inv);
            acc += w * (filterRead(src, c - axis * t, q.radiiY) + filterRead(src, c + axis * t, q.radiiY));
        }
        acc += filterRead(src, c, q.radiiY);
        return acc * q.extra.z;
    }
    if (op == 4u) {
        float k = q.extra.x;
        vec2 uv = p / k - 0.5;
        vec2 f = floor(uv);
        vec2 t = uv - f;
        ivec2 i0 = ivec2(f) + off;
        vec4 c00 = filterRead(src, i0, q.radiiY);
        vec4 c10 = filterRead(src, i0 + ivec2(1, 0), q.radiiY);
        vec4 c01 = filterRead(src, i0 + ivec2(0, 1), q.radiiY);
        vec4 c11 = filterRead(src, i0 + ivec2(1, 1), q.radiiY);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        return top + (bottom - top) * t.y;
    }
    vec4 c = filterRead(src, ip + off, q.radiiY);
    float s = filterRead(src2, ip + ivec2(q.paint0.xy), q.radiiX).w;
    return c + q.color * (s * (1.0 - c.w));
}

#endif
// ---------------------------------------------------------------- 片元

void main()
{
    QuadInstance q;
    q.bounds = vec4(0.0);
    q.shape = v_shape;
    q.radiiX = v_radiiX;
    q.radiiY = v_radiiY;
    q.color = v_color;
    q.paint0 = v_paint0;
    q.paint1 = v_paint1;
    q.tex = v_tex;
    q.clip = v_clip;
    q.extra = v_extra;
    q.kinds = v_kinds;

    // 纹理附件：gl_FragCoord 的行号就是左上原点行号；默认帧缓冲需要翻转（canvas 自下而上合成）。
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));
#if AWAUI_SIMPLE == 4
    fragColor = filterPass(q, p, ip, u_coverage, u_lut);
#else
    uint shape = q.kinds.x;
    uint paintBits = q.kinds.y;
    float cov = 1.0;
    vec4 src;

#if !AWAUI_SIMPLE
    if (shape == 7u) {
        fragColor = filterPass(q, p, ip, u_coverage, u_lut);
        return;
    }
#endif
#if AWAUI_SIMPLE == 5
    src = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0);
    cov = q.color.x;
#else
    if (shape == 4u) {
        src = texelFetch(u_layer, ip + ivec2(q.tex.xy), 0);
        cov = q.color.x;
    } else {
        switch (shape) {
            case 0u: cov = rectCoverage(q.shape, p); break;
            case 1u:
            case 2u: {
                float outer = roundRectCoverage(q.shape, q.radiiX, q.radiiY, p);
                if (shape == 2u) {
                    float lw = q.tex.x - q.shape.x, lh = q.tex.y - q.shape.y;
                    vec4 irx = max(q.radiiX - lw, 0.0), iry = max(q.radiiY - lh, 0.0);
                    float inner = (q.tex.z > q.tex.x && q.tex.w > q.tex.y) ? roundRectCoverage(q.tex, irx, iry, p) : 0.0;
                    outer = clamp(outer - inner, 0.0, 1.0);
                }
                cov = applyAliasing(outer, paintBits);
                break;
            }
            case 3u: cov = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0).r; break;
            default: {
                // 内、外阴影共用一次模糊调用，减少驱动展开的代码。完全遮挡时跳过。
                bool outside = shape == 5u;
                float box = roundRectCoverage(q.paint0, q.paint1, q.tex, p);
                if (outside ? box >= 1.0 : box <= 0.0) cov = 0.0;
                else {
                    float shadow = shadowShape(q, p);
                    cov = outside ? shadow * (1.0 - box) : (1.0 - shadow) * box;
                }
                break;
            }
        }
        src = q.color;
#if AWAUI_SIMPLE != 1
        uint paint = paintBits & 15u;
        if (paint == 5u) src = imageColor(q, p, (paintBits >> 4) & 15u, u_lut);
#if AWAUI_PAINT
        else if (paint != 0u) src = gradientColor(q, p, paint, (paintBits >> 4) & 15u, u_lut);
#endif
#endif
    }
#endif
    if (q.clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(q.clip.xy), 0).r;
    if (q.clip.w != 0.0) {
        int idx = int(q.clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

#if AWAUI_SIMPLE == 5
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    fragColor = d + (src - d) * cov;
#elif !AWAUI_BLEND
    fragColor = src * cov;
#else
    uint blend = q.kinds.w;
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
#endif
#endif
}`,!!r,!!i,!!o,`#version 300 es
precision highp float;
precision highp int;

// GpuPerspectiveQuadInstance（128 字节）的字段，按 16 字节步长作为实例属性（每实例 8 个 vec4）
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_v3;
layout(location = 4) in vec4 a_vCoord;
layout(location = 5) in vec4 a_texClamp;
layout(location = 6) in vec4 a_clip;
layout(location = 7) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec2 v_uv;
out vec2 v_edge;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID & 3;
    vec4 v;
    float vv;
    vec2 edge;
    if (vid == 0) {
        v = a_v0;
        vv = a_vCoord.x;
        edge = vec2(0.0, 0.0);
    } else if (vid == 1) {
        v = a_v1;
        vv = a_vCoord.y;
        edge = vec2(1.0, 0.0);
    } else if (vid == 2) {
        v = a_v2;
        vv = a_vCoord.z;
        edge = vec2(0.0, 1.0);
    } else {
        v = a_v3;
        vv = a_vCoord.w;
        edge = vec2(1.0, 1.0);
    }
    float w = max(v.w, 1e-6);
    float clipX = (v.x - u_target.x * w) * u_target.z - w;
    float clipY = (v.y - u_target.y * w) * u_target.w - w;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, w);
    v_uv = vec2(v.z, vv);
    v_edge = edge;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`))return a.ReleaseWithoutContext(),null;let f=qe.A2e(),u=(Ui(e,`#version 300 es
precision highp float;
precision highp int;

// GpuTriangleInstance（144 字节）的字段，按 16 字节步长作为实例属性（每实例 9 个 vec4，#324）
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_c0;
layout(location = 4) in vec4 a_c1;
layout(location = 5) in vec4 a_c2;
layout(location = 6) in vec4 a_texClamp;
layout(location = 7) in vec4 a_clip;
layout(location = 8) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec4 v_color;
out vec2 v_uv;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID;
    vec4 v;
    vec4 c;
    if (vid == 0) { v = a_v0; c = a_c0; }
    else if (vid == 1) { v = a_v1; c = a_c1; }
    else { v = a_v2; c = a_c2; }
    float clipX = (v.x - u_target.x) * u_target.z - 1.0;
    float clipY = (v.y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, 1.0);
    v_color = c;
    v_uv = v.zw;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,f)|0)!==0?1:0,m=Ei(e),d=new Nt((m|0)<=0?4096:m,0,0,0,0,1,0,0);return d.AHt(u),a.Fxt=d,a}finally{R(l)}}catch(c){if(L(l,c)===0)return a.ReleaseWithoutContext(),null;throw c}}})(),"System.Threading.Tasks.Task<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>")}yHt(){return"WebGL2"}PS(){return this.Fxt}BS0(){return this.cnt}GetInteropInfo(){this.ThrowIfDisposed();let e=xe(D(V(Uint8Array),1,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",[7]),null,el),t=xe(D(V(Uint8Array),1,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",[4]),null,tl),r=this.pK,i=new $t,o=p(i);return i=new $t,new In(e,t,o,p(i),r)}CreateTexture(e){this.ThrowIfDisposed();let t=s(this.PS()).fN();if((e.get().rt()|0)>(t|0)||(e.get().ot()|0)>(t|0)){let o=`Texture size ${e.get().rt()|0}x${e.get().ot()|0} exceeds the device limit ${t|0}.`;throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],o??"Specified argument was out of the range of valid values.",null,"desc")}let r=this.wHt;this.wHt=r+1|0;let i=new Wt(this,r,e.get().rt(),e.get().ot(),e.get().cn(),e.get().HIt(),1,0,0,0);return k(this.yK,i,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture"),re(this.ZQ,i),i}CreateSwapchain(e){if((e??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"surface");if(this.ThrowIfDisposed(),(s(s(e).Pd0()??(()=>{throw E(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],"The WebGL device requires a surface that provides IWebCanvasSurface.",null,null)})()).Gd0()|0)!==(this.pK|0))throw E(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],"The surface belongs to a different WebGL canvas.",null,null);return new Bn(this,p(s(e).Ye()))}BeginCommands(){this.ThrowIfDisposed();let e=this.ont;return(e??null)!==null?(this.ont=null,s(e).Reset()):e=new yt,new Pn(this,e)}ReturnEncoder(e){this.pn||(s(e).Reset(),(this.ont??null)===null&&(this.ont=e))}WaitIdle(){}AllocateBufferId(){let e=this.fHt;return this.fHt=e+1|0,e}ReleaseTexture(e){if(wo(this.yK,e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture")&&s(e).s2e()&&(this.Ant|0)>0){let t=this.Ant;this.Ant=t-1|0}re(this._Q,s(e).qt())}Submit(e,t,r,i){let o,a;if(this.pn)return new $e("The WebGL device has been disposed.");if(!this.xxt)return new $e("The WebGL module is not loaded.");if(this.cnt)return new $e(null);if(!ge(this.ZQ)&&!ge(this._Q)&&!this.Ant&&!this.YIt)o=e,a=t;else{this.BuildPrologue(),this.BuildEpilogue();let l=s(this.Ext).hHt(),c=s(this.Mxt).hHt();if(!l&&!c)o=e,a=t;else{if(a=l+t+c|0,s(this.ant).length<(a|0)){let f=W.Gt(1024,s(this.ant).length);for(;(f|0)<(a|0);)f=f*2|0;let u=D(V(Uint8Array),f,"System.Byte",null);this.ant=u}o=this.ant,(l|0)>0&&wr(s(this.Ext).mHt(),0,o,0,l),(t|0)>0&&wr(e,0,o,l,t),(c|0)>0&&wr(s(this.Mxt).mHt(),0,o,l+t|0,c)}}switch(ha(this.pK,o,a,r,i)|0){case 0:return new $e(null);case 1:return this.MarkLost(),new $e("The WebGL context was lost.");default:return new $e("The WebGL command interpreter failed.")}}BuildPrologue(){let e=this.Ext;s(e).Reset();for(let r=0;r<(ge(this.ZQ)|0);r++){let i=ut(this.ZQ,r);if(!s(i).t2e()){let o=s(i).qt(),a=i.rt(),l=i.ot(),c=i.cn(),f=i.HIt();s(e).CreateTexture(o,a,l,c,f),i.QIt(1)}}if(He(this.ZQ),(this.Ant|0)<=0&&!this.YIt)return;this.YIt=!1;let t=me(this.yK);{let r=null;try{for(;he(t);){let i=pe(t);if(!s(i).UA()){if(s(i).s2e()){let o=s(i).qt(),a=i.e2e(),l=i.rt(),c=i.ot(),f=i.cn(),u=i.gS0(),m=i.US0();s(e).ImportExternalTexture(o,a,l,c,f,u,m),i.QIt(1)}else if(!s(i).t2e()){let o=s(i).qt(),a=i.rt(),l=i.ot(),c=i.cn(),f=i.HIt();s(e).CreateTexture(o,a,l,c,f),i.QIt(1)}}}}catch(i){throw r=j(i),i}finally{fe(t),r!==null&&H(r)}}}BuildEpilogue(){let e=this.Mxt;s(e).Reset();for(let t=0;t<(ge(this._Q)|0);t++){let r=ut(this._Q,t);s(e).DestroyTexture(r)}He(this._Q)}HandleContextLost(){!s(this).pn&&!this.cnt&&n.prototype.MarkLost.call(this)}HandleContextRestored(){if(s(this).pn)return;s(this).cnt=!1;let e=me(s(this).yK);{let t=null;try{for(;he(e);)s(pe(e)).QIt(0)}catch(r){throw t=j(r),r}finally{fe(e),t!==null&&H(t)}}s(this).YIt=!0,(0,this.DeviceRestored)?.()}MarkLost(){if(s(this).cnt)return;s(this).cnt=!0,He(this.ZQ),He(this._Q);let e=me(s(this).yK);{let t=null;try{for(;he(e);)s(pe(e)).QIt(0)}catch(r){throw t=j(r),r}finally{fe(e),t!==null&&H(t)}}s(this).YIt=!0,this.OnDeviceLost()}ReleaseWithoutContext(){this.pn=!0,_e.Unregister(this.pK,this)}ThrowIfDisposed(){if(this.pn)throw s(Ar("WebGLDevice"))}Dispose(){if(this.pn)return;this.pn=!0,vo(this.yK),He(this.ZQ),He(this._Q),this.Ant=0,this.ont=null;let e=ie("System.Byte[]",ya);if(this.ant=e,_e.Unregister(this.pK,this),!!this.xxt){let t=B(r=>{try{if((()=>{let i=v(r,"System.Exception");return i!==null&&v(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{aa(this.pK)}finally{R(t)}}catch(r){if(L(t,r)!==0)throw r}}}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Ur=class n{constructor(){A(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice/<TryCreateAsync>d__17","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Rhi.WebGL.WebGLDevice/<TryCreateAsync>d__17")}ln=null;$builder=null;SR=null;ze=0;alpha=!1;antialias=!1;canvasHandle=0;preserveDrawingBuffer=!1;static j(e,t){return t??=new n,t.ln=e.ln,t.$builder=e.$builder,t.SR=e.SR,t.ze=e.ze,t.alpha=e.alpha,t.antialias=e.antialias,t.canvasHandle=e.canvasHandle,t.preserveDrawingBuffer=e.preserveDrawingBuffer,t}$fieldsEqual(e){return!(!w(this.ze,e.ze,"System.Int32")||!w(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>")||!w(this.canvasHandle,e.canvasHandle,"System.Int32")||!w(this.alpha,e.alpha,"System.Boolean")||!w(this.antialias,e.antialias,"System.Boolean")||!w(this.preserveDrawingBuffer,e.preserveDrawingBuffer,"System.Boolean")||!w(this.SR,e.SR,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice")||!w(this.ln,e.ln,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter"))}$hashCode(){return K(this.ze,"System.Int32")}MoveNext(){let e,t,r=this.ze;{let i=B(o=>1);try{try{e:{t:{if(!r)break t;if((this.canvasHandle|0)>0){this.SR=new Mt(this.canvasHandle,0);break t}e=null;break e}{let o=B(a=>{try{if((()=>{let l=v(a,"System.Exception");return l!==null&&v(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){if(t=De(Le(Ii(),1)),!Ge(t)){this.ze=0,this.ln=t,Ut(Q(J(this,null,()=>this,u=>{p(u,this)}),"$builder",u=>J(u,"$builder",()=>u.get().$builder,m=>{u.get().$builder=m}),!0),x(()=>t,u=>{t=u}),this,u=>u.MoveNext());return}}else t=this.ln,this.ln=null,this.ze=-1;Fe(t),s(this.SR).xxt=!0;let a=this.canvasHandle,l=this.alpha,c=this.antialias,f=this.preserveDrawingBuffer;if(Ci(a,`#version 300 es
precision highp float;
precision highp int;

// GpuQuadInstance（176 字节）的字段，按 16 字节步长作为实例属性（每实例 11 个四元组）
layout(location = 0) in vec4 a_bounds;
layout(location = 1) in vec4 a_shape;
layout(location = 2) in vec4 a_radiiX;
layout(location = 3) in vec4 a_radiiY;
layout(location = 4) in vec4 a_color;
layout(location = 5) in vec4 a_paint0;
layout(location = 6) in vec4 a_paint1;
layout(location = 7) in vec4 a_tex;
layout(location = 8) in vec4 a_clip;
layout(location = 9) in vec4 a_extra;
layout(location = 10) in uvec4 a_kinds;

uniform vec4 u_target; // xy = 附件左上角设备像素，zw = 2 / 宽、2 / 高
uniform float u_flipY; // 1 = 默认帧缓冲（canvas 显示需要 y 翻转），0 = 纹理（存储行号即左上原点行号）

flat out vec4 v_shape;
flat out vec4 v_radiiX;
flat out vec4 v_radiiY;
flat out vec4 v_color;
flat out vec4 v_paint0;
flat out vec4 v_paint1;
flat out vec4 v_tex;
flat out vec4 v_clip;
flat out vec4 v_extra;
flat out uvec4 v_kinds;

void main()
{
    float x = ((gl_VertexID & 1) != 0) ? a_bounds.z : a_bounds.x;
    float y = ((gl_VertexID & 2) != 0) ? a_bounds.w : a_bounds.y;
    float ndcY = (y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) ndcY = -ndcY;
    gl_Position = vec4((x - u_target.x) * u_target.z - 1.0, ndcY, 0.0, 1.0);
    v_shape = a_shape;
    v_radiiX = a_radiiX;
    v_radiiY = a_radiiY;
    v_color = a_color;
    v_paint0 = a_paint0;
    v_paint1 = a_paint1;
    v_tex = a_tex;
    v_clip = a_clip;
    v_extra = a_extra;
    v_kinds = a_kinds;
}`,`#version 300 es
// awaui-webgl.js 按批次选用 0（完整）、1（纯色）、2（含位图）、3（混合）、
// 4（滤镜）、5（Src 图层合成）或 6（渐变、无混合）。
#define AWAUI_SIMPLE 0
#define AWAUI_BLEND (AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 3)
#define AWAUI_PAINT (AWAUI_BLEND || AWAUI_SIMPLE == 6)
precision highp float;
precision highp int;

struct QuadInstance {
    vec4 bounds;
    vec4 shape;
    vec4 radiiX;
    vec4 radiiY;
    vec4 color;
    vec4 paint0;
    vec4 paint1;
    vec4 tex;
    vec4 clip;
    vec4 extra;
    uvec4 kinds;
};

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;      // 附件的设备像素尺寸（附件的存储行 0 在左下）
uniform float u_flipY;          // 1 = 默认帧缓冲（gl_FragCoord 是翻转的），0 = 纹理
uniform highp sampler2D u_coverage;  // 槽位 0
#if (AWAUI_SIMPLE >= 1 && AWAUI_SIMPLE <= 3) || AWAUI_SIMPLE == 6
// 蒙版与离屏图层都来自逻辑槽位 0；未读的采样器保留各自的纹理格式。
uniform highp sampler2D u_layer;
#else
#define u_layer u_coverage
#endif
uniform highp sampler2D u_lut;       // 槽位 1
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

flat in vec4 v_shape;
flat in vec4 v_radiiX;
flat in vec4 v_radiiY;
flat in vec4 v_color;
flat in vec4 v_paint0;
flat in vec4 v_paint1;
flat in vec4 v_tex;
flat in vec4 v_clip;
flat in vec4 v_extra;
flat in uvec4 v_kinds;

out vec4 fragColor;

// ---------------------------------------------------------------- 覆盖率

// 像素 [p-0.5, p+0.5]² 与矩形 r 的重叠面积（与软件后端 FillRect 相同）
float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

// 单位像素被半平面 { x : n·(x − c) ≤ s } 覆盖的精确面积；n 为单位向量，s 为像素中心到边界的有符号距离（内部为正）
float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);   // 指向角外为正
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    // 到椭圆的近似有符号距离（圆时精确）与法线
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float applyAliasing(float cov, uint paintBits)
{
    return (paintBits & 256u) != 0u ? (cov >= 0.5 ? 1.0 : 0.0) : cov;
}

// ---------------------------------------------------------------- 阴影（解析高斯模糊）

// Abramowitz–Stegun 7.1.26，最大误差 1.5e-7
float erfApprox(float x)
{
    float a = abs(x);
    float t = 1.0 / (1.0 + 0.3275911 * a);
    float y = 1.0 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t - 0.284496736) * t + 0.254829592) * t * exp(-a * a);
    return x < 0.0 ? -y : y;
}

// 标准差 sigma 的高斯分布在 (-inf, x] 上的积分
float gaussCdf(float x, float sigma)
{
    return 0.5 + 0.5 * erfApprox(x * (0.70710678 / sigma));
}

// 圆角矩形在高度 y 处的水平范围
vec2 roundRectSpan(vec4 r, vec4 rx, vec4 ry, float y)
{
    float l = r.x, rr = r.z;
    if (rx.x > 0.0 && ry.x > 0.0 && y < r.y + ry.x) {
        float d = (r.y + ry.x - y) / ry.x;
        l = r.x + rx.x * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.w > 0.0 && ry.w > 0.0 && y > r.w - ry.w) {
        float d = (y - (r.w - ry.w)) / ry.w;
        l = r.x + rx.w * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    if (rx.y > 0.0 && ry.y > 0.0 && y < r.y + ry.y) {
        float d = (r.y + ry.y - y) / ry.y;
        rr = r.z - rx.y * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.z > 0.0 && ry.z > 0.0 && y > r.w - ry.z) {
        float d = (y - (r.w - ry.z)) / ry.z;
        rr = r.z - rx.z * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    return vec2(l, rr);
}

// [y0, y1] 上按 n 段分段常数积分：∑ 横向覆盖(y_k) · 纵向高斯权重
float blurBand(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p, float y0, float y1, int n)
{
    if (y1 <= y0) return 0.0;
    float step = (y1 - y0) / float(n);
    float sum = 0.0;
    float prev = gaussCdf(p.y - y0, sigma);
    for (int i = 0; i < n; i++) {
        float ya = y0 + step * float(i);
        float yb = ya + step;
        float next = gaussCdf(p.y - yb, sigma);
        vec2 span = roundRectSpan(r, rx, ry, 0.5 * (ya + yb));
        float h = gaussCdf(p.x - span.x, sigma) - gaussCdf(p.x - span.y, sigma);
        sum += h * (prev - next);
        prev = next;
    }
    return sum;
}

// 圆角矩形覆盖率与各向同性高斯核的卷积：直边部分在 y 方向精确积分，圆角带按分段常数积分
float blurredRoundRect(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p)
{
    float reach = 4.0 * sigma;
    float y0 = max(r.y, p.y - reach), y1 = min(r.w, p.y + reach);
    if (y1 <= y0) return 0.0;
    // 离左右两侧的圆角列都超过 4σ：横向因子恒为 1，只剩纵向的闭式积分
    if (p.x - reach > r.x + max(rx.x, rx.w) && p.x + reach < r.z - max(rx.y, rx.z))
        return clamp(gaussCdf(p.y - r.y, sigma) - gaussCdf(p.y - r.w, sigma), 0.0, 1.0);
    float m0 = min(r.y + max(ry.x, ry.y), r.w);
    float m1 = max(r.w - max(ry.z, ry.w), m0);
    float sum = 0.0;
    sum += blurBand(r, rx, ry, sigma, p, y0, min(y1, m0), 12);
    float a = max(y0, m0), b = min(y1, m1);
    if (b > a) {
        float h = gaussCdf(p.x - r.x, sigma) - gaussCdf(p.x - r.z, sigma);
        sum += h * (gaussCdf(p.y - a, sigma) - gaussCdf(p.y - b, sigma));
    }
    sum += blurBand(r, rx, ry, sigma, p, max(y0, m1), y1, 12);
    return clamp(sum, 0.0, 1.0);
}

float shadowShape(QuadInstance q, vec2 p)
{
    float sigma = q.extra.x;
    return sigma < 0.3 ? roundRectCoverage(q.shape, q.radiiX, q.radiiY, p)
                       : blurredRoundRect(q.shape, q.radiiX, q.radiiY, sigma, p);
}

#if AWAUI_PAINT
// ---------------------------------------------------------------- 画刷

float applySpread(float t, uint spread)
{
    if (spread == 1u) return t - floor(t);
    if (spread == 2u) {
        // GLSL ES 3.00 没有 fmod（ANGLE 也拒绝它）；mod 正好是 d 上的 [0, d) 回绕，
        // 与 Metal 的 fmod 加负值补偿等价。
        float m = mod(t, 2.0);
        return m > 1.0 ? 2.0 - m : m;
    }
    return clamp(t, 0.0, 1.0);
}

// 双点锥形渐变（QuadPaint.TwoPointConical）：取 r0 + t·dr ≥ 0 的最大根；无解返回 false（像素透明）。
// 不用 NaN 表示无解：着色器按快速数学编译，NaN 的比较与 isnan 不可靠。
bool twoPointConical(vec2 q, vec4 e, float a, out float t)
{
    float b = dot(q, e.xy) + e.z * e.w;
    float c = dot(q, q) - e.z * e.z;
    if (abs(a) < 1e-5) {
        if (b == 0.0) return false;
        t = c / (2.0 * b);
        return e.z + t * e.w >= 0.0;
    }
    float disc = b * b - a * c;
    if (disc < 0.0) return false;
    float sq = sqrt(disc);
    float t1 = (b + sq) / a, t2 = (b - sq) / a;
    float hi = max(t1, t2), lo = min(t1, t2);
    if (e.z + hi * e.w >= 0.0) { t = hi; return true; }
    if (e.z + lo * e.w >= 0.0) { t = lo; return true; }
    return false;
}

vec4 gradientColor(QuadInstance q, vec2 p, uint kind, uint spread, sampler2D lut)
{
    vec3 hp = vec3(p, 1.0);
    float qx = dot(q.paint0.xyz, hp);
    float t;
    if (kind == 1u) {
        t = applySpread(qx, spread);
    } else if (kind == 2u) {
        float qy = dot(q.paint1.xyz, hp);
        t = applySpread(sqrt(qx * qx + qy * qy), spread);
    } else if (kind == 4u) {
        float qy = dot(q.paint1.xyz, hp);
        float tc = 0.0;
        if (!twoPointConical(vec2(qx, qy), q.extra, q.paint1.w, tc)) return vec4(0.0);
        t = applySpread(tc, spread);
    } else {
        float qy = dot(q.paint1.xyz, hp);
        const float twoPi = 6.28318530718;
        // 同上：mod 把任意角度回绕到 [0, 2π)，取代 GLSL ES 3.00 不提供的 fmod。
        float a = mod(atan(qy, qx) - q.paint1.w, twoPi);
        t = applySpread((a / twoPi - q.extra.x) * q.extra.y, spread);   // 转数 → t（Extra.xy，见 QuadPaint.Conic）
    }
    int row = int(q.paint0.w);
    float f = t * 255.0;
    int k = int(f);
    if (k >= 255) return texelFetch(lut, ivec2(255, row), 0);
    if (k < 0) return texelFetch(lut, ivec2(0, row), 0);
    vec4 c0 = texelFetch(lut, ivec2(k, row), 0);
    vec4 c1 = texelFetch(lut, ivec2(k + 1, row), 0);
    return c0 + (c1 - c0) * (f - float(k));
}

#endif

#if AWAUI_SIMPLE != 1
// 位图采样（QuadPaint.Image，与软件后端 ImageShader 相同）：(u, v) = (paint0·(p,1), paint1·(p,1)) 为纹素坐标；
// extra = 纹素下标的钳制范围 (x0, y0, x1, y1)（含两端）；mode 0 = 最近，1 = 双线性；paint1.w = 不透明度。
// 下标先在浮点域钳制再转整数（巨大或越界的坐标也只会读到钳制范围内的纹素）。
vec4 imageColor(QuadInstance q, vec2 p, uint mode, sampler2D img)
{
    vec3 hp = vec3(p, 1.0);
    vec2 uv = vec2(dot(q.paint0.xyz, hp), dot(q.paint1.xyz, hp));
    vec2 lo = q.extra.xy, hi = q.extra.zw;
    vec4 c;
    if (mode == 0u) {
        c = texelFetch(img, ivec2(clamp(floor(uv), lo, hi)), 0);
    } else {
        vec2 f = uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(img, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(img, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(img, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(img, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        c = top + (bottom - top) * t.y;
    }
    if ((q.kinds.y & 512u) != 0u) c.rgb *= c.a;
    return c * q.paint1.w;
}

#endif

#if AWAUI_BLEND
// ---------------------------------------------------------------- 混合（W3C Compositing 1）

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}


float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l)
{
    return clipColor(c + vec3(l - luminosity(c)));
}

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));   // Hue
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));   // Saturation
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));                                  // Color
    return setLuminosity(cb, luminosity(cs));                                                   // Luminosity
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;                                     // Multiply
        case 7u: b = Cs + Cb - Cs * Cb; break;                           // Screen
        case 8u: b = hardLight(Cb, Cs); break;                           // Overlay
        case 9u: b = min(Cs, Cb); break;                                 // Darken
        case 10u: b = max(Cs, Cb); break;                                // Lighten
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;          // ColorDodge
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;    // ColorBurn
        case 13u: b = hardLight(Cs, Cb); break;                          // HardLight
        case 14u: b = softLight(Cs, Cb); break;                          // SoftLight
        case 15u: b = abs(Cs - Cb); break;                               // Difference
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;                    // Exclusion
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);           // SrcOver
        case 1u: return s;                              // Src
        case 2u: return vec4(0.0);                      // Clear
        case 3u: return d * s.w;                        // DstIn
        case 4u: return d * (1.0 - s.w);                // DstOut
        case 5u: return min(vec4(1.0), s + d);          // Plus
        case 21u: return s * d.w;                       // SrcIn
        case 22u: return s * (1.0 - d.w);               // SrcOut
        case 23u: return s * d.w + d * (1.0 - s.w);     // SrcAtop
        case 24u: return d + s * (1.0 - d.w);           // DstOver
        case 25u: return d * s.w + s * (1.0 - d.w);     // DstAtop
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w); // Xor
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b,
                    sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

#endif

#if AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 4
// ---------------------------------------------------------------- 滤镜（QuadShape.Filter，与软件后端的 FilterExecutor 逐步相同）

vec4 filterRead(sampler2D t, ivec2 c, vec4 valid)
{
    if (c.x < int(valid.x) || c.y < int(valid.y) || c.x >= int(valid.z) || c.y >= int(valid.w)) return vec4(0.0);
    return texelFetch(t, c, 0);
}

// ---------------------------------------------------------------- 液态玻璃（QuadFilterOp.Glass = 8，与 GlassMath / FilterExecutor.Glass 逐句相同）

float glassPick(vec4 v, int i) {
    return i == 0 ? v.x : (i == 1 ? v.y : (i == 2 ? v.z : v.w));
}

void glassSdf(QuadInstance q, vec2 u, out float s, out vec2 n) {
    float cx = q.shape.x;
    float cy = q.shape.y;
    float hx = q.shape.z;
    float hy = q.shape.w;
    float wx = u.x - cx;
    float wy = u.y - cy;
    float ax = abs(wx);
    float ay = abs(wy);
    int corner = wy < 0.0 ? (wx < 0.0 ? 0 : 1) : (wx < 0.0 ? 3 : 2);
    float rx = glassPick(q.radiiX, corner);
    float ry = glassPick(q.color, corner);
    float ex = ax - (hx - rx);
    float ey = ay - (hy - ry);
    float d;
    float nax;
    float nay;
    if (ex > 0.0 && ey > 0.0 && rx > 0.0 && ry > 0.0) {
        float kx = ex / rx;
        float ky = ey / ry;
        float k = sqrt(kx * kx + ky * ky);
        float gx = ex / (rx * rx);
        float gy = ey / (ry * ry);
        float gl = sqrt(gx * gx + gy * gy);
        d = (k - 1.0) * k / gl;
        nax = gx / gl;
        nay = gy / gl;
    } else {
        float qx = ax - hx;
        float qy = ay - hy;
        if (qx > qy) { d = qx; nax = 1.0; nay = 0.0; }
        else { d = qy; nax = 0.0; nay = 1.0; }
    }
    n = vec2(wx < 0.0 ? -nax : nax, wy < 0.0 ? -nay : nay);
    s = -d;
}

float glassLens(float x) {
    float a = 1.0 - x;
    float a2 = a * a;
    float a4 = a2 * a2;
    float a6 = a4 * a2;
    float b = 1.0 - a4;
    float b15 = b * sqrt(b);
    float den = b15 + a6;
    if (!(den > 0.0)) return 0.0;
    float sinA = sqrt(a6 / den);
    float cosA = sqrt(b15 / den);
    float sinB = sinA * (1.0 / 1.5);
    float cosB = sqrt(1.0 - sinB * sinB);
    float sinD = sinA * cosB - cosA * sinB;
    float cosD = cosA * cosB + sinA * sinB;
    return sinD / cosD * 0.894427191;
}

vec4 glassFetch(sampler2D t, ivec2 c, ivec2 vmin, ivec2 vmax) {
    if (c.x < vmin.x || c.y < vmin.y || c.x >= vmax.x || c.y >= vmax.y) return vec4(0.0);
    return texelFetch(t, c, 0);
}

vec4 glassBilinear(sampler2D t, vec2 uv, ivec2 vmin, ivec2 vmax) {
    if (vmax.x <= vmin.x || vmax.y <= vmin.y) return vec4(0.0);
    uv = clamp(uv, vec2(vmin), vec2(vmax - ivec2(1)));
    vec2 f = floor(uv);
    ivec2 i0 = ivec2(f);
    vec2 tt = uv - f;
    ivec2 i1 = min(i0 + ivec2(1), vmax - ivec2(1));
    vec4 c00 = texelFetch(t, i0, 0);
    vec4 c10 = texelFetch(t, ivec2(i1.x, i0.y), 0);
    vec4 c01 = texelFetch(t, ivec2(i0.x, i1.y), 0);
    vec4 c11 = texelFetch(t, i1, 0);
    vec4 top = c00 + (c10 - c00) * tt.x;
    vec4 bottom = c01 + (c11 - c01) * tt.x;
    return top + (bottom - top) * tt.y;
}

vec4 glassPass(QuadInstance q, ivec2 ip, sampler2D src) {
    ivec2 off = ivec2(q.tex.xy);
    ivec2 vmin = max(ivec2(q.radiiY.xy), ivec2(0));
    ivec2 vmax = min(ivec2(q.radiiY.zw), textureSize(src, 0));
    float i11 = q.paint0.x;
    float i12 = q.paint0.y;
    float i21 = q.paint0.z;
    float i22 = q.paint0.w;
    vec2 pc = vec2(ip) + 0.5;
    float ux = pc.x * i11 + pc.y * i21 + q.paint1.x;
    float uy = pc.x * i12 + pc.y * i22 + q.paint1.y;
    float s;
    vec2 n;
    glassSdf(q, vec2(ux, uy), s, n);
    if (s < 0.0) return glassFetch(src, ip + off, vmin, vmax);
    vec4 c;
    float bezel = q.paint1.z;
    float disp = q.paint1.w;
    float k = q.extra.x;
    // 弧面带 / 高光带之外（平坦区）透镜剖面与高光衰减都为 0，结果恰为原纹素：跳过透镜与位移采样
    bool inBezel = bezel > 0.0 && disp != 0.0 && s < bezel;
    bool inBand = q.extra.y > 0.0 && q.extra.z > 0.0 && s < q.extra.z;
    if (!inBezel && !inBand) return glassFetch(src, ip + off, vmin, vmax);
    if (inBezel) {
        float m = disp * glassLens(min(s / bezel, 1.0));
        float dlx = n.x * m;
        float dly = n.y * m;
        vec2 dd = vec2(dlx * q.clip.x + dly * q.clip.z, dlx * q.clip.y + dly * q.clip.w);
        vec2 b = vec2(ip + off);
        vec4 cg = glassBilinear(src, b + dd, vmin, vmax);
        if (k > 0.0) {
            vec4 cr = glassBilinear(src, b + dd * (1.0 - k), vmin, vmax);
            vec4 cb = glassBilinear(src, b + dd * (1.0 + k), vmin, vmax);
            c = vec4(cr.x, cg.y, cb.z, max(max(cr.w, cg.w), cb.w));
        } else {
            c = cg;
        }
    } else {
        c = glassFetch(src, ip + off, vmin, vmax);
    }
    if (inBand) {
        float t = 1.0 - min(s / q.extra.z, 1.0);
        float band = t * t;
        float dt = n.x * q.tex.z + n.y * q.tex.w;
        float lit = dt > 0.0 ? 0.2 + 0.8 * dt * dt : 0.2 + 0.4 * dt * dt;
        float h = min(q.extra.y * band * lit, 1.0);
        c = vec4(c.xyz + (vec3(c.w) - c.xyz) * h, c.w);
    }
    return c;
}


vec4 filterPass(QuadInstance q, vec2 p, ivec2 ip, sampler2D src, sampler2D src2)
{
    uint op = q.kinds.z;
    ivec2 off = ivec2(q.tex.xy);
    if (op == 8u) return glassPass(q, ip, src);
    if (op == 0u) {
        vec4 c = filterRead(src, ip + off, q.radiiY);
        float a = c.w;
        vec4 u = a > 0.0 ? vec4(c.xyz / a, a) : vec4(0.0, 0.0, 0.0, a);
        float nr = clamp(dot(q.paint0, u) + q.extra.x, 0.0, 1.0);
        float ng = clamp(dot(q.paint1, u) + q.extra.y, 0.0, 1.0);
        float nb = clamp(dot(q.shape, u) + q.extra.z, 0.0, 1.0);
        float na = clamp(dot(q.radiiX, u) + q.extra.w, 0.0, 1.0);
        return vec4(nr * na, ng * na, nb * na, na);
    }
    if (op == 1u) {
        int k = int(q.extra.x);
        vec4 acc = vec4(0.0);
        for (int b = 0; b < k; b++)
            for (int a = 0; a < k; a++)
                acc += filterRead(src, ip * k + ivec2(a, b) + off, q.radiiY);
        return acc / float(k * k);
    }
    if (op == 2u || op == 3u) {
        float inv = q.extra.x;
        int r = int(q.extra.y);
        ivec2 axis = op == 2u ? ivec2(1, 0) : ivec2(0, 1);
        ivec2 c = ip + off;
        vec4 acc = vec4(0.0);
        for (int t = r; t >= 1; t--) {
            float w = exp(-float(t * t) * inv);
            acc += w * (filterRead(src, c - axis * t, q.radiiY) + filterRead(src, c + axis * t, q.radiiY));
        }
        acc += filterRead(src, c, q.radiiY);
        return acc * q.extra.z;
    }
    if (op == 4u) {
        float k = q.extra.x;
        vec2 uv = p / k - 0.5;
        vec2 f = floor(uv);
        vec2 t = uv - f;
        ivec2 i0 = ivec2(f) + off;
        vec4 c00 = filterRead(src, i0, q.radiiY);
        vec4 c10 = filterRead(src, i0 + ivec2(1, 0), q.radiiY);
        vec4 c01 = filterRead(src, i0 + ivec2(0, 1), q.radiiY);
        vec4 c11 = filterRead(src, i0 + ivec2(1, 1), q.radiiY);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        return top + (bottom - top) * t.y;
    }
    vec4 c = filterRead(src, ip + off, q.radiiY);
    float s = filterRead(src2, ip + ivec2(q.paint0.xy), q.radiiX).w;
    return c + q.color * (s * (1.0 - c.w));
}

#endif
// ---------------------------------------------------------------- 片元

void main()
{
    QuadInstance q;
    q.bounds = vec4(0.0);
    q.shape = v_shape;
    q.radiiX = v_radiiX;
    q.radiiY = v_radiiY;
    q.color = v_color;
    q.paint0 = v_paint0;
    q.paint1 = v_paint1;
    q.tex = v_tex;
    q.clip = v_clip;
    q.extra = v_extra;
    q.kinds = v_kinds;

    // 纹理附件：gl_FragCoord 的行号就是左上原点行号；默认帧缓冲需要翻转（canvas 自下而上合成）。
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));
#if AWAUI_SIMPLE == 4
    fragColor = filterPass(q, p, ip, u_coverage, u_lut);
#else
    uint shape = q.kinds.x;
    uint paintBits = q.kinds.y;
    float cov = 1.0;
    vec4 src;

#if !AWAUI_SIMPLE
    if (shape == 7u) {
        fragColor = filterPass(q, p, ip, u_coverage, u_lut);
        return;
    }
#endif
#if AWAUI_SIMPLE == 5
    src = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0);
    cov = q.color.x;
#else
    if (shape == 4u) {
        src = texelFetch(u_layer, ip + ivec2(q.tex.xy), 0);
        cov = q.color.x;
    } else {
        switch (shape) {
            case 0u: cov = rectCoverage(q.shape, p); break;
            case 1u:
            case 2u: {
                float outer = roundRectCoverage(q.shape, q.radiiX, q.radiiY, p);
                if (shape == 2u) {
                    float lw = q.tex.x - q.shape.x, lh = q.tex.y - q.shape.y;
                    vec4 irx = max(q.radiiX - lw, 0.0), iry = max(q.radiiY - lh, 0.0);
                    float inner = (q.tex.z > q.tex.x && q.tex.w > q.tex.y) ? roundRectCoverage(q.tex, irx, iry, p) : 0.0;
                    outer = clamp(outer - inner, 0.0, 1.0);
                }
                cov = applyAliasing(outer, paintBits);
                break;
            }
            case 3u: cov = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0).r; break;
            default: {
                // 内、外阴影共用一次模糊调用，减少驱动展开的代码。完全遮挡时跳过。
                bool outside = shape == 5u;
                float box = roundRectCoverage(q.paint0, q.paint1, q.tex, p);
                if (outside ? box >= 1.0 : box <= 0.0) cov = 0.0;
                else {
                    float shadow = shadowShape(q, p);
                    cov = outside ? shadow * (1.0 - box) : (1.0 - shadow) * box;
                }
                break;
            }
        }
        src = q.color;
#if AWAUI_SIMPLE != 1
        uint paint = paintBits & 15u;
        if (paint == 5u) src = imageColor(q, p, (paintBits >> 4) & 15u, u_lut);
#if AWAUI_PAINT
        else if (paint != 0u) src = gradientColor(q, p, paint, (paintBits >> 4) & 15u, u_lut);
#endif
#endif
    }
#endif
    if (q.clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(q.clip.xy), 0).r;
    if (q.clip.w != 0.0) {
        int idx = int(q.clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

#if AWAUI_SIMPLE == 5
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    fragColor = d + (src - d) * cov;
#elif !AWAUI_BLEND
    fragColor = src * cov;
#else
    uint blend = q.kinds.w;
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
#endif
#endif
}`,!!l,!!c,!!f,`#version 300 es
precision highp float;
precision highp int;

// GpuPerspectiveQuadInstance（128 字节）的字段，按 16 字节步长作为实例属性（每实例 8 个 vec4）
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_v3;
layout(location = 4) in vec4 a_vCoord;
layout(location = 5) in vec4 a_texClamp;
layout(location = 6) in vec4 a_clip;
layout(location = 7) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec2 v_uv;
out vec2 v_edge;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID & 3;
    vec4 v;
    float vv;
    vec2 edge;
    if (vid == 0) {
        v = a_v0;
        vv = a_vCoord.x;
        edge = vec2(0.0, 0.0);
    } else if (vid == 1) {
        v = a_v1;
        vv = a_vCoord.y;
        edge = vec2(1.0, 0.0);
    } else if (vid == 2) {
        v = a_v2;
        vv = a_vCoord.z;
        edge = vec2(0.0, 1.0);
    } else {
        v = a_v3;
        vv = a_vCoord.w;
        edge = vec2(1.0, 1.0);
    }
    float w = max(v.w, 1e-6);
    float clipX = (v.x - u_target.x * w) * u_target.z - w;
    float clipY = (v.y - u_target.y * w) * u_target.w - w;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, w);
    v_uv = vec2(v.z, vv);
    v_edge = edge;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`)){let u=this.canvasHandle,m=qe.A2e(),d=(Ui(u,`#version 300 es
precision highp float;
precision highp int;

// GpuTriangleInstance（144 字节）的字段，按 16 字节步长作为实例属性（每实例 9 个 vec4，#324）
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_c0;
layout(location = 4) in vec4 a_c1;
layout(location = 5) in vec4 a_c2;
layout(location = 6) in vec4 a_texClamp;
layout(location = 7) in vec4 a_clip;
layout(location = 8) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec4 v_color;
out vec2 v_uv;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID;
    vec4 v;
    vec4 c;
    if (vid == 0) { v = a_v0; c = a_c0; }
    else if (vid == 1) { v = a_v1; c = a_c1; }
    else { v = a_v2; c = a_c2; }
    float clipX = (v.x - u_target.x) * u_target.z - 1.0;
    float clipY = (v.y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, 1.0);
    v_color = c;
    v_uv = v.zw;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,m)|0)!==0?1:0,h=Ei(this.canvasHandle),y=this.SR,b=new Nt((h|0)<=0?4096:h,0,0,0,0,1,0,0);b.AHt(d),s(y).Fxt=b,e=this.SR}else s(this.SR).ReleaseWithoutContext(),e=null}finally{R(o)}}catch(a){if(L(o,a)===0)s(this.SR).ReleaseWithoutContext(),e=null;else throw a}}}}finally{R(i)}}catch(o){if(L(i,o)===1){let l=o;this.ze=-2,this.SR=null,Rt(this.$builder,l);return}else throw o}}this.ze=-2,this.SR=null,Tt(this.$builder,e)}};g(new URL("./AwAUI/Rhi/WebGL/WebGLDevice.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice",Mt.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice/<TryCreateAsync>d__17",Ur.prototype,Ur.j,[],!1]],[],[],["../../Render/Rhi/GpuDevice.js","./Interop/WebGLCallbacks.js","./WebGLCommandList.js","./WebGLEncoder.js","./WebGLResources.js","./WebGLShaderSources.js","./WebGLSwapchain.js"],null);function ya(n){return D(V(Uint8Array),n,"System.Byte",null)}var _e=class n{static $storages_devices=null;static get s_devices(){return n.f(),n.$storages_devices}static set s_devices(e){n.f(),n.$storages_devices=e}static $storages_gate=null;static get s_gate(){return n.f(),n.$storages_gate}static set s_gate(e){n.f(),n.$storages_gate=e}static Register(e,t){let r=n.s_gate;We(r);{let i=null;try{tn(n.s_devices,e,t,"System.Int32")}catch(o){throw i=j(o),o}finally{Me(r),i!==null&&H(i)}}}static Unregister(e,t){let r,i=n.s_gate;We(i);{let o=null;try{se(n.s_devices,e,x(()=>r,a=>{r=a}),null,"System.Int32")&&r===t&&en(n.s_devices,e,"System.Int32")}catch(a){throw o=j(a),a}finally{Me(i),o!==null&&H(o)}}}static OnContextLost(e){let t,r=n.s_gate;We(r);{let i=null;try{se(n.s_devices,e,x(()=>t,o=>{t=o}),null,"System.Int32")}catch(o){throw i=j(o),o}finally{Me(r),i!==null&&H(i)}}(t??null)!==null&&Mt.prototype.HandleContextLost.call(t)}static OnContextRestored(e){let t,r=n.s_gate;We(r);{let i=null;try{se(n.s_devices,e,x(()=>t,o=>{t=o}),null,"System.Int32")}catch(o){throw i=j(o),o}finally{Me(r),i!==null&&H(i)}}(t??null)!==null&&Mt.prototype.HandleContextRestored.call(t)}};g(new URL("./AwAUI/Rhi/WebGL/Interop/WebGLCallbacks.js",import.meta.url).href,[],[],[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.Interop.WebGLCallbacks",_e,[["s_devices","$storages_devices",!1],["s_gate","$storages_gate",!1]]]],["../WebGLDevice.js"],()=>{_e.f=()=>{_e.f=()=>{};try{ze(new URL("./AwAUI/Rhi/WebGL/Interop/WebGLCallbacks.js",import.meta.url).href,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.Interop.WebGLCallbacks",()=>{_e.s_gate=Vo(),_e.s_devices=Zt("System.Collections.Generic.Dictionary<System.Int32, [AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>","System.Collections.Generic.KeyValuePair<System.Int32, [AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>")})}catch(n){let e=Ye("[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.Interop.WebGLCallbacks",n);throw _e.f=()=>{throw e},e}}});var nl,rl,il,Rr=new Map([["projects",()=>import("./page-projects-FESOZKYB.js").then(n=>{({ProjectsPage:nl}=n)})],["schedule",()=>import("./page-schedule-4L2IPFX6.js").then(n=>{({SchedulePage:rl}=n)})],["settings",()=>import("./page-settings-XZXKJHGR.js").then(n=>{({SettingsPage:il}=n)})]]);var Tr,va=new Set;function ol(n){if(Tr??=JSON.parse(document.getElementById("page-dependencies").textContent),!!Object.hasOwn(Tr.pages,n))for(let e of Tr.pages[n]){if(va.has(e))continue;va.add(e);let t=document.createElement("link");t.rel="modulepreload",t.href=new URL(Tr.files[e],import.meta.url),document.head.append(t)}}var Ti=new Map;function Aa(){if(Rr.size===0)return"ready";let n=na.get_Current()?.get_Lifetime()?.get_MainView()?.get_ActivePageId(),e=Rr.get(n);if(!e)return"ready";let t=Ti.get(n);if(t){if(Object.hasOwn(t,"error"))return al(n,t.error),"failed"}else{let r={};Ti.set(n,r),e().then(()=>{Rr.delete(n),Ti.delete(n)},i=>{r.error=i}),ol(n)}return"loading"}function al(n,e){if(!document.getElementById("page-load-error")){console.error("Failed to load "+n,e);let t=document.createElement("dialog");t.id="page-load-error",t.setAttribute("role","alertdialog"),t.setAttribute("aria-label","Page unavailable");let r=document.createElement("button");r.textContent="Reload",r.addEventListener("click",()=>location.reload()),t.append("Could not load this page. Check your connection and try again. ",r),t.addEventListener("cancel",i=>i.preventDefault()),document.body.append(t),t.showModal()}}var _i=0,sl=1,wa=2,ga=3,ll=4,cl=5,ul=0,xa=1,fl=2,ml=0,pl=1,Pi=2,hl=3,dl=1,yl=2,vl=4,Al=8,wl=-1,gl=-2,xl=1,bl=2,ba=3,Sa=4,Dr="",ki=`
`,cf=16*1024*1024,Ia=1,Br=0,Sl=1,Lr=2,La=3,Il=4,Cl=5;var Li=7,Di=8;var El=1,Ca=2,G=null,X=new Map,Da=globalThis.__awauiCanvases??(globalThis.__awauiCanvases=new Map);var Ea=!1,_r=null,Bi=null,Fi=new Map,Fa=0;var Gi=!1,sn=null,vt=null;async function Ni(){G=await import("./callbacks-C4LEQYRV.js"),vt=new AbortController,sn=new MessageChannel,sn.port1.onmessage=()=>{Gi=!1,G.Drain()},sn.port1.unref?.(),sn.port2.unref?.(),Ul()}function Oi(){try{return typeof document.hasFocus=="function"?!!document.hasFocus():!0}catch{return!0}}function Ul(){if(typeof document>"u")return;let n={signal:vt.signal},e=r=>{for(let i of X.values())G.OnActivation(i.handle,r)},t=r=>{for(let i of X.values())G.OnLifecycle(i.handle,r)};typeof globalThis.addEventListener=="function"&&(globalThis.addEventListener("focus",()=>{e(!0),t(xl)},n),globalThis.addEventListener("blur",()=>{e(!1),t(bl)},n),globalThis.addEventListener("pagehide",()=>{e(!1),t(ba)},n),globalThis.addEventListener("pageshow",()=>{e(Oi()),t(Sa)},n)),document.addEventListener("visibilitychange",()=>{let r=document.visibilityState!=="hidden";for(let i of X.values())Ja(i);e(r&&Oi()),t(r?Sa:ba)},n),document.addEventListener("fullscreenchange",()=>{let r=!!document.fullscreenElement;for(let i of X.values())G.OnFullscreen(i.handle,r)},n)}function Wi(){Gi||!sn||(Gi=!0,sn.port2.postMessage(0))}function Ga(){return performance.now()}var zt=n=>(n.shiftKey?1:0)|(n.ctrlKey?2:0)|(n.altKey?4:0)|(n.metaKey?8:0)|(typeof n.getModifierState=="function"&&n.getModifierState("AltGraph")?16:0),Rl=n=>n==="touch"?1:n==="pen"?2:0;function Oa(n,e,t,r){let i=document.getElementById(e);if(!i||String(i.tagName).toUpperCase()!=="CANVAS")return null;for(let d of X.values())if(d.canvas===i)return Float64Array.of(wl);let o=null;if(!((r&Al)!==0)){try{o=i.getContext("2d",{alpha:!!t})}catch{}if(!o)return Float64Array.of(gl)}let l=o&&typeof o.getContextAttributes=="function"?o.getContextAttributes().alpha!==!1:!!t,c=new AbortController,f=c.signal,u={handle:n,canvas:i,ctx:o,abort:c,input:null,raf:0,image:null,imageBuffer:null,imagePtr:0,cssWidth:0,cssHeight:0,dpr:globalThis.devicePixelRatio||1,deviceWidth:NaN,deviceHeight:NaN,pageVisible:document.visibilityState!=="hidden",intersecting:!0,visible:!0,composing:!1,resetting:!1,afterReset:!1,caret:{x:0,y:0,w:1,h:16},textInput:{enabled:!1,mode:"text",lang:null,enterKeyHint:null},resizeObserver:null,intersectionObserver:null,dprQuery:null,a11y:null,nativeOverlay:null};X.set(n,u),Da.set(n,i),i.style.touchAction="none",i.style.userSelect="none",i.style.webkitUserSelect="none",i.style.webkitTapHighlightColor="transparent",i.style.outline="none",u.input=Fl(u,f),Vi(u),_l(u,r,f),Dl(u,f),Tl(u),r&vl&&typeof IntersectionObserver=="function"&&(u.intersectionObserver=new IntersectionObserver(d=>{let h=d[d.length-1];u.intersecting=!!h.isIntersecting,Ja(u)}),u.intersectionObserver.observe(i)),r&dl&&i.addEventListener("contextmenu",d=>d.preventDefault(),{signal:f});let m=i.getBoundingClientRect();return u.rect={left:m.left,top:m.top,width:m.width,height:m.height},u.cssWidth=m.width,u.cssHeight=m.height,u.visible=u.pageVisible,Float64Array.of(u.cssWidth,u.cssHeight,u.dpr,NaN,NaN,l?1:0,u.visible?1:0)}function qa(n,e){let t=X.get(n);t&&(X.delete(n),Da.delete(n),ss(t),Ml(t),t.raf&&cancelAnimationFrame(t.raf),t.abort.abort(),t.resizeObserver?.disconnect(),t.intersectionObserver?.disconnect(),t.dprQuery?.removeEventListener("change",t.dprListener),t.input.remove(),t.image=null,e&&t.canvas.remove())}function Fr(n){let e=X.get(n);!e||e.raf||(e.raf=requestAnimationFrame(t=>{e.raf=0;let r=Aa();if(r==="loading")return Fr(n);if(r!=="failed"){e.inFrame=!0;try{G.OnFrame(n,t)}finally{e.inFrame=!1,e.inputRect=null}}}))}function Mi(n){let e=X.get(n);!e||!e.raf||(cancelAnimationFrame(e.raf),e.raf=0)}function ka(n,e,t,r){let i=X.get(n);if(!i||!i.ctx)return 0;let o=performance.now();if(!(e instanceof Uint8Array)||e.length<t*r*4)throw new RangeError("Invalid RGBA frame");let{buffer:a,byteOffset:l}=e;(i.image===null||i.imageBuffer!==a||i.imagePtr!==l||i.image.width!==t||i.image.height!==r)&&(i.image=new ImageData(new Uint8ClampedArray(a,l,t*r*4),t,r),i.imageBuffer=a,i.imagePtr=l);let c=i.canvas;return c.width!==t&&(c.width=t),c.height!==r&&(c.height=r),i.ctx.putImageData(i.image,0,0),performance.now()-o}function Na(n,e){let t=X.get(n);t&&(t.canvas.style.cursor=e)}function Wa(n,e){let t=X.get(n);if(!t)return!1;if(t.ctx)return!0;try{t.ctx=t.canvas.getContext("2d",{alpha:!!e})}catch{t.ctx=null}return!!t.ctx}function Ma(){return Oi()}function za(){try{return!!document.fullscreenElement}catch{return!1}}function ja(n){let e=X.get(n);if(e){zi(e);try{typeof globalThis.focus=="function"&&globalThis.focus()}catch{}}}function Ha(n){if(!X.has(n)||typeof document.createElement!="function")return new Float64Array(4);let e=null;try{e=document.createElement("div");let t=e.style;t.position="fixed",t.left="0",t.top="0",t.width="0",t.height="0",t.visibility="hidden",t.pointerEvents="none",t.paddingTop="env(safe-area-inset-top)",t.paddingRight="env(safe-area-inset-right)",t.paddingBottom="env(safe-area-inset-bottom)",t.paddingLeft="env(safe-area-inset-left)",document.body.appendChild(e);let r=getComputedStyle(e),i=o=>{let a=parseFloat(r[o]);return Number.isFinite(a)?Math.max(0,a):0};return Float64Array.of(i("paddingLeft"),i("paddingTop"),i("paddingRight"),i("paddingBottom"))}catch{return new Float64Array(4)}finally{e&&e.remove()}}function Va(){try{let n=globalThis.screen;if(!n)return"";let e=Number(n.width)||0,t=Number(n.height)||0,r=Number(n.availWidth)||e,i=Number(n.availHeight)||t,o=Number.isFinite(n.availLeft)?n.availLeft:0,a=Number.isFinite(n.availTop)?n.availTop:0,l=Number(globalThis.devicePixelRatio)||1;return[n.orientation&&n.orientation.type?String(n.orientation.type):"",e,t,r,i,o,a,l].join("|")}catch{return""}}function Ya(){if(Ea||typeof document>"u")return;Ea=!0;let n=()=>{G.OnScreensChanged()};if(typeof globalThis.addEventListener=="function"&&(globalThis.addEventListener("resize",n,{signal:vt?.signal}),globalThis.addEventListener("orientationchange",n,{signal:vt?.signal})),typeof globalThis.matchMedia=="function"){let e=()=>{_r&&_r.removeEventListener("change",Bi);let t=Number(globalThis.devicePixelRatio)||1;_r=globalThis.matchMedia(`(resolution: ${t}dppx)`),Bi=()=>{n(),e()},_r.addEventListener("change",Bi,{signal:vt?.signal})};e()}}var Ua=null,Ke=null;function Qe(n){try{return typeof globalThis.matchMedia=="function"?globalThis.matchMedia(n):null}catch{return null}}function ln(n,e){n&&typeof n.addEventListener=="function"&&n.addEventListener("change",e,{signal:vt?.signal})}function Xa(){let n=Qe("(prefers-color-scheme: dark)"),e=Qe("(prefers-reduced-motion: reduce)");return Ua||(Ua={dark:n,reduced:e},ln(n,()=>{try{G.OnPreference(0,!!n.matches)}catch{}}),ln(e,()=>{try{G.OnPreference(1,!!e.matches)}catch{}})),Float64Array.of(n&&n.matches?1:0,e&&e.matches?1:0)}function $a(){let n=Ke?Ke.forced:Qe("(forced-colors: active)"),e=Ke?Ke.contrast:Qe("(prefers-contrast: more)"),t=Ke?Ke.pointer:Qe("(pointer: coarse)"),r=Ke?Ke.anyPointer:Qe("(any-pointer: coarse)"),i=!!(n&&n.matches||e&&e.matches),o=!!(t&&t.matches),a=!!(r&&r.matches),l=!1,c="";try{let f=globalThis.CSS;if(f&&typeof f.supports=="function"&&f.supports("color","AccentColor")&&typeof globalThis.getComputedStyle=="function"&&typeof document.createElement=="function"){let u=document.createElement("div");u.style.color="AccentColor",u.style.display="none",document.body.appendChild(u);try{c=globalThis.getComputedStyle(u).color||""}finally{u.remove()}l=c.length>0}}catch{l=!1,c=""}return`${i?1:0}|${l?1:0}|${c}|${o?1:0}|${a?1:0}`}function Ka(){return $a()}function Qa(){if(!Ke){let n=Qe("(forced-colors: active)"),e=Qe("(prefers-contrast: more)"),t=Qe("(pointer: coarse)"),r=Qe("(any-pointer: coarse)");Ke={forced:n,contrast:e,pointer:t,anyPointer:r};let i=()=>{try{G.OnPlatformSettingsChanged()}catch{}};ln(n,i),ln(e,i),ln(t,i),ln(r,i)}return $a()}function Ln(n){let e=n.canvas.getBoundingClientRect();return n.rect={left:e.left,top:e.top,width:e.width,height:e.height},n.rect}function Tl(n){let e=()=>G.OnResize(n.handle,n.cssWidth,n.cssHeight,n.dpr,n.deviceWidth,n.deviceHeight);if(typeof ResizeObserver=="function"){n.resizeObserver=new ResizeObserver(r=>{let i=r[r.length-1],o=i.contentBoxSize&&i.contentBoxSize[0];n.cssWidth=o?o.inlineSize:i.contentRect.width,n.cssHeight=o?o.blockSize:i.contentRect.height;let a=i.devicePixelContentBoxSize&&i.devicePixelContentBoxSize[0];n.deviceWidth=a?a.inlineSize:NaN,n.deviceHeight=a?a.blockSize:NaN,n.dpr=globalThis.devicePixelRatio||1;let l=Ln(n);e(),Yi(n,l)});try{n.resizeObserver.observe(n.canvas,{box:"device-pixel-content-box"})}catch{n.resizeObserver.observe(n.canvas,{box:"content-box"})}}let t=()=>{typeof matchMedia=="function"&&(n.dprQuery?.removeEventListener("change",n.dprListener),n.dprQuery=matchMedia(`(resolution: ${globalThis.devicePixelRatio||1}dppx)`),n.dprListener=()=>{X.has(n.handle)&&(n.dpr=globalThis.devicePixelRatio||1,n.deviceWidth=NaN,n.deviceHeight=NaN,e(),t())},n.dprQuery.addEventListener("change",n.dprListener))};t(),typeof navigator<"u"&&navigator.windowControlsOverlay&&typeof navigator.windowControlsOverlay.addEventListener=="function"&&navigator.windowControlsOverlay.addEventListener("geometrychange",()=>{X.has(n.handle)&&e()},{signal:n.abort.signal})}function Ja(n){n.pageVisible=document.visibilityState!=="hidden";let e=n.pageVisible&&n.intersecting;e!==n.visible&&(n.visible=e,G.OnVisibility(n.handle,e))}function _l(n,e,t){let r=n.canvas,i=(e&yl)!==0,o=(_,O,Y)=>G.OnPointer(n.handle,O,Rl(_.pointerType),_.pointerId,_.clientX-Y.left,_.clientY-Y.top,Y.width,Y.height,_.button,_.buttons,_.pressure,zt(_),_.timeStamp),a=()=>{n.rect=null};typeof globalThis.addEventListener=="function"&&(globalThis.addEventListener("resize",a,{passive:!0,signal:t}),globalThis.addEventListener("scroll",a,{capture:!0,passive:!0,signal:t}));let l=(_,O)=>r.addEventListener(_,Y=>{let Pe=O===_i||O===ga||!n.rect?Ln(n):n.rect;if(O===_i){try{r.setPointerCapture(Y.pointerId)}catch{}Y.preventDefault(),zi(n)}if(O===wa&&i&&Y.button===-1&&typeof Y.getCoalescedEvents=="function"){let Ze=Y.getCoalescedEvents();if(Ze.length>0){for(let et of Ze)o(et,O,Pe);return}}o(Y,O,Pe)},{signal:t});l("pointerdown",_i),l("pointerup",sl),l("pointermove",wa),l("pointerenter",ga),l("pointerleave",ll),l("pointercancel",cl);let c=!1,f=1,u=0,m=!1,d=!1,h=1,y=0,b=0,I=0,N=0,T=()=>{if(y=0,!d)return;d=!1;let _=n.rect||Ln(n);typeof G.OnGesture=="function"&&G.OnGesture(n.handle,0,3,b,I,_.width,_.height,h,0,0,0,N,performance.now()),h=1},U=(_,O)=>{O.preventDefault();let Y=n.rect||Ln(n),Pe=(typeof O.clientX=="number"?O.clientX:Y.left)-Y.left,Ze=(typeof O.clientY=="number"?O.clientY:Y.top)-Y.top,et=typeof O.scale=="number"&&Number.isFinite(O.scale)&&O.scale>0?O.scale:1,It=typeof O.rotation=="number"&&Number.isFinite(O.rotation)?O.rotation:0,lt=zt(O);_===1&&(c=!0,f=1,u=0,m=!1);let Zr=et-f,eo=It-u;if(f=et,u=It,typeof G.OnGesture=="function"&&(G.OnGesture(n.handle,0,_,Pe,Ze,Y.width,Y.height,et,Zr,0,0,lt,O.timeStamp),m||Math.abs(eo)>.001)){let Ps=_===3?3:m?2:1;m=!0,G.OnGesture(n.handle,1,Ps,Pe,Ze,Y.width,Y.height,1,0,It,eo,lt,O.timeStamp)}_===3&&(c=!1,m=!1)};r.addEventListener("gesturestart",_=>U(1,_),{passive:!1,signal:t}),r.addEventListener("gesturechange",_=>U(2,_),{passive:!1,signal:t}),r.addEventListener("gestureend",_=>U(3,_),{passive:!1,signal:t}),r.addEventListener("wheel",_=>{_.preventDefault();let O=n.rect||Ln(n),Y=_.clientX-O.left,Pe=_.clientY-O.top;if(_.ctrlKey&&_.deltaMode===0&&!c&&typeof G.OnGesture=="function"){let et=d?2:1;d||(d=!0,h=1);let It=Math.exp(-Math.max(-100,Math.min(100,_.deltaY))*.01),lt=Math.max(.001,Math.min(1e3,h*It)),Zr=lt-h;h=lt,b=Y,I=Pe,N=zt(_),G.OnGesture(n.handle,0,et,Y,Pe,O.width,O.height,lt,Zr,0,0,N,_.timeStamp),y&&clearTimeout(y),y=setTimeout(T,150);return}let Ze=typeof _.wheelDeltaY=="number"?_.wheelDeltaY:NaN;G.OnWheel(n.handle,Y,Pe,O.width,O.height,_.deltaX,_.deltaY,_.deltaMode,Ze,_.buttons,zt(_),_.timeStamp)},{passive:!1,signal:t}),t.addEventListener("abort",()=>{y&&(clearTimeout(y),y=0)})}var Pl=new Set(["text/plain","text/html","text/uri-list","Files"]);function Za(n){let e=typeof n.size=="number"?n.size:-1,t=n.type||"",r=n.name||"file",i=++Fa;return Fi.set(i,{kind:"r",file:n,name:r,size:e,type:t,writable:!1}),us(i,r,e,t,!1)}function es(n){let e=[];if(!n)return"";for(let t=0;t<n.length;t++){let r=n[t];r&&e.push(Za(r))}return e.join(ki)}function Ra(n){let e=++Fa,t=n.name;if(n.isDirectory)return Fi.set(e,{kind:"directory",handle:n,name:t}),[e,encodeURIComponent(t),-1,"","directory"].join(Dr);let r={getFile:()=>new Promise((i,o)=>n.file(i,o))};return Fi.set(e,{kind:"r",handle:r,name:t,size:-1,writable:!1}),us(e,t,-1,"",!1)}function Bl(n){let e=n&&n.items&&Array.from(n.items).filter(r=>r.kind==="file");if(!e||!e.length)return es(n&&n.files);let t=[];for(let[r,i]of e.entries()){let o,a;try{o=(i.getAsEntry||i.webkitGetAsEntry)?.call(i)}catch{}if(o?.isDirectory){t.push(Ra(o));continue}try{a=i.getAsFile?.()}catch{}a??=n.files?.[r],a?t.push(Za(a)):o?.isFile&&t.push(Ra(o))}return t.join(ki)}function Ll(n){let e=i=>{try{return(n&&typeof n.getData=="function"?n.getData(i):"")||""}catch{return""}},t=n&&n.types?Array.from(n.types):[],r=[];for(let i of t){if(Pl.has(i))continue;let o=e(i);o&&r.push(encodeURIComponent(i)+Dr+encodeURIComponent(o))}return{text:e("text/plain"),html:e("text/html"),uris:e("text/uri-list"),custom:r.join(ki),files:Bl(n)}}function Dl(n,e){let t=n.canvas,r=(o,a,l)=>{let c=a.dataTransfer,f=t.getBoundingClientRect(),u=c&&c.types?Array.from(c.types):[],m=c&&typeof c.effectAllowed=="string"?c.effectAllowed:"uninitialized",d=l?Ll(c):{text:"",html:"",uris:"",custom:"",files:""},h=G.OnDrag(n.handle,o,a.clientX-f.left,a.clientY-f.top,m,zt(a),u.join(Dr),d.text,d.html,d.uris,d.custom,d.files);return{effect:typeof h=="string"&&h.length>0?h:"none",dt:c}},i=(o,a,l)=>t.addEventListener(o,c=>{if(a===Pi){G.OnDrag(n.handle,Pi,0,0,"uninitialized",0,"","","","","","");return}let{effect:f,dt:u}=r(a,c,l);if(f!=="none"&&(c.preventDefault(),u))try{u.dropEffect=f}catch{}},{signal:e});i("dragenter",ml,!1),i("dragover",pl,!1),i("dragleave",Pi,!1),i("drop",hl,!0)}function Fl(n,e){let t=document.createElement("textarea");t.setAttribute("autocomplete","off"),t.setAttribute("autocorrect","off"),t.setAttribute("autocapitalize","off"),t.setAttribute("spellcheck","false"),t.setAttribute("aria-label",n.canvas.getAttribute("aria-label")||"AwAUI input"),t.setAttribute("inputmode","none"),t.tabIndex=-1;let r=t.style;r.position="fixed",r.left="0px",r.top="0px",r.width="1px",r.height="16px",r.padding="0",r.margin="0",r.border="0",r.outline="none",r.resize="none",r.overflow="hidden",r.whiteSpace="pre",r.opacity="0",r.color="transparent",r.background="transparent",r.caretColor="transparent",r.pointerEvents="none",r.fontSize="16px",r.zIndex="-1",document.body.appendChild(t);let i=n.handle,o=()=>{!n.composing&&t.value!==""&&(t.value="")},a=c=>f=>{let u=f.isComposing||f.keyCode===229;G.OnKey(i,c,f.code||"",f.key||"",f.keyCode|0,zt(f),!!f.repeat,u,f.timeStamp)&&f.preventDefault()};t.addEventListener("keydown",a(!0),{signal:e}),t.addEventListener("keyup",a(!1),{signal:e}),t.addEventListener("beforeinput",c=>{if(n.resetting)return;let f=c.data??(c.dataTransfer?c.dataTransfer.getData("text/plain"):null);G.OnBeforeInput(i,c.inputType||"",f,!!c.isComposing||n.composing)&&c.preventDefault()},{signal:e}),t.addEventListener("input",c=>{if(n.resetting)return;if(n.composing||c.isComposing){G.OnComposition(i,xa,t.value,t.selectionStart|0,t.selectionEnd|0);return}if((c.inputType||"").includes("Composition")){o();return}if(t.value!==""){let u=t.value;t.value="",G.OnTextInput(i,u)}},{signal:e}),t.addEventListener("compositionstart",c=>{n.resetting||(n.afterReset=!1,o(),n.composing=!0,G.OnComposition(i,ul,c.data||"",-1,-1))},{signal:e}),t.addEventListener("compositionupdate",c=>{n.resetting||(n.composing=!0,G.OnComposition(i,xa,c.data||"",t.selectionStart|0,t.selectionEnd|0))},{signal:e}),t.addEventListener("compositionend",c=>{n.resetting||n.afterReset&&!n.composing||(n.composing=!1,G.OnComposition(i,fl,c.data||"",-1,-1),setTimeout(o,0))},{signal:e}),t.addEventListener("focus",()=>{Yi(n),n.resetting||G.OnFocus(i,!0)},{signal:e}),t.addEventListener("blur",()=>{n.resetting||G.OnFocus(i,!1)},{signal:e}),t.addEventListener("paste",c=>{c.preventDefault();let f=c.clipboardData;if(!f)return;let u=f.getData("text/plain")||"",m=es(f.files);(u||m)&&G.OnPaste(i,u,m)},{signal:e});let l=c=>f=>{let u=G.OnCopy(i,c);u==null||!f.clipboardData||(f.clipboardData.setData("text/plain",u),f.preventDefault())};return t.addEventListener("copy",l(!1),{signal:e}),t.addEventListener("cut",l(!0),{signal:e}),t}function zi(n){document.activeElement!==n.input&&n.input.focus({preventScroll:!0})}function ts(n){let e=X.get(n);e&&zi(e)}function ns(n){let e=X.get(n);if(e){e.resetting=!0;try{let t=document.activeElement===e.input;e.composing=!1,t&&e.input.blur(),e.input.value="",t&&e.input.focus({preventScroll:!0})}finally{e.resetting=!1}e.afterReset=!0,setTimeout(()=>{e.afterReset=!1},0)}}function ji(n,e){let t=X.get(n);t&&(t.textInput.enabled=!!e,Vi(t))}function Hi(n,e,t,r){let i=X.get(n);i&&(i.textInput.lang=e||null,i.textInput.mode=t||"text",i.textInput.enterKeyHint=r||null,Vi(i))}function Vi(n){let e=n.input,t=n.textInput;e.setAttribute("inputmode",t.enabled?t.mode:"none"),t.lang?e.setAttribute("lang",t.lang):e.removeAttribute("lang"),t.enterKeyHint?e.setAttribute("enterkeyhint",t.enterKeyHint):e.removeAttribute("enterkeyhint")}function rs(n,e,t,r,i){let o=X.get(n);o&&(o.caret={x:e,y:t,w:r,h:i},Yi(o))}function Yi(n,e=n.inputRect||n.canvas.getBoundingClientRect()){let t=n.cssWidth>0?e.width/n.cssWidth:1,r=n.cssHeight>0?e.height/n.cssHeight:1,i=n.caret,o=n.input.style;o.left=`${e.left+i.x*t}px`,o.top=`${e.top+i.y*r}px`,o.height=`${Math.max(1,i.h*r)}px`}function Gl(){try{if(globalThis.AWAUI_BROWSER_A11Y===0||globalThis.AWAUI_BROWSER_A11Y==="0")return!0;let n=globalThis.process&&globalThis.process.env;if(n&&n.AWAUI_BROWSER_A11Y==="0")return!0}catch{}return!1}function Ol(n){let e="";for(let t=0;t<n.length;t++){let r=n.charCodeAt(t);if(r>=55296&&r<=56319){let i=t+1<n.length?n.charCodeAt(t+1):0;if(i>=56320&&i<=57343){e+=n[t]+n[t+1],t++;continue}e+="�"}else r>=56320&&r<=57343?e+="�":e+=n[t]}return encodeURIComponent(e)}function qi(n,e){return"awaui-a11y-"+n+"-"+Ol(String(e))}function P(n,e,t){if(t==null||t===""){n.getAttribute(e)!=null&&n.removeAttribute(e);return}let r=String(t);n.getAttribute(e)!==r&&n.setAttribute(e,r)}function cn(n,e){(n.textContent??"")!==e&&(n.textContent=e)}function Pr(n,e){let t=Number(n);return Number.isFinite(t)?Math.max(e??-1e7,Math.min(1e7,t)):0}function Ta(n,e){for(let t=e;t;t=t.parentNode)if(t===n)return!0;return!1}function is(n){let e=X.get(n);if(!e||Gl()||typeof document>"u"||!document.body)return!1;if(e.a11y)return!0;let t=document.createElement("div");t.setAttribute("data-awaui-a11y",String(n));let r=t.style;r.position="absolute",r.opacity="0",r.pointerEvents="none",r.overflow="hidden",r.contain="layout style",r.zIndex="2147483647",r.margin="0",r.padding="0",r.border="0",document.body.appendChild(t);let i=new AbortController,o={container:t,abort:i,nodes:new Map,focusedId:null,internalFocus:!1,structure:null,resizeObserver:null};e.a11y=o;let a=()=>{try{let l=e.canvas.getBoundingClientRect(),c=Number(globalThis.scrollX??globalThis.pageXOffset??0)||0,f=Number(globalThis.scrollY??globalThis.pageYOffset??0)||0;r.left=`${l.left+c}px`,r.top=`${l.top+f}px`,r.width=`${Math.max(0,l.width)}px`,r.height=`${Math.max(0,l.height)}px`}catch{}};if(o.reposition=a,a(),typeof globalThis.addEventListener=="function"?(globalThis.addEventListener("scroll",a,{capture:!0,passive:!0,signal:i.signal}),globalThis.addEventListener("resize",a,{passive:!0,signal:i.signal})):typeof document.addEventListener=="function"&&document.addEventListener("scroll",a,{capture:!0,passive:!0,signal:i.signal}),typeof ResizeObserver=="function")try{o.resizeObserver=new ResizeObserver(a),o.resizeObserver.observe(e.canvas)}catch{o.resizeObserver=null}return!0}function os(n,e){let t=X.get(n);if(!t||!t.a11y)return!1;let r;try{r=JSON.parse(e)}catch{return!1}if(!r||typeof r!="object"||r.v!=null&&r.v!==Ia)return!1;if(t.inFrame&&t.textInput.enabled&&!t.inputRect&&(t.inputRect=t.canvas.getBoundingClientRect()),r.bounds!=null||r.edits!=null||r.moves!=null){let i=t.a11y,o=r.edits==null?r.bounds:r.moves;if(r.v!==Ia||r.n!=null||!Array.isArray(o)||o.length>i.nodes.size||r.bounds!=null&&(r.moves!=null||r.edits!=null))return!1;if(r.edits!=null){if(!Array.isArray(r.edits)||r.edits.length>i.nodes.size)return!1;for(let a of r.edits){if(!Array.isArray(a)||a.length!==5||!i.nodes.has(a[0])||typeof a[4]!="boolean")return!1;for(let c=1;c<=3;c++)if(a[c]!==null&&typeof a[c]!="string")return!1;let l=i.nodes.get(a[0]).__awauiNode;if(Array.isArray(l.st)&&l.st.includes("password"))return!1}}for(let a of o)if(!Array.isArray(a)||a.length!==2||!i.nodes.has(a[0])||!Array.isArray(a[1])||a[1].length!==4||!a[1].every(Number.isFinite))return!1;!t.rect&&typeof i.reposition=="function"&&i.reposition();for(let[a,l]of o){let c=i.nodes.get(a);cs(c,l),c.__awauiNode.b=l,c.__awauiSig=null}if(r.edits!=null)for(let[a,l,c,f,u]of r.edits){let m=i.nodes.get(a),d=m.__awauiNode,h=Array.isArray(d.st)?d.st.filter(y=>y!=="selected"):[];u&&h.push("selected"),ls(t,m,{...d,nm:l,d:c,v:f,st:h},!0),m.__awauiSig=null,a===i.focusedId&&t.input&&P(t.input,"aria-label",l||t.canvas.getAttribute("aria-label")||"AwAUI input")}return!0}return Array.isArray(r.n)?(Nl(t,r),!0):!1}function as(n){let e=X.get(n);e&&ss(e)}function ss(n){let e=n.a11y;if(e){if(n.a11y=null,e.abort.abort(),e.resizeObserver)try{e.resizeObserver.disconnect()}catch{}for(let t of e.nodes.values())try{t.remove()}catch{}e.nodes.clear();try{e.container.remove()}catch{}}}function ql(n,e){let t=document.createElement("div");t.__awauiId=e,t.setAttribute("id",qi(n.handle,e)),t.setAttribute("data-awaui-id",e);let r=t.style;r.position="absolute",r.margin="0",r.padding="0",r.border="0",r.pointerEvents="none",r.overflow="visible",r.whiteSpace="nowrap";let i=n.a11y,o=i.abort.signal;return t.addEventListener("click",a=>{a&&typeof a.preventDefault=="function"&&a.preventDefault(),_a(n,t,[Br,Lr,Li])},{signal:o}),t.addEventListener("keydown",a=>{let l=a&&a.key?a.key:"";if(l==="Tab"){typeof G.OnKey=="function"&&G.OnKey(n.handle,!0,a.code||"Tab","Tab",9,zt(a),!!a.repeat,!1,a.timeStamp||0)&&a&&typeof a.preventDefault=="function"&&a.preventDefault();return}let c;if(l==="Enter")c=[Br,Lr];else if(l===" "||l==="Spacebar")c=[Lr,Br];else if(l==="ArrowUp")c=[Il];else if(l==="ArrowDown")c=[Cl];else if(l==="ArrowRight")c=[Li];else if(l==="ArrowLeft")c=[Di];else return;_a(n,t,c)&&a&&typeof a.preventDefault=="function"&&a.preventDefault()},{signal:o}),t.addEventListener("focus",()=>{i.internalFocus||typeof t.__awauiId=="string"&&G.OnA11yFocus(n.handle,t.__awauiId)},{signal:o}),t.addEventListener("input",()=>{i.internalFocus||t.getAttribute("contenteditable")==="true"&&typeof t.__awauiId=="string"&&G.OnA11yAction(n.handle,t.__awauiId,La,t.textContent??"")},{signal:o}),t}function _a(n,e,t){let r=e.__awauiActions;if(!Array.isArray(r))return!1;for(let i of t)if(r.indexOf(i)>=0)return G.OnA11yAction(n.handle,e.__awauiId,i,null),!0;return!1}function kl(n,e){if(n.__awauiLiveText===e)return;let t=n.__awauiLiveText===void 0;if(n.__awauiLiveText=e,t){cn(n,e);return}cn(n,"");let r=()=>{n.__awauiLiveText===e&&cn(n,e)};typeof setTimeout=="function"?setTimeout(r,0):r()}function ls(n,e,t,r=!1){let i=Array.isArray(t.a)?t.a.filter(U=>Number.isInteger(U)&&U>=Br&&U<=Di):[];e.__awauiActions=i;let a=(Array.isArray(t.c)?t.c.filter(U=>typeof U=="string"&&U.length>0):[]).length===0,l=typeof t.nm=="string"?t.nm:null,c=typeof t.d=="string"?t.d:null,f=typeof t.v=="string"?t.v:null,u=new Set(Array.isArray(t.st)?t.st.filter(U=>typeof U=="string"):[]),m=typeof t.r=="string"&&t.r.length>0&&t.r.length<=64?t.r:"group",d=t.lv===El?"polite":t.lv===Ca?"assertive":null;d&&(m==="group"||m==="generic"||m==="application"||m==="paragraph")&&(m=t.lv===Ca?"alert":"status"),P(e,"role",m);let h=u.has("password"),y=!h&&(m==="textbox"||m==="searchbox"||m==="spinbutton")&&i.indexOf(La)>=0;P(e,"contenteditable",y?"true":null),P(e,"spellcheck",y?"false":null),P(e,"aria-roledescription",h?"password":null),P(e,"aria-label",l),P(e,"aria-description",c),y?(P(e,"aria-valuetext",null),P(e,"aria-valuenow",null)):f!=null?(P(e,"aria-valuetext",f),P(e,"aria-valuenow",/^-?\d+(?:\.\d+)?$/.test(f)?f:null)):(P(e,"aria-valuetext",null),P(e,"aria-valuenow",null)),a&&!y&&!d&&cn(e,l??f??""),a&&y&&cn(e,f??""),a||P(e,"aria-label",l),d?(P(e,"aria-live",d),P(e,"aria-atomic","true"),a&&kl(e,l??f??"")):(P(e,"aria-live",null),P(e,"aria-atomic",null),e.__awauiLiveText=null);let b=i.indexOf(Li)>=0||i.indexOf(Di)>=0,I=m==="checkbox"||m==="radio"||m==="switch"||m==="menuitemcheckbox"||m==="menuitemradio",N=!I&&i.indexOf(Lr)>=0;P(e,"aria-disabled",u.has("disabled")?"true":null),P(e,"aria-checked",I?u.has("mixed")?"mixed":u.has("checked")?"true":"false":null),P(e,"aria-selected",u.has("selected")?"true":null),P(e,"aria-expanded",u.has("expanded")?"true":b?"false":null),P(e,"aria-pressed",N?u.has("pressed")?"true":"false":null),P(e,"aria-invalid",u.has("invalid")?"true":null),P(e,"aria-busy",u.has("busy")?"true":null),P(e,"aria-required",u.has("required")?"true":null),P(e,"aria-readonly",u.has("readonly")?"true":null),P(e,"aria-multiselectable",u.has("multiselectable")?"true":null),P(e,"aria-hidden",u.has("hidden")?"true":null),P(e,"data-awaui-focused",u.has("focused")?"true":null),Number.isInteger(t.lvl)?P(e,"aria-level",String(t.lvl)):P(e,"aria-level",null),P(e,"aria-posinset",Number.isInteger(t.ps)?String(t.ps):null),P(e,"aria-setsize",Number.isInteger(t.ss)?String(t.ss):null),P(e,"aria-haspopup",typeof t.hp=="string"?t.hp:null),P(e,"aria-modal",t.md===1?"true":null),P(e,"aria-keyshortcuts",typeof t.ks=="string"?t.ks:null);let T=U=>{let _=Array.isArray(t[U])?t[U].filter(O=>typeof O=="string"&&O.length>0):[];return _.length>0?_.map(O=>qi(n.handle,O)).join(" "):null};P(e,"aria-labelledby",T("lb")),P(e,"aria-controls",T("ct")),P(e,"aria-describedby",T("db")),P(e,"aria-activedescendant",typeof t.ad=="string"&&t.ad.length>0?qi(n.handle,t.ad):null),e.__awauiFocusable=(y||h||i.indexOf(Sl)>=0)&&!u.has("disabled")&&!u.has("hidden"),e.__awauiName=l,r||P(e,"tabindex",e.__awauiFocusable?"-1":null),cs(e,Array.isArray(t.b)?t.b:[0,0,0,0]),e.__awauiNode=t}function cs(n,e){let t=Pr(e[0]),r=Pr(e[1]),i=Pr(e[2],0),o=Pr(e[3],0);n.__awauiBx!==t&&(n.style.left=`${t}px`,n.__awauiBx=t),n.__awauiBy!==r&&(n.style.top=`${r}px`,n.__awauiBy=r),n.__awauiBw!==i&&(n.style.width=`${i}px`,n.__awauiBw=i),n.__awauiBh!==o&&(n.style.height=`${o}px`,n.__awauiBh=o)}function Nl(n,e){let t=n.a11y;if(!t)return;!n.rect&&typeof t.reposition=="function"&&t.reposition();let r=[],i=new Set;for(let h of e.n){if(!h||typeof h!="object")continue;let y=h.i;typeof y!="string"||y.length===0||y.length>4096||i.has(y)||(i.add(y),r.push(h))}for(let[h,y]of t.nodes)if(!i.has(h)){t.nodes.delete(h);try{y.remove()}catch{}}for(let h of r){let y=t.nodes.get(h.i),b=!1;y||(y=ql(n,h.i),t.nodes.set(h.i,y),b=!0);let I=JSON.stringify(h);(b||y.__awauiSig!==I)&&(ls(n,y,h),y.__awauiSig=I)}let o=new Map;for(let h of r)if(Array.isArray(h.c))for(let y of h.c)typeof y=="string"&&i.has(y)&&!o.has(y)&&o.set(y,h.i);let a=r.map(h=>h.i+"|"+(Array.isArray(h.c)?h.c.join(","):"")).join(";"),l=a!==t.structure,c=Ta(t.container,document.activeElement);if(l){for(let h of r)if(Array.isArray(h.c)&&h.c.length>0){let y=t.nodes.get(h.i);y&&cn(y,"")}}for(let h of r){let y=t.nodes.get(h.i),b=o.get(h.i),I=b&&t.nodes.has(b)?t.nodes.get(b):t.container;(l||y.parentNode!==I)&&I.appendChild(y)}t.structure=a;let f=null,u=null;for(let h of r){let y=t.nodes.get(h.i);y&&(!u&&y.__awauiFocusable&&(u=y),!f&&Array.isArray(h.st)&&h.st.indexOf("focused")>=0&&(f=y))}let m=f&&f.__awauiFocusable?f:u;for(let h of r){let y=t.nodes.get(h.i);!y||!y.__awauiFocusable||P(y,"tabindex",y===m?"0":"-1")}t.focusedId=f?f.__awauiId:null;let d=f?f.getAttribute("id"):null;if(P(t.container,"aria-activedescendant",d),n.input&&(P(n.input,"aria-activedescendant",d),P(n.input,"aria-label",f&&f.__awauiName||n.canvas.getAttribute("aria-label")||"AwAUI input")),f&&f!==document.activeElement&&(c||Ta(t.container,document.activeElement))){t.internalFocus=!0;try{f.focus({preventScroll:!0})}catch{try{f.focus()}catch{}}finally{t.internalFocus=!1}}}async function Xi(){try{return await navigator.clipboard.readText()}catch{return null}}async function $i(n){try{return await navigator.clipboard.writeText(n),!0}catch{return!1}}function us(n,e,t,r,i){return[n,encodeURIComponent(e||""),t,encodeURIComponent(r||""),i?1:0].join(Dr)}var Pa=!1;function Wl(){return typeof window>"u"||!window.location?"/":(window.location.pathname||"/")+(window.location.search||"")+(window.location.hash||"")}function fs(){if(Pa||typeof window>"u")return;Pa=!0;let n=()=>{try{G?.OnHistoryLocationChanged(Wl())}catch{}};window.addEventListener("popstate",n,{signal:vt?.signal}),window.addEventListener("hashchange",n,{signal:vt?.signal})}var ff=globalThis.__awauiNativeViews??(globalThis.__awauiNativeViews=new Map),Ba=new Map;function Ml(n){let e=n.nativeOverlay;if(e){n.nativeOverlay=null;for(let[t,r]of Ba)r.w===n&&(r.abort.abort(),Ba.delete(t));e.abort.abort(),e.resizeObserver?.disconnect(),e.root.remove()}}function ms(n){X.get(n)?.nativeOverlay?.reposition()}function ps(){if(typeof navigator>"u"||typeof window>"u")return null;let n=navigator.windowControlsOverlay;if(!n||!n.visible||typeof n.getTitlebarAreaRect!="function")return null;let e=n.getTitlebarAreaRect();return e?Float64Array.of(window.innerWidth||0,e.x||0,e.y||0,e.width||0,e.height||0):null}function mf(){return typeof location<"u"&&typeof location.search=="string"?location.search:""}function pf(){return typeof location<"u"&&typeof location.href=="string"?location.href:""}var At=class{static Hp0(e,t){return dr.zN(e,t)}static Qp0(e,t,r){return dr.RR(e,t,r)}static Yp0(e,t,r,i){return dr.oP(e,t,r,i)}};var zl={type:"[AwAUI.Browser]AwAUI.Browser.TextCompositionKind",width:8,unsigned:!0,flags:!1,names:["Start","Update","End"],values:[0n,1n,2n],format:de},un=class n{constructor(e){A(this,["[AwAUI.Browser]AwAUI.Browser.CompositionTracker","System.Object"],n.prototype,null,"AwAUI.Browser.CompositionTracker"),this._text="",this.Xst=e}static MaxCommitLength=0;static MaxCompositionLength=0;jG=!1;vIt=0;RIt=0;Xst=null;_text=null;Io(){return this.jG}Q9(e){this.jG=!!e}Handle(e,t,r,i){switch(e|0){case 0:this.Start();break;case 1:this.Update(t,r,i);break;case 2:this.End(t)}}Start(){let e=new ve;if(!this.Io()){this.Q9(1),this._text="",this.vIt=0,this.RIt=0;let t=this.Xst;e=p(ve.J(0,"",0,0),e),s(t).pxt(x(()=>e,r=>{e=p(r,e)}))}}Update(e,t,r){let i=new ve;this.Io()||this.Start();let o=n.Truncate(e??"",4096),a=s(o).length;if((t|0)<0&&(t=a),(r|0)<0&&(r=t),(t|0)>a&&(t=a),(r|0)>a&&(r=a),(r|0)<(t|0)){let l=r;r=t,t=l}if(!(nt(o,this._text,4)&&(t|0)===(this.RIt|0)&&(r|0)===(this.vIt|0))){this._text=o,this.RIt=t|0,this.vIt=r|0;let l=this.Xst;i=p(ve.J(1,o,t,r),i),s(l).pxt(x(()=>i,c=>{i=p(c,i)}))}}End(e){let t=new ve,r=n.Truncate(e??"",4096);if(this.Io()){this.Q9(0),this._text="",this.vIt=0,this.RIt=0;let i=this.Xst;t=p(ve.J(2,r,s(r).length,r.length),t),s(i).pxt(x(()=>t,o=>{t=p(o,t)}))}s(r).length>0&&s(this.Xst).zp0(r)}Reset(){let e=new ve;if(this.Io()){this.Q9(0),this._text="",this.vIt=0,this.RIt=0;let t=this.Xst;e=p(ve.J(2,"",0,0),e),s(t).pxt(x(()=>e,r=>{e=p(r,e)}))}}static Truncate(e,t){if(s(e).length<=(t|0))return e;let r=t;return(r|0)>0&&Ce.nU(Ue(e,r-1|0))&&(r=r-1|0),Ee(e,0,r)}},ve=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent>","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.TextCompositionEvent")}ee=0;hC=0;IC=0;O0=null;static j(e,t){return t??=new n,t.ee=e.ee,t.hC=e.hC,t.IC=e.IC,t.O0=e.O0,t}static Cs(e){let t=new n;return t.ee=e.Kind|0,t.O0=e.Text,t.IC=e.SelectionStart|0,t.hC=e.SelectionEnd|0,t}static us(e){return{Kind:e.ee>>>0,Text:e.O0,SelectionStart:e.IC,SelectionEnd:e.hC}}static J(e,t,r,i){let o=new n;return o.nt(e,t,r,i),o}nt(e,t,r,i){this.ee=e,this.O0=t,this.IC=r|0,this.hC=i|0}bt(){return this.ee}ve(){return this.O0}Cc(){return this.IC}Km(){return this.hC}Wp0(e){return(this.bt()|0)===(e.bt()|0)&&nt(this.ve(),e.ve(),4)&&(this.Cc()|0)===(e.Cc()|0)&&(this.Km()|0)===(e.Km()|0)?1:0}Equals(e){let t=new n,r=v(e,"[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent");return r!==null&&(t=Z(r,"[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent",!0),1)?this.Wp0(p(t)):0}GetHashCode(){return At.Yp0(this.bt(),so(ne("System.StringComparer"),this.ve()??""),this.Cc(),this.Km())}ToString(){let e=Vt(7,4);return Se(e,lr(this.bt(),zl)),Ie(e,' "'),Se(e,this.ve()),Ie(e,'" ['),Se(e,Re("System.Int32",this.Cc(),!0)),Ie(e,","),Se(e,Re("System.Int32",this.Km(),!0)),Ie(e,")"),Yt(e)}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$objectString(){return this.ToString()}zt(e){return this.Equals(e)}Ft(){return this.GetHashCode()}},at=class n{static Classify(e,t,r){if(t)return 0;if(r)switch(e){case"deleteContentBackward":return 3;case"deleteContentForward":return 4;case"insertParagraph":case"insertLineBreak":return 5}switch(e){case"insertCompositionText":case"deleteCompositionText":case"insertFromComposition":case"deleteByComposition":return 0;case"insertText":case"insertReplacementText":return 2;default:return 1}}static SanitizeCommit(e){if(!e)return"";let t=un.Truncate(e,1048576),r=0;for(;r<s(t).length&&!n.IsDropped(Ue(t,r));)r=r+1|0;if(r===s(t).length)return t;let i=Xt(s(t).length);for(go(i,t,0,r);r<s(t).length;)n.IsDropped(Ue(t,r))||M(i,Ue(t,r)),r=r+1|0;return ft(i)}static IsDropped(e){return(e|0)<32&&(e|0)!==9&&(e|0)!==10||(e|0)===127?1:0}static DeletionRange(e,t,r,i,o){if(!e.Mt())return p(e);let a=e.Ie();return r?(a|0)<=0?p(e):it.J(W.Gt(0,a-(!(s(i).length<2)&&Ce.IP(i.charCodeAt(i.length-1))&&Ce.nU(i.charCodeAt(i.length-2))?2:1)|0),a):(a|0)>=(t|0)?p(e):it.J(a,W.Yt(t,a+(!(s(o).length<2)&&Ce.nU(o.charCodeAt(0))&&Ce.IP(o.charCodeAt(1))?2:1)|0))}};g(new URL("./AwAUI/Browser/TextComposition.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.CompositionTracker",un.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent",ve.prototype,ve.j,[],!1]],[],[],["../HashCodeCompat.js","../Platform/TextInput.js"],null);var jl={type:"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",width:32,unsigned:!1,flags:!1,names:["Invoke","Focus","Toggle","SetValue","Increment","Decrement","ScrollIntoView","Expand","Collapse","ScrollForward","ScrollBackward"],values:[0n,1n,2n,3n,4n,5n,6n,7n,8n,9n,10n],format:de},ee=class n{static HCe=0;static get ActionCollapse(){return n.f(),n.HCe}static set ActionCollapse(e){n.f(),n.HCe=e}static QCe=0;static get ActionDecrement(){return n.f(),n.QCe}static set ActionDecrement(e){n.f(),n.QCe=e}static YCe=0;static get ActionExpand(){return n.f(),n.YCe}static set ActionExpand(e){n.f(),n.YCe=e}static zCe=0;static get ActionFocus(){return n.f(),n.zCe}static set ActionFocus(e){n.f(),n.zCe=e}static WCe=0;static get ActionIncrement(){return n.f(),n.WCe}static set ActionIncrement(e){n.f(),n.WCe=e}static JCe=0;static get ActionInvoke(){return n.f(),n.JCe}static set ActionInvoke(e){n.f(),n.JCe=e}static KCe=0;static get ActionScrollIntoView(){return n.f(),n.KCe}static set ActionScrollIntoView(e){n.f(),n.KCe=e}static $Ce=0;static get ActionSetValue(){return n.f(),n.$Ce}static set ActionSetValue(e){n.f(),n.$Ce=e}static qCe=0;static get ActionToggle(){return n.f(),n.qCe}static set ActionToggle(e){n.f(),n.qCe=e}static kat=0;static get FormatVersion(){return n.f(),n.kat}static set FormatVersion(e){n.f(),n.kat=e}static XCe=0;static get LiveAssertive(){return n.f(),n.XCe}static set LiveAssertive(e){n.f(),n.XCe=e}static ZCe=0;static get LiveOff(){return n.f(),n.ZCe}static set LiveOff(e){n.f(),n.ZCe=e}static _Ce=0;static get LivePolite(){return n.f(),n._Ce}static set LivePolite(e){n.f(),n._Ce=e}static t1e=0;static get MaxValueLength(){return n.f(),n.t1e}static set MaxValueLength(e){n.f(),n.t1e=e}static $storages_compositeRoles=null;static get s_compositeRoles(){return n.f(),n.$storages_compositeRoles}static set s_compositeRoles(e){n.f(),n.$storages_compositeRoles=e}static $storages_knownStates=null;static get s_knownStates(){return n.f(),n.$storages_knownStates}static set s_knownStates(e){n.f(),n.$storages_knownStates=e}static Encode(e,t){if((e??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"snapshot");let r=s(e).sO()??ie("[AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot[]",Hl),i=n.ComputeActiveDescendants(r),o=Xt(256+F(r)*192|0),a=S(o,'{"v":'),l=1;S(a,mt(x(()=>l,m=>{l=m|0}),te("System.Globalization.CultureInfo|System.IFormatProvider")));let c=S(o,',"sv":'),f=s(e).Aa();S(c,mt(x(()=>f,m=>{f=m}),te("System.Globalization.CultureInfo|System.IFormatProvider"))),s(e).Ibt()&&(S(o,',"r":'),n.AppendString(o,s(e).Ibt())),S(o,',"n":[');let u=1;for(let m=0;m<(F(r)|0);m++){let d=q(r,m);(d??null)!==null&&d.qt()&&(u||M(o,44),u=0,n.AppendNode(o,d,i,t))}return S(o,"]}"),ft(o)}static ToAriaRole(e){if(!e)return"group";let t=yr(pt(e));switch(t){case"":return"group";case"root":return"application";case"generic":return"group";case"text":case"statictext":return"paragraph";case"image":return"img";case"none":case"presentation":return"presentation";default:if(s(t).length>64)return"group";for(let r=0;r<t.length;r++){let i=t.charCodeAt(r);if(!(i>=97&&i<=122)&&!(i>=48&&i<=57)&&i!==45&&i!==95)return"group"}return t}}static IsKnownState(e){return(e??null)===null?0:ni(n.s_knownStates,e,"System.String")}static ActionCode(e){switch(e|0){case 0:return 0;case 1:return 1;case 2:return 2;case 3:return 3;case 4:return 4;case 5:return 5;case 6:return 6;case 7:return 7;case 8:return 8;default:return-1}}static TryParseAction(e,t){switch(e|0){case 0:return t.set(0),1;case 1:return t.set(1),1;case 2:return t.set(2),1;case 3:return t.set(3),1;case 4:return t.set(4),1;case 5:return t.set(5),1;case 6:return t.set(6),1;case 7:return t.set(7),1;case 8:return t.set(8),1;default:return t.set(0),0}}static CollectActions(e){let t=Xe(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","System.Collections.Generic.KeyValuePair<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),r=e?.sO()??null;if((r??null)===null)return t;for(let i=0;i<(F(r)|0);i++){let o=q(r,i);if((o??null)===null||!o.qt())continue;let a=s(o).kG();if((a??null)!==null&&F(a)){let l=pr(F(a),"System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>",jl);for(let c=0;c<(F(a)|0);c++)re(l,q(a,c));tn(t,s(o).qt(),l,"System.String")}}return t}static SanitizeValue(e){return at.SanitizeCommit(e)}static IsActionAllowed(e,t,r){let i;if((e??null)===null||!t||!ri(e,t,x(()=>i,o=>{i=o}),null,"System.String")||(i??null)===null)return 0;for(let o=0;o<(ge(i)|0);o++)if((ut(i,o)|0)===(r|0))return 1;return 0}static AppendNode(e,t,r,i){let o=x(()=>m,T=>{m=T|0}),a,l,c,f,u,m,d=n.ToAriaRole(s(t).su());S(e,'{"i":'),n.AppendString(e,t.qt()),S(e,',"r":'),n.AppendString(e,d),s(t).Ot()&&(S(e,',"nm":'),n.AppendString(e,s(t).Ot())),s(t).Zx()&&(S(e,',"d":'),n.AppendString(e,s(t).Zx())),s(t).It()&&(S(e,',"v":'),n.AppendString(e,s(t).It()));let h=s(t).Ho();if((h??null)!==null&&((typeof h.Xt=="function"?h.Xt():F(h))|0)>0){let T=0;for(let U=0;U<((typeof h.Xt=="function"?h.Xt():F(h))|0);U++)n.IsKnownState(typeof h.Ce=="function"?h.Ce(U):q(h,U))&&(T?M(e,44):(S(e,',"st":['),T=1),n.AppendString(e,typeof h.Ce=="function"?h.Ce(U):q(h,U)));T&&M(e,93)}let y=s(t).kG();if((y??null)!==null&&(F(y)|0)>0){let T=0;for(let U=0;U<(F(y)|0);U++)m=n.ActionCode(q(y,U)),(m|0)>=0&&(T?M(e,44):(S(e,',"a":['),T=1),S(e,mt(o,te("System.Globalization.CultureInfo|System.IFormatProvider"))));T&&M(e,93)}S(e,',"b":'),n.AppendBounds(e,s(t).Te()),n.AppendIdArray(e,"c",t.qat());let b=(t.oD()|0)===1?1:(t.oD()|0)!==2?0:2;b&&S(S(e,',"lv":'),mt(x(()=>b,T=>{b=T|0}),te("System.Globalization.CultureInfo|System.IFormatProvider")));let I=s(t).xtt();(I??null)!==null&&(a=I??0,S(S(e,',"lvl":'),mt(x(()=>a,T=>{a=T|0}),te("System.Globalization.CultureInfo|System.IFormatProvider")))),I=s(t).vtt(),(I??null)!==null&&(l=I??0,S(S(e,',"ps":'),mt(x(()=>l,T=>{l=T|0}),te("System.Globalization.CultureInfo|System.IFormatProvider")))),I=s(t).Rtt(),(I??null)!==null&&(c=I??0,S(S(e,',"ss":'),mt(x(()=>c,T=>{c=T|0}),te("System.Globalization.CultureInfo|System.IFormatProvider"))));let N=n.ComputeHasPopup(t,d);(N??null)!==null&&(S(e,',"hp":'),n.AppendString(e,N)),n.IsModalRole(d)&&S(e,',"md":1'),(i??null)!==null&&ri(i,s(t).qt(),x(()=>f,T=>{f=T}),null,"System.String")&&f&&(S(e,',"ks":'),n.AppendString(e,f)),se(r,s(t).qt(),x(()=>u,T=>{u=T}),null,"System.String")&&(S(e,',"ad":'),n.AppendString(e,u)),n.AppendIdArray(e,"lb",s(t).j9()),n.AppendIdArray(e,"ct",t.Ftt()),n.AppendIdArray(e,"db",t.H9()),M(e,125)}static AppendIdArray(e,t,r){if((r??null)===null||!(typeof r.Xt=="function"?r.Xt():F(r)))return;let i=0;for(let o=0;o<((typeof r.Xt=="function"?r.Xt():F(r))|0);o++){let a=typeof r.Ce=="function"?r.Ce(o):q(r,o);a&&(i?M(e,44):(S(S(S(e,',"'),t),'":['),i=1),n.AppendString(e,a))}i&&M(e,93)}static ComputeHasPopup(e,t){switch(t){case"combobox":return"listbox";case"button":case"menuitem":case"tab":case"treeitem":if(n.HasAction(s(e).kG(),7))return"true"}return null}static IsModalRole(e){return e!=="dialog"?e==="alertdialog":1}static HasAction(e,t){if((e??null)===null)return 0;for(let r=0;r<(F(e)|0);r++)if((q(e,r)|0)===(t|0))return 1;return 0}static HasState(e,t){if((e??null)===null)return 0;for(let r=0;r<((typeof e.Xt=="function"?e.Xt():F(e))|0);r++)if(nt(typeof e.Ce=="function"?e.Ce(r):q(e,r),t,4))return 1;return 0}static ComputeActiveDescendants(e){let t=x(()=>r,a=>{r=a}),r,i=Xe(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.String>","System.Collections.Generic.KeyValuePair<System.String, System.String>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");if((e??null)===null||!F(e))return i;let o=Xe(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, [AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot>","System.Collections.Generic.KeyValuePair<System.String, [AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");for(let a=0;a<(F(e)|0);a++){let l=q(e,a);(l??null)!==null&&l.qt()&&!xn(o,l.qt(),"System.String")&&rt(o,l.qt(),l,"System.String")}for(let a=0;a<(F(e)|0);a++){let l=q(e,a);if((l??null)===null||!l.qt()||!n.HasState(l.Ho(),"focused"))continue;let c=s(l).$at(),f=0;for(;c;){let u=f;if(f=u+1|0,u>=1e4||!se(o,c,t,null,"System.String"))break;if(ni(n.s_compositeRoles,n.ToAriaRole(s(r).su()),"System.String")){xn(i,s(r).qt(),"System.String")||rt(i,s(r).qt(),s(l).qt(),"System.String");break}c=s(r).$at()}}return i}static AppendBounds(e,t){M(e,91),n.AppendNumber(e,t.ut()),M(e,44),n.AppendNumber(e,t.ht()),M(e,44),n.AppendNumber(e,t.rt()),M(e,44),n.AppendNumber(e,t.ot()),M(e,93)}static AppendNumber(e,t){!Number.isNaN(t)&&!fr.IsInfinity(t)?t>=0&&t<=16777216&&Math.fround(Math.min(Math.max(t,-2147483648),2147483647)|0)===t?hr(e,Math.min(Math.max(t,-2147483648),2147483647)|0):S(e,ii(t,"0.####",te("System.Globalization.CultureInfo|System.IFormatProvider"),"System.Single")):M(e,48)}static AppendString(e,t){M(e,34),s(t);for(let r=0;r<t.length;r++){let i=t.charCodeAt(r);switch(i){case 34:S(e,'\\"');continue;case 92:S(e,"\\\\");continue;case 8:S(e,"\\b");continue;case 12:S(e,"\\f");continue;case 10:S(e,"\\n");continue;case 13:S(e,"\\r");continue;case 9:S(e,"\\t");continue}i>=32&&(i<55296||i>57343)?M(e,i):(S(e,"\\u"),S(e,ii(i,"x4",te("System.Globalization.CultureInfo|System.IFormatProvider"),"System.Int32")))}M(e,34)}};g(new URL("./AwAUI/Browser/BrowserAriaCodec.js",import.meta.url).href,[],[],[["[AwAUI.Browser]AwAUI.Browser.BrowserAriaCodec",ee,[["s_compositeRoles","$storages_compositeRoles",!1],["s_knownStates","$storages_knownStates",!1]]]],["../Platform/AccessibilityBridge.js","./TextComposition.js"],()=>{ee.f=()=>{ee.f=()=>{};try{ze(new URL("./AwAUI/Browser/BrowserAriaCodec.js",import.meta.url).href,"[AwAUI.Browser]AwAUI.Browser.BrowserAriaCodec",()=>{let n=gn(ne("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");k(n,"disabled","System.String"),k(n,"checked","System.String"),k(n,"mixed","System.String"),k(n,"selected","System.String"),k(n,"expanded","System.String"),k(n,"pressed","System.String"),k(n,"invalid","System.String"),k(n,"busy","System.String"),k(n,"hidden","System.String"),k(n,"focused","System.String"),k(n,"required","System.String"),k(n,"readonly","System.String"),k(n,"multiselectable","System.String"),k(n,"live","System.String"),ee.s_knownStates=n;let e=gn(ne("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");k(e,"application","System.String"),k(e,"combobox","System.String"),k(e,"grid","System.String"),k(e,"group","System.String"),k(e,"listbox","System.String"),k(e,"menu","System.String"),k(e,"menubar","System.String"),k(e,"radiogroup","System.String"),k(e,"row","System.String"),k(e,"searchbox","System.String"),k(e,"tablist","System.String"),k(e,"textbox","System.String"),k(e,"toolbar","System.String"),k(e,"tree","System.String"),k(e,"treegrid","System.String"),ee.s_compositeRoles=e})}catch(n){let e=Ye("[AwAUI.Browser]AwAUI.Browser.BrowserAriaCodec",n);throw ee.f=()=>{throw e},e}}});function Hl(n){return D(null,n,"[AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot",null)}var ds={type:"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",width:32,unsigned:!1,flags:!1,names:["Invoke","Focus","Toggle","SetValue","Increment","Decrement","ScrollIntoView","Expand","Collapse","ScrollForward","ScrollBackward"],values:[0n,1n,2n,3n,4n,5n,6n,7n,8n,9n,10n],format:de},Dn=class n{constructor(e,t,r){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserAriaCache","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserAriaCache"),this.qQ=ae("System.Collections.Generic.List<System.Int32>","System.Int32"),this.aK=ae("System.Collections.Generic.List<System.ValueTuple<System.Int32, [AwAUI.Foundation]AwAUI.Rect>>","System.ValueTuple<System.Int32, [AwAUI.Foundation]AwAUI.Rect>"),this.Dt=e,this.JA=t,this.t5=r}qQ=null;aK=null;JA=null;t5=null;Dt=null;static Capture(e){let t=x(()=>r,f=>{r=f|0}),r,i=s(e).sO();if((i??null)===null)return null;let o=D(null,F(i),"[AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot",null),a=No(F(i),ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.Int32>","System.Collections.Generic.KeyValuePair<System.String, System.Int32>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),l=D(V(Int32Array),F(i),"System.Int32",null);for(let f=0;f<(F(i)|0);f++){let u=q(i,f);if((u??null)===null||!u.qt()||xn(a,u.qt(),"System.String"))return null;rt(a,u.qt(),f,"System.String"),ht(l,f,-1,!1);let m=new Ko,d=u.qt();m.Ti(d);let h=u.$at();m.Soe(h);let y=u.su();m.rl(y);let b=u.Ot();m.Ng(b);let I=u.Zx();m._x(I);let N=u.It();m.ke(N);let T=u.oD();m.Abt(T);let U=u.xtt();m.cbt(U);let _=u.vtt();m.mbt(_);let O=u.Rtt();m.hbt(O);let Y=n.Zst(u.Ho());m.fkt(Y);let Pe=n.Copy(u.kG());m.Kat(Pe);let Ze=n.Zst(u.qat());m.goe(Ze);let et=n.Zst(u.j9());m.ubt(et);let It=n.Zst(u.Ftt());m.obt(It);let lt=n.Zst(u.H9());m.abt(lt),ht(o,f,m,!1)}for(let f=0;f<o.length;f++){let u=s(C(o,f,!1)).qat();for(let m=0;m<((typeof s(u).Xt=="function"?u.Xt():F(u))|0);m++){let d=typeof s(u).Ce=="function"?u.Ce(m):q(u,m);d&&se(a,d,t,0,"System.String")&&(l[r|0]??Ho())<0&&ht(l,r,f,!1)}}let c=new n(s(e).Ibt(),o,l);for(let f=0;f<o.length;f++){let u=C(o,f,!1),m=c.LocalBounds(i,f);s(u).cC(m)}return c}EncodeFull(e){let t=new Qo;t.QX(e);let r=s(this).Dt;t.Coe(r);let i=this.JA;return t.boe(i),ee.Encode(t,null)}LocalBounds(e,t){let r=new we,i=s(q(e,t)).Te(),o=C(this.t5,t,!1)|0;if((o|0)>=0){let a=q(e,o);if((a??null)!==null)return r=p(a.Te(),r),i.Offset(Math.fround(-n.Coordinate(r.ut())),Math.fround(-n.Coordinate(r.ht())))}return p(i)}static Coordinate(e){return!Number.isNaN(e)&&!fr.IsInfinity(e)?e:0}EncodeChanges(e,t){let r=new we;if(He(this.qQ),He(this.aK),(s(e).Ibt()??null)===(this.Dt??null)){let i=s(e).sO();if((i??null)!==null&&(F(i)|0)===s(this.JA).length){let o=0;for(;o<s(this.JA).length;){let l=C(this.JA,o,!1),c=q(i,o);if((c??null)!==null&&(s(l).qt()??null)===(c.qt()??null)&&(l.$at()??null)===(c.$at()??null)&&(l.su()??null)===(c.su()??null)&&(l.oD()|0)===(c.oD()|0)){let f=s(l).xtt(),u=c.xtt();if(((f??0)|0)===((u??0)|0)&((f??null)!==null|0)===((u??null)!==null|0)&&(u=s(l).vtt(),f=c.vtt(),((u??0)|0)===((f??0)|0)&((u??null)!==null|0)===((f??null)!==null|0)&&(f=s(l).Rtt(),u=c.Rtt(),((f??0)|0)===((u??0)|0)&((f??null)!==null|0)===((u??null)!==null|0)&&n.EqualBrowserActions(s(l).kG(),c.kG())&&n.DIt(l.qat(),c.qat())&&n.DIt(l.j9(),c.j9())&&n.DIt(l.Ftt(),c.Ftt())&&n.DIt(l.H9(),c.H9())))){if(!(!((s(l).Ot()??null)!==(c.Ot()??null)||(l.Zx()??null)!==(c.Zx()??null))&&(l.It()??null)===(c.It()??null)&&n.DIt(l.Ho(),c.Ho()))){if(!t||!n.EqualExceptSelected(s(l).Ho(),c.Ho())||ee.HasState(c.Ho(),"password"))return null;re(this.qQ,o)}let m=this.LocalBounds(i,o);if(r=p(s(l).Te(),r),!r.tc(p(m))){if(!t)return null;re(this.aK,oo("System.ValueTuple<System.Int32, [AwAUI.Foundation]AwAUI.Rect>",2,[o,p(m)]))}o=o+1|0;continue}}return null}if(!ge(this.aK)&&!ge(this.qQ))return"";let a=hr(S(Xt(512),'{"v":'),1);if(ge(this.qQ)){S(a,',"edits":[');for(let l=0;l<(ge(this.qQ)|0);l++){l&&M(a,44);let c=q(i,ut(this.qQ,l));M(a,91),ee.AppendString(a,s(c).qt()),n.Ljt(a,c.Ot()),n.Ljt(a,c.Zx()),n.Ljt(a,c.It()),S(a,ee.HasState(c.Ho(),"selected")?",true]":",false]")}S(a,'],"moves":[')}else S(a,',"bounds":[');for(let l=0;l<(ge(this.aK)|0);l++){l&&M(a,44);let c=p(ut(this.aK,l));M(a,91),ee.AppendString(a,s(C(this.JA,An(c,1),!1)).qt()),M(a,44),ee.AppendBounds(a,p(An(c,2))),M(a,93)}return ft(S(a,"]}"))}}return null}CommitChanges(e){let t=me(this.aK);{let i=null;try{for(;he(t);){let o=p(pe(t)),a=C(this.JA,An(o,1),!1),l=p(An(o,2));s(a).cC(l)}}catch(o){throw i=j(o),o}finally{fe(t),i!==null&&H(i)}}let r=me(this.qQ);{let i=null;try{for(;he(r);){let o=pe(r),a=C(this.JA,o,!1),l=q(s(e).sO(),o),c=s(l).Ot();s(a).Ng(c);let f=l.Zx();a._x(f);let u=l.It();a.ke(u);let m=n.Zst(l.Ho());a.fkt(m)}}catch(o){throw i=j(o),o}finally{fe(r),i!==null&&H(i)}}}static EqualExceptSelected(e,t){let r=0;(t??null)===null&&(t=ie("System.String[]",hs));for(let i=0;i<((typeof s(e).Xt=="function"?e.Xt():F(e))|0);i++)if((typeof s(e).Ce=="function"?e.Ce(i):q(e,i))!=="selected"){for(;r<((typeof s(t).Xt=="function"?t.Xt():F(t))|0)&&(typeof s(t).Ce=="function"?t.Ce(r):q(t,r))==="selected";)r=r+1|0;if(r!==((typeof s(t).Xt=="function"?t.Xt():F(t))|0)){let o=typeof s(e).Ce=="function"?e.Ce(i):q(e,i),a=r;if(r=a+1|0,(o??null)===((typeof s(t).Ce=="function"?t.Ce(a):q(t,a))??null))continue}return 0}for(;r<((typeof s(t).Xt=="function"?t.Xt():F(t))|0)&&(typeof s(t).Ce=="function"?t.Ce(r):q(t,r))==="selected";)r=r+1|0;return r===((typeof s(t).Xt=="function"?t.Xt():F(t))|0)?1:0}static Copy(e){if((e??null)===null||!F(e))return ie("[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind[]",Vl);let t=xe(D(V(Int32Array),F(e),"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",null),null,ds);for(let r=0;r<t.length;r++)ht(t,r,q(e,r)|0,!1);return t}static Zst(e){if((e??null)===null||!(typeof e.Xt=="function"?e.Xt():F(e)))return ie("System.String[]",hs);let t=xe(D(null,typeof e.Xt=="function"?e.Xt():F(e),"System.String",null),["System.Collections.Generic.IReadOnlyList<System.String>"]);for(let r=0;r<t.length;r++)ht(t,r,typeof e.Ce=="function"?e.Ce(r):q(e,r),!1);return t}static EqualBrowserActions(e,t){let r=x(()=>a,c=>{a=c|0}),i=x(()=>l,c=>{l=c|0}),o;if(n.Equal(e,t))return 1;let a=0,l=0;do if(o=n.e1e(e,r),o!==n.e1e(t,i))return 0;while(o>=0);return 1}static Equal(e,t){if(e===t)return 1;let r=F(e);if((r|0)!==(((t??null)===null?0:F(t))|0))return 0;for(let i=0;i<(r|0);i++)if(!je(oe("System.Collections.Generic.EqualityComparer<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>","[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind"),q(e,i),q(t,i),"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind"))return 0;return 1}static DIt(e,t){if(e===t)return 1;let r=typeof s(e).Xt=="function"?e.Xt():F(e);if((r|0)!==(((t??null)===null?0:typeof t.Xt=="function"?t.Xt():F(t))|0))return 0;for(let i=0;i<(r|0);i++)if((typeof s(e).Ce=="function"?e.Ce(i):q(e,i))!==(typeof s(t).Ce=="function"?t.Ce(i):q(t,i)))return 0;return 1}static Ljt(e,t){M(e,44),t?ee.AppendString(e,t):S(e,"null")}static e1e(e,t){for(;(e??null)!==null&&(t.get()|0)<(F(e)|0);){let r=t.get(),i=r+1|0;t.set(i);let o=ee.ActionCode(q(e,r));if(o>=0)return o}return-1}};g(new URL("./AwAUI/Browser/BrowserAriaCache.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserAriaCache",Dn.prototype,null,[],!1]],[],[],["../Platform/AccessibilityBridge.js","../Rect.js","./BrowserAriaCodec.js"],null);function hs(n){return xe(D(null,n,"System.String",null),["System.Collections.Generic.IReadOnlyList<System.String>"])}function Vl(n){return xe(D(V(Int32Array),n,"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",null),null,ds)}var Fn=class n extends xr{constructor(e){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.Accessibility.BrowserAccessibilityBridge","System.IDisposable","[AwAUI.Platform]AwAUI.Platform.AccessibilityBridge","System.Object"],n.prototype,null,"AwAUI.Browser.Accessibility.BrowserAccessibilityBridge"),this.NIt=Xe(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","System.Collections.Generic.KeyValuePair<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),this.Ojt=!0,xr.prototype.nt.call(this),this._handle=e|0}NIt=null;_cache=null;pn=!1;wN=!1;_handle=0;Ojt=!1;static TryCreate(e){if(n.IsDisabledByEnvironment())return null;let t=new n(e);{let r=B(i=>{try{if((()=>{let o=v(i,"System.Exception");return o!==null&&v(o,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{t.wN=!!is(e)}finally{R(r)}}catch(i){if(L(r,i)===0)t.wN=!1;else throw i}}return t.wN?t:null}static IsDisabledByEnvironment(){{let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{return nt(Uo("AWAUI_BROWSER_A11Y"),"0",4)}finally{R(e)}}catch(t){if(L(e,t)===0)return 0;throw t}}}Update(e){let t,r,i;if(!(!this.wN||this.pn||(e??null)===null)){{let o=B(a=>{try{if((()=>{let l=v(a,"System.Exception");return l!==null&&v(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let a=this._cache;if((a??null)!==null){let l=this.Ojt,c=a.EncodeChanges(e,l);if((c??null)!==null){if(!c.length)return;if(this.TryPublish(c)){a.CommitChanges(e);return}this.Ojt=!1}}r=Dn.Capture(e),t=r?.EncodeFull(e.Aa())??ee.Encode(e,null),i=ee.CollectActions(e)}finally{R(o)}}catch(a){if(L(o,a)===0)return;throw a}}this.TryPublish(t)?(this._cache=r,this.NIt=i):(this.wN=!1,this._cache=null,ci(this.NIt))}}TryPublish(e){{let t=B(r=>{try{if((()=>{let i=v(r,"System.Exception");return i!==null&&v(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{return os(this._handle,e)}finally{R(t)}}catch(r){if(L(t,r)===0)return 0;throw r}}}HandleAction(e,t,r){let i;if(s(this).wN&&!this.pn&&e&&ee.TryParseAction(t,x(()=>i,o=>{i=o|0}))&&ee.IsActionAllowed(this.NIt,e,i)){let o=(i|0)!==3?null:ee.SanitizeValue(r);xr.prototype.RaiseActionRequested.call(this,new $o(e,i,o))}}HandleFocus(e){n.prototype.HandleAction.call(this,e,1,null)}Dispose(){if(!s(this).pn){s(this).pn=!0,this.wN=!1,ci(this.NIt),this._cache=null;{let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{as(s(this)._handle)}finally{R(e)}}catch(t){if(L(e,t)!==0)throw t}}}}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}};g(new URL("./AwAUI/Browser/Accessibility/BrowserAccessibilityBridge.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.Accessibility.BrowserAccessibilityBridge",Fn.prototype,null,[],!1]],[],[],["../../Platform/AccessibilityBridge.js","../BrowserAriaCache.js","../BrowserAriaCodec.js"],null);var Ki=null;function Om(n){return Yl(n,1)}function As(n){if(Ji(n))return n.href;throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"This operation is not supported for a relative URI.",null,null)}function ws(n){let e=new Array;return e.push("System.UriFormatException"),e.push("System.FormatException"),e.push("System.SystemException"),e.push("System.Exception"),e.push("System.Object"),E(e,n,null,null)}function qm(n,e){let t,r;if((n??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"baseUri");if(!Ji(n))throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"baseUri");let i=Is(e??"",As(n))??(r=ws("Invalid URI: The format of the URI could not be determined."),t=s(r),(()=>{throw t})());return Qi(i,i.href,0)}function Yl(n,e){if((n??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"uriString");let t=gs(n,e);if((t??null)!==null)return t;throw s(ws((e|0)===2?"A relative URI cannot be created because the 'uriString' parameter represents an absolute URI.":/^(?:https?|wss?|ftp):/i.test(n)?"Invalid URI: The hostname could not be parsed.":"Invalid URI: The format of the URI could not be determined."))}function ys(n){return(n|0)>=48&&(n|0)<=57?n-48|0:(n|=32,(n|0)<97||(n|0)>102?-1:n-87|0)}function Ji(n){let e=bs(n);return(e??null)===null||(e.Relative|0)===0?1:0}function vs(n,e){if((e|0)>s(n).length-3||(Ue(n,e)|0)!==37)return-1;let t=ys(Ue(n,e+1|0)),r=ys(Ue(n,e+2|0));return t>=0&&r>=0?t*16+r|0:-1}function km(n){let e=bs(n);return((e??null)===null?null:e.Original)??As(n)}function gs(n,e){if(e>>>0>2)throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Enum value was out of legal range.",null,"uriKind");let t=n.trim(),r=/^[a-z]:[\\/]/i.test(t),i=/^[a-z][a-z0-9+.-]*:/i.test(t);if(r)t="file:///"+(t??"");else if(!i&&(e|0)===1&&t.startsWith("/"))t="file://"+(t??"");else{if(!i)return(e|0)!==1?Qi({},n,1):null;if(/^(?:https?|wss?|ftp):/i.test(t)&&(t.indexOf("://")|0)!==(t.indexOf(":")|0))return null}if((e|0)===2)return null;let o=Is(t,null);return(o??null)===null?null:Qi(o,n,0)}function Qi(n,e,t){to(n,"System.Uri|System.ISpanFormattable|System.IFormattable|System.IEquatable<System.Uri>|System.Runtime.Serialization.ISerializable|System.Object");let r=Ki??=new WeakMap,i={Original:e,Relative:t};return r.set(n,i),n}function xs(n){if(!Ji(n))throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"This operation is not supported for a relative URI.",null,null);let e=n.protocol,t=e.length-1|0;return e.slice(0,0+(t|0))}function bs(n){if((n??null)===null)throw E(["System.NullReferenceException","System.SystemException","System.Exception","System.Object"],"Object reference not set to an instance of an object.",null,null);return(Ki??null)===null?null:Ki.get(n)}function Ss(n,e,t){let r=t,i=(n??null)===null?null:gs(n,e);return r.set(i),(t.get()??null)!==null?1:0}function Is(n,e){{let t=B(r=>0);try{try{return new URL(n,e??void 0)}finally{R(t)}}catch(r){if(L(t,r)===0)return null;throw r}}}function fn(n){if((n??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"stringToUnescape");if(!n.includes("%"))return n;{let e=B(t=>0);try{try{return globalThis.decodeURIComponent(n)}finally{R(e)}}catch(t){if(L(e,t)===0)return Xl(n);throw t}}}function Xl(n){let e,t,r,i="",o=0,a=0;for(;(a+2|0)<s(n).length;){e:{t:{r:{n:{if((Ue(n,a)|0)!==37)break e;if(e=vs(n,a),t=e<0?1:0,!t){if(e<194){if(e>=128)break n}else if(e>244)break n;r=0;break r}break t}r=1}t=r}if(t)break e;let c=e<128?1:e<224?2:e>=240?4:3,f=c!==1?e&127>>c:e;for(let u=1;u<c;u++){let m=vs(n,a+3*u|0);if(m<128||m>191){f=-1;break}f=f<<6|m&63}if(f>=0&&f<=1114111&&!(f>=55296&&f<=57343)&&!(c===3&&f<2048)&&!(c===4&&f<65536)){let u=a-o|0;i=(i??"")+(n.slice(o|0,(o|0)+(u|0))??"")+(Ce.ConvertFromUtf32(f)??""),o=a+3*c|0,a=o-1|0}break e}a=a+1|0}let l=s(n).length-o|0;return(i??"")+(n.slice(o|0,(o|0)+(l|0))??"")}var ue=class n{static $storageMap=null;static get Map(){return n.f(),n.$storageMap}static set Map(e){n.f(),n.$storageMap=e}static w1e=0;static get MaxCodeLength(){return n.f(),n.w1e}static set MaxCodeLength(e){n.f(),n.w1e=e}static Build(){let e=x(()=>t,r=>{t=p(r,t)}),t=new Gn;return t.m=Xe(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, [AwAUI.Platform]AwAUI.Platform.PhysicalKey>","System.Collections.Generic.KeyValuePair<System.String, [AwAUI.Platform]AwAUI.Platform.PhysicalKey>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),n.T0(1,"KeyA",e),n.T0(2,"KeyB",e),n.T0(3,"KeyC",e),n.T0(4,"KeyD",e),n.T0(5,"KeyE",e),n.T0(6,"KeyF",e),n.T0(7,"KeyG",e),n.T0(8,"KeyH",e),n.T0(9,"KeyI",e),n.T0(10,"KeyJ",e),n.T0(11,"KeyK",e),n.T0(12,"KeyL",e),n.T0(13,"KeyM",e),n.T0(14,"KeyN",e),n.T0(15,"KeyO",e),n.T0(16,"KeyP",e),n.T0(17,"KeyQ",e),n.T0(18,"KeyR",e),n.T0(19,"KeyS",e),n.T0(20,"KeyT",e),n.T0(21,"KeyU",e),n.T0(22,"KeyV",e),n.T0(23,"KeyW",e),n.T0(24,"KeyX",e),n.T0(25,"KeyY",e),n.T0(26,"KeyZ",e),n.T0(27,"Digit0",e),n.T0(28,"Digit1",e),n.T0(29,"Digit2",e),n.T0(30,"Digit3",e),n.T0(31,"Digit4",e),n.T0(32,"Digit5",e),n.T0(33,"Digit6",e),n.T0(34,"Digit7",e),n.T0(35,"Digit8",e),n.T0(36,"Digit9",e),n.T0(37,"Enter",e),n.T0(38,"Escape",e),n.T0(39,"Backspace",e),n.T0(40,"Tab",e),n.T0(41,"Space",e),n.T0(42,"Minus",e),n.T0(43,"Equal",e),n.T0(44,"BracketLeft",e),n.T0(45,"BracketRight",e),n.T0(46,"Backslash",e),n.T0(47,"Semicolon",e),n.T0(48,"Quote",e),n.T0(49,"Backquote",e),n.T0(50,"Comma",e),n.T0(51,"Period",e),n.T0(52,"Slash",e),n.T0(53,"CapsLock",e),n.T0(54,"F1",e),n.T0(55,"F2",e),n.T0(56,"F3",e),n.T0(57,"F4",e),n.T0(58,"F5",e),n.T0(59,"F6",e),n.T0(60,"F7",e),n.T0(61,"F8",e),n.T0(62,"F9",e),n.T0(63,"F10",e),n.T0(64,"F11",e),n.T0(65,"F12",e),n.T0(66,"Insert",e),n.T0(67,"Delete",e),n.T0(68,"Home",e),n.T0(69,"End",e),n.T0(70,"PageUp",e),n.T0(71,"PageDown",e),n.T0(72,"ArrowLeft",e),n.T0(73,"ArrowRight",e),n.T0(74,"ArrowUp",e),n.T0(75,"ArrowDown",e),n.T0(76,"ShiftLeft",e),n.T0(77,"ShiftRight",e),n.T0(78,"ControlLeft",e),n.T0(79,"ControlRight",e),n.T0(80,"AltLeft",e),n.T0(81,"AltRight",e),n.T0(82,"MetaLeft",e),n.T0(83,"MetaRight",e),n.T0(84,"ContextMenu",e),n.T0(85,"NumLock",e),n.T0(86,"Numpad0",e),n.T0(87,"Numpad1",e),n.T0(88,"Numpad2",e),n.T0(89,"Numpad3",e),n.T0(90,"Numpad4",e),n.T0(91,"Numpad5",e),n.T0(92,"Numpad6",e),n.T0(93,"Numpad7",e),n.T0(94,"Numpad8",e),n.T0(95,"Numpad9",e),n.T0(96,"NumpadAdd",e),n.T0(97,"NumpadSubtract",e),n.T0(98,"NumpadMultiply",e),n.T0(99,"NumpadDivide",e),n.T0(100,"NumpadDecimal",e),n.T0(101,"NumpadEnter",e),n.T0(102,"NumpadEqual",e),n.T0(103,"NumpadComma",e),n.T0(104,"IntlBackslash",e),n.T0(105,"IntlRo",e),n.T0(106,"IntlYen",e),n.T0(107,"PrintScreen",e),n.T0(108,"ScrollLock",e),n.T0(109,"Pause",e),n.T0(110,"F13",e),n.T0(111,"F14",e),n.T0(112,"F15",e),n.T0(113,"F16",e),n.T0(114,"F17",e),n.T0(115,"F18",e),n.T0(116,"F19",e),n.T0(117,"F20",e),n.T0(118,"F21",e),n.T0(119,"F22",e),n.T0(120,"F23",e),n.T0(121,"F24",e),n.T0(82,"OSLeft",e),n.T0(83,"OSRight",e),t.m}static ToPhysicalKey(e){let t;return!e||e.length>32?0:se(n.Map,e,x(()=>t,r=>{t=r|0}),0,"System.String")?t:0}static ToModifiers(e){let t=0;return e&1&&(t=1),e&2&&(t|=2),e&4&&(t|=4),e&8&&(t|=8),t}static ToKeyModifiers(e,t){let r=n.ToModifiers(e);return mn.IsAltGraphText(r,t,(e&16)!==0?1:0)?((r&6)===6?r&249:r&251)|16:r}static ToLogicalKey(e){if(!e||e.length>32)return null;for(let t=0;t<e.length;t++){let r=e.charCodeAt(t);if(r<32||r===127)return null}return e}static T0(e,t,r){rt(r.get().m,t,e,"System.String")}},Gn=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.DomKeyMap/<>c__DisplayClass2_0","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.DomKeyMap/<>c__DisplayClass2_0")}m=null;static j(e,t){return t??=new n,t.m=e.m,t}},mn=class n{static ImeProcessKeyCode=0;static ShouldForward(e,t){return!e&&(t|0)!==229?1:0}static ShouldPreventDefault(e,t,r,i,o,a){if(!n.ShouldForward(r,i)||n.IsAltGraphText(t,o,a))return 0;let l=(t&10)!==0?1:0;switch(e|0){case 58:case 65:case 3:case 18:case 22:case 24:return 0;case 9:case 10:return((!l||!(t&5))&&l)|0;case 37:case 38:case 39:case 40:case 66:case 67:case 68:case 69:case 70:case 71:case 72:case 73:case 74:case 75:case 101:return 1;default:return l}}static IsAltGraphText(e,t,r){return e&8||!r&&((e&6)!==6||(t??null)!==null&&t.length===1&&n.IsAsciiLetterOrDigit(t.charCodeAt(0)))?0:t!=="Dead"?n.IsPrintableKeyValue(t):1}static IsAsciiLetterOrDigit(e){return(e|0)>=97&&(e|0)<=122||(e|0)>=65&&(e|0)<=90||(e|0)>=48&&(e|0)<=57?1:0}static IsPrintableKeyValue(e){return(e??null)===null?0:e.length===1?!Ce.Q3t(e.charCodeAt(0))&&(Ce.Mpt(e.charCodeAt(0))|0)===0?1:0:e.length===2?Ce.Y3t(e.charCodeAt(0),e.charCodeAt(1)):0}};g(new URL("./AwAUI/Browser/DomKeyMap.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.DomKeyMap/<>c__DisplayClass2_0",Gn.prototype,Gn.j,[],!1]],[],[["[AwAUI.Browser]AwAUI.Browser.DomKeyMap",ue,[["Map","$storageMap",!1]]]],[],()=>{ue.f=()=>{ue.f=()=>{};try{ze(new URL("./AwAUI/Browser/DomKeyMap.js",import.meta.url).href,"[AwAUI.Browser]AwAUI.Browser.DomKeyMap",()=>{ue.Map=ue.Build()})}catch(n){let e=Ye("[AwAUI.Browser]AwAUI.Browser.DomKeyMap",n);throw ue.f=()=>{throw e},e}}});var z=class n{static CompositionEnd=0;static CompositionStart=0;static CompositionUpdate=0;static DeltaLine=0;static DeltaPage=0;static DeltaPixel=0;static DeviceMouse=0;static DevicePen=0;static DeviceTouch=0;static MaxCoordinate=0;static ModAlt=0;static ModAltGraph=0;static ModControl=0;static ModMeta=0;static ModShift=0;static PointerCancel=0;static PointerDown=0;static PointerEnter=0;static PointerLeave=0;static PointerMove=0;static PointerUp=0;static WheelLineStep=0;static IsFinite(e){return!Number.isNaN(e)&&Math.abs(e)!==1/0?1:0}static Sanitize(e,t,r,i){return n.IsFinite(e)?e<t?t:e>r?r:e:i}static ToTimeSpan(e){return!n.IsFinite(e)||e<=0?p(tt.Zero):(e>9e12&&(e=9e12),tt.FromTicks(_o(e*1e4)))}};var Gr=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.DomGestureSample","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.DomGestureSample")}int=0;Mb=0;ee=0;Yn=0;qi=0;cl=0;vy=0;Yp=0;zp=0;lnt=0;$backing$Scale=0;Wp=0;static j(e,t){return t??=new n,t.int=e.int,t.Mb=e.Mb,t.ee=e.ee,t.Yn=e.Yn,t.qi=e.qi,t.cl=e.cl,t.vy=e.vy,t.Yp=e.Yp,t.zp=e.zp,t.lnt=e.lnt,t.$backing$Scale=e.$backing$Scale,t.Wp=e.Wp,t}$fieldsEqual(e){return!(!w(this.ee,e.ee,"System.Int32")||!w(this.vy,e.vy,"System.Int32")||!w(this.qi,e.qi,"System.Double")||!w(this.cl,e.cl,"System.Double")||!w(this.zp,e.zp,"System.Double")||!w(this.Yp,e.Yp,"System.Double")||!w(this.$backing$Scale,e.$backing$Scale,"System.Double")||!w(this.Mb,e.Mb,"System.Double")||!w(this.lnt,e.lnt,"System.Double")||!w(this.int,e.int,"System.Double")||!w(this.Yn,e.Yn,"System.Int32")||!w(this.Wp,e.Wp,"System.Double"))}$hashCode(){return K(this.ee,"System.Int32")}static J(e,t,r,i,o,a,l,c,f,u,m,d){let h=new n;return h.nt(e,t,r,i,o,a,l,c,f,u,m,d),h}nt(e,t,r,i,o,a,l,c,f,u,m,d){this.ee=e|0,this.vy=t|0,this.qi=r,this.cl=i,this.zp=o,this.Yp=a,this.$backing$Scale=l,this.Mb=c,this.lnt=f,this.int=u,this.Yn=m|0,this.Wp=d}bt(){return this.ee}Rb(){return this.vy}Ms(){return this.qi}Ns(){return this.cl}PIt(){return this.zp}kIt(){return this.Yp}os(){return this.$backing$Scale}jat(){return this.Mb}dd0(){return this.lnt}S1e(){return this.int}an(){return this.Yn}wK(){return this.Wp}},Or=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.DomPointerSample","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.DomPointerSample")}gL=0;YI=0;dS=0;ee=0;Yn=0;qi=0;cl=0;$backing$PointerId=0;Db=0;Yp=0;zp=0;Wp=0;static j(e,t){return t??=new n,t.gL=e.gL,t.YI=e.YI,t.dS=e.dS,t.ee=e.ee,t.Yn=e.Yn,t.qi=e.qi,t.cl=e.cl,t.$backing$PointerId=e.$backing$PointerId,t.Db=e.Db,t.Yp=e.Yp,t.zp=e.zp,t.Wp=e.Wp,t}$fieldsEqual(e){return!(!w(this.ee,e.ee,"System.Int32")||!w(this.dS,e.dS,"System.Int32")||!w(this.$backing$PointerId,e.$backing$PointerId,"System.Int32")||!w(this.qi,e.qi,"System.Double")||!w(this.cl,e.cl,"System.Double")||!w(this.zp,e.zp,"System.Double")||!w(this.Yp,e.Yp,"System.Double")||!w(this.gL,e.gL,"System.Int32")||!w(this.YI,e.YI,"System.Int32")||!w(this.Db,e.Db,"System.Double")||!w(this.Yn,e.Yn,"System.Int32")||!w(this.Wp,e.Wp,"System.Double"))}$hashCode(){return K(this.ee,"System.Int32")}static J(e,t,r,i,o,a,l,c,f,u,m,d){let h=new n;return h.nt(e,t,r,i,o,a,l,c,f,u,m,d),h}nt(e,t,r,i,o,a,l,c,f,u,m,d){this.ee=e|0,this.dS=t|0,this.$backing$PointerId=r|0,this.qi=i,this.cl=o,this.zp=a,this.Yp=l,this.gL=c|0,this.YI=f|0,this.Db=u,this.Yn=m|0,this.Wp=d}bt(){return this.ee}cr(){return this.dS}c0(){return this.$backing$PointerId}Ms(){return this.qi}Ns(){return this.cl}PIt(){return this.zp}kIt(){return this.Yp}Zj(){return this.gL}mC(){return this.YI}sbt(){return this.Db}an(){return this.Yn}wK(){return this.Wp}},qr=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.DomWheelSample","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.DomWheelSample")}YI=0;WH=0;Fb=0;xb=0;rnt=0;Yn=0;qi=0;cl=0;Yp=0;zp=0;Wp=0;static j(e,t){return t??=new n,t.YI=e.YI,t.WH=e.WH,t.Fb=e.Fb,t.xb=e.xb,t.rnt=e.rnt,t.Yn=e.Yn,t.qi=e.qi,t.cl=e.cl,t.Yp=e.Yp,t.zp=e.zp,t.Wp=e.Wp,t}$fieldsEqual(e){return!(!w(this.qi,e.qi,"System.Double")||!w(this.cl,e.cl,"System.Double")||!w(this.zp,e.zp,"System.Double")||!w(this.Yp,e.Yp,"System.Double")||!w(this.Fb,e.Fb,"System.Double")||!w(this.xb,e.xb,"System.Double")||!w(this.WH,e.WH,"System.Int32")||!w(this.rnt,e.rnt,"System.Double")||!w(this.YI,e.YI,"System.Int32")||!w(this.Yn,e.Yn,"System.Int32")||!w(this.Wp,e.Wp,"System.Double"))}$hashCode(){return K(this.qi,"System.Double")}static J(e,t,r,i,o,a,l,c,f,u,m){let d=new n;return d.nt(e,t,r,i,o,a,l,c,f,u,m),d}nt(e,t,r,i,o,a,l,c,f,u,m){this.qi=e,this.cl=t,this.zp=r,this.Yp=i,this.Fb=o,this.xb=a,this.WH=l|0,this.rnt=c,this.YI=f|0,this.Yn=u|0,this.Wp=m}Ms(){return this.qi}Ns(){return this.cl}PIt(){return this.zp}kIt(){return this.Yp}Vj(){return this.Fb}Pj(){return this.xb}_jt(){return this.WH}Sd0(){return this.rnt}mC(){return this.YI}an(){return this.Yn}wK(){return this.Wp}},pn=class n{static TryTranslate(e,t,r){let i,o=n.ToButtons(e.get().mC()),a=n.ToButton(e.get().Zj());switch(e.get().bt()|0){case 0:i=0;break;case 1:i=1;break;case 3:i=3,a=0;break;case 4:i=4,a=0;break;case 5:i=5,a=0;break;case 2:a?i=o&a?0:1:i=2;break;default:return r.set(new Gt),0}switch(i){case 1:o&=~a&255;break;case 0:o|=a}let l=n.ToDevice(e.get().cr()),c=n.ToLogical(e.get().Ms(),e.get().Ns(),e.get().PIt(),e.get().kIt(),p(t)),f=globalThis.Math.fround(z.Sanitize(e.get().sbt(),0,1,o?.5:0));return r.set(Gt.loe(i,l,BigInt(e.get().c0()),c,a,o,ue.ToModifiers(e.get().an()),z.ToTimeSpan(e.get().wK()),f,0,0,0)),1}static gd0(e,t,r){let i,o,a=z.Sanitize(e.get().Vj(),-1e7,1e7,0),l=z.Sanitize(e.get().Pj(),-1e7,1e7,0);switch(e.get()._jt()|0){case 1:a*=40,l*=40;break;case 2:a*=t.rt()>0?t.rt():800,l*=t.ot()>0?t.ot():600;break}let c=globalThis.Math.fround(z.Sanitize(-a,-1e7,1e7,0)),f=globalThis.Math.fround(z.Sanitize(-l,-1e7,1e7,0)),u=n.ToLogical(e.get().Ms(),e.get().Ns(),e.get().PIt(),e.get().kIt(),p(t));switch(e.get()._jt()|0){case 1:i=1;break;case 2:i=2;break;default:i=0}if(n.IsPreciseWheel(e.get()._jt(),e.get().Sd0()))o=1;else if(i)o=0;else{let h=e.get().wK()-r.get();o=h>=0&&h<=80?1:0}let m=r,d=o?e.get().wK():-1/0;return m.set(d),Gt.CreateWheel(p(u),c,f,i,o,0,0,n.ToButtons(e.get().mC()),ue.ToModifiers(e.get().an()),z.ToTimeSpan(e.get().wK()),0,0n)}static IsPreciseWheel(e,t){if(e)return 0;if(!z.IsFinite(t)||t===0)return 1;{let r=W.IEEERemainder(t,120);return globalThis.Math.abs(r)>1e-6?1:0}}static ToLogical(e,t,r,i,o){let a=z.Sanitize(e,-1e7,1e7,0),l=z.Sanitize(t,-1e7,1e7,0);z.IsFinite(r)&&r>.001&&o.rt()>0&&(a*=o.rt()/r),z.IsFinite(i)&&i>.001&&o.ot()>0&&(l*=o.ot()/i);let c=z.Sanitize(a,-1e7,1e7,0),f=z.Sanitize(l,-1e7,1e7,0);return mr.J(globalThis.Math.fround(c),globalThis.Math.fround(f))}static ToDevice(e){switch(e|0){case 1:return 1;case 2:return 2;default:return 0}}static ToButton(e){switch(e|0){case 0:return 1;case 1:return 4;case 2:return 2;case 3:return 8;case 4:return 16;default:return 0}}static ToButtons(e){let t=0;return e&1&&(t=1),e&2&&(t|=2),e&4&&(t|=4),e&8&&(t|=8),e&16&&(t|=16),t}static TranslateGesture(e,t){let r,i=n.ToLogical(e.get().Ms(),e.get().Ns(),e.get().PIt(),e.get().kIt(),p(t)),o=ue.ToModifiers(e.get().an()),a=z.ToTimeSpan(e.get().wK());switch(e.get().Rb()|0){case 1:r=1;break;case 2:r=2;break;case 3:r=3;break;case 4:r=4;break;default:r=0}switch(e.get().bt()|0){case 1:return Ft.CreateRotate(r,p(i),globalThis.Math.fround(e.get().dd0()),globalThis.Math.fround(e.get().S1e()),o,p(a),2);case 2:return Ft.CreateSwipe(r,p(i),globalThis.Math.fround(e.get().jat()),globalThis.Math.fround(e.get().S1e()),o,p(a),0);case 3:return Ft.CreateSmartMagnify(p(i),o,p(a));default:return Ft.CreatePinch(r,p(i),globalThis.Math.fround(e.get().os()),globalThis.Math.fround(e.get().jat()),o,p(a),2)}}};g(new URL("./AwAUI/Browser/PointerTranslator.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.DomGestureSample",Gr.prototype,Gr.j,[],!1],["[AwAUI.Browser]AwAUI.Browser.DomPointerSample",Or.prototype,Or.j,[],!1],["[AwAUI.Browser]AwAUI.Browser.DomWheelSample",qr.prototype,qr.j,[],!1]],[],[],["../Platform/GestureInput.js","../Platform/Input.js","../Point.js","./DomKeyMap.js","./DomProtocol.js"],null);var Ae=class{m1e=null;h1e=null;tw(){return s(this).m1e}rSe(e){this.m1e=e}SetClientSize(e){}Rh0(){return 0}_Mt(){return 0}Mm0(){return 0}uSe(){return this.h1e}oSe(e){this.h1e=e}Fm0(){return 0}md0(){return 0}xm0(){return this.md0()?1:0}Xu0(){return 0}v8t(){return 0}SetModalBlocked(e){}Dispose(){this.Close()}nt(){}};function Zi(n,e,t,r){Wo(n),tn(Mo(n),e,t,r)}var ke=class n{static AllEffects=0;static DropKind=0;static EnterKind=0;static FilesFormat=null;static FormatSeparator=0;static HtmlFormat=null;static LeaveKind=0;static OverKind=0;static RecordSeparator=0;static TextFormat=null;static UriListFormat=null;static ParseFormats(e){if(!e)return ie("System.String[]",$l);let t=ae("System.Collections.Generic.List<System.String>|System.Collections.Generic.IReadOnlyList<System.String>",null),r=gn(ne("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),i=Oe(e,31,0);for(let o=0;o<s(i).length;o++){let a=C(i,o,!1);s(a).length&&k(r,a,"System.String")&&re(t,a)}return t}static FromEffectAllowed(e){switch(yr(e??"")){case"none":return 0;case"copy":return 1;case"copylink":return 5;case"copymove":return 3;case"link":return 4;case"linkmove":return 6;case"move":return 2;case"all":case"uninitialized":return n.AllEffects;default:return n.AllEffects}}static Sanitize(e,t){return e&t&n.AllEffects}static ToDropEffectName(e){return e&1?"copy":e&2?"move":e&4?"link":"none"}static ToModifiers(e){return e&31}static DecodeFormatOnly(e){let t=new hi,r=n.ParseFormats(e),i=typeof s(r).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator=="function"?r.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator():me(r);{let o=null;try{for(;typeof s(i).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():he(i);){let a=typeof s(i).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current():pe(i);Zi(t.dB(),a,ie("System.Byte[]",Kl),"System.String")}return t}catch(a){throw o=j(a),a}finally{(i??null)!==null&&(typeof i.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():fe(i)),o!==null&&H(o)}}}static DecodeDrop(e,t,r,i,o){let a=new hi;t&&a.LG(t),r&&a.Yt0(r);let l=n.ParseUriList(i);a.zt0(l);let c=n.ParseCustom(o),f=typeof s(c).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__System_2ECollections_2EGeneric_2EKeyValuePair_602_3Cstring_2Cstring_3E$GetEnumerator=="function"?c.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__System_2ECollections_2EGeneric_2EKeyValuePair_602_3Cstring_2Cstring_3E$GetEnumerator():me(c);{let u=null;try{for(;typeof s(f).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?f.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():he(f);){let m=pe(f);switch(ti(m)){case"text/plain":case"text/html":case"text/uri-list":case"Files":continue}Zi(a.dB(),ti(m),So(Io(),yo(m)),"System.String")}return a}catch(m){throw u=j(m),m}finally{(f??null)!==null&&(typeof f.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?f.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():fe(f)),u!==null&&H(u)}}}static ParseUriList(e){let t=x(()=>r,a=>{r=a}),r;if(!e)return ie("System.Uri[]",Ql);let i=ae("System.Collections.Generic.List<System.Uri>",null),o=Oe(e,10,0);for(let a=0;a<s(o).length;a++){let l=pt(C(o,a,!1));s(l).length&&l.charCodeAt(0)!==35&&Ss(l,1,t)&&!nt(xs(r),"file",5)&&re(i,r)}return i}static ParseCustom(e){let t,r,i=ae("System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<System.String, System.String>>","System.Collections.Generic.KeyValuePair<System.String, System.String>");if(!e)return i;let o=Oe(e,10,0);for(let a=0;a<s(o).length;a++){let l=C(o,a,!1);if(!s(l).length)continue;let c=Qt(l,31);if((c|0)>0){{let f=B(u=>v(u,"System.FormatException")!==null?0:-1);try{try{t=fn(Ee(l,0,c)),r=fn(vr(l,c+1|0))}finally{R(f)}}catch(u){if(L(f,u)===0)continue;throw u}}s(t).length&&re(i,ho(t,r))}}return i}};g(new URL("./AwAUI/Browser/BrowserDragCodec.js",import.meta.url).href,[],[],[["[AwAUI.Browser]AwAUI.Browser.BrowserDragCodec",ke,[["AllEffects","AllEffects",!1]]]],["../Platform/DragDrop.js"],()=>{(()=>{try{ze(new URL("./AwAUI/Browser/BrowserDragCodec.js",import.meta.url).href,"[AwAUI.Browser]AwAUI.Browser.BrowserDragCodec",()=>{ke.AllEffects=7})}catch(n){throw Ye("[AwAUI.Browser]AwAUI.Browser.BrowserDragCodec",n)}})()});function $l(n){return xe(D(null,n,"System.String",null),["System.Collections.Generic.IReadOnlyList<System.String>"])}function Kl(n){return D(V(Uint8Array),n,"System.Byte",null)}function Ql(n){return D(null,n,"System.Uri",null)}var On=class n extends mi{constructor(e){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserNativeViewHostManager","[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserNativeViewHostManager"),this._slots=Zt("System.Collections.Generic.Dictionary<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserNativeViewSlot>","System.Collections.Generic.KeyValuePair<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserNativeViewSlot>"),mi.prototype.nt.call(this),this._window=e}qjt=!1;_slots=null;_window=null;BeginLayoutTransaction(){this.qjt=!0}EndLayoutTransaction(){if(this.qjt&&(this.qjt=!1,!!s(this._window).I1e())){let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{ms(s(this._window).Nh())}finally{R(e)}}catch(t){if(L(e,t)!==0)throw t}}}HandleFocus(e,t){let r;se(s(this)._slots,e,x(()=>r,i=>{r=i}),null,"System.Int32")&&(t?s(r).tw()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EINativeViewSlotEvents$OnNativeFocused():s(r).tw()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EINativeViewSlotEvents$OnNativeBlurred())}};g(new URL("./AwAUI/Browser/BrowserNativeViewHost.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserNativeViewHostManager",On.prototype,null,[],!1]],[],[],["../Platform/NativeViewHost.js"],null);var qn=class{ToString(){return s(this.PI()).length<=0?this.Ot():this.PI()}nt(){}},kn=class{ToString(){return s(this.PI()).length<=0?this.Ot():this.PI()}nt(){}},Nn=class{nt(){}};var Wn=class{static FieldSeparator=0;static RecordSeparator=0;static Parse(e){let t=x(()=>i,u=>{i=u|0}),r=x(()=>o,u=>{o=u}),i,o,a,l,c=ae("System.Collections.Generic.List<[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry>","[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry");if(!e)return c;let f=Oe(e,10,0);for(let u=0;u<s(f).length;u++){let m=C(f,u,!1);if(!s(m).length)continue;let d=Oe(m,31,0);if(s(d).length>=5&&Po(C(d,0,!1),7,te("System.Globalization.CultureInfo|System.IFormatProvider"),t)&&(i|0)>0){let h=Bo(C(d,2,!1),7,te("System.Globalization.CultureInfo|System.IFormatProvider"),r)?o:-1n;{let y=B(b=>v(b,"System.FormatException")!==null?0:-1);try{try{a=fn(C(d,1,!1)),l=fn(C(d,3,!1))}finally{R(y)}}catch(b){if(L(y,b)===0)continue;throw b}}re(c,st.J(i,a,h,l,C(d,4,!1)==="1",C(d,4,!1)==="directory"))}}return c}},st=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.BrowserStorageEntry")}jV=0;ent=!1;De=null;$backing$Size=0n;Sn=null;snt=!1;static j(e,t){return t??=new n,t.jV=e.jV,t.ent=e.ent,t.De=e.De,t.$backing$Size=e.$backing$Size,t.Sn=e.Sn,t.snt=e.snt,t}$fieldsEqual(e){return!(!w(this.jV,e.jV,"System.Int32")||!w(this.De,e.De,"System.String")||!w(this.$backing$Size,e.$backing$Size,"System.Int64")||!w(this.Sn,e.Sn,"System.String")||!w(this.snt,e.snt,"System.Boolean")||!w(this.ent,e.ent,"System.Boolean"))}$hashCode(){return K(this.jV,"System.Int32")}static J(e,t,r,i,o,a){let l=new n;return l.nt(e,t,r,i,o,a),l}nt(e,t,r,i,o,a){this.jV=e|0,this.De=t??"",this.$backing$Size=r,this.Sn=i??"",this.snt=!!o,this.ent=!!a}Nh(){return this.jV}Ot(){return this.De}Ye(){return this.$backing$Size}kt(){return this.Sn}ad0(){return this.snt}A1e(){return this.ent}};g(new URL("./AwAUI/Browser/BrowserStorageCodec.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry",st.prototype,st.j,["$backing$Size"],!1]],[],[],[],null);var Mn=class n extends qn{constructor(e){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFile","[AwAUI.Platform]AwAUI.Platform.StorageFile","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserStorageFile"),qn.prototype.nt.call(this),this._handle=e.get().Nh()|0,this.c1e=e.get().Ot();let t=Jt(e.get().kt())?null:e.get().kt();this.pet=t,this.mW=!!e.get().ad0(),this._size=e.get().Ye()}pet=null;_handle=0;c1e=null;_size=0n;mW=!1;Ot(){return this.c1e}PI(){return""}$objectString(){return this.ToString()}},kr=class n extends kn{constructor(e){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFolder","[AwAUI.Platform]AwAUI.Platform.StorageFolder","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserStorageFolder",["entry"]);let t=p(e);this.entry=p(t,this.entry),kn.prototype.nt.call(this)}ds=null;entry=new st;Ot(){return this.entry.Ot()}PI(){return""}$objectString(){return this.ToString()}},wt=class n extends Nn{constructor(){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider","[AwAUI.Platform]AwAUI.Platform.StorageProvider","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserStorageProvider"),Nn.prototype.nt.call(this)}static MaxFileBytes=0n;static Parse(e){let t=x(()=>r,l=>{r=p(l,r)}),r=new st;if(!e)return ie("[AwAUI.Platform]AwAUI.Platform.StorageFile[]",Jl);let i=Wn.Parse(e),o=pr(F(i),"System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.StorageFile>",null),a=me(i);{let l=null;try{for(;typeof s(a).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?a.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():he(a);)r=p(pe(a),r),r.A1e()||re(o,new Mn(t));return o}catch(c){throw l=j(c),c}finally{(a??null)!==null&&(typeof a.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?a.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():fe(a)),l!==null&&H(l)}}}static ReadDrop(e,t){let r=x(()=>i,c=>{i=p(c,i)}),i=new st;if(!t)return;let o=ae("System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.StorageFile>",null),a=ae("System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.StorageFolder>",null),l=me(Wn.Parse(t));{let c=null;try{for(;typeof s(l).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?l.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():he(l);)i=p(pe(l),i),i.A1e()?re(a,new kr(p(i))):re(o,new Mn(r))}catch(f){throw c=j(f),f}finally{(l??null)!==null&&(typeof l.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?l.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():fe(l)),c!==null&&H(c)}}s(e).Jt0(o),e.Kt0(a)}};g(new URL("./AwAUI/Browser/BrowserStorageProvider.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFile",Mn.prototype,null,["_size"],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFolder",kr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider",wt.prototype,null,[],!1]],[],[],["../Platform/StorageProvider.js","./BrowserStorageCodec.js"],null);function Jl(n){return D(null,n,"[AwAUI.Platform]AwAUI.Platform.StorageFile",null)}var zn=class n extends Ot{constructor(){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard","[AwAUI.Platform]AwAUI.Platform.Clipboard","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserClipboard"),Ot.prototype.nt.call(this)}static MaxImagePixels=0n;Ad0=null;Pasted=null;ma0(){return _t(function*(){{let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let t=De(Le(Xi(),1));if(!Ge(t)){let i=t;R(e);try{yield i}finally{Lt(e,e)}}let r=Fe(t);return r?Ot.LimitLength(r,16777216):null}finally{R(e)}}catch(t){if(L(e,t)===0)return null;throw t}}}.call(this),"System.Threading.Tasks.Task<System.String>")}T5t(e){return _t(function*(){if((e??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"text");{let t=B(r=>{try{if((()=>{let i=v(r,"System.Exception");return i!==null&&v(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let r=De(Le($i(Ot.LimitLength(e,16777216)),1));if(!Ge(r)){let i=r;R(t);try{yield i}finally{Lt(t,t)}}return!!Fe(r)}finally{R(t)}}catch(r){if(L(t,r)===0)return!1;throw r}}}.call(this),"System.Threading.Tasks.Task<System.Boolean>")}cd0(){return this.Ad0}RaisePasted(e,t){let r=this.Pasted;return(r??null)===null?0:(r(e,t),1)}},Nr=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<GetTextAsync>d__3","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.BrowserClipboard/<GetTextAsync>d__3")}ln=null;$builder=null;ze=0;static j(e,t){return t??=new n,t.ln=e.ln,t.$builder=e.$builder,t.ze=e.ze,t}$fieldsEqual(e){return!(!w(this.ze,e.ze,"System.Int32")||!w(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.String>")||!w(this.ln,e.ln,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<System.String>"))}$hashCode(){return K(this.ze,"System.Int32")}MoveNext(){let e,t,r=this.ze;{let i=B(o=>1);try{try{{let o=B(a=>{try{if((()=>{let l=v(a,"System.Exception");return l!==null&&v(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){if(t=De(Le(Xi(),1)),!Ge(t)){this.ze=0,this.ln=t,Ut(Q(J(this,null,()=>this,l=>{p(l,this)}),"$builder",l=>J(l,"$builder",()=>l.get().$builder,c=>{l.get().$builder=c}),!0),x(()=>t,l=>{t=l}),this,l=>l.MoveNext());return}}else t=this.ln,this.ln=null,this.ze=-1;let a=Fe(t);e=a?Ot.LimitLength(a,16777216):null}finally{R(o)}}catch(a){if(L(o,a)===0)e=null;else throw a}}}finally{R(i)}}catch(o){if(L(i,o)===1){let l=o;this.ze=-2,Rt(this.$builder,l);return}else throw o}}this.ze=-2,Tt(this.$builder,e)}},Wr=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<SetTextAsync>d__4","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.BrowserClipboard/<SetTextAsync>d__4")}ln=null;$builder=null;ze=0;text=null;static j(e,t){return t??=new n,t.ln=e.ln,t.$builder=e.$builder,t.ze=e.ze,t.text=e.text,t}$fieldsEqual(e){return!(!w(this.ze,e.ze,"System.Int32")||!w(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Boolean>")||!w(this.text,e.text,"System.String")||!w(this.ln,e.ln,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<System.Boolean>"))}$hashCode(){return K(this.ze,"System.Int32")}MoveNext(){let e,t,r=this.ze;{let i=B(o=>1);try{try{if(r&&(this.text??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"text");{let o=B(a=>{try{if((()=>{let l=v(a,"System.Exception");return l!==null&&v(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){if(t=De(Le($i(Ot.LimitLength(this.text,16777216)),1)),!Ge(t)){this.ze=0,this.ln=t,Ut(Q(J(this,null,()=>this,a=>{p(a,this)}),"$builder",a=>J(a,"$builder",()=>a.get().$builder,l=>{a.get().$builder=l}),!0),x(()=>t,a=>{t=a}),this,a=>a.MoveNext());return}}else t=this.ln,this.ln=null,this.ze=-1;e=Fe(t)}finally{R(o)}}catch(a){if(L(o,a)===0)e=0;else throw a}}}finally{R(i)}}catch(o){if(L(i,o)===1){let l=o;this.ze=-2,Rt(this.$builder,l);return}else throw o}}this.ze=-2,Tt(Q(J(this,null,()=>this,i=>{p(i,this)}),"$builder",i=>J(i,"$builder",()=>i.get().$builder,o=>{i.get().$builder=o}),!0),!!e)}},jn=class n extends di{constructor(e,t){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserTextInput","[AwAUI.Platform]AwAUI.Platform.TextInputMethod","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserTextInput"),di.prototype.nt.call(this),this._owner=e,this.$jt=t}CompositionChanged=null;wN=!1;_owner=null;$jt=null;CEt(){return 1}OnClientChanged(e,t){s(this.$jt).Io()&&this.ResetComposition(),(t??null)===null&&this.wN&&this.Hide()}NotifyStateChanged(){let e=this.oV();(e??null)!==null&&this.SetCaretRect(p(e.ZTt()))}ResetComposition(){s(this._owner).gI()||(ns(s(this._owner).Nh()),s(this.$jt).Reset())}Show(){s(this._owner).gI()||(this.wN=!0,ji(s(this._owner).Nh(),!0),ts(s(this._owner).Nh()))}Hide(){s(this._owner).gI()||(this.wN=!1,ji(s(this._owner).Nh(),!1))}SetCaretRect(e){if(!s(this._owner).gI()){let t=s(this._owner).Nh(),r=e.ut(),i=e.ht(),o=e.rt(),a=e.ot();rs(t,r,i,o,a)}}OnComposition(e){let t,r;(o=>{try{return r=no(this.CompositionChanged,!1,!1,!1,o),t=p(e.get()),s(r)(ve.us(t))}catch(a){if(a===o)return null;throw a}})({});let i=this.oV();if((i??null)!==null)switch(e.get().bt()|0){case 1:{let o=e.get().ve(),a=it.J(e.get().Cc(),e.get().Km());i._Tt(o,a);break}case 2:if(!s(e.get().ve()).length){let a=new it;i._Tt("",a)}}}};g(new URL("./AwAUI/Browser/BrowserTextInput.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard",zn.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<GetTextAsync>d__3",Nr.prototype,Nr.j,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<SetTextAsync>d__4",Wr.prototype,Wr.j,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserTextInput",jn.prototype,null,[],!1]],[],[],["../Platform/Clipboard.js","../Platform/TextInput.js","./TextComposition.js"],null);var Mr=class{static ComputePwaTitleBarInsets(e,t,r,i,o,a){if(!e||o<=0||a<=0||t<=0)return ce.r0();let l=globalThis.Math.fround(W.ye(0,r)),c=globalThis.Math.fround(W.ye(0,i+a)),f=globalThis.Math.fround(W.ye(0,t-(r+o)));return ce.X2t(l,c,f,0)}};g(new URL("./AwAUI/Browser/BrowserWindowChromeLogic.js",import.meta.url).href,[],[],[],["../Platform/WindowLifecycle.js"],null);var Ne=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.CanvasMetrics","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.CanvasMetrics>","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.CanvasMetrics")}static MaxLogicalDimension=0;static MaxPixelArea=0n;static MaxPixelDimension=0;static MaxScale=0;static MinScale=0;_st=new wn;tnt=new Te;$backing$Scale=0;static j(e,t){return t??=new n,t._st=p(e._st,t._st),t.tnt=p(e.tnt,t.tnt),t.$backing$Scale=e.$backing$Scale,t}static J(e,t,r){let i=new n;return i.nt(e,t,r),i}nt(e,t,r){this._st=p(e,this._st),this.$backing$Scale=t,this.tnt=p(r,this.tnt)}iR(){return p(this._st)}os(){return this.$backing$Scale}xV(){return p(this.tnt)}static Compute(e,t,r,i,o){let a,l,c=z.Sanitize(r,.25,8,1),f=z.Sanitize(e,0,1e6,0),u=z.Sanitize(t,0,1e6,0);if(globalThis.Math.fround(f)<=0&&(f=0),globalThis.Math.fround(u)<=0&&(u=0),z.IsFinite(i)&&z.IsFinite(o)&&f>0&&u>0&&n.Agrees(i,f*c)&&n.Agrees(o,u*c)?(a=W.vo(i),l=W.vo(o)):(a=W.vo(f*c),l=W.vo(u*c)),f>0&&a<1&&(a=1),u>0&&l<1&&(l=1),f<=0||u<=0)return n.J(wn.J(globalThis.Math.fround(f),globalThis.Math.fround(u)),c,Te.J(0,0));let m=1;if(a>16384&&(m=W.E0(m,16384/a)),l>16384&&(m=W.E0(m,16384/l)),a*l*m*m>33554432&&(m=W.E0(m,globalThis.Math.sqrt(33554432/(a*l)))),m<1){let d=a*m;a=W.ye(1,globalThis.Math.floor(d));let h=l*m;l=W.ye(1,globalThis.Math.floor(h)),c*=m}return n.J(wn.J(globalThis.Math.fround(f),globalThis.Math.fround(u)),c,Te.J(globalThis.Math.min(globalThis.Math.max(a,-2147483648),2147483647)|0,globalThis.Math.min(globalThis.Math.max(l,-2147483648),2147483647)|0))}static Agrees(e,t){if(e>=1){let r=e-t;return globalThis.Math.abs(r)<=W.ye(2,t*.01)?1:0}else return 0}s1e(e){return wn.op_Equality(this.iR(),e.iR())&&To(this.os(),e.os())?Te.op_Equality(this.xV(),e.xV()):0}Equals(e){let t=new n,r=v(e,"[AwAUI.Browser]AwAUI.Browser.CanvasMetrics");return r!==null&&(t=Z(r,"[AwAUI.Browser]AwAUI.Browser.CanvasMetrics",!0),1)?this.s1e(p(t)):0}GetHashCode(){let t=this.iR().GetHashCode(),r=this.os(),i=ao(r),o=this.xV();return At.Qp0(t,i,o.GetHashCode())}static op_Equality(e,t){return e.s1e(p(t))}ToString(){let e=D(null,3,"System.Object",[Re("[AwAUI.Foundation]AwAUI.Size",this.iR(),!0),Re("System.Double",this.os(),!0),Re("[AwAUI.Foundation]AwAUI.PixelSize",this.xV(),!0)]);return fo.Invariant(mo.Create("{0} @{1} → {2}",e))}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$objectString(){return this.ToString()}zt(e){return this.Equals(e)}Ft(){return this.GetHashCode()}};g(new URL("./AwAUI/Browser/CanvasMetrics.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.CanvasMetrics",Ne.prototype,Ne.j,[],!1]],[],[],["../HashCodeCompat.js","../Pixels.js","../Size.js","./DomProtocol.js"],null);var zr=class{static Copy(e){let t=Pt(s(e).rt(),4),r=D(V(Uint8Array),Pt(t,e.ot()),"System.Byte",null);for(let i=0;i<(s(e).ot()|0);i++)ur(s(e).GetRow(i),Ht(r,Math.imul(i,t),t,null));return r}};var Hn=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.FrameScheduler","System.Object"],n.prototype,null,"AwAUI.Browser.FrameScheduler"),this.nnt=-1/0,this.wE=!0}f1e=!1;$backing$CallbacksReceived=0n;y1e=!1;p1e=!1;$backing$FramesDelivered=0n;wE=!1;nnt=0;d1e(){return this.p1e}Xjt(e){this.p1e=!!e}Zjt(){return this.f1e}bxt(e){this.f1e=!!e}PQ(){return this.wE}hd0(e){this.wE=!!e}O4(){return this.y1e}Id0(e){this.y1e=!!e}wd0(){return this.$backing$CallbacksReceived}fd0(e){this.$backing$CallbacksReceived=e}yd0(){return this.$backing$FramesDelivered}pd0(e){this.$backing$FramesDelivered=e}Request(){return this.Xjt(1),this.TrySchedule()}OnAnimationFrame(e,t){return this.fd0(BigInt.asIntN(64,this.wd0()+1n)),this.bxt(0),t.set(tt.Zero),this.O4()||!this.PQ()||!this.d1e()?0:(this.Xjt(0),z.IsFinite(e)||(e=this.nnt>0?this.nnt:0),e<this.nnt&&(e=this.nnt),this.nnt=e,t.set(z.ToTimeSpan(e)),this.pd0(BigInt.asIntN(64,this.yd0()+1n)),1)}SetVisible(e){return(e|0)===(this.PQ()|0)?0:(this.hd0(e),e?this.TrySchedule()?1:0:this.Zjt()?(this.bxt(0),2):0)}Close(){this.Id0(1),this.Xjt(0);let e=this.Zjt();return this.bxt(0),e}TrySchedule(){return this.O4()||!this.PQ()||this.Zjt()||!this.d1e()?0:(this.bxt(1),1)}};g(new URL("./AwAUI/Browser/FrameScheduler.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.FrameScheduler",Hn.prototype,null,["$backing$CallbacksReceived","$backing$FramesDelivered"],!1]],[],[],["./DomProtocol.js"],null);var jr=class{static ToCss(e){switch(e|0){case 1:return"text";case 2:return"pointer";case 3:return"crosshair";case 4:return"ew-resize";case 5:return"ns-resize";case 9:return"nwse-resize";case 10:return"nesw-resize";case 6:return"wait";case 7:return"not-allowed";case 8:return"none";case 11:return"move";default:return"default"}}},Hr=class n{static UnpremultiplyRgba(e,t){if((ye(t)|0)<(ye(e)|0))throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Destination is too small.",null,"destination");let r=ye(e)&-4;for(let i=0;i<r;i=i+4|0){let o=$(e,i+3|0).get();switch(o|0){case 255:{let a=$(t,i),l=$(e,i).get();a.set(l|0);let c=$(t,i+1|0),f=$(e,i+1|0).get();c.set(f|0);let u=$(t,i+2|0),m=$(e,i+2|0).get();u.set(m|0),$(t,i+3|0).set(255);break}case 0:$(t,i).set(0),$(t,i+1|0).set(0),$(t,i+2|0).set(0),$(t,i+3|0).set(0);break;default:{let a=o>>1,l=$(t,i),c=n.Unpremultiply($(e,i).get(),o,a);l.set(c);let f=$(t,i+1|0),u=n.Unpremultiply($(e,i+1|0).get(),o,a);f.set(u);let m=$(t,i+2|0),d=n.Unpremultiply($(e,i+2|0).get(),o,a);m.set(d),$(t,i+3|0).set(o|0)}}}}static Unpremultiply(e,t,r){let i=Ro(e*255+r|0,t);return i<=255?i&255:255}};var hn=class{static FirstLocaleHint(e){return(e??null)===null||((typeof e.Xt=="function"?e.Xt():F(e))|0)<=0||Jt(typeof e.Ce=="function"?e.Ce(0):q(e,0))?null:typeof e.Ce=="function"?e.Ce(0):q(e,0)}static InputModeFor(e){if(e.get().gC())switch(e.get().gC()|0){case 1:return"none";case 3:return"decimal";case 4:return"numeric";case 5:return"tel";case 6:return"search";case 7:return"email";case 8:return"url";default:return"text"}if(e.get().i5t())return"text";switch(e.get().QTt()|0){case 2:return"numeric";case 3:return"email";case 4:return"url";case 5:return"search";case 6:return"tel";default:return"text"}}static EnterKeyHintFor(e){switch(e.get().l5t()|0){case 1:return"done";case 2:return"go";case 3:return"next";case 4:return"previous";case 5:return"enter";case 6:return"search";case 7:return"send";default:return null}}};var Vn=class n extends Ae{constructor(e,t,r,i,o){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindow","[AwAUI.Browser]AwAUI.Browser.ITextInputSink","[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface","[AwAUI.Platform]AwAUI.Platform.WindowImpl","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserWindow",["_metrics","_safeArea","_titleBarColor","_titleBarInsets"]),this.unt=new Hn,this._lastPreciseWheelMs=-1/0,this.Ast="default",this.LIt=!0,Ae.prototype.nt.call(this),this.sI=e,this.jV=t|0,this.Ud0=r,this.Jf=i;let a=o.get().hc();this._metrics=p(a,this._metrics),this.Txt=!!o.get().Cm();let l=this.unt,c=o.get().PQ();s(l).SetVisible(c),this.x0=new Vr(this),this.v2=new un(this),this.Ca=new jn(this,this.v2);let f=this.Ca,u=jt(this,Es,"[AwAUI.Browser]AwAUI.Browser.BrowserWindow::<.ctor>b__20_0|32/0/1/void<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>|","System.Action<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>",2,1);s(f).add_ClientChanged(u);{let m=B(d=>{try{if((()=>{let h=v(d,"System.Exception");return h!==null&&v(h,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{this.LIt=!!Ma();let d=za()?3:0;this.OIt=d;let h=this.ReadSafeArea();this._safeArea=p(h,this._safeArea);let y=n.ReadPwaTitleBarInsets();this._titleBarInsets=p(y,this._titleBarInsets)}finally{R(m)}}catch(d){if(L(m,d)===0){this.LIt=!0,this.OIt=0;let y=ce.r0();this._safeArea=p(y,this._safeArea);let b=ce.r0();this._titleBarInsets=p(b,this._titleBarInsets)}else throw d}}}Ud0=null;Cd0=null;jV=0;bd0=0;$backing$PresentCount=0n;g1e=0;S0t=null;U1e=!1;LIt=!1;Txt=!1;wo=!1;v2=null;Ast=null;Iu=!1;_lastPreciseWheelMs=0;C1e=0;_metrics=new Ne;tHt=null;Jf=null;sI=null;_safeArea=new ce;unt=null;eHt=0;x0=null;Ca=null;RB0=0;_titleBarColor=null;_titleBarInsets=new ce;OIt=0;Nh(){return s(this).jV}I1e(){return this.wo?0:this.Nh()}rv(){return this.x0}iR(){return this._metrics.iR()}P9(){return this._metrics.os()}tF(){return s(this).Ca}Cv(){return s(this.sI).Cv()}fxt(){return s(this.sI).fxt()}yxt(){return s(this.sI).yxt()}pEt(){if(!this.U1e){this.U1e=!0;let e=Fn.TryCreate(this.Nh());this.S0t=e}return this.S0t}ih0(){return this.OIt}Activate(){if(!this.wo){let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{ja(this.Nh())}finally{R(e)}}catch(t){if(L(e,t)!==0)throw t}}}D8t(){return p(this._safeArea)}v6t(){return p(this._titleBarInsets)}PS(){return 393216|(this.Txt?512:0)|(ce.op_Inequality(p(this._titleBarInsets),ce.r0())?32768:0)}gI(){return this.wo}b1e(e){s(this).Cd0=e}Td0(e){this.bd0=e}Bd0(){return this.g1e}Ed0(e){this.g1e=e}Md0(){return this.$backing$PresentCount}Fd0(e){this.$backing$PresentCount=e}Show(){}Close(){if(!this.wo){let e=this.tw();if((e??null)!==null&&(e.wh0()|0)===0)return;this.wo=!0,s(this.unt).Close()&&Mi(this.Nh()),s(this.v2).Reset();let t=this.S0t;(t??null)===null||t.Dispose();let r=this.Nh(),i=s(this.Jf).xd0();qa(r,!!i),s(this.sI).Remove(this),this.tw()?.fh0(),s(this.x0).Dispose()}}SetCursor(e){if(!this.wo){let t=jr.ToCss(e);(t??null)!==(this.Ast??null)&&(this.Ast=t,Na(this.Nh(),t))}}RequestFrame(){if(!this.wo)if(s(s(this.sI).Vl()).fn())s(this.unt).Request()&&Fr(this.Nh());else{let e=s(this.sI).Vl(),t=jt(this,Us,"[AwAUI.Platform]AwAUI.Platform.WindowImpl::RequestFrame|32/0/0/void|","System.Action",1,0);s(e).Gl(t)}}GetFeature(){let e=v(this,"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface");if(e!==null)return e;let t=v(n.prototype.tF.call(this),"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface");return t!==null?t:null}vd0(){let e=v(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface");if(e!==null)return e;let t=v(n.prototype.tF.call(this),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface");return t!==null?t:null}Rd0(){let e=v(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink");if(e!==null)return e;let t=v(n.prototype.tF.call(this),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink");return t!==null?t:null}Dd0(){let e=v(this,"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface");if(e!==null)return e;let t=v(n.prototype.tF.call(this),"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface");return t!==null?t:null}qo0(){let e=v(this,"[AwAUI.Platform]AwAUI.Platform.DragSource");if(e!==null)return e;let t=v(n.prototype.tF.call(this),"[AwAUI.Platform]AwAUI.Platform.DragSource");return t!==null?t:null}Rm0(){let e=v(this,"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference");return e!==null?e:v(n.prototype.tF.call(this),"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference")??Z(v(s(this.sI).sHt(),"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference"),"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference",!1)}Eo0(){let e=v(this,"[AwAUI.Platform]AwAUI.Platform.IPlatformClock");if(e!==null)return e;let t=v(n.prototype.tF.call(this),"[AwAUI.Platform]AwAUI.Platform.IPlatformClock");return t!==null?t:null}zwe(){let e=v(this,"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference");return e!==null?e:v(n.prototype.tF.call(this),"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference")??Z(v(s(this.sI).sHt(),"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference"),"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference",!1)}xh0(){let e=v(this,"[AwAUI.Platform]AwAUI.Platform.IWindowChrome");if(e!==null)return e;let t=v(n.prototype.tF.call(this),"[AwAUI.Platform]AwAUI.Platform.IWindowChrome");return t!==null?t:null}sh0(){let e=v(this,"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager");if(e!==null)return e;let t=v(n.prototype.tF.call(this),"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager");if(t!==null)return t;if(!this.wo){let r=this.tHt;if((r??null)===null){let i=new On(this);this.tHt=i,r=i}return Z(v(r,"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager"),"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager",!1)}return null}HandleNativeViewFocus(e,t){s(this).wo||s(this).tHt?.HandleFocus(e,t)}oV(){return s(n.prototype.tF.call(this)).oV()}EnsureSoftwarePresentation(){let e;if(!this.eHt){{let t=B(r=>{try{if((()=>{let i=v(r,"System.Exception");return i!==null&&v(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let r=this.Nh(),i=this.Txt;e=Wa(r,!!i)}finally{R(t)}}catch(r){if(L(t,r)===0)e=0;else throw r}}this.eHt=e?1:-1}return(this.eHt|0)>0?1:0}Present(e){let t;if(!this.wo&&!(s(this.Jf).T1e()&&!this.EnsureSoftwarePresentation())){let r=e;this.Txt&&(r=s(this.x0).Unpremultiplied(e));let i=this.Nh(),o=zr.Copy(r),a=s(r).rt(),l=s(r).ot();this.Td0(t=ka(i,o,a,l)),this.Ed0(this.Bd0()+t),this.Fd0(BigInt.asIntN(64,this.Md0()+1n))}}HandleAnimationFrame(e){let t=new tt;s(s(this).unt).OnAnimationFrame(e,x(()=>t,r=>{t=p(r,t)}))&&Ae.prototype.tw.call(this)?.ph0(p(t))}HandleResize(e,t,r,i,o){let a=new Ne;if(!s(this).wo&&(n.prototype.RefreshSafeArea.call(this),a=p(Ne.Compute(e,t,r,i,o),a),!Ne.op_Equality(p(a),p(s(this)._metrics)))){let l=p(a);gr(s(this),"_metrics",l),this.tw()?.dh0(a.iR(),a.os()),this.RequestFrame()}}HandlePointer(e){let t=x(()=>r,i=>{r=p(i,r)}),r=new Gt;!s(this).wo&&pn.TryTranslate(e,p(this.iR()),t)&&Ae.prototype.tw.call(this)?.vSe(t)}HandleWheel(e){let t=new Gt;s(this).wo||(t=p(pn.gd0(e,p(s(this).iR()),Q(this,"_lastPreciseWheelMs",Zl)),t),this.tw()?.vSe(x(()=>t,r=>{t=p(r,t)})))}HandleGesture(e){let t=new Ft;s(this).wo||(t=p(pn.TranslateGesture(e,p(s(this).iR())),t),v(this.tw(),"[AwAUI.Platform]AwAUI.Platform.IWindowGestureEvents")?.Sh0(x(()=>t,r=>{t=p(r,t)})))}HandleDrag(e,t,r,i,o,a,l,c,f,u,m){let d,h;if(s(this).wo)return"none";let y=v(Ae.prototype.tw.call(this),"[AwAUI.Platform]AwAUI.Platform.IWindowDragDropEvents");if(y===null)return"none";switch(e|0){case 2:return y.mh0(),"none";case 3:d=ke.DecodeDrop(a,l,c,f,u);break;default:d=ke.DecodeFormatOnly(a)}(e|0)===3&&wt.ReadDrop(d,m);let b=ke.FromEffectAllowed(i),I=new Jo(d,mr.J(globalThis.Math.fround(t),globalThis.Math.fround(r)),b,ke.ToModifiers(o));switch(e|0){case 0:h=y.ch0(I);break;case 1:h=y.hh0(I);break;case 3:h=y.Ih0(I);break;default:h=0}return ke.ToDropEffectName(ke.Sanitize(h,b))}HandleKey(e,t,r,i,o,a,l,c){let f=new nn;if(s(this).wo)return 0;let u=ue.ToPhysicalKey(t),m=ue.ToModifiers(o),d=ue.ToLogicalKey(r);if(mn.ShouldForward(l,i)){n.prototype.b1e.call(this,d);{let h=null;try{let y=Ae.prototype.tw.call(this);(y??null)!==null&&(f=p(nn.okt(e?0:1,u,ue.ToKeyModifiers(o,d),a&e,i,z.ToTimeSpan(c),d),f),y.F6t(x(()=>f,b=>{f=p(b,f)})))}catch(y){throw h=j(y),y}finally{n.prototype.b1e.call(this,null),h!==null&&H(h)}}}return mn.ShouldPreventDefault(u,m,l,i,r,(o&16)!==0?1:0)}HandleBeforeInput(e,t,r){let i=x(()=>o,c=>{o=p(c,o)}),o=new nn;if(s(this).wo)return 0;let a=n.prototype.oV.call(this),l=at.Classify(e,r,(a??null)!==null?1:0);switch(l|0){case 2:n.prototype.HandleText.call(this,t);break;case 3:case 4:(a??null)!==null&&n.DeleteAroundCaret(a,(l|0)===3?1:0);break;case 5:{let c=z.ToTimeSpan(Ga()),f=Ae.prototype.tw.call(this);if((f??null)!==null&&(o=p(nn.okt(0,37,0,0,13,p(c),"Enter"),o),f.F6t(i)),!s(this).wo){let u=Ae.prototype.tw.call(this);(u??null)!==null&&(o=p(nn.okt(1,37,0,0,13,p(c),"Enter"),o),u.F6t(i))}break}}return(l|0)!==0?1:0}static DeleteAroundCaret(e,t){let r=p(s(e).Uet()),i=e.qTt(),o=it.J(W.Gt(0,r.Ie()-2|0),r.Ie()),a=e.lct(o),l=it.J(r.Pe(),W.Yt(i,r.Pe()+2|0)),c=e.lct(l),f=at.DeletionRange(p(r),i,t,a,c);if(!f.Mt()){let u=p(f);s(e).rct(u,"")}}HandleText(e){if(s(this).wo)return;let t=at.SanitizeCommit(e);if(s(t).length){let r=n.prototype.oV.call(this);(r??null)!==null?r.tBt(t):Ae.prototype.tw.call(this)?.RSe(t)}}HandleComposition(e,t,r,i){s(this).wo||s(s(this).v2).Handle(e,t,r,i)}ApplyTextInputOptions(){let e=x(()=>t,r=>{t=p(r,t)}),t=new yi;if(!this.wo){let r=s(this.Ca).oV();if((r??null)!==null){t=p(r.R7(),t);let i=this.Nh(),o=hn.FirstLocaleHint(t.r5t()),a=hn.InputModeFor(e),l=hn.EnterKeyHintFor(e);Hi(i,o,a,l)}else Hi(this.Nh(),null,"text",null)}}HandleFocus(e){!s(this).wo&&(e|0)!==(this.Iu|0)&&(s(this).Iu=!!e,this.tw()?.yh0(e))}HandleActivation(e){if(s(this).wo||(e|0)===(this.LIt|0))return;s(this).LIt=!!e;let t=v(this.tw(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents");t!==null&&(t.gh0(e),t.DSe(e?1:2))}HandleLifecycle(e){if(!s(this).wo){(e|0)>=0&&(e|0)<=4||(e=0);let t=e;(t|0)!==(s(this).C1e|0)&&(s(this).C1e=t,v(this.tw(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents")?.DSe(t))}}HandleFullscreen(e){if(!s(this).wo){let t=e?3:0;t!==(s(this).OIt|0)&&(s(this).OIt=t,v(this.tw(),"[AwAUI.Platform]AwAUI.Platform.IWindowStateEvents")?.bh0(t))}}ReadSafeArea(){{let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let t=Dt((r=>Array.isArray(r)?Float64Array.from(r):r)(Ha(n.prototype.Nh.call(this))),"System.Double[]",Cs);return(t??null)!==null&&t.length>=4?ce.X2t(C(t,0,!1),C(t,1,!1),C(t,2,!1),C(t,3,!1)):ce.r0()}finally{R(e)}}catch(t){if(L(e,t)===0)return ce.r0();throw t}}}RefreshSafeArea(){let e=n.prototype.ReadSafeArea.call(this);if(ce.op_Inequality(p(e),p(s(this)._safeArea))){let r=p(e);gr(s(this),"_safeArea",r),v(this.tw(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents")?.Uh0(p(e))}let t=n.ReadPwaTitleBarInsets();if(ce.op_Inequality(p(t),p(s(this)._titleBarInsets))){let r=p(t);gr(s(this),"_titleBarInsets",r),v(this.tw(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents")?.Ch0(p(t))}}static ReadPwaTitleBarInsets(){{let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let t=Dt((r=>Array.isArray(r)?Float64Array.from(r):r)(ps()),"System.Double[]",Cs);return(t??null)!==null&&t.length>=5?Mr.ComputePwaTitleBarInsets(1,C(t,0,!1),C(t,1,!1),C(t,2,!1),C(t,3,!1),C(t,4,!1)):ce.r0()}finally{R(e)}}catch(t){if(L(e,t)===0)return ce.r0();throw t}}}HandleVisibility(e){if(!s(this).wo)switch(s(s(this).unt).SetVisible(e)|0){case 1:Fr(n.prototype.Nh.call(this));break;case 2:Mi(n.prototype.Nh.call(this))}}HandlePaste(e,t){let r;if(s(this).wo)return;let i=at.SanitizeCommit(e),o=v(Ae.prototype.tw.call(this),"[AwAUI.Platform]AwAUI.Platform.IWindowClipboardEvents");if(!(o!==null&&(r=wt.Parse(t),o.Ah0(i,r)))&&s(i).length&&!s(s(s(this).sI).Cv()).RaisePasted(this,i)){let a=n.prototype.oV.call(this);if((a??null)!==null){let l=p(a.Uet());a.rct(l,i)}else Ae.prototype.tw.call(this)?.RSe(i)}}HandleCopy(e){let t=new yi;if(s(this).wo)return null;let r=s(s(s(this).sI).Cv()).cd0();if((r??null)!==null)return r(this,!!e);let i=n.prototype.oV.call(this);if((i??null)===null)return null;let o=p(i.Uet());if(!o.Mt()&&(t=p(i.R7(),t),!t.KI())){let a=p(o),l=i.lct(a);if(e){let c=p(o);i.rct(c,"")}return l}return null}AwAUI_2EBrowser_2EITextInputSink_2EOnComposition(e){s(n.prototype.tF.call(this)).OnComposition(e)}AwAUI_2EBrowser_2EITextInputSink_2EOnCommit(e){this.HandleText(e)}Nd0(e){this.ApplyTextInputOptions()}zp0(e){return this.AwAUI_2EBrowser_2EITextInputSink_2EOnCommit(e)}pxt(e){return this.AwAUI_2EBrowser_2EITextInputSink_2EOnComposition(e)}Gd0(){return this.I1e()}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Vr=class n extends fi{constructor(e){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface","[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface","System.IDisposable","[AwAUI.Graphics]AwAUI.Graphics.NativeSurface","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserWindow/BrowserSurface"),fi.prototype.nt.call(this),this._owner=e}rF=null;_owner=null;J5=null;Ye(){return s(this._owner)._metrics.xV()}os(){return s(this._owner)._metrics.os()}GetFeature(){return Z(v(this,"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface"),"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface",!1)??s(this._owner).GetFeature()}p6t(){return Z(v(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface"),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface",!1)??s(this._owner).vd0()}Vd0(){return Z(v(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink"),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink",!1)??s(this._owner).Rd0()}Pd0(){return Z(v(this,"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface"),"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface",!1)??s(this._owner).Dd0()}Lock(){if(s(this._owner).wo)throw s(Ar("BrowserWindow"));let e=p(this.Ye());if(e.Mt()&&e.nt(1,1),!((this.rF??null)!==null&&!Te.op_Inequality(s(this.rF).Ye(),p(e)))){let t=this.rF;(t??null)===null||t.Dispose(),this.rF=null;let r=pi.RB(p(e),0);this.rF=r}return new Yr(this.rF,this._owner)}Unpremultiplied(e){if((this.J5??null)===null||Te.op_Inequality(s(this.J5).Ye(),s(e).Ye())){let r=this.J5;(r??null)===null||r.Dispose(),this.J5=null;let i=pi.RB(s(e).Ye(),0);this.J5=i}let t=Pt(s(e).Qo(),e.ot());return Hr.UnpremultiplyRgba(oi(e.bM(),t,1,"Uint8",Uint8Array),oi(s(this.J5).bM(),t,1,"Uint8",Uint8Array)),this.J5}Dispose(){let e=this.rF;(e??null)===null||e.Dispose(),this.rF=null;let t=this.J5;(t??null)===null||t.Dispose(),this.J5=null}Yue(){return this.Lock()}Z2t(e){return Yo.prototype.Z2t.call(this,e)}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Yr=class n{constructor(e,t){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface/Locked","[AwAUI.Graphics]AwAUI.Graphics.ILockedFramebuffer","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserWindow/BrowserSurface/Locked"),this.Ga=e,this._owner=t}Ga=null;pn=!1;_owner=null;bM(){return s(this.Ga).bM()}Ye(){return s(this.Ga).Ye()}Qo(){return s(this.Ga).Qo()}cn(){return s(this.Ga).cn()}Dispose(){if(!this.pn){this.pn=!0;let e=this._owner,t=this.Ga;s(e).Present(t)}}kd0(){return this.bM()}Ld0(){return this.cn()}Od0(){return this.Qo()}jd0(){return this.Ye()}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Es=(n,...e)=>n.Nd0(...e),Us=(n,...e)=>n.RequestFrame(...e);function Zl(n,e){return J(n,e,()=>n[e],t=>{n[e]=t})}g(new URL("./AwAUI/Browser/BrowserWindow.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserWindow",Vn.prototype,null,["$backing$PresentCount"],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface",Vr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface/Locked",Yr.prototype,null,[],!1]],[["[AwAUI.Browser]AwAUI.Browser.BrowserWindow::<.ctor>b__20_0|32/0/1/void<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>|","System.Action<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>",Es],["[AwAUI.Platform]AwAUI.Platform.WindowImpl::RequestFrame|32/0/0/void|","System.Action",Us]],[],["../Graphics/Backends.js","../Graphics/Bitmap.js","../Pixels.js","../Platform/DragDrop.js","../Platform/GestureInput.js","../Platform/Input.js","../Platform/TextInput.js","../Platform/WindowImpl.js","../Platform/WindowLifecycle.js","../Point.js","./Accessibility/BrowserAccessibilityBridge.js","./BrowserDragCodec.js","./BrowserNativeViewHost.js","./BrowserStorageProvider.js","./BrowserTextInput.js","./BrowserWindowChromeLogic.js","./CanvasMetrics.js","./DomKeyMap.js","./DomProtocol.js","./FrameBytes.js","./FrameScheduler.js","./PointerTranslator.js","./PresentHelpers.js","./TextComposition.js","./TextInputHintsMapping.js"],null);function Cs(n){return D(V(Float64Array),n,"System.Double",null)}var gt=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.AttachAlreadyAttached","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.AttachAlreadyAttached")}static j(e,t){return t??=new n,t}$fieldsEqual(e){return!0}},xt=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.AttachNoContext","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.AttachNoContext")}static j(e,t){return t??=new n,t}$fieldsEqual(e){return!0}},Je=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.AttachNotFound","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.AttachNotFound")}static j(e,t){return t??=new n,t}$fieldsEqual(e){return!0}},dn=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.AttachResult","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.AttachResult")}static ErrorAlreadyAttached=0;static ErrorNoContext=0;static Fields=0;static TagAlreadyAttached=0;static TagNoContext=0;static TagNotFound=0;static TagOk=0;Pg=new be;Se=0;static j(e,t){return t??=new n,t.Pg=p(e.Pg,t.Pg),t.Se=e.Se,t}$fieldsEqual(e){return!(!w(this.Se,e.Se,"System.Byte")||!w(this.Pg,e.Pg,"[AwAUI.Browser]AwAUI.Browser.AttachedCanvas"))}$hashCode(){return K(this.Se,"System.Byte")}static Jp0(e){let t=new n;return t.Kp0(e),t}Kp0(e){this.Se=3,this.Pg=p(e,this.Pg)}static n1e(e){let t=new n;return t.$p0(e),t}$p0(e){this.Se=0,p(new be,this.Pg)}static qp0(e){let t=new n;return t.Xp0(e),t}Xp0(e){this.Se=1,p(new be,this.Pg)}static Zp0(e){let t=new n;return t._p0(e),t}_p0(e){this.Se=2,p(new be,this.Pg)}td0(e){return(this.Se|0)===3?(e.set(this.Pg),1):(e.set(new be),0)}ed0(e){return e.set(new Je),(this.Se|0)===0?1:0}sd0(e){return e.set(new gt),(this.Se|0)===1?1:0}nd0(e){return e.set(new xt),(this.Se|0)===2?1:0}static Parse(e,t){let r=new Je;if((e??null)===null||!e.length)return r=new Je,n.n1e(p(r));if(e.length<7)return C(e,0,!1)!==-1?C(e,0,!1)!==-2?(r=new Je,n.n1e(p(r))):n.Zp0(new xt):n.qp0(new gt);let i=C(e,5,!1)!==1?C(e,5,!1)!==0&t:1,o=C(e,6,!1)!==0?1:0;return n.Jp0(be.J(C(e,0,!1),C(e,1,!1),C(e,2,!1),C(e,3,!1),C(e,4,!1),i,o))}},be=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.AttachedCanvas","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.AttachedCanvas>","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.AttachedCanvas")}vA=!1;cK=0;mK=0;hK=0;NV=0;IK=0;wE=!1;static j(e,t){return t??=new n,t.vA=e.vA,t.cK=e.cK,t.mK=e.mK,t.hK=e.hK,t.NV=e.NV,t.IK=e.IK,t.wE=e.wE,t}static J(e,t,r,i,o,a,l){let c=new n;return c.nt(e,t,r,i,o,a,l),c}nt(e,t,r,i,o,a,l){this.mK=e,this.cK=t,this.NV=r,this.IK=i,this.hK=o,this.vA=!!a,this.wE=!!l}i1e(){return this.mK}l1e(){return this.cK}yFt(){return this.NV}r1e(){return this.IK}u1e(){return this.hK}Cm(){return this.vA}PQ(){return this.wE}hc(){return Ne.Compute(this.i1e(),this.l1e(),this.yFt(),this.r1e(),this.u1e())}ToString(){let e=xo();return S(e,"AttachedCanvas"),S(e," { "),this.PrintMembers(e)&&M(e,32),M(e,125),ft(e)}PrintMembers(e){S(e,"CssWidth = "),S(e,Kt(this.i1e(),"System.Double")),S(e,", CssHeight = "),S(e,Kt(this.l1e(),"System.Double")),S(e,", DevicePixelRatio = "),S(e,Kt(this.yFt(),"System.Double")),S(e,", DeviceWidth = "),S(e,Kt(this.r1e(),"System.Double")),S(e,", DeviceHeight = "),S(e,Kt(this.u1e(),"System.Double")),S(e,", Alpha = "),S(e,this.Cm()?"True":"False"),S(e,", Visible = "),S(e,this.PQ()?"True":"False"),S(e,", Metrics = ");let t=this.hc();return S(e,t.ToString()),1}GetHashCode(){return Math.imul(Math.imul(Math.imul(Math.imul(Math.imul(Math.imul(ct(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.mK,"System.Double"),-1521134295)+ct(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.cK,"System.Double"),-1521134295)+ct(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.NV,"System.Double"),-1521134295)+ct(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.IK,"System.Double"),-1521134295)+ct(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.hK,"System.Double"),-1521134295)+ct(oe("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),!!this.vA,"System.Boolean"),-1521134295)+ct(oe("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),!!this.wE,"System.Boolean")|0}Equals(e){return v(e,"[AwAUI.Browser]AwAUI.Browser.AttachedCanvas")===null?0:this.id0(Z(e,"[AwAUI.Browser]AwAUI.Browser.AttachedCanvas",!0))}id0(e){let t,r,i,o,a;return je(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.mK,e.mK,"System.Double")&&je(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.cK,e.cK,"System.Double")&&je(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.NV,e.NV,"System.Double")&&je(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.IK,e.IK,"System.Double")&&je(oe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.hK,e.hK,"System.Double")&&(a=oe("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),o=this.vA,i=e.vA,r=!!o,t=!!i,je(a,r,t,"System.Boolean"))?je(oe("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),!!this.wE,!!e.wE,"System.Boolean"):0}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$objectString(){return this.ToString()}zt(e){return this.Equals(e)}Ft(){return this.GetHashCode()}};g(new URL("./AwAUI/Browser/AttachResult.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.AttachAlreadyAttached",gt.prototype,gt.j,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachNoContext",xt.prototype,xt.j,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachNotFound",Je.prototype,Je.j,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachResult",dn.prototype,dn.j,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachedCanvas",be.prototype,be.j,[],!1]],[],[],["./CanvasMetrics.js"],null);var Yn=class{nt(){}};var Xn=class n extends Yn{constructor(){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserLauncher","[AwAUI.Platform]AwAUI.Platform.Launcher","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserLauncher"),Yn.prototype.nt.call(this)}};g(new URL("./AwAUI/Browser/BrowserLauncher.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserLauncher",Xn.prototype,null,[],!1]],[],[],["../Platform/Launcher.js"],null);var $n=class{nt(){}};var Kn=class n extends $n{constructor(){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserLocationHistoryService","[AwAUI.Platform]AwAUI.Platform.LocationHistoryService","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserLocationHistoryService"),$n.prototype.nt.call(this)}LocationChanged=null;Ua=!1;EnsureInitialized(){this.Ua||(this.Ua=!0,fs())}HandleExternalLocationChanged(e){let t=this.LocationChanged;(t??null)!==null&&t(e||"/")}};g(new URL("./AwAUI/Browser/BrowserLocationHistoryService.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserLocationHistoryService",Kn.prototype,null,[],!1]],[],[],["../Platform/LocationHistoryService.js"],null);var Qn=class{Activated=null;Dismissed=null;nt(){}OnActivated(e){(0,this.Activated)?.(e)}OnDismissed(e){(0,this.Dismissed)?.(e)}},Jn=class n{constructor(e,t,r){A(this,["[AwAUI.Platform]AwAUI.Platform.NotificationActivatedEventArgs","System.Object"],n.prototype,null,"AwAUI.Platform.NotificationActivatedEventArgs"),this.jjt=e??"",this.ld0=t,this.rd0=r}ld0=null;jjt=null;rd0=null},Zn=class n{constructor(e,t){A(this,["[AwAUI.Platform]AwAUI.Platform.NotificationDismissedEventArgs","System.Object"],n.prototype,null,"AwAUI.Platform.NotificationDismissedEventArgs"),this.jjt=e??"",this.rb=t}jjt=null;rb=0};g(new URL("./AwAUI/Platform/Notifications.js",import.meta.url).href,[["[AwAUI.Platform]AwAUI.Platform.NotificationActivatedEventArgs",Jn.prototype,null,[],!1],["[AwAUI.Platform]AwAUI.Platform.NotificationDismissedEventArgs",Zn.prototype,null,[],!1]],[],[],[],null);var er=class n extends Qn{constructor(){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserNotificationService","[AwAUI.Platform]AwAUI.Platform.NotificationService","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserNotificationService"),this.Hjt=Xe(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.String>","System.Collections.Generic.KeyValuePair<System.String, System.String>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),Qn.prototype.nt.call(this)}vB0=0;Hjt=null;HandleActivated(e){let t;se(this.Hjt,e,x(()=>t,r=>{t=r}),null,"System.String"),this.OnActivated(new Jn(e,null,t))}HandleClosed(e){en(this.Hjt,e,"System.String"),this.OnDismissed(new Zn(e,1))}};g(new URL("./AwAUI/Browser/BrowserNotifications.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserNotificationService",er.prototype,null,[],!1]],[],[],["../Platform/Notifications.js"],null);var tr=class{Changed=null;Ya(){return p(null)}BQ(){return 0}E5t(){return tt.Sh(500n)}ABt(){return 4}ha0(){return 16}yEt(){return 2}xSe(){return 2}fUt(){return 1}add_Changed(e){let t,r=this.Changed;do{t=r;let i=le(Ct(t,e),"System.Action");r=Be(Q(this,"Changed",Rs),i,t)}while(r!==t)}remove_Changed(e){let t,r=this.Changed;do{t=r;let i=le(Et(t,e),"System.Action");r=Be(Q(this,"Changed",Rs),i,t)}while(r!==t)}OnChanged(){(0,this.Changed)?.()}nt(){}};function Rs(n,e){return J(n,e,()=>n[e],t=>{n[e]=t})}var bt=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot>","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.BrowserPlatformSettingsSnapshot")}$backing$AccentColor=null;dxt=!1;Sxt=!1;gxt=!1;static j(e,t){return t??=new n,t.$backing$AccentColor=p(e.$backing$AccentColor,t.$backing$AccentColor),t.dxt=e.dxt,t.Sxt=e.Sxt,t.gxt=e.gxt,t}static J(e,t,r,i){let o=new n;return o.nt(e,t,r,i),o}nt(e,t,r,i){this.Sxt=!!e,this.$backing$AccentColor=p(t,this.$backing$AccentColor),this.gxt=!!r,this.dxt=!!i}BQ(){return this.Sxt}Ya(){return p(this.$backing$AccentColor)}Uxt(){return this.gxt}Cxt(){return this.dxt}ud0(e){return(this.BQ()|0)===(e.BQ()|0)&&cr(p(this.Ya()),p(e.Ya()),"[AwAUI.Foundation]AwAUI.Color")&&(this.Uxt()|0)===(e.Uxt()|0)&&(this.Cxt()|0)===(e.Cxt()|0)?1:0}Equals(e){let t=new n,r=v(e,"[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot");return r!==null&&(t=Z(r,"[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot",!0),1)?this.ud0(p(t)):0}GetHashCode(){return At.Hp0(this.BQ()?1:0,K(p(this.Ya()),"[AwAUI.Foundation]AwAUI.Color"))}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}zt(e){return this.Equals(e)}Ft(){return this.GetHashCode()}},yn=class n{static ParsePreferenceFlags(e){return(e??null)===null||e.length<2?D(null,2,"System.Boolean",null):D(null,2,"System.Boolean",[C(e,0,!1)!==0,C(e,1,!1)!==0])}static ParseSettings(e){let t=new Ve;if(!e)return new bt;let r=Oe(e,124,0),i=s(r).length?C(r,0,!1)==="1":0,o=null;s(r).length>=3&&C(r,1,!1)==="1"&&n.TryParseCssColor(C(r,2,!1),x(()=>t,c=>{t=p(c,t)}))&&(o=p(p(t)));let a=s(r).length>3?C(r,3,!1)==="1":0,l=s(r).length>4?C(r,4,!1)==="1":0;return bt.J(i,p(o),a,l)}static TryParseCssColor(e,t){if(t.set(new Ve),Jt(e))return 0;let r=pt(e);return s(r).length?r.charCodeAt(0)===35?Ve.C3e(r,t):n.StartsWithFunction(r,"rgb")||n.StartsWithFunction(r,"rgba")?n.TryParseRgb(r,t):n.StartsWithFunction(r,"color")?n.TryParseColorSrgb(r,t):0:0}static StartsWithFunction(e,t){return s(e).length>s(t).length&&qo(e,t,5)&&(Ue(e,t.length)|0)===40?1:0}static TryParseRgb(e,t){let r,i,o;t.set(new Ve);let a=Qt(e,40),l=si(e,41);if((a|0)<0||(l|0)<=(a|0))return 0;let c=li(Go(Ee(e,a+1|0,l-a-1|0),47,32),D(V(Uint16Array),3,"System.Char",[44,32,9]),1);return s(c).length<3||!n.TryParseByte(C(c,0,!1),255,x(()=>r,f=>{r=f|0}))||!n.TryParseByte(C(c,1,!1),255,x(()=>i,f=>{i=f|0}))||!n.TryParseByte(C(c,2,!1),255,x(()=>o,f=>{o=f|0}))?0:(t.set(Ve.FromRgb(r,i,o)),1)}static TryParseColorSrgb(e,t){let r,i,o;t.set(new Ve);let a=Qt(e,40),l=si(e,41);if((a|0)<0||(l|0)<=(a|0))return 0;let c=pt(Ee(e,a+1|0,l-a-1|0)),f=Qt(c,32);if((f|0)<0||!Do(Ee(c,0,f),"srgb",5))return 0;let u=li(vr(c,f+1|0),D(V(Uint16Array),2,"System.Char",[32,9]),1);return s(u).length<3||!n.TryParseUnit(C(u,0,!1),x(()=>r,m=>{r=globalThis.Math.fround(m)}))||!n.TryParseUnit(C(u,1,!1),x(()=>i,m=>{i=globalThis.Math.fround(m)}))||!n.TryParseUnit(C(u,2,!1),x(()=>o,m=>{o=globalThis.Math.fround(m)}))?0:(t.set(Ve.J(r,i,o,1)),1)}static TryParseByte(e,t,r){let i,o,a;if(r.set(0),e=pt(e),ai(e,"%",4)){if(!Bt(Ee(e,0,s(e).length-1),167,te("System.Globalization.CultureInfo|System.IFormatProvider"),x(()=>o,l=>{o=l})))return 0;i=o*t/100}else if(!Bt(e,167,te("System.Globalization.CultureInfo|System.IFormatProvider"),x(()=>i,l=>{i=l})))return 0;return Number.isNaN(i)||(a=i,globalThis.Math.abs(a)===1/0)?0:(r.set(globalThis.Math.min(globalThis.Math.max(W.vo(W.ye(0,W.E0(t,i))),0),255)|0),1)}static TryParseUnit(e,t){let r,i,o;return t.set(globalThis.Math.fround(0)),ai(e,"%",4)?Bt(Ee(e,0,s(e).length-1),167,te("System.Globalization.CultureInfo|System.IFormatProvider"),x(()=>i,a=>{i=a}))?(t.set(globalThis.Math.fround(W.ye(0,W.E0(100,i))/100)),1):0:!Bt(e,167,te("System.Globalization.CultureInfo|System.IFormatProvider"),x(()=>r,a=>{r=a}))||Number.isNaN(r)||(o=r,globalThis.Math.abs(o)===1/0)?0:(t.set(globalThis.Math.fround(W.ye(0,W.E0(1,r)))),1)}};g(new URL("./AwAUI/Browser/BrowserPreferenceCodec.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot",bt.prototype,bt.j,[],!1]],[],[],["../Color.js","../HashCodeCompat.js"],null);var nr=class n extends tr{constructor(){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettings","[AwAUI.Platform]AwAUI.Platform.PlatformSettings","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserPlatformSettings",["_accentColor"]),tr.prototype.nt.call(this)}_accentColor=null;Qjt=!1;Yjt=!1;Ua=!1;zjt=!1;BQ(){return this.Yjt}Ya(){return p(this._accentColor)}yEt(){return this.zjt?1:2}xSe(){return this.Qjt?1:2}Initialize(){if(!this.Ua){this.Ua=!0;{let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{this.Apply(yn.ParseSettings(Qa()))}finally{R(e)}}catch(t){if(L(e,t)===0)this.Apply(new bt);else throw t}}}}Refresh(){if(this.Ua){let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{this.Apply(yn.ParseSettings(Ka()))}finally{R(e)}}catch(t){if(L(e,t)!==0)throw t}}}Apply(e){let t=(e.BQ()|0)!==(this.Yjt|0)||!cr(p(e.Ya()),p(this._accentColor),"[AwAUI.Foundation]AwAUI.Color")||(e.Uxt()|0)!==(this.zjt|0)||(e.Cxt()|0)!==(this.Qjt|0)?1:0,r=e.BQ();this.Yjt=!!r;let i=p(e.Ya());this._accentColor=p(i,this._accentColor);let o=e.Uxt();this.zjt=!!o;let a=e.Cxt();this.Qjt=!!a,t&&this.OnChanged()}},rr=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPreferences","[AwAUI.Platform]AwAUI.Platform.IAppearancePreference","[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserPreferences")}PrefersDarkChanged=null;PrefersReducedMotionChanged=null;Ua=!1;GIt=!1;VIt=!1;od0(){return this.GIt}d4(){return this.VIt}add_PrefersDarkChanged(e){let t,r=this.PrefersDarkChanged;do{t=r;let i=le(Ct(t,e),"System.Action<System.Boolean>");r=Be(Q(this,"PrefersDarkChanged",Xr),i,t)}while(r!==t)}remove_PrefersDarkChanged(e){let t,r=this.PrefersDarkChanged;do{t=r;let i=le(Et(t,e),"System.Action<System.Boolean>");r=Be(Q(this,"PrefersDarkChanged",Xr),i,t)}while(r!==t)}add_PrefersReducedMotionChanged(e){let t,r=this.PrefersReducedMotionChanged;do{t=r;let i=le(Ct(t,e),"System.Action<System.Boolean>");r=Be(Q(this,"PrefersReducedMotionChanged",Xr),i,t)}while(r!==t)}remove_PrefersReducedMotionChanged(e){let t,r=this.PrefersReducedMotionChanged;do{t=r;let i=le(Et(t,e),"System.Action<System.Boolean>");r=Be(Q(this,"PrefersReducedMotionChanged",Xr),i,t)}while(r!==t)}Initialize(){if(!this.Ua){this.Ua=!0;{let e=B(t=>{try{if((()=>{let r=v(t,"System.Exception");return r!==null&&v(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let t=yn.ParsePreferenceFlags(Dt((o=>Array.isArray(o)?Float64Array.from(o):o)(Xa()),"System.Double[]",ec)),r=C(t,0,!1)&255;this.GIt=!!r;let i=C(t,1,!1)&255;this.VIt=!!i}finally{R(e)}}catch(t){if(L(e,t)===0)this.GIt=!1,this.VIt=!1;else throw t}}}}HandleChange(e,t){switch(e|0){case 0:if((this.GIt|0)!==(t|0)){this.GIt=!!t;let r=this.PrefersDarkChanged;(r??null)===null||r(!!t)}break;case 1:if((this.VIt|0)!==(t|0)){this.VIt=!!t;let r=this.PrefersReducedMotionChanged;(r??null)===null||r(!!t)}}}Dm0(e){return this.add_PrefersDarkChanged(e)}Nm0(){return this.od0()}uh0(e){return this.remove_PrefersDarkChanged(e)}vm0(e){return this.add_PrefersReducedMotionChanged(e)}Wwe(){return this.d4()}rh0(e){return this.remove_PrefersReducedMotionChanged(e)}};function Xr(n,e){return J(n,e,()=>n[e],t=>{n[e]=t})}g(new URL("./AwAUI/Browser/BrowserPreferences.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettings",nr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserPreferences",rr.prototype,null,[],!1]],[],[],["../Platform/PlatformSettings.js","./BrowserPreferenceCodec.js"],null);function ec(n){return D(V(Float64Array),n,"System.Double",null)}var ir=class{Changed=null;OnChanged(){(0,s(this).Changed)?.()}nt(){}},vn=class n{constructor(e,t,r,i,o){A(this,["[AwAUI.Platform]AwAUI.Platform.Screen","System.Object"],n.prototype,null,"AwAUI.Platform.Screen",["$backing$Bounds","$backing$WorkingArea"]),this.De=e??"";let a=p(t);this.$backing$Bounds=p(a,this.$backing$Bounds);let l=p(r);this.$backing$WorkingArea=p(l,this.$backing$WorkingArea);let c=i>0&&Math.abs(i)!==1/0?i:1;this.o1e=c,this.kbt=!!o}$backing$Bounds=new we;kbt=!1;De=null;o1e=0;$backing$WorkingArea=new we;Ot(){return this.De}Te(){return p(this.$backing$Bounds)}a1e(){return p(this.$backing$WorkingArea)}Wjt(){return this.o1e}Jjt(){return this.kbt}ToString(){let e=Vt(4,4),t=this.Ot();Se(e,t),Ie(e," ");let r=Re("[AwAUI.Foundation]AwAUI.Rect",this.Te(),!0);Se(e,r),Ie(e," @");let i=Re("System.Double",this.Wjt(),!0);return Se(e,i),Ie(e,"x"),Se(e,this.Jjt()?" (primary)":""),Yt(e)}$objectString(){return this.ToString()}};g(new URL("./AwAUI/Platform/Screens.js",import.meta.url).href,[["[AwAUI.Platform]AwAUI.Platform.Screen",vn.prototype,null,[],!1]],[],[],["../Rect.js"],null);var or=class n extends ir{constructor(){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserScreens","[AwAUI.Platform]AwAUI.Platform.Screens","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserScreens"),ir.prototype.nt.call(this);{let r=B(i=>{try{if((()=>{let o=v(i,"System.Exception");return o!==null&&v(o,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{Ya()}finally{R(r)}}catch(i){if(L(r,i)!==0)throw i}}let e=n.ReadScreen(),t=D(null,1,"[AwAUI.Platform]AwAUI.Platform.Screen",[e]);this.ZB=t,this.Kjt=e}ZB=null;Kjt=null;Refresh(){let e=n.ReadScreen();if(!(s(s(this).ZB).length===1&&n.Same(this.Kjt,e))){let t=D(null,1,"[AwAUI.Platform]AwAUI.Platform.Screen",[e]);s(this).ZB=t,this.Kjt=e,this.OnChanged()}}static Same(e,t){return(s(e).Ot()??null)===(s(t).Ot()??null)&&we.op_Equality(e.Te(),t.Te())&&we.op_Equality(e.a1e(),t.a1e())&&e.Wjt()===t.Wjt()&&(e.Jjt()|0)===(t.Jjt()|0)?1:0}static ReadScreen(){let e;{let r=B(i=>{try{if((()=>{let o=v(i,"System.Exception");return o!==null&&v(o,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{e=Va()??""}finally{R(r)}}catch(i){if(L(r,i)===0)e="";else throw i}}let t=Oe(e,124,0);if(s(t).length>=8){let r=new Float64Array(7),i=1;for(let o=0;o<r.length;o++)if(!Bt(C(t,o+1|0,!1),167,te("System.Globalization.CultureInfo|System.IFormatProvider"),zo(r,o,!1))){i=0;break}if(i){let o=r[0],a=r[1],l=r[2],c=r[3],f=r[4],u=r[5],m=r[6];if(o>0&&a>0&&l>0&&c>0)return new vn(C(t,0,!1)?C(t,0,!1):"Browser",we.u0(0,0,Math.fround(o),Math.fround(a)),we.u0(Math.fround(f),Math.fround(u),Math.fround(l),Math.fround(c)),m,1)}}return new vn("Browser",we.hs(),we.hs(),1,1)}};g(new URL("./AwAUI/Browser/BrowserScreens.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserScreens",or.prototype,null,[],!1]],[],[],["../Platform/Screens.js","../Rect.js"],null);var ar=class n{constructor(e){A(this,["[AwAUI.Browser]AwAUI.Browser.DispatchQueue","System.Object"],n.prototype,null,"AwAUI.Browser.DispatchQueue"),this._queue=ea("System.Collections.Generic.Queue<System.Action>",null),this.nHt=e??(()=>{throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"requestDrain")})()}_queue=null;nHt=null;jIt=!1;Enqueue(e){let t;if((e??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"action");let r=this._queue;We(r);{let i=null;try{Zo(this._queue,e),t=(this.jIt|0)===0?1:0,this.jIt=!0}catch(o){throw i=j(o),o}finally{Me(r),i!==null&&H(i)}}t&&s(this.nHt)()}Drain(){let e,t,r,i=this._queue;We(i);{let o=null;try{e=br(this._queue),this.jIt=!1}catch(a){throw o=j(a),a}finally{Me(i),o!==null&&H(o)}}{let o=null;try{for(let a=0;a<(e|0);a++){let l=this._queue;We(l);{let c=null;try{if(!br(this._queue))break;t=ta(this._queue)}catch(f){throw c=j(f),f}finally{Me(l),c!==null&&H(c)}}s(t)()}}catch(a){throw o=j(a),a}finally{{let a=this._queue;We(a);{let l=null;try{r=(br(this._queue)|0)>0&&(this.jIt|0)===0?1:0,r&&(this.jIt=!0)}catch(c){throw l=j(c),c}finally{Me(a),l!==null&&H(l)}}r&&s(this.nHt)()}o!==null&&H(o)}}}};g(new URL("./AwAUI/Browser/DispatchQueue.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.DispatchQueue",ar.prototype,null,[],!1]],[],[],[],null);var $r=class n{constructor(){A(this,["[AwAUI.Browser]<PrivateImplementationDetails>","System.Object"],n.prototype,null,"<PrivateImplementationDetails>")}static ThrowSwitchExpressionException(e){throw s(ko(e))}},Kr=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher","[AwAUI.Foundation]AwAUI.Threading.IDispatcher","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserDispatcher"),this.B1e=ei()|0,this.iHt=ro(),this._queue=new ar(jt(this,Ts,"[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher::RequestDrain|32/0/0/void|","System.Action",1,0))}iHt=null;_queue=null;B1e=0;CheckAccess(){return(ei()|0)===(this.B1e|0)?1:0}Post(e){s(this._queue).Enqueue(e)}Drain(){s(this._queue).Drain()}RequestDrain(){if(this.CheckAccess())Wi();else if((this.iHt??null)!==null){let e=this.iHt,t=sr.Uz??=jt(sr.Bt,_s,"[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c::<RequestDrain>b__7_0|32/0/1/void<object>|","System.Threading.SendOrPostCallback",2,1,null,!0);typeof s(e).N$=="function"?e.N$(t,null):io(e,t,null)}}fn(){return this.CheckAccess()}Gl(e){return this.Post(e)}},sr=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserDispatcher/<>c")}static Uz=null;static Bt=null;static{n.Bt=new n}Hd0(e){Wi()}},St=class n extends ui{constructor(){super(),A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform","[AwAUI.Platform]AwAUI.Platform.PlatformBackend","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserPlatform"),this.ae=new Kr,this.Bxt=Zt("System.Collections.Generic.Dictionary<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserWindow>","System.Collections.Generic.KeyValuePair<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserWindow>"),this.Zb=Co(64,"System.Threading.Tasks.TaskCompletionSource<System.Boolean>","System.Boolean"),this.E1e=new zn,this.lHt=1,ui.prototype.nt.call(this)}static s_current=null;E1e=null;DB0=null;ae=null;Zb=null;M1e=null;rHt=null;lHt=0;PB=null;uHt=null;oHt=null;fg=null;NB0=null;Vb=null;Bxt=null;static get_Current(){return n.s_current}static CreateAsync(e){return _t((function*(){if((n.s_current??null)!==null)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"Only one BrowserPlatform may be created per runtime.",null,null);let t=new n;n.s_current=t;{let r=B(i=>0);try{try{let i=De(Le(Ni(),1));if(!Ge(i)){let o=i;R(r);try{yield o}finally{Lt(r,r)}}return Fe(i),t}finally{R(r)}}catch(i){throw L(r,i)===0&&(n.s_current=null),i}}})(),"System.Threading.Tasks.Task<[AwAUI.Browser]AwAUI.Browser.BrowserPlatform>")}Vl(){return this.ae}AttachCanvas(e,t){let r=new be,i=new be,o=new Je,a=new gt,l=new xt;if((e??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"canvasId");Xo.VerifyAccess(this.ae),(t??null)===null&&(t=new Jr);let c=this.lHt;this.lHt=c+1|0;let f=s(t).Qd0()|(s(t).Yd0()?2:0)|(s(t).zd0()?4:0)|(s(t).T1e()?8:0),u=s(t).YR(),m=dn.Parse(Dt((y=>Array.isArray(y)?Float64Array.from(y):y)(Oa(c,e,!!u,f)),"System.Double[]",tc),s(t).YR());if(m.td0(x(()=>i,y=>{i=p(y,i)})))r=p(i);else{if(m.ed0(x(()=>o,y=>{o=p(y,o)}))){let y="No <canvas> element with id '"+(e??"")+"'.";throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],y??"Value does not fall within the expected range.",null,"canvasId")}if(m.sd0(x(()=>a,y=>{a=p(y,a)}))){let y="The <canvas> '"+(e??"")+"' is already attached to a window.";throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],y??"Operation is not valid due to the current state of the object.",null,null)}if(m.nd0(x(()=>l,y=>{l=p(y,l)}))){let y="Cannot get a 2D context for <canvas> '"+(e??"")+"' (it already has another context type).";throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],y??"Operation is not valid due to the current state of the object.",null,null)}$r.ThrowSwitchExpressionException(Re("[AwAUI.Browser]AwAUI.Browser.AttachResult",m,!0))}let d=p(r),h=new Vn(this,c,e,t,x(()=>d,y=>{d=p(y,d)}));return rt(this.Bxt,c,h,"System.Int32"),h}Exit(){Eo(this.Zb,!0)}Wd0(){return this.aHt()}aHt(){let e=s(this).PB;if((e??null)===null){let t=new er;s(this).PB=t,e=t}return e}Jd0(){if((s(this).rHt??null)===null){let e=new Kn;e.EnsureInitialized(),s(this).rHt=e}return s(this).rHt}GetService(){let e=v(this,"[AwAUI.Platform]AwAUI.Platform.PlatformSettings");return e!==null?e:Z(v(n.prototype.Cv.call(this),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Z(v(this.Kd0(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Z(v(this.fxt(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Z(v(this.yxt(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Z(v(this.Wd0(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Z(v(this.F1e(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)}sHt(){if((s(this).uHt??null)===null){let e=new rr;e.Initialize(),s(this).uHt=e}return s(this).uHt}F1e(){if((s(this).fg??null)===null){let e=new nr;e.Initialize(),s(this).fg=e}return s(this).fg}Kd0(){let e=this.oHt;if((e??null)===null){let t=new or;this.oHt=t,e=t}return e}yxt(){let e=this.M1e;if((e??null)===null){let t=new Xn;this.M1e=t,e=t}return e}fxt(){let e=this.Vb;if((e??null)===null){let t=new wt;this.Vb=t,e=t}return e}Cv(){return this.E1e}FindWindow(e){let t;return se(s(this).Bxt,e,x(()=>t,r=>{t=r}),null,"System.Int32")?t:null}Remove(e){en(this.Bxt,s(e).Nh(),"System.Int32")}DrainDispatcher(){s(s(this).ae).Drain()}RefreshScreens(){s(this).oHt?.Refresh()}},Qr=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform/<CreateAsync>d__18","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],n.prototype,n.j,"AwAUI.Browser.BrowserPlatform/<CreateAsync>d__18")}ln=null;$builder=null;Iy=null;ze=0;static j(e,t){return t??=new n,t.ln=e.ln,t.$builder=e.$builder,t.Iy=e.Iy,t.ze=e.ze,t}$fieldsEqual(e){return!(!w(this.ze,e.ze,"System.Int32")||!w(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<[AwAUI.Browser]AwAUI.Browser.BrowserPlatform>")||!w(this.Iy,e.Iy,"[AwAUI.Browser]AwAUI.Browser.BrowserPlatform")||!w(this.ln,e.ln,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter"))}$hashCode(){return K(this.ze,"System.Int32")}MoveNext(){let e,t,r=this.ze;{let i=B(o=>1);try{try{if(r){if((St.s_current??null)!==null)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"Only one BrowserPlatform may be created per runtime.",null,null);this.Iy=new St,St.s_current=this.Iy}{let o=B(a=>0);try{try{if(r){if(t=De(Le(Ni(),1)),!Ge(t)){this.ze=0,this.ln=t,Ut(Q(J(this,null,()=>this,a=>{p(a,this)}),"$builder",a=>J(a,"$builder",()=>a.get().$builder,l=>{a.get().$builder=l}),!0),x(()=>t,a=>{t=a}),this,a=>a.MoveNext());return}}else t=this.ln,this.ln=null,this.ze=-1;Fe(t)}finally{R(o)}}catch(a){throw L(o,a)===0&&(St.s_current=null),a}}e=this.Iy}finally{R(i)}}catch(o){if(L(i,o)===1){let l=o;this.ze=-2,this.Iy=null,Rt(this.$builder,l);return}else throw o}}this.ze=-2,this.Iy=null,Tt(this.$builder,e)}},Jr=class n{constructor(){A(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindowOptions","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserWindowOptions"),this.x1e=!0,this.v1e=!0,this.R1e=!0,this.$d0=!0}qd0=!1;R1e=!1;x1e=!1;$d0=!1;Xd0=!1;v1e=!1;D1e=!1;YR(){return this.Xd0}Qd0(){return this.x1e}Yd0(){return this.v1e}zd0(){return this.R1e}xd0(){return this.qd0}T1e(){return this.D1e}N1e(e){this.D1e=!!e}},Ts=(n,...e)=>n.RequestDrain(...e),_s=(n,...e)=>n.Hd0(...e);g(new URL("./AwAUI/Browser/BrowserPlatform.js",import.meta.url).href,[["[AwAUI.Browser]<PrivateImplementationDetails>",$r.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher",Kr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c",sr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform",St.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform/<CreateAsync>d__18",Qr.prototype,Qr.j,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWindowOptions",Jr.prototype,null,[],!1]],[["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher::RequestDrain|32/0/0/void|","System.Action",Ts],["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c::<RequestDrain>b__7_0|32/0/1/void<object>|","System.Threading.SendOrPostCallback",_s]],[["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform",St,[["s_current","s_current",!1]]]],["../Platform/PlatformBackend.js","../Threading/IDispatcher.js","./AttachResult.js","./BrowserLauncher.js","./BrowserLocationHistoryService.js","./BrowserNotifications.js","./BrowserPreferences.js","./BrowserScreens.js","./BrowserStorageProvider.js","./BrowserTextInput.js","./BrowserWindow.js","./DispatchQueue.js"],null);function tc(n){return D(V(Float64Array),n,"System.Double",null)}export{Zi as a,nl as b,rl as c,il as d,Om as e,As as f,qm as g,Ji as h,km as i,xs as j,Ss as k,Gr as l,Or as m,qr as n,St as o,Jr as p,Ir as q,rn as r,ot as s,Cr as t,Mt as u,_e as v,mf as w,pf as x};
